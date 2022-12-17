using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using WWCoreLib;
using WWCoreLib.Cryptography;
using WWCoreLib.HardwareAccessController;
using WWServiceLib;

namespace WindWallServerApp
{
    public partial class WindWallServerApp : Form
    {
        private DataGridView lastFocused = null;
        private WWClient cli = null;
        private WWInstance inst = null;        

        // Form handling
        public WindWallServerApp()
        {
            InitializeComponent();            
            inst = new WWInstance
            {
                ClientDataMethod = ClientDataReceived,
                ClientInfoMethod = ClientInfoReceived,
                ClientSendMethod = ClientDataSent,
                HacDataMethod = HacDataReceived,
                HacInfoMethod = HacInfoReceived,
                HacSendMethod = HacDataSent,
                ClientConnectedMethod = ClientAddConnection,
                ClientDisconnectedMethod = ClientRemoveConnection,
                HacConnectedMethod = HacAddConnection,
                HacDisconnectedMethod = HacRemoveConnection
            };                        
        }
        
        private void ServerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            inst.Stop();            
        }
        private void LogClick(object sender, EventArgs e)
        {
            lastFocused = (DataGridView)sender;
        }
        private void Start_Click(object sender, EventArgs e)
        {
            inst.Start();
            miTest.Enabled = true;            
        }
        private void Stop_Click(object sender, EventArgs e)
        {
            inst.Stop();
            miTest.Enabled = false;
        }
        private void Clear_Click(object sender, EventArgs e)
        {
            if(lastFocused != null)
                lastFocused.Rows.Clear();            
        }
        private void DropHac_Click(object sender, EventArgs e)
        {
            if(inst != null && inst.serverHac != null && inst.serverHac.Connections.Count > 0)
            {
                inst.serverHac.Connections[0].Enqueue(new WWAction(ActionType.Close, true));
            }            
        }
        private void Test_Click(object sender, EventArgs e)
        {
            cli = new WWClient(false, InteractionUnit.Object);
            cli.InitDelegation(null, ConnectionTestResult, null, null, null);
            cli.Connect("127.0.0.1", WWServerSettings.ConnectionPortForClients);
        }
        private void TestCert_Click(object sender, EventArgs e)
        {
            //byte[] certData = WWCertManager.GetNewCertData();
            /*if (tbCAName.Text.Length > 0)
            {
                akp = WWCertGenerator.GenCACert("CN=" + tbCAName.Text);
                btnGenEntityCert.Enabled = true;
            }*/
            /*string pemPrivate = "";
            X509Certificate2 caCert = WWCertManager.GetCurrentCACert();
            X509Certificate2 clientCert = WWCertManager.GenerateSignedCert(caCert, "", out pemPrivate, true);
            X509Certificate2 serverCert = WWCertManager.GenerateSignedCert(caCert, "", out pemPrivate, false);
            
            byte[] serverCertBytes = WWCertManager.Serialize(serverCert);
            byte[] clientCertBytes = WWCertManager.Serialize(clientCert);
            File.WriteAllBytes("C:\\cert2", serverCertBytes);*/
            /*try
            {
               if (tbEntityName.Text.Length > 0 && tbCAName.Text.Length > 0)
                    WWCertGenerator.GenCert("CN=" + tbEntityName.Text, "CN=" + tbCAName.Text, akp);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }*/
        }
        private void Exit_Click(object sender, EventArgs e)
        {
            Close();
        }        
        
        // Connections list
        private void ClientAddConnection(WWConnection con)
        {
            Invoke(new MethodInvoker(delegate () { if (!lbClients.Items.Contains(con)) lbClients.Items.Add(con); }));            
        }
        private void HacAddConnection(WWConnection con)
        {
            Invoke(new MethodInvoker(delegate () { if (!lbHacs.Items.Contains(con)) lbHacs.Items.Add(con); }));            
        }
        private void ClientRemoveConnection(WWConnection con)
        {
            Invoke(new MethodInvoker(delegate () { if (lbClients.Items.Contains(con)) lbClients.Items.Remove(con); }));
        }
        private void HacRemoveConnection(WWConnection con)
        {
            Invoke(new MethodInvoker(delegate () { if (lbHacs.Items.Contains(con)) lbHacs.Items.Remove(con); }));
        }

        // Output methods
        private void ConnectionTestResult(WWConnection con, object data)
        {
            MessageBox.Show(data.ToString());
            cli.Disconnect();
        }
        private void ClientInfoReceived(WWConnection con, object data)
        {
            if (cbShowInfo.Checked)
                Invoke(new MethodInvoker(delegate () { AddRow(dgvClient, "", data); }));
        }
        private void ClientDataReceived(WWConnection con, object data)
        {
            Invoke(new MethodInvoker(delegate ()
            {
                if (data.GetType().Name == "WWEvent")
                {
                    if (((WWEvent)data).Type != WWPurpose.EventArmHacList &&
                        (((WWEvent)data).Type != WWPurpose.EventArmHeartbeat || cbShowSync.Checked))
                        AddRow(dgvClient, con.Remote, data, "\u2190");
                }
                else 
                    AddRow(dgvClient, con.Remote, data, "\u2190");
            }));            
        }        
        private void ClientDataSent(WWConnection con, object data)
        {
            Invoke(new MethodInvoker(delegate ()
            {
                if(data.GetType().Name == "WWEvent")
                {
                    if (((WWEvent)data).Type != WWPurpose.ControlArmRenewCache || cbShowSync.Checked)
                        AddRow(dgvClient, con.Remote, data, "\u2192");
                }                    
                else
                    AddRow(dgvClient, con.Remote, data, "\u2192");
            }));
        }
        private void HacInfoReceived(WWConnection con, object data)
        {
            if (cbShowInfo.Checked)            
                Invoke(new MethodInvoker(delegate () { AddRow(dgvHac, "", data); }));                                
        }
        private void HacDataReceived(WWConnection con, object msg)
        {
            Invoke(new MethodInvoker(delegate ()
            {
                if (((WWMessage)msg).Type != WWPurpose.GetHacTask || cbShowSync.Checked)                
                    AddRow(dgvHac, con.Remote, msg, "\u2190");                                   
            }));            
        }
        private void HacDataSent(WWConnection con, object msg)
        {
            Invoke(new MethodInvoker(delegate ()
            {
                if (((WWMessage)msg).Type != WWMessage.GetReceiptType(WWPurpose.GetHacTask) || cbShowSync.Checked)                
                    AddRow(dgvHac, con.Remote, msg, "\u2192");
            }));
        }
        private void AddRow(DataGridView dgv,string subject, object data, string direction = "")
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
            if(data.GetType().Name == "WWMessage")
            {
                typeStr = ((WWMessage)data).Type.ToString();
                dataStr = ((WWMessage)data).ToString(true, true).Trim('\r', '\n', '\t', ' ');
            }
            else if (data.GetType().Name == "WWEvent")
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
        
    }
         
}
