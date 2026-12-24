// LicenseRef-MITNC-1.0
// Non-displayed WinForms regression test. Use only the installer we just built.
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;

static class TestUi {
    const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;
    static Type type;
    static Form form;
    static Button action;
    static T Field<T>(string name) {
        return (T)type.GetField(name, Instance).GetValue(form);
    }
    static void Require(bool ok, string message) {
        if (!ok) throw new InvalidOperationException(message);
    }
    static void WaitForWorker(string expected, bool completed) {
        Require(Field<bool>("busy") && !action.Enabled, "Primary action available during background work");
        Stopwatch timer = Stopwatch.StartNew();
        while (Field<bool>("busy") && timer.ElapsedMilliseconds < 30000) {
            Application.DoEvents();
            Thread.Sleep(5);
        }
        string actual = Field<object>("state").ToString();
        Console.WriteLine("{0}: {1}, primary={2}, browse={3}, rescan={4}, lang={5}, done={6}",
            actual, action.Text, action.Enabled, Field<Button>("browse").Enabled,
            Field<Button>("rescan").Enabled, Field<Button>("lang").Enabled, Field<bool>("done"));
        Require(!Field<bool>("busy"), "Background work timed out");
        Require(actual == expected && Field<bool>("done") == completed, "Unexpected result, expected " + expected);
        Require(action.Enabled, "Primary action still disabled after " + actual);
        foreach (string name in new []{"browse", "rescan", "lang"})
            Require(Field<Button>(name).Enabled, "Disabled control: " + name);
    }
    // Exercise the actual event handler without creating a visible window.
    static void InvokeEnabled(Button button) {
        Require(button.Enabled, "Disabled action");
        typeof(Button).GetMethod("OnClick", Instance).Invoke(button, new object[]{EventArgs.Empty});
    }
    [STAThread] static int Main(string[] args) {
        try {
            if (args.Length != 4) return 2;
            string file = Path.GetFullPath(args[1]);
            string scenario = args[2];
            Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(args[3]);
            type = Assembly.LoadFrom(Path.GetFullPath(args[0])).GetType("JourneyPlus.Setup",true);
            Application.EnableVisualStyles();
            using (form = (Form)Activator.CreateInstance(type, Instance, null, new object[]{file}, null)) {
                action = Field<Button>("change");
                string expected = scenario == "InstallCopy" ? "Ready" : scenario;
                type.GetMethod("CheckPath", Instance).Invoke(form, new object[]{false});
                WaitForWorker(expected, false);
                InvokeEnabled(Field<Button>("rescan"));
                WaitForWorker(expected, false);
                if (scenario == "InstallCopy") {
                    Require(File.Exists(Path.Combine(Path.GetDirectoryName(file), "test-copy-only.flag")),
                        "InstallCopy requires an explicitly marked test directory");
                    InvokeEnabled(action);
                    WaitForWorker("Installed", true);
                    Require(action.Text == "Done" || action.Text == "完成", "Unexpected completion button");
                    InvokeEnabled(Field<Button>("rescan"));
                    WaitForWorker("Installed", false);
                    Require(action.Text == "Uninstall and restore" || action.Text == "卸载并还原",
                        "Unexpected restore button");
                } else if (scenario == "Unsupported" || scenario == "Conflict") {
                    InvokeEnabled(action);
                    WaitForWorker(scenario, false);
                }
            }
            return 0;
        } catch(Exception e) {
            Console.Error.WriteLine(e.GetBaseException().Message);
            return 1;
        }
    }
}
