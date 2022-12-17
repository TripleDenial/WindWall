using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using System.ServiceProcess;
using WWCoreLib;

namespace WWServerConfigurator
{
    class WWTrayIcon : ApplicationContext
    {
        private bool serviceMissing = false;
        private NotifyIcon trayIcon;
        private ServiceController sc;
        private SettingsForm sf;
        private readonly Icon icon_white = Properties.Resources.ww_white;
        private readonly Icon icon_grey = Properties.Resources.ww_grey;

        //initialization
        public WWTrayIcon()
        {
            // Initialize Tray Icon
            sf = null;
            sc = new ServiceController("WindWallServer");            
            InitIcon();
            Thread th = new Thread(RefreshIcon);
            th.Start();
        }
        private void InitIcon()
        {
            ContextMenu menu = new ContextMenu();
            MenuItem mi = new MenuItem("Запуск", Start) { Name = "miStart" }; menu.MenuItems.Add(mi);
            mi = new MenuItem("Перезапуск", Restart) { Name = "miRestart" }; menu.MenuItems.Add(mi);
            mi = new MenuItem("Остановка", Stop) { Name = "miStop" }; menu.MenuItems.Add(mi);
            menu.MenuItems.Add("-");
            mi = new MenuItem("Настройки", Settings) { Name = "miSettings" }; menu.MenuItems.Add(mi);
            menu.MenuItems.Add("-");
            mi = new MenuItem("Выход", Exit) { Name = "miExit" }; menu.MenuItems.Add(mi);
            menu.Popup += Menu_Popup;

            trayIcon = new NotifyIcon
            {
                Icon = icon_grey,
                Visible = true,
                ContextMenu = menu
            };
            trayIcon.DoubleClick += Settings;  
        }        
        private void RefreshIcon()
        {
            if (serviceMissing) return;
            while (trayIcon.Visible && sc != null)
            {
                try
                {
                    sc.Refresh();
                    if (sc.Status == ServiceControllerStatus.Running) trayIcon.Icon = icon_white;
                    else trayIcon.Icon = icon_grey;
                    Thread.Sleep(1000);
                }
                catch(Exception ex)
                {
                    trayIcon.Icon = icon_grey;
                    serviceMissing = true;
                    WWLogger.LogThis(this, ex.Message, ex.StackTrace);                    
                }                
            }
        }
        private void Menu_Popup(object sender, EventArgs e)
        {
            if (serviceMissing) return;
            sc.Refresh();
            trayIcon.ContextMenu.MenuItems["miStart"].Enabled = (sc.Status == ServiceControllerStatus.Stopped);
            trayIcon.ContextMenu.MenuItems["miRestart"].Enabled = (sc.Status != ServiceControllerStatus.Stopped && sc.Status != ServiceControllerStatus.StopPending);
            trayIcon.ContextMenu.MenuItems["miStop"].Enabled = (sc.Status != ServiceControllerStatus.Stopped && sc.Status != ServiceControllerStatus.StopPending);

        }

        private bool CheckOpened()
        {
            if (sf == null) return false;
            foreach (Form form in Application.OpenForms)            
                if (form == sf)                
                    return true;
            return false;
        }

        //menu item handlers 
        void Start(object sender, EventArgs e)
        {
            try
            {
                sc.Start();                
            }
            catch(Exception ex)
            {
                WWLogger.LogThis(this, ex.Message, ex.StackTrace);
                WWLogger.ReportLive(ex.Message, ex.StackTrace);
            }
        }
        void Stop(object sender, EventArgs e)
        {
            try
            {
                sc.Stop();                
            }
            catch (Exception ex)
            {
                WWLogger.LogThis(this, ex.Message, ex.StackTrace);
                WWLogger.ReportLive(ex.Message, ex.StackTrace);
            }
        }
        void Restart(object sender, EventArgs e)
        {
            try
            {
                sc.Stop();
                Thread.Sleep(1000);                           
                sc.Start();                
            }
            catch (Exception ex)
            {
                WWLogger.LogThis(this, ex.Message, ex.StackTrace);
                WWLogger.ReportLive(ex.Message, ex.StackTrace);
            }
        }
        void Settings(object sender, EventArgs e)
        {
            try
            {
                if (sf == null)
                {
                    sf = new SettingsForm(sc);
                    sf.Show();
                }
                else if (CheckOpened())
                {
                    sf.Focus();
                }
                else
                {
                    if (!sf.IsDisposed)
                        sf.Dispose();
                    sf = new SettingsForm(sc);
                    sf.Show();
                }
                    
            }
            catch(Exception ex)
            {
                WWLogger.LogThis(this, ex.Message, ex.StackTrace);
                WWLogger.ReportLive(ex.Message, ex.StackTrace);
            }
        }
        void Exit(object sender, EventArgs e)
        {
            trayIcon.Visible = false;
            sc.Dispose();
            Application.Exit();
        }

    }
}
