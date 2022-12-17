using System;
using System.Collections.Generic;
using System.Timers;
using System.Data;
using WWCoreLib;
using WWCoreLib.Cryptography;
using WWCoreLib.HardwareAccessController;

namespace WWServiceLib
{
    public class WWInstance
    {
        public WWServer serverClient, serverHac;
        private WWConnection lastCon = null, curCon = null;
        private Timer cacheSignal;

        #region PROPERTIES
        public OutputDelegate ClientDataMethod { get; set; }
        public OutputDelegate ClientInfoMethod { get; set; }
        public OutputDelegate ClientSendMethod { get; set; }
        public OutputDelegate HacDataMethod { get; set; }
        public OutputDelegate HacInfoMethod { get; set; }
        public OutputDelegate HacSendMethod { get; set; }
        public ConnectDelegate ClientConnectedMethod { get; set; }
        public ConnectDelegate ClientDisconnectedMethod { get; set; }        
        public ConnectDelegate HacConnectedMethod { get; set; }
        public ConnectDelegate HacDisconnectedMethod { get; set; }
        #endregion

        // Initialization
        public WWInstance()
        {
            SqlConnector dbCon = new SqlConnector("Data Source=tcp:" + WWServerSettings.DBServerAddress
                + ";user id=" + WWServerSettings.DBUserID
                + ";password=" + WWServerSettings.DBPassword
                + ";initial catalog=" + WWServerSettings.DBCatalog
                + ";pooling=true"
                //+ ";MultipleActiveResultSets=False"
                );
            WWQuery.DBWindWall = dbCon;
            WWLogger.LogFilePath = WWServerSettings.InstallFolder + "\\ww.log";
            WWLogger.Level = WWServerSettings.LogLevel;
            WWLogger.DbConnector = dbCon;
            WWLogger.ReportLive = Report;
            try
            {
                WWLogger.XmlFilePath = WWServerSettings.InstallFolder + "\\xml_trail.log";
            }
            catch(Exception ex)
            {
                WWLogger.LogThis(this, ex.Message, ex.StackTrace);
                WWLogger.ReportLive(ex.Message, ex.StackTrace);
            }
        }        
        
        // Control
        public void Start()
        {
            try
            {
                serverClient = new WWServer(false, InteractionUnit.Object, WWServerSettings.ConnectionCheckPeriod, WWServerSettings.ConnectionTimeout);
                serverClient.InitDelegation(ClientDataReceived, ClientInfoReceived, ClientConnected, ClientDisconnected, ClientDataSent);
                serverClient.Start(WWCertManager.GetCertByThumbprint(WWServerSettings.CertificateStore, WWServerSettings.CertificateLocation, WWServerSettings.Certificate), WWServerSettings.ConnectionPortForClients);

                serverHac = new WWServer(false, InteractionUnit.Bytes, WWServerSettings.ConnectionCheckPeriod, WWServerSettings.ConnectionTimeout);
                serverHac.InitDelegation(HacDataReceived, HacInfoReceived, HacConnected, HacDisconnected, HacDataSent);
                serverHac.Start(WWCertManager.GetCertByThumbprint(WWServerSettings.CertificateStore, WWServerSettings.CertificateLocation, WWServerSettings.Certificate), WWServerSettings.ConnectionPortForControllers);                
                WWBuffer.Server = serverHac;

                cacheSignal = new Timer(10000) { AutoReset = true };
                cacheSignal.Elapsed += CacheSignalHandler;
                cacheSignal.Start();
            }
            catch (Exception ex)
            {
                WWLogger.LogThis(this, ex.Message, ex.StackTrace);
            }
        }
        public void Stop()
        {
            cacheSignal?.Close();
            serverClient?.Stop();
            serverHac?.Stop();
        }

        // Connections list
        private void ClientConnected(WWConnection con)
        {
            ClientConnectedMethod?.Invoke(con);
        }
        private void HacConnected(WWConnection con)
        {
            con.Context = new WWContext();
            WWBuffer.AddConnection(con);
            WWMessage msg = new WWMessage(WWPurpose.GetHacFirmware);
            WWBuffer.PutMessage(msg, con);            
            HacConnectedMethod?.Invoke(con);
            WWProcessor.LogHacConnetion(con,true);            
            //WWProcessor.ReportHacConnections(serverHac, serverClient);
        }
        private void ClientDisconnected(WWConnection con)
        {
            if (curCon == con) curCon = null;
            if (lastCon == con) lastCon = null;
            ClientDisconnectedMethod?.Invoke(con);
        }
        private void HacDisconnected(WWConnection con)
        {
            WWBuffer.DelConnection(con);
            HacDisconnectedMethod?.Invoke(con);
            if (serverHac.Server.IsActive && serverClient.Server.IsActive)
            {
                WWProcessor.LogHacConnetion(con, false);
                WWProcessor.ReportHacConnections(serverHac, serverClient);
            }                
        }

        // Delegates
        private void ClientInfoReceived(WWConnection con, object data)
        {
            WWLogger.LogThis(this, "ClientInfoReceived " + data.ToString());
            WWLogger.ReportLive(data.ToString(), "");
            ClientInfoMethod?.Invoke(con, data);
        }
        private void ClientDataReceived(WWConnection con, object data)
        {
            try
            {
                if (data == null) throw new Exception("Received data is corrupted and unreadable!");
                if (data.GetType().Name == "String")
                {
                    WWLogger.LogThis(this, "ClientDataReceived " + (string)data);
                    WWLogger.ReportLive((string)data, "");
                }
                else if (data.GetType().Name == "WWEvent")
                {
                    ((WWEvent)data).SourceConnection = con;
                    ClientDataMethod?.Invoke(con, data);
                    if (((WWEvent)data).Type == WWPurpose.EventArmHacList)
                        con.Context = "_monitor";
                    else
                        WWLogger.ReportLive("\u2190", con.Remote, data);
                    WWProcessor processor = new WWProcessor(serverClient, serverHac, con, data);
                    processor.Do();
                }                
            }
            catch (Exception ex)
            {
                string details = ex.StackTrace;
                if(ex.InnerException != null) {
                    details += $"\r\n{ex.InnerException.Message}\r\n{ex.InnerException.StackTrace}";
                }
                WWLogger.LogThis(this, ex.Message, details);
                WWLogger.ReportLive(ex.Message, details);
            }
        }
        private void ClientDataSent(WWConnection con, object data)
        {
            if (con.Context == null || con.Context.ToString() != "_monitor")
            {
                WWLogger.ReportLive("\u2192", con.Remote, data);
                ClientSendMethod?.Invoke(con, data);
            }
        }
        private void HacInfoReceived(WWConnection con, object data)
        {
            WWLogger.LogThis(this, "HacInfoReceived " + data.ToString());
            WWLogger.ReportLive(data.ToString(), "");
            HacInfoMethod?.Invoke(con, data);
        }
        private void HacDataReceived(WWConnection con, object bytes)
        {
            List<WWMessage> msgs = null;
            try
            {
                if (bytes == null || ((byte[])bytes).Length < WWMessage.HeaderSize)
                    throw new Exception("Received message is corrupted and unreadable! ["+WW.ToString((byte[])bytes, " ")+"]");
                msgs = ((WWContext)con.Context).MessagesFromBytes((byte[])bytes);
            }
            catch (Exception ex)
            {
                WWLogger.LogThis(this, ex.Message, ex.StackTrace);
                WWLogger.ReportLive(ex.Message, ex.StackTrace);
                msgs = new List<WWMessage>();
            }

            foreach (WWMessage msg in msgs)
                try
                {
                    HacDataMethod?.Invoke(con, msg);
                    WWLogger.ReportLive("\u2190", con.Remote, msg);
                    WWProcessor processor = new WWProcessor(serverClient, serverHac, con, msg);
                    bool goon = processor.Do();
                    if(!goon)
                    {
                        con.Enqueue(new WWAction(ActionType.Close, true));
                        break;
                    }                        
                }
                catch (Exception ex)
                {
                    //if(ex.Message == "Unknown controller!" || ex.Message == "Controller uses wrong IP!")
                        //con.Enqueue(new WWAction(ActionType.Close, true));
                    WWLogger.LogThis(this, ex.Message, ex.StackTrace);
                    WWLogger.ReportLive(ex.Message, ex.StackTrace);
                }
        }
        private void HacDataSent(WWConnection con, object data)
        {
            WWLogger.ReportLive("\u2192", con.Remote, data);
            HacSendMethod?.Invoke(con, data);                            
        }

        // Reporting
        private void Report(string str1, string str2 = "", object data = null)
        {
            try
            {
                WWConnection[] cons = serverClient.Connections.ToArray();
                object data_to_send = null;
                if (cons.Length > 0)
                {
                    if (data == null)
                        data_to_send = str1 + (str2 == "" ? "" : "\r\n" + str2);
                    else
                    {
                        if (data.GetType().Name == "WWMessage")
                            data_to_send = new WWEvent()
                            {
                                Type = ((WWMessage)data).Type,
                                MessageShort = str1,
                                MessageLong = str2,
                                Data = ((WWMessage)data).CloneDictionary(),
                            };                        
                        else if (data.GetType().Name == "WWEvent")
                        {
                            data_to_send = new WWEvent((WWEvent)data);
                            ((WWEvent)data_to_send).MessageShort = str1;
                            ((WWEvent)data_to_send).MessageLong = str2;
                        }                        
                    }
                }
                for (int i = 0; i < cons.Length && data_to_send != null; i++)
                    if (cons[i] != null && cons[i].IsConnected && cons[i].Context != null && cons[i].Context.ToString() == "_monitor")                    
                        serverClient.Send(data_to_send, cons[i]);
            }
            catch (Exception ex)
            {
                WWLogger.LogThis(this, ex.Message, ex.StackTrace);
            }
        }        
        
        // Cache renew timer
        public void CacheSignalHandler(object sender, ElapsedEventArgs e)
        {
            try
            {
                WWQuery.ClearExpiredCardholders();
                if (serverClient.Connections.Count == 0) return;
                WWConnection[] cons = serverClient.Connections.ToArray();                
                if (curCon == null && lastCon != null)
                {
                    for (int i = 0; i < cons.Length; i++)
                        if (cons[i] == lastCon)
                        {
                            if (i + 1 != cons.Length && cons[i + 1] != null)
                                curCon = cons[i + 1];
                            else curCon = cons[0];
                            break;
                        }
                        else if (cons[0] != null) RenewCache(cons[0]);
                }
                if (curCon == null && cons[0] != null) curCon = cons[0];
                if (curCon != null)
                {
                    RenewCache(curCon);
                    lastCon = curCon;
                    for (int i = 0; i < cons.Length; i++)
                        if (cons[i] == curCon)
                        {
                            if (i + 1 != cons.Length && cons[i + 1] != null)
                                curCon = cons[i + 1];
                            else curCon = cons[0];
                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                WWLogger.LogThis(this, ex.Message, ex.StackTrace);
                WWLogger.ReportLive(ex.Message, ex.StackTrace);
            }

        }
        private void RenewCache(WWConnection con)
        {
            try
            {
                if (con == null || !con.IsConnected || 
                    (con.Context != null && con.Context.ToString() == "_monitor")) return;
                WWEvent ev = new WWEvent()
                {
                    Type = WWPurpose.ControlArmRenewCache,
                    Sender = WWEventSource.Server,
                };
                serverClient.Send(ev, con);
            }
            catch (Exception ex)
            {
                WWLogger.LogThis(this, ex.Message, ex.StackTrace);
                WWLogger.ReportLive(ex.Message, ex.StackTrace);
            }
        }
        
    }
}
