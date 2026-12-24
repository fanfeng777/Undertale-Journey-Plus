// LicenseRef-MITNC-1.0
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyTitle("Journey Plus v1 Setup")]
[assembly: AssemblyProduct("Journey Plus v1")]
[assembly: AssemblyCompany("Journey Plus Contributors")]
[assembly: AssemblyCopyright("Copyright (c) 2026 Journey Plus Contributors")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.1.0")]
[assembly: AssemblyInformationalVersion("v1.0.1")]

namespace JourneyPlus {
    internal sealed class Setup : Form {
        readonly Color ink=Color.FromArgb(16,20,28);
        readonly Color panel=Color.FromArgb(27,34,45);
        readonly Color mint=Color.FromArgb(104,235,204);
        readonly Color amber=Color.FromArgb(255,214,112);
        readonly Color dim=Color.FromArgb(180,193,211);
        bool zh=CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="zh";
        bool busy, done;
        string file;
        Status state=Status.Missing;
        Label pathLabel, status, detail, note, subtitle;
        Button change, browse, rescan, lang, about;
        ProgressBar progress;
        string T(string cn,string en){return zh?cn:en;}

        [STAThread] static int Main(string[] args) {
            bool dropped=args.Length==1 && Path.GetFileName(args[0]).Equals("data.win",StringComparison.OrdinalIgnoreCase);
            if(args.Length!=0 && !dropped) {
                if(args.Length!=2 || (args[0]!="--check" && args[0]!="--install" && args[0]!="--uninstall"))return 2;
                try {
                    var session=new Install(args[1]);
                    Status s=session.Check();
                    if(args[0]=="--check")return s==Status.Ready?0:s==Status.Installed?1:10+(int)s;
                    bool install=args[0]=="--install";
                    if(s!=(install?Status.Ready:Status.Installed))return 10+(int)s;
                    return session.Change(install)==(install?Status.Installed:Status.Ready)?0:3;
                } catch { return 4; }
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Setup(dropped?args[0]:null));
            return 0;
        }
        Label TextAt(int x,int y,int w,int h,float size,Color color,bool bold) {
            var label=new Label {Bounds=new Rectangle(x,y,w,h),BackColor=Color.Transparent,ForeColor=color,
                TextAlign=ContentAlignment.MiddleLeft, UseMnemonic=false,
                Font=new Font("Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel)};
            Controls.Add(label);
            return label;
        }
        Button ActionAt(int x,int y,int w,int h,EventHandler click) {
            var b=new Button {Bounds=new Rectangle(x,y,w,h),BackColor=panel,ForeColor=Color.White,
                FlatStyle=FlatStyle.Flat,UseVisualStyleBackColor=false, Cursor=Cursors.Hand,
                Font=new Font("Microsoft YaHei UI",14,FontStyle.Bold,GraphicsUnit.Pixel)};
            b.FlatAppearance.BorderSize=0;
            b.Click+=click;
            Controls.Add(b);
            return b;
        }
        Setup(string selected) {
            file=selected;
            Text="Journey Plus v1";
            ClientSize=new Size(580,452);
            BackColor=ink;
            ForeColor=Color.White;
            Font=new Font("Microsoft YaHei UI",10);
            StartPosition=FormStartPosition.CenterScreen;
            FormBorderStyle=FormBorderStyle.FixedSingle;
            MaximizeBox=false;
            AutoScaleMode=AutoScaleMode.None;
            DoubleBuffered=true;
            Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            TextAt(80,22,345,40,28,Color.White,true).Text="Journey Plus v1";
            subtitle=TextAt(82,61,365,23,13,dim,false);
            lang=ActionAt(450,32,98,38,delegate{zh=!zh; UpdateLabels();});
            pathLabel=TextAt(32,110,363,32,15,Color.White,true);
            browse=ActionAt(404,106,144,40,Choose);
            status=TextAt(32,169,516,36,21,mint,true);
            detail=TextAt(32,207,516,64,14,dim,false);
            progress=new ProgressBar {Bounds=new Rectangle(32,277,516,4),Style=ProgressBarStyle.Marquee,Visible=false};
            Controls.Add(progress);
            change=ActionAt(32,295,365,54,Perform);
            change.Font=new Font("Microsoft YaHei UI",17,FontStyle.Bold,GraphicsUnit.Pixel);
            rescan=ActionAt(407,295,141,54,delegate{done=false; CheckPath(false);});
            note=TextAt(32,358,516,38,13,dim,false);
            about=ActionAt(28,406,310,32,Information);
            about.BackColor=ink;
            about.ForeColor=mint;
            about.TextAlign=ContentAlignment.MiddleLeft;
            var version=TextAt(368,406,180,32,12,dim,false);
            version.Text="WINDOWS  x64    /    v1.0.1";
            version.TextAlign=ContentAlignment.MiddleRight;
            UpdateLabels();
            Shown+=delegate{CheckPath(file==null);};
            FormClosing+=delegate(object s,FormClosingEventArgs e){if(busy)e.Cancel=true;};
        }
        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            var g=e.Graphics;
            g.SmoothingMode=SmoothingMode.AntiAlias;
            using(var brush=new SolidBrush(mint)){
                g.FillRectangle(brush,44,31,10,36);g.FillRectangle(brush,31,44,36,10);
                brush.Color=amber;g.FillRectangle(brush,58,31,9,9);
            }
            using(var pen=new Pen(panel)){g.DrawLine(pen,32,94,548,94);g.DrawLine(pen,32,157,548,157);g.DrawLine(pen,32,399,548,399);}
        }
        void SetBusy(bool value) {
            busy=value;
            progress.Visible=value;
            change.Enabled=browse.Enabled=rescan.Enabled=lang.Enabled=!value;
        }
        void Run(Func<Status> work,Action<Status> finish,string label) {
            if(busy)return;
            SetBusy(true);
            status.Text=label;status.ForeColor=mint;detail.Text="";
            var runner=new BackgroundWorker();
            runner.DoWork+=delegate(object s,DoWorkEventArgs e){e.Result=work();};
            runner.RunWorkerCompleted+=delegate(object s,RunWorkerCompletedEventArgs e){
                try {
                    finish(e.Error==null?(Status)e.Result:Status.Failed);
                    UpdateLabels();
                } finally {
                    SetBusy(false);
                    runner.Dispose();
                }
            };
            runner.RunWorkerAsync();
        }
        void CheckPath(bool auto){
            done=false;
            Run(delegate{
                if(auto || file==null)file=Install.Locate();
                return file==null?Status.Missing:new Install(file).Check();
            },delegate(Status s){state=s;},T("正在检查游戏版本…","Checking game files…"));
        }
        void Choose(object sender,EventArgs e) {
            using(var d=new OpenFileDialog {
                Title=T("选择 UNDERTALE 游戏文件","Choose UNDERTALE game file"),
                Filter="UNDERTALE|data.win",CheckFileExists=true,RestoreDirectory=true}) {
                if(d.ShowDialog(this)==DialogResult.OK){file=d.FileName; CheckPath(false);}
            }
        }
        void Perform(object sender,EventArgs e) {
            if(done){Close();return;}
            if(state==Status.Missing){Choose(sender,e);return;}
            if(state!=Status.Ready && state!=Status.Installed){CheckPath(false);return;}
            bool install=state==Status.Ready;
            if(!install && MessageBox.Show(this,T("恢复安装前的游戏文件？","Restore the pre-install game file?"),Text,
                MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
            Status expected=state;
            bool completed=false;
            Run(delegate{
                var session=new Install(file);
                Status check=session.Check();
                if(check!=expected)return check;
                Status result=session.Change(install);
                completed=result==(install?Status.Installed:Status.Ready);
                return result;
            },delegate(Status s){state=s;done=completed;},
            install?T("正在备份和安装…","Backing up and installing…"):T("正在还原…","Restoring…"));
        }
        void UpdateLabels() {
            lang.Text=zh?"English":"中文";
            subtitle.Text=T("UNDERTALE   /   非官方便捷功能 Mod","UNDERTALE   /   Unofficial quality-of-life mod");
            browse.Text=T("选择文件","Browse");
            rescan.Text=T("重新检测","Check again");
            about.Text=T("隐私、版权与许可","Privacy and license");
            note.Text=T("全程离线  ·  不访问存档  ·  仅在获得授权时使用","Offline  /  No save access  /  Use only where permitted");
            pathLabel.Text=file==null?T("尚未找到游戏","Game not found"):"UNDERTALE   /   data.win";
            status.ForeColor=mint;
            change.BackColor=mint;change.ForeColor=ink;
            if(done){
                bool installed=state==Status.Installed;
                status.Text=installed?T("安装完成","Installed"):T("已还原游戏文件","Restored");
                detail.Text=installed?T("从 Steam 启动游戏。可以自由行动后，按 F6 或手柄 Menu 查看按键。再次运行本程序可卸载。","Start the game. Press F6 or Menu during free movement. Run this installer again to uninstall."):
                    T("已校验还原结果。现在可以正常启动游戏。","The restored file was verified. You can start the game.");
                change.Text=T("完成","Done");
            } else if(state==Status.Ready){
                status.Text=T("游戏版本兼容","Compatible game found");
                detail.Text=T("安装快走、传送和对话控制。原文件将自动备份在游戏目录，文件名为 data.win.journeyplus.bak。","Adds run, travel and dialogue controls. The original is automatically backed up as data.win.journeyplus.bak.");
                change.Text=T("安装 Journey Plus v1","Install Journey Plus v1");
            } else if(state==Status.Installed){
                status.Text=T("已安装 Journey Plus","Journey Plus is installed");
                detail.Text=T("按 F6 或手柄 Menu 查看按键。卸载将还原已验证的安装前备份。","Press F6 or Menu in the game. Uninstall restores the verified pre-install backup.");
                change.Text=T("卸载并还原","Uninstall and restore");change.BackColor=amber;
            } else {
                status.ForeColor=amber;
                status.Text=T("需要检查文件","Check game files");
                change.Text=T("重试","Retry");
                switch(state){
                    case Status.Missing:
                        status.Text=T("请选择游戏文件","Choose the game file");
                        detail.Text=T("请在 UNDERTALE 的安装目录选择 data.win。","Select data.win in the UNDERTALE install directory.");
                        change.Text=T("查找 data.win","Locate data.win");break;
                    case Status.Running:
                        detail.Text=T("请先保存进度并退出 UNDERTALE，再重新检测。","Save and exit UNDERTALE, then check again.");break;
                    case Status.Unsupported:
                        detail.Text=T("版本不匹配，或已有其他修改。旧版用户请先用自己的备份还原。不会覆盖当前文件。","Unsupported or modified version. Restore your original backup first. No changes made.");break;
                    case Status.Conflict:
                        detail.Text=T("备份和当前文件不匹配。请保留两者，避免覆盖其他修改。","The backup does not match the current file. Keep both files. Nothing was replaced.");break;
                    case Status.Access:
                        detail.Text=T("无法读写文件。请检查权限、磁盘空间和文件占用。","Check space, permissions and files in use before retrying.");break;
                    case Status.Changed:
                        detail.Text=T("游戏文件发生了变化。请重新检测。","The game file changed. Check again.");break;
                    default:
                        detail.Text=T("校验未通过。请保留现有文件和备份，再检查游戏目录。","Verification failed. Keep the current file and backup and check the game directory.");break;
                }
            }
        }
        void Information(object sender,EventArgs args){
            using(var window=new Form())
            using(var reader=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("license"))){
                window.Text=about.Text;window.StartPosition=FormStartPosition.CenterParent;window.Size=new Size(590,470);
                var box=new RichTextBox {Dock=DockStyle.Fill,ReadOnly=true,DetectUrls=false,BackColor=panel,ForeColor=Color.White,
                    BorderStyle=BorderStyle.None,Font=new Font("Microsoft YaHei UI",10)};
                box.Text=T("本程序只在本机查询 Steam 安装路径和游戏库，检查游戏是否运行，校验并处理 data.win 和它的备份。不采集账号、存档或设备标识。按右侧按钮可以手动选择文件。",
                    "This offline tool checks Steam library paths and whether the game is running, then verifies and updates data.win and its backup. It does not collect account, save or device identifiers.")+
                    "\n\n"+T("本项目与游戏作者、汉化作者和 Valve 无隶属关系。游戏和素材归 Toby Fox 及相关权利人所有。游戏许可对修改和分发设有限制，以下许可只涵盖本项目原创部分。请勿分享游戏文件。",
                    "Unofficial project. UNDERTALE belongs to Toby Fox and its respective rights holders. Game terms restrict modification and distribution. Only original contributions are licensed below. Do not share game files.")+
                    "\nhttps://store.steampowered.com/eula/391540_eula_0\n\n"+reader.ReadToEnd();
                window.Controls.Add(box);window.ShowDialog(this);
            }
        }
    }
}
