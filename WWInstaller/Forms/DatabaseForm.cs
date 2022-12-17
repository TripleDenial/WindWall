using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InstaLib;
using WWCoreLib.Cryptography;

namespace WWInstaller.Forms
{
    public partial class DatabaseForm : BaseForm
    {
        private bool initDone = false;
        public DatabaseForm(DoneDelegate _goToNext) : base(_goToNext, true, true, true)
        {
            InitializeComponent();            
        }
        public override void Init()
        {
            if (initDone) return;
            tbServerAddress.Text = WWApp.DatabaseServer;
            tbServerPort.Text = WWApp.DatabasePort.ToString();
            tbUsername.Text = WWApp.DatabaseUsername;
            tbPassword.Text = WWApp.DatabasePassword;
            try
            {
                string dbServer = RegistryManager.GetString(RegistryRoot.LocalMachineSoftware, "WindWall\\ServerSettings\\DBServerAddress");
                if (dbServer.Length > 0)
                    if (dbServer.Contains(","))
                    {
                        tbServerAddress.Text = dbServer.Substring(0, dbServer.IndexOf(','));
                        tbServerPort.Text = dbServer.Substring(dbServer.IndexOf(',') + 1);
                    }
                    else
                        tbServerAddress.Text = dbServer;
                string dbUserId = RegistryManager.GetString(RegistryRoot.LocalMachineSoftware, "WindWall\\ServerSettings\\DBUserID");
                if (dbUserId.Length > 0) tbUsername.Text = dbUserId;
                string dbPassword = WWEncryptor.StringDecrypt(RegistryManager.GetString(RegistryRoot.LocalMachineSoftware, "WindWall\\ServerSettings\\DBPassword"), WWApp.ProgramName);
                if (dbPassword.Length > 0) tbPassword.Text = dbPassword;
                
            }            
            catch(Exception ex)
            {
                ex.Source = ex.Source;
            }
            initDone = true;
        }
        public override void Apply()
        {
            if (cbNoDbInstall.Checked)
            {
                WWApp.InstallMode &= ~InstallOptions.InstallDatabase;
                WWApp.DatabaseServer = tbServerAddress.Text;
                WWApp.DatabasePort = ushort.Parse(tbServerPort.Text);
                WWApp.DatabaseUsername = tbUsername.Text;
                WWApp.DatabasePassword = tbPassword.Text;
            }
            else
            {
                WWApp.InstallMode |= InstallOptions.InstallDatabase;
                WWApp.DatabaseServer = tbServerAddress.Text;
                WWApp.DatabasePort = ushort.Parse(tbServerPort.Text);
                WWApp.DatabaseUsername = tbUsername.Text;
                WWApp.DatabasePassword = tbPassword.Text;
            }            
        }

        // controls handlers
        private void NoDbInstall_CheckedChanged(object sender, EventArgs e)
        {
            //tbServerAddress.Enabled = !cbNoDbInstall.Checked;
            //tbServerPort.Enabled = !cbNoDbInstall.Checked;
            //tbUsername.Enabled = !cbNoDbInstall.Checked;
            //tbPassword.Enabled = !cbNoDbInstall.Checked;
        }
    }
}
