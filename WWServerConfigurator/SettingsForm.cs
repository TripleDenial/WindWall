using System;
using System.Collections.Generic;
using System.Drawing;
using System.Diagnostics;
using System.ServiceProcess;
using System.Threading;
using System.Windows.Forms;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using WWCoreLib;

namespace WWServerConfigurator
{
    public partial class SettingsForm : Form
    {
        bool stop = false;
        private ServiceController serviceController;
        private WWClient client;

        public SettingsForm(ServiceController sc)
        {
            InitializeComponent();
            typeof(DataGridView).InvokeMember("DoubleBuffered", 
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty, 
                null,
                dgvLog, 
                new object[] { true });
            dgvLog.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.EnableResizing;

            lVersion.Text = "Версия: " + Application.ProductVersion + " Release";

            serviceController = sc;
            //tabControl1.TabPages.Remove(tpLog);

            foreach(string logLevelName in Enum.GetNames(typeof(LogLevel)))
                cbLogLevel.Items.Add(logLevelName);            

            cbStore.Items.Add(StoreName.My);
            cbStore.Items.Add(StoreName.Root);
            cbStore.SelectedIndex = 0;
            cbStore.SelectedIndexChanged += StoreChanged;
            cbLocation.Items.Add(StoreLocation.CurrentUser);
            cbLocation.Items.Add(StoreLocation.LocalMachine);
            cbLocation.SelectedIndexChanged += StoreChanged;
            cbLocation.SelectedIndex = 0;            

            CheckRegistry();            
            Thread checker = new Thread(Checker);
            checker.Start();
        }

        //monitoring
        private void Checker()
        {
            while (!stop)
            {
                try
                {
                    if (WindowState != FormWindowState.Minimized)
                    {
                        if(client == null || client.Connection == null || !client.Connection.IsConnected)
                        {
                            client = new WWClient(false, InteractionUnit.Object, 1000);
                            client.InitDelegation(DataReceived, null, null, null, null);
                            client.Connect("127.0.0.1", WWServerSettings.ConnectionPortForClients);
                            Thread.Sleep(1000);
                        }
                        if (client.Connection.IsConnected)
                        {
                            WWEvent ev = new WWEvent { Type = WWPurpose.EventArmHacList };
                            client.Send(ev);
                        }
                        UpdateServiceState();
                        //Invoke(new MethodInvoker(delegate () { Check(); }));                        
                        //else Invoke(new MethodInvoker(delegate () { lbClients.DataSource = new string[0]; }));
                        Thread.Sleep(1000);
                    }
                }
                catch (Exception ex)
                {
                    WWLogger.LogThis(this, ex.Message, ex.StackTrace);
                    WWLogger.ReportLive?.Invoke(ex.Message, ex.StackTrace);
                }
            }
        }
        private void DataReceived(WWConnection con, object data)
        {
            Invoke(new MethodInvoker(delegate ()
            {
                if (data.GetType().Name == "WWEvent")
                {
                    if (((WWEvent)data).Type == WWPurpose.EventArmHacList && ((WWEvent)data).MessageShort == "Controllers connected")                    
                        RefreshLists((Dictionary<int, string[]>)((WWEvent)data).Data);
                    else if(((WWEvent)data).Type != WWPurpose.EventArmHeartbeat
                        && ((WWEvent)data).Type != WWPurpose.ControlArmRenewCache
                        && ((WWEvent)data).Type != WWPurpose.GetHacTask
                        && ((WWEvent)data).Type != WWPurpose.EventArmHacList
                        && (UInt16)((WWEvent)data).Type != 14352)
                        AddRow(dgvLog, ((WWEvent)data).MessageLong, data, ((WWEvent)data).MessageShort);
                }
                else
                    AddRow(dgvLog, "", data);
            }));
        }
        private void TestSuccessful(WWConnection con)
        {
            Invoke(new MethodInvoker(delegate () { MessageBox.Show("Тестовое подключение прошло успешно!"); }));            
            con.Enqueue(new WWAction(ActionType.Close, false));
        }

        //data output handling
        private void UpdateServiceState()
        {
            serviceController.Refresh();
            Invoke(new MethodInvoker(delegate ()
            {
                try
                {
                    if (stop) return;
                    lServiceWw.ForeColor = Color.DarkRed;
                    switch (serviceController.Status)
                    {
                        case ServiceControllerStatus.Stopped: lServiceWw.Text = "Остановлена"; break;
                        case ServiceControllerStatus.StartPending: lServiceWw.Text = "Запускается..."; break;
                        case ServiceControllerStatus.StopPending: lServiceWw.Text = "Останавливается..."; break;
                        case ServiceControllerStatus.Paused: lServiceWw.Text = "Приостановлена"; break;
                        case ServiceControllerStatus.PausePending: lServiceWw.Text = "Приостанавливается..."; break;
                        case ServiceControllerStatus.ContinuePending: lServiceWw.Text = "Возобновляется..."; break;
                        case ServiceControllerStatus.Running: lServiceWw.Text = "Запущена"; lServiceWw.ForeColor = Color.DarkGreen; break;
                    }
                    btnWwStart.Enabled = (serviceController.Status == ServiceControllerStatus.Stopped);
                    btnWwRestart.Enabled = (serviceController.Status != ServiceControllerStatus.Stopped && serviceController.Status != ServiceControllerStatus.StopPending);
                    btnWwStop.Enabled = (serviceController.Status != ServiceControllerStatus.Stopped && serviceController.Status != ServiceControllerStatus.StopPending);
                    cbLogLevel.Enabled = (serviceController.Status == ServiceControllerStatus.Stopped);
                }
                catch (Exception ex)
                {
                    ex.Source = ex.Source;
                }
            }));                     
        }
        private void RefreshLists(Dictionary<int, string[]> subjects)
        {
            if (subjects != null)
            {
                for (int i = 0; i < lvHacs.Items.Count;)
                {
                    int key = (int)lvHacs.Items[i].Tag;
                    if (subjects.ContainsKey(key) && subjects[key][0] == "0")
                    {
                        lvHacs.Items[i].BackColor = bool.Parse(subjects[key][3]) ? Color.White : Color.LightGray;
                        lvHacs.Items[i].ForeColor = bool.Parse(subjects[key][3]) ? Color.Black : Color.DarkGray;
                        subjects.Remove(key);
                        i++;
                    }
                    else
                        lvHacs.Items.RemoveAt(i);
                }
                for (int i = 0; i < lvClients.Items.Count;)
                {
                    int key = (int)((long)lvClients.Items[i].Tag);
                    int port = (int)((long)lvClients.Items[i].Tag >> 32);
                    if (subjects.ContainsKey(key) && subjects[key][0] != port.ToString())
                    {
                        lvClients.Items[i].SubItems[1].Text = subjects[key][2];
                        lvClients.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
                        subjects.Remove(key);                        
                        i++;
                    }
                    else
                        lvClients.Items.RemoveAt(i);
                }

                foreach (int key in subjects.Keys)
                {
                    if (subjects[key][0] == "0")
                    {
                        ListViewItem lvi = new ListViewItem(new string[] { subjects[key][1], subjects[key][2] })
                        {
                            Tag = key,
                            BackColor = bool.Parse(subjects[key][3]) ? Color.White : Color.LightGray,
                            ForeColor = bool.Parse(subjects[key][3]) ? Color.Black : Color.DarkGray
                        };
                        lvHacs.Items.Add(lvi);
                        lvHacs.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
                    }
                    else
                    {
                        ListViewItem lvi = new ListViewItem(new string[] { subjects[key][1], subjects[key][2] }) { Tag = (Int64.Parse(subjects[key][0]) << 32) + Convert.ToInt64(key) };
                        lvClients.Items.Add(lvi);
                        lvClients.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
                    }
                }
            }
        }
        private void AddRow(DataGridView dgv, string subject, object data, string direction = "")
        {
            DataGridViewRow row = new DataGridViewRow();
            row.Cells.Add(new DataGridViewTextBoxCell());
            row.Cells.Add(new DataGridViewTextBoxCell());
            row.Cells.Add(new DataGridViewTextBoxCell());
            row.Cells.Add(new DataGridViewTextBoxCell());
            row.Cells.Add(new DataGridViewTextBoxCell());
            switch (direction)
            {
                case "": row.DefaultCellStyle.BackColor = Color.LightYellow; break;
                case "\u2192": row.DefaultCellStyle.BackColor = Color.LightGray; break;
                default: break;
            }
            string typeStr = "", dataStr = "";
            if (data.GetType().Name == "WWEvent")
            {

                typeStr = ((WWEvent)data).Type.ToString();
                dataStr = ((WWEvent)data).ToString(true, true).Trim('\r', '\n', '\t', ' ');
            }
            else
                dataStr = data.ToString();
            row.SetValues(direction, DateTime.Now.ToString("yyyy-MM-dd_hh:mm:ss"), subject, typeStr, dataStr);
            dgv.Rows.Add(row);
            if (dgv.RowCount > 2 && dgv.Rows[dgv.RowCount - 2].Displayed)
                dgv.FirstDisplayedScrollingRowIndex = dgv.RowCount - 1;
        }
        private void CheckRegistry()
        {
            LogLevel curLogLevel = WWServerSettings.LogLevel;
            foreach (string str in cbLogLevel.Items)
                if (str == curLogLevel.ToString("G"))
                {
                    cbLogLevel.SelectedItem = str;
                    break;
                }                    

            cbStore.SelectedItem = (StoreName)WWServerSettings.CertificateStore;
            cbLocation.SelectedItem = (StoreLocation)WWServerSettings.CertificateLocation;

            foreach (X509Certificate2 cert in cbCert.Items)
                if (cert.Thumbprint == WWServerSettings.Certificate)
                {
                    cbCert.SelectedItem = cert;
                    break;
                }
            tbInstallFolder.Text = WWServerSettings.InstallFolder;
            tbServer.Text = WWServerSettings.DBServerAddress;
            tbCatalog.Text = WWServerSettings.DBCatalog;
            tbUserid.Text = WWServerSettings.DBUserID;
            tbPassword.Text = WWServerSettings.DBPassword;

            tbConnectionTimeout.Text = WWServerSettings.ConnectionTimeout.ToString();
            tbCheckPeriod.Text = WWServerSettings.ConnectionCheckPeriod.ToString();
            tbClientPort.Text = WWServerSettings.ConnectionPortForClients.ToString();
            tbControllerPort.Text = WWServerSettings.ConnectionPortForControllers.ToString();
        }
        private void UpdateRegistry()
        {
            WWServerSettings.LogLevel = (LogLevel)Enum.Parse(typeof(LogLevel), cbLogLevel.SelectedItem.ToString());

            WWServerSettings.CertificateStore = (int)cbStore.SelectedItem;
            WWServerSettings.CertificateLocation = (int)cbLocation.SelectedItem;
            WWServerSettings.Certificate = ((X509Certificate2)cbCert.SelectedItem).Thumbprint;

            WWServerSettings.InstallFolder = tbInstallFolder.Text;
            WWServerSettings.DBServerAddress = tbServer.Text;
            WWServerSettings.DBCatalog = tbCatalog.Text;
            WWServerSettings.DBUserID = tbUserid.Text;
            WWServerSettings.DBPassword = tbPassword.Text;

            WWServerSettings.ConnectionTimeout = Convert.ToUInt16(tbConnectionTimeout.Text);
            WWServerSettings.ConnectionCheckPeriod = Convert.ToUInt16(tbCheckPeriod.Text);
            WWServerSettings.ConnectionPortForClients = Convert.ToUInt16(tbClientPort.Text);
            WWServerSettings.ConnectionPortForControllers = Convert.ToUInt16(tbControllerPort.Text);
        }

        //interface handlers
        private void SettingsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            stop = true;
            client.Disconnect();            
        }
        private void Refresh_Click(object sender, EventArgs e)
        {
            CheckRegistry();
        }
        private void Apply_Click(object sender, EventArgs e)
        {
            UpdateRegistry();
        }
        private void WwStart_Click(object sender, EventArgs e)
        {
            try
            {
                serviceController.Start();
            }
            catch (Exception ex)
            {
                WWLogger.LogThis(this, ex.Message, ex.StackTrace);
                WWLogger.ReportLive?.Invoke(ex.Message, ex.StackTrace);
            }
        }
        private void WwRestart_Click(object sender, EventArgs e)
        {
            try
            {
                serviceController.Stop();
                Thread.Sleep(1000);
                serviceController.Start();
            }
            catch (Exception ex)
            {
                WWLogger.LogThis(this, ex.Message, ex.StackTrace);
                WWLogger.ReportLive?.Invoke(ex.Message, ex.StackTrace);
            }
        }
        private void WwStop_Click(object sender, EventArgs e)
        {
            try
            {
                serviceController.Stop();
            }
            catch (Exception ex)
            {
                WWLogger.LogThis(this, ex.Message, ex.StackTrace);
                WWLogger.ReportLive?.Invoke(ex.Message, ex.StackTrace);
            }
        }
        private void WwLog_Click(object sender, EventArgs e)
        {
            Process.Start("notepad", tbInstallFolder.Text + "\\ww.log");
        }
        private void Test_Click(object sender, EventArgs e)
        {
            try
            {
                WWClient testclient = new WWClient(false, InteractionUnit.Object, 1000);
                testclient.InitDelegation(null, null, TestSuccessful, null, null);
                testclient.Connect("127.0.0.1", WWServerSettings.ConnectionPortForClients);
            }
            catch (Exception ex)
            {
                WWLogger.LogThis(this, ex.Message, ex.StackTrace);
                WWLogger.ReportLive?.Invoke(ex.Message, ex.StackTrace);
            }

        }
        private void ClearLog_Click(object sender, EventArgs e)
        {
            dgvLog.Rows.Clear();
        }
        private void StoreChanged(object sender, EventArgs e)
        {
            try
            {
                X509Store store = new X509Store((StoreName)cbStore.SelectedItem, (StoreLocation)cbLocation.SelectedItem);
                store.Open(OpenFlags.ReadOnly);
                cbCert.DataSource = store.Certificates;
            }
            catch (Exception ex)
            {
                WWLogger.LogThis(this, ex.Message, ex.StackTrace);
                WWLogger.ReportLive(ex.Message, ex.StackTrace);
            }

        }

    }
}
