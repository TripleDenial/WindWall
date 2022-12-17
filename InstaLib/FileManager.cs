using System;
using System.Collections.Generic;
using IWshRuntimeLibrary;
using System.IO;
using System.Diagnostics;

namespace InstaLib
{
    public class FileManager
    {
        public static void CreateDirectories(List<string> dirs, string baseFolder)
        {
            try
            {
                foreach(string dir in dirs)
                {
                    Directory.CreateDirectory(baseFolder + "\\" + dir);                    
                }                
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        public static void CreateFiles(Dictionary<string,byte[]> files, string baseFolder)
        {
            try
            {
                foreach (string filename in files.Keys)
                    System.IO.File.WriteAllBytes(baseFolder + "\\" + filename, files[filename]);
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        public static void CreateInstallerPackage(string programName, string fileName)
        {
            try
            {
                string targetDir = "C:\\ProgramData\\Package Cache\\" + programName + "\\";                
                if (Directory.Exists(targetDir))
                    Directory.Delete(targetDir, true);
                Directory.CreateDirectory(targetDir);
                System.IO.File.Copy(Process.GetCurrentProcess().MainModule.FileName, targetDir + fileName, true);
            }
            catch(Exception ex)
            {
                throw ex;
            }            
        }
        public static void CreateStartMenu(string programName, Dictionary<string,string> files)
        {
            try
            {
                string targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu) +"\\Programs\\" + programName;
                if (!Directory.Exists(targetDir))
                    Directory.CreateDirectory(targetDir);
                
                foreach (string fileName in files.Keys)
                {
                    WshShell wsh = new WshShell();
                    IWshShortcut shortcut = (IWshShortcut)wsh.CreateShortcut(targetDir + "\\" + files[fileName] + ".lnk");
                    shortcut.TargetPath = fileName;
                    //shortcut.Description = "WindWall Server Configurator";
                    shortcut.WorkingDirectory = fileName.Substring(0, fileName.LastIndexOf('\\'));
                    shortcut.IconLocation = fileName;
                    shortcut.Save();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }            
        }

        public static void DeleteDirectories(List<string> dirs, string baseFolder, bool ignoreFiles = false)
        {
            try
            {
                if (!Directory.Exists(baseFolder)) return;
                if (ignoreFiles)
                    Directory.Delete(baseFolder, true);
                else
                {
                    dirs.Sort();
                    dirs.Reverse();
                    foreach (string dir in dirs)
                    {
                        string targetDir = baseFolder + "\\" + dir;
                        if (Directory.Exists(targetDir) && Directory.GetFiles(targetDir).Length == 0)
                            Directory.Delete(targetDir, true);
                    }
                    if(Directory.GetFiles(baseFolder,"",SearchOption.AllDirectories).Length == 0)
                        Directory.Delete(baseFolder, true);
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        public static void DeleteFiles(Dictionary<string,byte[]> files, string baseFolder)
        {
            try
            {
                if (!Directory.Exists(baseFolder)) return;
                foreach (string fileName in files.Keys)
                    System.IO.File.Delete(baseFolder + "\\" + fileName);
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        public static void DeleteStartMenu(string programName)
        {
            try
            {
                string targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu) + "\\Programs\\" + programName;
                if (Directory.Exists(targetDir))
                    Directory.Delete(targetDir,true);
            }
            catch(Exception ex)
            {
                throw ex;
            }            
        }
        public static void DeleteInstallerPackage(string programName)
        {
            try
            {
                string targetDir = "C:\\ProgramData\\Package Cache\\" + programName + "\\";
                ProcessStartInfo info = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = "/C rd /s /q \"" + targetDir + "\"",
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true
                };
                Process.Start(info);             
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
