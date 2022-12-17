using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Win32;
using Microsoft.Win32.TaskScheduler;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using WWCoreLib.Cryptography;
using InstaLib;

namespace WWInstaller.Forms
{
    delegate void SetProgressDelegate(int val, bool append);

    public partial class ProgressForm : BaseForm
    {
        private delegate void SetProgressDelegate(int val, string description, bool append);
        private readonly List<KeyNode> regKeys = new List<KeyNode>();
        private RegistryKey hklm;

        public ProgressForm(DoneDelegate _done) : base(_done, false, false, false)
        {
            InitializeComponent();            
        }
        public override void Init()
        {
            hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
            Thread progressThread = new Thread(InstallationProcess);
            progressThread.Start();
        }        

        // progress        
        private void InstallationProcess()
        {
            if(WWApp.InstallMode.HasFlag(InstallOptions.Uninstall))
            {
                foreach (Process wwscProcess in Process.GetProcessesByName("WWServerConfigurator"))
                    wwscProcess.Kill();
                Thread.Sleep(200);
                Invoke(new SetProgressDelegate(SetProgress), 0, "Очистка предыдущей инсталляции", false);
                if (WWApp.InstallMode.HasFlag(InstallOptions.DeleteTask)) DeleteTask();
                Thread.Sleep(200);
                Invoke(new SetProgressDelegate(SetProgress), 100, "", false);
                if (WWApp.InstallMode.HasFlag(InstallOptions.DeleteService)) UninstallService();
                Thread.Sleep(200);
                Invoke(new SetProgressDelegate(SetProgress), 200, "", false);
                if (WWApp.InstallMode.HasFlag(InstallOptions.DeleteCertificate)) DeleteCertificate();
                Thread.Sleep(200);
                Invoke(new SetProgressDelegate(SetProgress), 300, "", false);
                if (WWApp.InstallMode.HasFlag(InstallOptions.DeleteDatabase)) DeleteDatabase();
                Thread.Sleep(200);
                Invoke(new SetProgressDelegate(SetProgress), 400, "", false);
                if (WWApp.InstallMode.HasFlag(InstallOptions.DeleteShortcuts)) DeleteShortcuts();
                Thread.Sleep(200);
                Invoke(new SetProgressDelegate(SetProgress), 500, "", false);
                if (WWApp.InstallMode.HasFlag(InstallOptions.DeleteFiles)) DeleteFiles();
                Thread.Sleep(200);
                Invoke(new SetProgressDelegate(SetProgress), 600, "", false);
                if (WWApp.InstallMode.HasFlag(InstallOptions.ClearRegistry)) ClearRegistry();
            }
            if(WWApp.InstallMode.HasFlag(InstallOptions.Install))
            {
                Thread.Sleep(200);
                Invoke(new SetProgressDelegate(SetProgress), 700, "Копирование файлов программы", false);
                if (WWApp.InstallMode.HasFlag(InstallOptions.InstallFiles)) ExtractFiles();
                Thread.Sleep(200);
                Invoke(new SetProgressDelegate(SetProgress), 800, "Создание ярлыков", false);
                if (WWApp.InstallMode.HasFlag(InstallOptions.CreateShortcuts)) CreateShortcuts();
                Thread.Sleep(200);
                Invoke(new SetProgressDelegate(SetProgress), 900, "Установка базы данных", false);
                if (WWApp.InstallMode.HasFlag(InstallOptions.InstallDatabase)) InstallDatabase();
                else UpdateDatabase();
                Thread.Sleep(200);
                Invoke(new SetProgressDelegate(SetProgress), 1000, "Установка сертификата", false);
                if (WWApp.InstallMode.HasFlag(InstallOptions.InstallCertificate)) InstallCertificate();
                Thread.Sleep(200);
                Invoke(new SetProgressDelegate(SetProgress), 1100, "Регистрация в системе", false);
                if (WWApp.InstallMode.HasFlag(InstallOptions.FillRegistry)) FillRegistry();
                Thread.Sleep(200);
                Invoke(new SetProgressDelegate(SetProgress), 1200, "Установка службы", false);
                if (WWApp.InstallMode.HasFlag(InstallOptions.InstallService)) InstallService();
                Thread.Sleep(200);
                Invoke(new SetProgressDelegate(SetProgress), 1300, "Создание задачи автозапуска", false);
                if (WWApp.InstallMode.HasFlag(InstallOptions.CreateTask)) CreateTask();
                Thread.Sleep(200);
                Invoke(new SetProgressDelegate(SetProgress), 1400, "Удаление временных файлов", false);
                if (WWApp.InstallMode.HasFlag(InstallOptions.InstallFiles)) DeleteTempFiles();
                Thread.Sleep(200);
                Invoke(new SetProgressDelegate(SetProgress), 1500, "Установка завершена", false);                
            }
            hklm?.Close();
            Invoke(new MethodInvoker(delegate () { Done(this); }));
        }        
        private void SetProgress(int val, string description, bool append)
        {
            if (description.Length > 0) lDescription.Text = description;
            if (append) val += pbInstallation.Value;
            if (val >= pbInstallation.Maximum)
                pbInstallation.Value = pbInstallation.Maximum;
            else if (val <= pbInstallation.Minimum)
                pbInstallation.Value = pbInstallation.Minimum;
            else pbInstallation.Value = val;
        }

        // clear steps
        private void DeleteFiles()
        {
            try
            {
                string dir = RegistryManager.GetString(RegistryRoot.LocalMachineSoftware, WWApp.ProgramName + "\\ServerSettings\\InstallFolder");
                if (dir.Length == 0)
                    dir = RegistryManager.GetString(RegistryRoot.LocalMachineUninstall, WWApp.Guid + "\\InstallLocation");
                if (dir.Length > 0)
                {
                    FileManager.DeleteFiles(WWApp.Files, WWApp.InstallFolder);
                    FileManager.DeleteDirectories(WWApp.Directories, WWApp.InstallFolder);
                }                
            }
            catch (Exception ex)
            {
                Invoke(new MethodInvoker(delegate () { MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace); }));
            }
        }
        private void DeleteShortcuts()
        {
            try
            {
                FileManager.DeleteStartMenu(WWApp.ProgramName);
            }
            catch (Exception ex)
            {
                Invoke(new MethodInvoker(delegate () { MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace); }));
            }
        }
        private void DeleteDatabase()
        {
            try
            {
                string server = RegistryManager.GetString(RegistryRoot.LocalMachineSoftware, WWApp.ProgramName + "\\ServerSettings\\DBServerAddress");
                string userId = RegistryManager.GetString(RegistryRoot.LocalMachineSoftware, WWApp.ProgramName + "\\ServerSettings\\DBUserID");
                string pass = WWEncryptor.StringDecrypt(RegistryManager.GetString(RegistryRoot.LocalMachineSoftware, WWApp.ProgramName + "\\ServerSettings\\DBPassword"),WWApp.ProgramName);
                string dbname = RegistryManager.GetString(RegistryRoot.LocalMachineSoftware, WWApp.ProgramName + "\\ServerSettings\\DBCatalog");
                DatabaseManager.DropDatabase(server,userId,pass,dbname); 
            }
            catch (Exception ex)
            {
                Invoke(new MethodInvoker(delegate () { MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace); }));
            }
        }
        private void DeleteCertificate()
        {
            try
            {
                string thumbprint = "";
                RegistryKey srv = hklm.OpenSubKey("Software\\"+WWApp.ProgramName+"\\ServerSettings", false);
                if (srv != null && srv.GetValue("Certificate") != null && srv.GetValue("Certificate").ToString().Length > 0)
                {
                    thumbprint = srv.GetValue("Certificate").ToString();
                    CertificateManager.DeleteCertificate(thumbprint, ((StoreName)srv.GetValue("CertificateStore")).ToString());
                    /*using (X509Store store = new X509Store((StoreName)srv.GetValue("CertificateStore"), (StoreLocation)srv.GetValue("CertificateLocation")))
                    {
                        store.Open(OpenFlags.ReadWrite);
                        for (int i = 0; i < store.Certificates.Count; i++)
                            if (store.Certificates[i].Thumbprint == thumbprint)
                            {
                                store.Remove(store.Certificates[i]);
                                break;
                            }
                    }*/
                }
                srv?.Close();                                
            }
            catch (Exception ex)
            {
                Invoke(new MethodInvoker(delegate () { MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace); }));
            }
            Invoke(new SetProgressDelegate(SetProgress), 50, "", true);
            try
            {
                CertificateManager.DeleteCertificate("WindWall Certification Authority", "Root");
                /*using (X509Store store = new X509Store(StoreName.Root, StoreLocation.LocalMachine))
                {
                    store.Open(OpenFlags.ReadWrite);
                    for (int i = 0; i < store.Certificates.Count; i++)
                        if (store.Certificates[i].Subject == "WindWall Certification Authority")
                        {
                            store.Remove(store.Certificates[i]);
                            break;
                        }
                }*/
            }
            catch(Exception ex)
            {
                Invoke(new MethodInvoker(delegate () { MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace); }));
            }
        }
        private void ClearRegistry()
        {
            try
            {
                RegistryManager.RemoveFolder(RegistryRoot.LocalMachineSoftware, WWApp.ProgramName);
                RegistryManager.RemoveFolder(RegistryRoot.LocalMachineUninstall, WWApp.Guid);
                /*
                RegistryKey soft = hklm.OpenSubKey("Software", true);
                RegistryKey ww = soft.OpenSubKey(WWApp.ProgramName, true);
                ww.DeleteSubKeyTree("ServerSettings");
                if (ww.GetSubKeyNames().Length == 0)
                {
                    ww?.Close();
                    soft.DeleteSubKeyTree(WWApp.ProgramName);
                }
                else
                    ww?.Close();
                soft?.Close();
                Invoke(new SetProgressDelegate(SetProgress), 50, "", true);
                RegistryKey uninstall = hklm.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall", true);
                string[] guids = uninstall.GetSubKeyNames();
                foreach (string guid in guids)
                    if (guid == WWApp.Guid)
                    {
                        uninstall.DeleteSubKeyTree(WWApp.Guid);
                        break;
                    }
                uninstall?.Close();

                RegistryKey auto = hklm.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run", true);
                auto.DeleteValue(WWApp.AutoRunName, false);                
                auto.Close();*/
            }
            catch (Exception ex)
            {
                Invoke(new MethodInvoker(delegate () { MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace); }));
            }
        }
        private void UninstallService()
        {
            try
            {

                ServiceManager.PerformUninstall(WWApp.AssemblyName);
            }
            catch (Exception ex)
            {
                Invoke(new MethodInvoker(delegate () { MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace); }));
            }
        }
        private void DeleteTask()
        {
            try
            {
                TaskManager.RemoveTask(WWApp.AutoRunName);                
            }
            catch(Exception ex)
            {
                Invoke(new MethodInvoker(delegate () { MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace); }));
            }            
        }

        // installation steps
        private void ExtractFiles()
        {
            try
            {
                FileManager.CreateDirectories(WWApp.Directories, WWApp.InstallFolder);
                FileManager.CreateFiles(WWApp.Files, WWApp.InstallFolder);
                FileManager.CreateInstallerPackage(WWApp.Guid + "v" + WWApp.DisplayVersion, WWApp.UninstallFileName);
            }
            catch(Exception ex)
            {
                Invoke(new MethodInvoker(delegate () { MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace); }));
            }            
        }
        private void CreateShortcuts()
        {
            try
            {
                Dictionary<string, string> shortcuts = new Dictionary<string, string>() { { WWApp.InstallFolder + "\\WWServerConfigurator.exe", "Server Configurator" } };
                FileManager.CreateStartMenu(WWApp.ProgramName, shortcuts);
            }
            catch(Exception ex)
            {
                Invoke(new MethodInvoker(delegate () { MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace); }));
            }
        }
        private void InstallDatabase()
        {
            try
            {
                DatabaseManager.CreateDatabase(WWApp.DatabaseServer + "," + WWApp.DatabasePort, WWApp.DatabaseUsername,
                    WWApp.DatabasePassword, WWApp.DatabaseCatalog, WWApp.InstallFolder + "\\wwdb");                
            }
            catch(Exception ex)
            {
                Invoke(new MethodInvoker(delegate () { MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace); }));
            }            
        }
        private void UpdateDatabase()
        {
            try
            {
                DatabaseManager.UpdateDatabase(WWApp.DatabaseServer + "," + WWApp.DatabasePort, WWApp.DatabaseUsername,
                    WWApp.DatabasePassword, WWApp.DatabaseCatalog, WWApp.VersionOld);
            }
            catch (Exception ex)
            {
                Invoke(new MethodInvoker(delegate () { MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace); }));
            }
        }
        private void InstallCertificate()
        {
            try
            {
                CertificateManager.InstallPfxCertificate(WWApp.InstallFolder + "\\ca.p12", "Root", WWApp.ProgramName);
                CertificateManager.InstallPfxCertificate(WWApp.InstallFolder + "\\ca.p12", "Root", WWApp.ProgramName, true);
                Invoke(new SetProgressDelegate(SetProgress), 50, "", true);
                CertificateManager.InstallPfxCertificate(WWApp.CertificatePath, ((StoreName)WWApp.CertificateStore).ToString(), WWApp.ProgramName);                
            }
            catch (Exception ex)
            {
                Invoke(new MethodInvoker(delegate () { MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace); }));
            }                        
        }
        private void FillRegistry()
        {
            try
            {
                BuildRegistryKeys();
                RegistryManager.SetTree(regKeys[0], RegistryRoot.LocalMachineSoftware);
                RegistryManager.SetTree(regKeys[1], RegistryRoot.LocalMachineUninstall);

                /*
                RegistryKey soft = hklm.OpenSubKey("Software", true);
                RegistryKey ww = soft.CreateSubKey(WWApp.ProgramName,true);                
                RegistryKey uninstall = soft.OpenSubKey("Microsoft\\Windows\\CurrentVersion\\Uninstall", true);

                RegistryKey uww = uninstall.CreateSubKey(WWApp.Guid, true);
                uww.SetValue("AuthorizedCDFPrefix", WWApp.ArpAuthorizedCdPrefix);
                uww.SetValue("Comments", WWApp.ArpComments);
                uww.SetValue("Contact", WWApp.ArpContact);
                uww.SetValue("DisplayName", WWApp.DisplayName);
                uww.SetValue("DisplayIcon", WWApp.DisplayIcon);
                uww.SetValue("DisplayVersion", WWApp.DisplayVersion);
                uww.SetValue("EstimatedSize", WWApp.EstimatedSize);
                uww.SetValue("HelpLink", WWApp.ArpHelpLink);
                uww.SetValue("HelpTelephone", WWApp.ArpHelpTelephone);
                uww.SetValue("InstallDate", WWApp.InstallDate);
                uww.SetValue("InstallLocation", WWApp.ArpInstallLocation);
                uww.SetValue("InstallSource", WWApp.SourceDir);
                uww.SetValue("Language", 1049); // 1033 - english, 1049 - russian
                uww.SetValue("ModifyPath", WWApp.ModifyPath);
                uww.SetValue("NoModify",1);
                uww.SetValue("Publisher", WWApp.Publisher);
                uww.SetValue("Readme", WWApp.ArpReadme);
                uww.SetValue("UninstallString", WWApp.UninstallString);
                uww.SetValue("URLInfoAbout", WWApp.ArpUrlInfoAbout);
                uww.SetValue("URLUpdateInfo", WWApp.ArpUrlUpdateInfo);
                uww.SetValue("Version", WWApp.Version);
                uww.SetValue("VersionMajor", WWApp.VersionMajor);
                uww.SetValue("VersionMinor", WWApp.VersionMinor);
                uww.SetValue("WindowsInstaller", 0);
                uww.Close();
                uninstall.Close();                

                RegistryKey srv = ww.CreateSubKey("ServerSettings", true);
                srv.SetValue("CertificateStore", WWApp.CertifivateStore);
                srv.SetValue("CertificateLocation", WWApp.CertificateLocation);
                srv.SetValue("Certificate", WWApp.Certificate);
                srv.SetValue("InstallFolder", WWApp.InstallFolder);
                srv.SetValue("DBServerAddress", WWApp.DatabaseServer + "," + WWApp.DatabasePort);
                srv.SetValue("DBUserID", WWApp.DatabaseUsername);
                srv.SetValue("DBPassword", WWEncryptor.StringEncrypt(WWApp.DatabasePassword,"WindWall"));
                srv.SetValue("DBCatalog", WWApp.DatabaseCatalog);
                srv.SetValue("ConnectionTimeout", WWApp.ConnectionTimeout);                
                srv.SetValue("ConnectionCheckPeriod", WWApp.ConnectionCheckPeriod);
                srv.SetValue("ConnectionPortForClients", WWApp.ConnectionPortForClients);
                srv.SetValue("ConnectionPortForControllers", WWApp.ConnectionPortForControllers);
                srv.SetValue("ProtocolVersion", WWApp.ProtocolVersion);
                srv.SetValue("Version", WWApp.Version);
                srv.Close();
                ww.Close();
                soft.Close();*/
            }
            catch(Exception ex)
            {
                Invoke(new MethodInvoker(delegate () { MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace); }));
            }
        }
        private void InstallService()
        {
            try
            {
                ServiceManager.PerformUninstall(WWApp.AssemblyName);
                ServiceManager.InstallAndStart(WWApp.AssemblyName, WWApp.DisplayName, WWApp.InstallFolder + "\\" + WWApp.MainFileName, false);
                ServiceManager.SetServiceAccount(WWApp.AssemblyName, WWApp.ServiceUsername, WWApp.ServicePassword);
            }
            catch(Exception ex)
            {
                Invoke(new MethodInvoker(delegate () { MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace); }));
            }
            
        }
        private void CreateTask()
        {
            try
            {
                TaskManager.CreateTask(WWApp.AutoRunName, WWApp.InstallFolder + "\\" + WWApp.AutoRunFile, TaskTrigger.LogonAny, true, "Start Aspect SKD ServerConfigurator on user logon.");                
            }
            catch (Exception ex)
            {
                Invoke(new MethodInvoker(delegate () { MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace); }));
            }
        }
        private void DeleteTempFiles()
        {
            try
            {
                File.Delete(WWApp.InstallFolder + "\\wwdb");
                File.Delete(WWApp.InstallFolder + "\\ca.p12");
            }
            catch (Exception ex)
            {
                Invoke(new MethodInvoker(delegate () { MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace); }));
            }
        }        
        
        // work methods
        private void BuildRegistryKeys()
        {
            KeyNode program = new KeyNode(WWApp.ProgramName);
            program.Children.Add(new KeyNode("ServerSettings"));
            program.Children[0].Add("CertificateStore", WWApp.CertificateStore);
            program.Children[0].Add("CertificateLocation", WWApp.CertificateLocation);
            program.Children[0].Add("Certificate", WWApp.Certificate);
            program.Children[0].Add("InstallFolder", WWApp.InstallFolder);
            program.Children[0].Add("DBServerAddress", WWApp.DatabaseServer + "," + WWApp.DatabasePort);
            program.Children[0].Add("DBUserID", WWApp.DatabaseUsername);
            program.Children[0].Add("DBPassword", WWEncryptor.StringEncrypt(WWApp.DatabasePassword, "WindWall"));
            program.Children[0].Add("DBCatalog", WWApp.DatabaseCatalog);
            program.Children[0].Add("ConnectionTimeout", WWApp.ConnectionTimeout);
            program.Children[0].Add("ConnectionCheckPeriod", WWApp.ConnectionCheckPeriod);
            program.Children[0].Add("ConnectionPortForClients", WWApp.ConnectionPortForClients);
            program.Children[0].Add("ConnectionPortForControllers", WWApp.ConnectionPortForControllers);
            program.Children[0].Add("ProtocolVersion", WWApp.ProtocolVersion);
            program.Children[0].Add("Version", WWApp.Version);
            regKeys.Add(program);

            KeyNode guid = new KeyNode(WWApp.Guid)
            {
                { "AuthorizedCDFPrefix", WWApp.ArpAuthorizedCdPrefix },
                { "Comments", WWApp.ArpComments },
                { "Contact", WWApp.ArpContact },
                { "DisplayName", WWApp.DisplayName },
                { "DisplayIcon", WWApp.DisplayIcon },
                { "DisplayVersion", WWApp.DisplayVersion },
                { "EstimatedSize", WWApp.EstimatedSize },
                { "HelpLink", WWApp.ArpHelpLink },
                { "HelpTelephone", WWApp.ArpHelpTelephone },
                { "InstallDate", WWApp.InstallDate },
                { "InstallLocation", WWApp.ArpInstallLocation },
                { "InstallSource", WWApp.SourceDir },
                { "Language", 1049 }, // 1033 - english, 1049 - russian
                { "ModifyPath", WWApp.ModifyPath },
                { "NoModify", 1 },
                { "Publisher", WWApp.Publisher },
                { "Readme", WWApp.ArpReadme },
                { "UninstallString", WWApp.UninstallString },
                { "URLInfoAbout", WWApp.ArpUrlInfoAbout },
                { "URLUpdateInfo", WWApp.ArpUrlUpdateInfo },
                { "Version", WWApp.Version },
                { "VersionMajor", WWApp.VersionMajor },
                { "VersionMinor", WWApp.VersionMinor },
                { "WindowsInstaller", 0 }
            };
            regKeys.Add(guid);
        }
        /*private void ImportServerSertificate()
        {
            try
            {
                SecureString secStr = new SecureString(), secStr2 = new SecureString();
                secStr.AppendChar('W');
                secStr.AppendChar('i');
                secStr.AppendChar('n');
                secStr.AppendChar('d');
                secStr.AppendChar('W');
                secStr.AppendChar('a');
                secStr.AppendChar('l');
                secStr.AppendChar('l');
                X509Certificate2 cert = new X509Certificate2();
                cert.Import(File.ReadAllBytes(WWApp.CertificatePath), secStr2, X509KeyStorageFlags.UserKeySet);
                
                WWApp.Certificate = cert.Thumbprint;
                using (X509Store store = new X509Store((StoreName)WWApp.CertifivateStore, StoreLocation.LocalMachine))
                {
                    store.Open(OpenFlags.ReadWrite);
                    AddAccessToCertificate2(cert, WWApp.ServiceUsername);
                    store.Add(cert);
                    //int indexInStore = store.Certificates.IndexOf(cert);
                    //cert = store.Certificates[indexInStore];
                    //AddAccessToCertificate(cert, WWApp.ServiceUsername);
                    store.Close();
                }
                using (X509Store store = new X509Store((StoreName)WWApp.CertifivateStore, StoreLocation.CurrentUser))
                {
                    store.Open(OpenFlags.ReadWrite);
                    AddAccessToCertificate2(cert, WWApp.ServiceUsername);
                    store.Add(cert);
                    //int indexInStore = store.Certificates.IndexOf(cert);
                    //cert = store.Certificates[indexInStore];
                    //AddAccessToCertificate(cert, WWApp.ServiceUsername);
                    store.Close();
                }
            }
            catch (Exception ex)
            {
                Invoke(new MethodInvoker(delegate () { MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace); }));
            }
        }
        private void ImportCACertificate()
        {
            try
            {
                SecureString secStr = new SecureString();
                secStr.AppendChar('W');
                secStr.AppendChar('i');
                secStr.AppendChar('n');
                secStr.AppendChar('d');
                secStr.AppendChar('W');
                secStr.AppendChar('a');
                secStr.AppendChar('l');
                secStr.AppendChar('l');
                X509Certificate2 ca_cert = new X509Certificate2();
                ca_cert.Import(File.ReadAllBytes(WWApp.InstallFolder + "\\ca.pfx"), secStr, X509KeyStorageFlags.Exportable);                
                using (X509Store store = new X509Store(StoreName.Root, StoreLocation.LocalMachine))
                {
                    store.Open(OpenFlags.ReadWrite);
                    store.Add(ca_cert);
                    store.Close();
                }
            }
            catch (Exception ex)
            {
                Invoke(new MethodInvoker(delegate () { MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace); }));
            }
        }

        private static void PlaceInStore(X509Certificate2 cert)
        {
            X509Store store = new X509Store(StoreName.My, StoreLocation.LocalMachine);

            try
            {
                store.Open(OpenFlags.ReadWrite);

                if (!store.Certificates.Contains(cert))
                    store.Add(cert);

                int indexInStore = store.Certificates.IndexOf(cert);
                cert = store.Certificates[indexInStore];

                AddAccessToCertificate(cert, "ARCHITECT\\testuser");
            }
            finally
            {
                store.Close();
            }
        }
        private static void AddAccessToCertificate(X509Certificate2 cert, string user)
        {

            if (cert.PrivateKey is RSACryptoServiceProvider rsa)
            {
                string keyfilepath =
                    FindKeyLocation(rsa.CspKeyContainerInfo.UniqueKeyContainerName);

                FileInfo file = new FileInfo(keyfilepath + "\\" +
                    rsa.CspKeyContainerInfo.UniqueKeyContainerName);

                FileSecurity fs = file.GetAccessControl();

                NTAccount account = new NTAccount(user);
                fs.AddAccessRule(new FileSystemAccessRule(account,
                FileSystemRights.FullControl, AccessControlType.Allow));

                file.SetAccessControl(fs);
            }
        }
        private static void AddAccessToCertificate2(X509Certificate2 certificate, string user)
        {
            if (certificate.PrivateKey is RSACryptoServiceProvider rsa)
            {
                // Modifying the CryptoKeySecurity of a new CspParameters and then instantiating
                // a new RSACryptoServiceProvider seems to be the trick to persist the access rule.
                // cf. http://blogs.msdn.com/b/cagatay/archive/2009/02/08/removing-acls-from-csp-key-containers.aspx
                var cspParams = new CspParameters(rsa.CspKeyContainerInfo.ProviderType, rsa.CspKeyContainerInfo.ProviderName, rsa.CspKeyContainerInfo.KeyContainerName)
                {
                    Flags = CspProviderFlags.UseExistingKey | CspProviderFlags.UseMachineKeyStore,
                    CryptoKeySecurity = rsa.CspKeyContainerInfo.CryptoKeySecurity
                };
                
                NTAccount account = new NTAccount(user);
                cspParams.CryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(account, CryptoKeyRights.FullControl, AccessControlType.Allow));

                //using (var rsa2 = new RSACryptoServiceProvider(cspParams))
                //{
                    // Only created to persist the rule change in the CryptoKeySecurity
                //}
            }
        }
        private static string FindKeyLocation(string keyFileName)
        {
            string text1 =
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            string text2 = text1 + @"\Microsoft\Crypto\RSA\MachineKeys";
            string[] textArray1 = Directory.GetFiles(text2, keyFileName);
            if (textArray1.Length > 0)
            {
                return text2;
            }
            string text3 =
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string text4 = text3 + @"\Microsoft\Crypto\RSA\";
            textArray1 = Directory.GetDirectories(text4);
            if (textArray1.Length > 0)
            {
                foreach (string text5 in textArray1)
                {
                    textArray1 = Directory.GetFiles(text5, keyFileName);
                    if (textArray1.Length != 0)
                    {
                        return text5;
                    }
                }
            }
            return "Private key exists but is not accessible";
        }*/
    }
}
