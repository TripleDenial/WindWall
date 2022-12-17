using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WWInstaller.Forms
{
    public partial class FolderForm : BaseForm
    {
        private long spaceRequired;
        private long spaceFree;

        public FolderForm(DoneDelegate _goToNext) : base(_goToNext, true, true, true)
        {
            InitializeComponent();            
        }
        public override void Init()
        {
            spaceRequired = (WWApp.EstimatedSize * 1024) + 20971520;
            spaceFree = GetFreeDiskSpace(tbFolderPath.Text, out string drive_name);
            lSpaceRequired.Text = GetSpaceString(spaceRequired);
            lSpaceFree.Text = GetSpaceString(spaceFree);
            lDriveLetter.Text = lDriveLetter.Text.Substring(0, lDriveLetter.Text.LastIndexOf(" ") + 1);
            lDriveLetter.Text += drive_name;
            Done(this, spaceRequired < spaceFree || spaceFree == -1);
        }
        public override void Apply()
        {
            WWApp.InstallFolder = tbFolderPath.Text;
            WWApp.ArpInstallLocation = tbFolderPath.Text;            
            WWApp.DisplayIcon = tbFolderPath.Text + "\\" + WWApp.MainFileName;
        }

        // control handlers
        private void Browse_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                tbFolderPath.Text = fbd.SelectedPath;
                Init();                
            }                
        }

        // utilities        
        private long GetFreeDiskSpace(string path, out string drive_name)
        {
            long result = -1;
            drive_name = ":";
            try
            {
                drive_name = path.Split(':')[0] + ":";
                foreach (DriveInfo drive in DriveInfo.GetDrives())                
                    if (drive.Name.Replace("\\","") == drive_name)
                    {
                        result = drive.AvailableFreeSpace;
                        break;
                    }
            }
            catch(Exception ex)
            {
                ex.Source = ex.Source;
            }
            return result;
        }        
        private string GetSpaceString(long space)
        {
            if (space == -1) return "-";
            long spaceKb = space / 1024;
            long spaceMb = spaceKb / 1024;
            long spaceGb = spaceMb / 1024;
            if (spaceGb > 0) return (spaceGb + 1).ToString() + " ГБ";
            else if (spaceMb > 0) return (spaceMb + 1).ToString() + " МБ";
            else if (spaceKb > 0) return (spaceKb + 1).ToString() + " КБ";
            else return space.ToString() + " Б";
        }
    }
}
