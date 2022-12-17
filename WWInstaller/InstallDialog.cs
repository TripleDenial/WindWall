using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;
using WWInstaller.Forms;
using InstaLib;

namespace WWInstaller
{
    public partial class InstallDialog : Form
    {
        private List<BaseForm> forms;        

        // Initialization
        public InstallDialog()
        {
            InitializeComponent();
            DefineMode();
            LoadResources();
            PrepareForms();
            RotateForms();            
        }
        private void DefineMode()
        {
            string filepath = Process.GetCurrentProcess().MainModule.FileName;
            if (filepath.Contains("\\"))
                filepath = filepath.Substring(filepath.LastIndexOf('\\') + 1);
            if (filepath == WWApp.UninstallFileName)
                WWApp.InstallMode &= ~InstallOptions.Install;
        }
        private void LoadResources()
        {
            WWApp.Directories.Add("Files");
            WWApp.Directories.Add("Files\\Cert");
            WWApp.Directories.Add("Files\\Firmware");
            WWApp.Directories.Add("Files\\Firmware\\Hac");
            WWApp.Directories.Add("Files\\Firmware\\Ims");
            WWApp.Directories.Add("Files\\Other");
            WWApp.Directories.Sort();
            WWApp.Files.Add("WindWallServer.exe", Properties.Resources.WindWallServer);
            WWApp.Files.Add("BouncyCastle.Crypto.dll", Properties.Resources.BouncyCastle_Crypto);
            WWApp.Files.Add("WWServerConfigurator.exe", Properties.Resources.WWServerConfigurator);
            WWApp.Files.Add("WWCoreLib.dll", Properties.Resources.WWCoreLib);
            WWApp.Files.Add("WWServiceLib.dll", Properties.Resources.WWServiceLib);
            WWApp.Files.Add("WWVizirLib.dll", Properties.Resources.WWVizirLib);
            WWApp.Files.Add("wwdb", Properties.Resources.WWDB);
            WWApp.Files.Add("ca.p12", Properties.Resources.ca);
            WWApp.Files.Add("WW.log", new byte[0]);
            WWApp.Files.Add("xml_trail.log", new byte[0]);
            WWApp.MainFileName = "WindWallServer.exe";
            WWApp.AutoRunFile = "WWServerConfigurator.exe";
            long size = (new FileInfo(Process.GetCurrentProcess().MainModule.FileName).Length) * 2;
            foreach (string filename in WWApp.Files.Keys)
                size += WWApp.Files[filename].LongLength;
            WWApp.EstimatedSize = Convert.ToInt32(size / 1024);
        }

        // Forms management
        private void PrepareForms()
        {
            forms = new List<BaseForm>() { new GreetingForm(FormFinished), new CheckForm(FormFinished) };            
            if(WWApp.InstallMode.HasFlag(InstallOptions.Install))
            {
                forms.Add(new CertificateForm(FormFinished));
                forms.Add(new FolderForm(FormFinished));
                forms.Add(new DatabaseForm(FormFinished));
                forms.Add(new UserForm(FormFinished));
            }            
            forms.Add(new SummaryForm(FormFinished));
            forms.Add(new ProgressForm(FormFinished));
            forms.Add(new ResultForm(FormFinished));
        }        
        private void RotateForms(bool backward = false)
        {
            if (Controls[0].GetType().BaseType.Name != "BaseForm")
            {
                SetActiveForm(forms[0], false);
            }
            else if (backward)
            {
                for (int i = 0; i < forms.Count; i++)
                    if (forms[i] == Controls[0] && i > 0)
                    {
                        SetActiveForm(forms[i - 1], true);
                        break;
                    }
            }
            else
            {
                ((BaseForm)Controls[0]).Apply();
                for (int i = 0; i < forms.Count; i++)
                    if (forms[i] == Controls[0] && i < forms.Count - 1)
                    {
                        SetActiveForm(forms[i + 1], true);
                        break;
                    }
            }                 
        }
        private void SetActiveForm(BaseForm form, bool delete_old)
        {
            if (delete_old)
            {
                Controls[0].Dock = DockStyle.None;
                Controls.RemoveAt(0);
            }
            Controls.Add(form);
            Controls.SetChildIndex(form, 0);
            btnNext.Visible = form.AllowNext;
            btnPrev.Visible = form.AllowPrev;
            btnExit.Visible = form.AllowQuit;
            form.Dock = DockStyle.Fill;
            form.Init();
        }
        private void FormFinished(BaseForm sender, params object[] args)
        {
            switch(sender.GetType().Name)
            {
                case "CheckForm":
                    WWApp.InstallMode &= ~InstallOptions.Uninstall;                    
                    RotateForms();
                    break;                
                case "FolderForm": btnNext.Visible = (bool)args[0]; break;
                case "SummaryForm": RotateForms(); break;
                case "ProgressForm": RotateForms(); break;
                default: break;
            }            
        }

        // Buttons
        private void Exit_Click(object sender, EventArgs e)
        {
            if(Controls[0].GetType().Name == "ResultForm" && WWApp.UseAutoStart)
            {
                Process.Start(WWApp.InstallFolder + "\\" + WWApp.AutoRunFile);
            }
            Close();
        }
        private void Next_Click(object sender, EventArgs e)
        {
            RotateForms();
        }
        private void Prev_Click(object sender, EventArgs e)
        {
            RotateForms(true);            
        }

        private void InstallDialog_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!WWApp.InstallMode.HasFlag(InstallOptions.Install))
                FileManager.DeleteInstallerPackage(WWApp.Guid + "v" + WWApp.DisplayVersion);
        }
    }
}
