// LicenseRef-MITNC-1.0
using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using Microsoft.Win32;

namespace JourneyPlus {
    internal enum Status { Ready, Installed, Running, Unsupported, Conflict, Missing, Access, Changed, Failed }

    internal class Install {
        internal const string Backup = "data.win.journeyplus.bak";
        internal readonly string Target, Copy;
        internal bool Localized;
        byte[] fileHash, backupHash, generated;
        internal Install(string file) {
            Target = Path.GetFullPath(file);
            Copy = Path.Combine(Path.GetDirectoryName(Target),Backup);
        }
        internal static IEnumerable<string> LibraryPaths(string root,string index) {
            yield return root;
            foreach (Match line in Regex.Matches(index,@"(?im)^\s*""path""\s*""([^""]+)""")) {
                string lib=line.Groups[1].Value.Replace(@"\\",@"\");
                if(Regex.IsMatch(lib,@"^[A-Za-z]:[\\/]")) yield return lib;
            }
        }
        internal static string Locate() {
            foreach(string key in new []{@"HKEY_CURRENT_USER\Software\Valve\Steam",
                    @"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam",
                    @"HKEY_LOCAL_MACHINE\SOFTWARE\Valve\Steam"}) {
                try {
                    string root=Registry.GetValue(key,key.StartsWith("HKEY_CURRENT_USER")?"SteamPath":"InstallPath",null) as string;
                    if(String.IsNullOrWhiteSpace(root)) continue;
                    string list=Path.Combine(root,"steamapps","libraryfolders.vdf");
                    string text="";
                    try { if(File.Exists(list)) text=File.ReadAllText(list); } catch(IOException) {}
                    foreach(string path in LibraryPaths(root,text)) {
                        string file=Path.Combine(path,"steamapps","common","Undertale","data.win");
                        if(File.Exists(file)) return Path.GetFullPath(file);
                    }
                } catch(IOException) {} catch(UnauthorizedAccessException) {} catch(ArgumentException) {}
            }
            return null;
        }
        static bool IsOpen() {
            Process[] list=Process.GetProcessesByName("UNDERTALE");
            foreach(Process p in list) p.Dispose();
            return list.Length>0;
        }
        static byte[] Read(string file) {
            var info=new FileInfo(file);
            if(!info.Exists || info.Length<16000000 || info.Length>180000000 ||
               (info.Attributes & FileAttributes.ReparsePoint)!=0) throw new InvalidDataException();
            return File.ReadAllBytes(file);
        }
        static bool Matches(string file,byte[] expected) {
            return Patch.Same(Patch.Digest(Read(file)),expected);
        }
        internal Status Check() {
            if(IsOpen())return Status.Running;
            if(!Path.GetFileName(Target).Equals("data.win",StringComparison.OrdinalIgnoreCase) ||
               !File.Exists(Target)) return Status.Missing;
            bool hasCopy=File.Exists(Copy);
            try {
                byte[] current=Read(Target);
                fileHash=Patch.Digest(current);
                if(!hasCopy){
                    generated=Patch.Build(current,out Localized);
                    return Status.Ready;
                }
                byte[] old=Read(Copy);
                backupHash=Patch.Digest(old);
                byte[] expected=Patch.Build(old,out Localized);
                return Patch.Same(expected,current) ? Status.Installed : Status.Conflict;
            } catch(InvalidDataException) {
                return hasCopy?Status.Conflict:Status.Unsupported;
            } catch(ArgumentException) {
                return hasCopy?Status.Conflict:Status.Unsupported;
            } catch(UnauthorizedAccessException) { return Status.Access; }
            catch(IOException) {return Status.Access;}
            catch(Exception) {return Status.Failed;}
        }
        internal Status Change(bool install) {
            if(fileHash==null || (install ? generated==null : backupHash==null))return Status.Changed;
            if(IsOpen())return Status.Running;
            string tmp=Path.Combine(Path.GetDirectoryName(Target),".jp-"+Guid.NewGuid().ToString("N")+".tmp");
            bool own=false;
            try {
                if(!Matches(Target,fileHash))return Status.Changed;
                if(install){
                    if(File.Exists(Copy) || Directory.Exists(Copy))return Status.Conflict;
                    byte[] digest=Patch.Digest(generated);
                    using(var f=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                        own=true;
                        f.Write(generated,0,generated.Length);
                        f.Flush(true);
                    }
                    if(!Matches(tmp,digest) || !Matches(Target,fileHash) || File.Exists(Copy))return Status.Changed;
                    if(IsOpen())return Status.Running;
                    File.Replace(tmp,Target,Copy);
                    own=false;
                    if(!Matches(Target,digest) || !Matches(Copy,fileHash))return Status.Failed;
                    return Status.Installed;
                }
                if(!Matches(Copy,backupHash) || !Matches(Target,fileHash))return Status.Changed;
                if(IsOpen())return Status.Running;
                // Consume the verified backup only as part of the atomic restore.
                File.Replace(Copy,Target,null);
                return Matches(Target,backupHash)?Status.Ready:Status.Failed;
            } catch(UnauthorizedAccessException) {return Status.Access;}
            catch(IOException) {return Status.Access;}
            catch(Exception) {return Status.Failed;}
            finally {
                generated=null;
                if(own) try{File.Delete(tmp);}catch(IOException){}catch(UnauthorizedAccessException){}
            }
        }
    }
}
