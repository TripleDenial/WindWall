using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Reflection;
using Microsoft.Win32;
using WWCoreLib;

namespace WWInstaller.Forms
{
    public partial class CheckForm : BaseForm
    {
        public CheckForm(DoneDelegate _goToNext) : base(_goToNext, true, true, true)
        {
            InitializeComponent();            
        }
        public override void Init()
        {
            try
            {
                ShowControls(true);
                ExtractAssemblyInfo();
                if (CheckPreviousInstallation())
                {
                    lNewVersion.Text = VersionToString(WWApp.Version);
                    lOldVersion.Text = VersionToString(WWApp.VersionOld);                                        
                    ShowControls();
                }
                else
                {
                    WWApp.InstallMode &= ~InstallOptions.Uninstall;                    
                    Done(this, null);
                }   
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace);
            }
        }
        public override void Apply()
        {
            if (rbDeleteProgram.Checked)
                WWApp.InstallMode &= ~InstallOptions.DeleteDatabase;
        }        

        // check actions
        private void ExtractAssemblyInfo()
        {
            try
            {
                Assembly assembly = Assembly.Load(Properties.Resources.WindWallServer);
                foreach (CustomAttributeData attribute in assembly.CustomAttributes)
                    if (attribute.AttributeType.Name == "GuidAttribute")
                        WWApp.Guid = "{" + attribute.ConstructorArguments[0].ToString().ToUpper().Trim('\"') + "}";
                    else if (attribute.AttributeType.Name == "AssemblyCompanyAttribute")
                        WWApp.Publisher = attribute.ConstructorArguments[0].ToString().Trim('\"');
                    else if (attribute.AttributeType.Name == "AssemblyProductAttribute")
                        WWApp.DisplayName = attribute.ConstructorArguments[0].ToString().Trim('\"');
                    else if (attribute.AttributeType.Name == "AssemblyTitleAttribute")
                        WWApp.AssemblyName = attribute.ConstructorArguments[0].ToString().Trim('\"');
                WWApp.DisplayVersion = assembly.GetName().Version.Major.ToString()
                    + "." + assembly.GetName().Version.Minor.ToString()
                    + "." + assembly.GetName().Version.Build.ToString()
                    + "." + assembly.GetName().Version.MinorRevision.ToString();
                WWApp.Version = (assembly.GetName().Version.Major << 24)
                    + (assembly.GetName().Version.Minor << 16)
                    + (assembly.GetName().Version.Build << 8)
                    + assembly.GetName().Version.MinorRevision;
                WWApp.VersionMajor = assembly.GetName().Version.Major;
                WWApp.VersionMinor = assembly.GetName().Version.Minor;
                WWApp.SourceDir = "C:v\\ProgramData\\Package Cache\\" + WWApp.Guid + "v" + WWApp.DisplayVersion + "\\";
                WWApp.UninstallString = WWApp.SourceDir + WWApp.UninstallFileName;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace);
            }
        }
        private bool CheckPreviousInstallation() {
            try {
                RegistryKey ww = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine,RegistryView.Registry64).OpenSubKey("Software\\WindWall",false);                
                if (ww != null) {
                    RegistryKey srv = ww.OpenSubKey("ServerSettings", false);
                    if (srv.GetValue("Version") != null)
                    {
                        WWApp.VersionOld = (int)srv.GetValue("Version");
                        return true;
                    }                        
                }
            } catch(Exception ex) {
                ex.Source = ex.Source;
            }            
            try {
                RegistryKey uninstall = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\" + WWApp.Guid, false);
                if (uninstall != null && uninstall.GetValue("Version") != null) {
                    WWApp.VersionOld = (int)uninstall.GetValue("Version");
                    return true;
                }                
            } catch (Exception ex) {
                ex.Source = ex.Source;
            }
            return false;            
        }
        private void ShowControls(bool hide = false)
        {
            foreach (Control control in Controls)
                control.Visible = !hide;
        }

        //utility
        private string VersionToString(int ver)
        {
            string display_version = "";
            display_version += ((ver & 0xff000000) >> 24).ToString();
            display_version += "." + ((ver & 0x00ff0000) >> 16).ToString();
            display_version += "." + ((ver & 0x0000ff00) >> 8).ToString();
            display_version += "." + (ver & 0x000000ff).ToString();
            return display_version;
        }
        
    }
}
