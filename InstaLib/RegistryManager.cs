using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace InstaLib
{
    public class RegistryManager
    {
        public static object GetValue(RegistryRoot root, string path)
        {
            object val = null;
            RegistryKey hklm = null, key = null;
            try
            {
                if (path.Contains("\\"))
                {
                    string valueName = path.Substring(path.LastIndexOf('\\') + 1);
                    string valuePath = path.Substring(0, path.LastIndexOf('\\'));
                    hklm = ResolveRoot(root, out string rootPath);
                    key = hklm.OpenSubKey(rootPath + valuePath, false);
                    if (key != null && key.GetValue(valueName) != null && key.GetValue(valueName).ToString().Length > 0)
                        val = key.GetValue(valueName);
                }
            }
            catch (Exception ex)
            {
                ex.Source = ex.Source;
            }
            finally
            {
                key?.Close();
                hklm?.Close();
            }
            return val;
        }       
        public static string GetString(RegistryRoot root, string path)
        {
            return (GetValue(root, path) ?? "").ToString();
        }
        public static void SetTree(KeyNode node , RegistryRoot root, string path = "" )
        {
            RegistryKey hklm = null, key = null;
            try
            {
                hklm = ResolveRoot(root, out string rootPath);
                key = hklm.OpenSubKey(rootPath + path, true);
                node.SetNode(key);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                key?.Close();
                hklm?.Close();
            }
        }
        public static void RemoveFolder(RegistryRoot root, string path, bool recursive = true)
        {
            RegistryKey hklm = null;
            try
            {
                hklm = ResolveRoot(root, out string rootPath);
                RegistryKey key = hklm.OpenSubKey(rootPath + path, true);
                bool delete = key != null && (key.GetSubKeyNames().Length == 0 || recursive);                
                key?.Close();
                if(delete) hklm.DeleteSubKeyTree(rootPath + path);                                
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                hklm?.Close();
            }
        }

        private static RegistryKey ResolveRoot(RegistryRoot root, out string rootPath)
        {
            rootPath = "";
            if (root == RegistryRoot.LocalMachineUninstall)
            {
                rootPath = "Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\";
                root = RegistryRoot.LocalMachine;
            }
            else if (root == RegistryRoot.LocalMachineSoftware)
            {
                rootPath = "Software\\";
                root = RegistryRoot.LocalMachine;
            }
            return RegistryKey.OpenBaseKey((RegistryHive)(int)root, RegistryView.Registry64);
        }
    }

    public enum RegistryRoot : Int32
    {
        LocalMachineSoftware = 2,
        LocalMachineUninstall = 3,
        DynData = -2147483642,
        CurrentConfig = -2147483643,
        PerformanceData = -2147483644,
        Users = -2147483645,
        LocalMachine = -2147483646,
        CurrentUser = -2147483647,
        ClassesRoot = -2147483648
    }
    public class KeyNode : Dictionary<string,object>
    {
        public string Name { get; set; }
        public object Context { get; set; }
        public KeyNode Parent { get; set; }
        public List<KeyNode> Children { get; }        

        public KeyNode(string name) : base()
        {
            Name = name;
            Context = null;
            Children = new List<KeyNode>();            
        }
        public void SetNode(RegistryKey baseKey)
        {
            RegistryKey curKey = null;
            foreach (string keyName in baseKey.GetSubKeyNames())
                if(keyName == Name)
                {
                    curKey = baseKey.OpenSubKey(Name, true);
                    break;
                }
            if(curKey == null)
                curKey = baseKey.CreateSubKey(Name, true);
            foreach (string valName in Keys)
                curKey.SetValue(valName, this[valName]);
            foreach (KeyNode childNode in Children)
                childNode.SetNode(curKey);
            curKey.Close();
        }        
    }

}
