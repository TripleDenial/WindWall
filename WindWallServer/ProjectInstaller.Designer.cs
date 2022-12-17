namespace WindWallServer
{
    partial class ProjectInstaller
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.spiWindWall = new System.ServiceProcess.ServiceProcessInstaller();
            this.siWindWall = new System.ServiceProcess.ServiceInstaller();
            // 
            // spiWindWall
            // 
            this.spiWindWall.Account = System.ServiceProcess.ServiceAccount.LocalService;
            this.spiWindWall.Password = null;
            this.spiWindWall.Username = null;
            // 
            // siWindWall
            // 
            this.siWindWall.DisplayName = "WindWall Server";
            this.siWindWall.ServiceName = "WindWallServer";
            this.siWindWall.StartType = System.ServiceProcess.ServiceStartMode.Automatic;
            this.siWindWall.AfterInstall += new System.Configuration.Install.InstallEventHandler(this.WindWall_AfterInstall);
            // 
            // ProjectInstaller
            // 
            this.Installers.AddRange(new System.Configuration.Install.Installer[] {
            this.spiWindWall,
            this.siWindWall});

        }

        #endregion

        private System.ServiceProcess.ServiceProcessInstaller spiWindWall;
        private System.ServiceProcess.ServiceInstaller siWindWall;
    }
}