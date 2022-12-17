using System.ComponentModel;
using System.Configuration.Install;
using System.ServiceProcess;

namespace WindWallServer
{
    [RunInstaller(true)]
    public partial class ProjectInstaller : Installer
    {
        public ProjectInstaller()
        {
            InitializeComponent();
        }

        private void WindWall_AfterInstall(object sender, InstallEventArgs e)
        {
            using (ServiceController sc = new ServiceController(siWindWall.ServiceName))
            {
                sc.Start();
            }
        }
    }
}
