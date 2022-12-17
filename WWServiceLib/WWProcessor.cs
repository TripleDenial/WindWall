using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using WWCoreLib;
using WWCoreLib.Cryptography;
using WWCoreLib.HardwareAccessController;
using WWServiceLib.FileGeneration;

namespace WWServiceLib { 
    public partial class WWProcessor {
        private WWServer serverClient;
        private WWServer serverHac;
        private WWMessage message;
        private WWEvent ev;
        private WWConnection senderCon;

        public WWProcessor(WWServer serverClient, WWServer serverHac, WWConnection senderCon, object obj) {
            this.senderCon = senderCon;
            if (obj is WWMessage msg) {
                message = msg;
            } else if (obj is WWEvent ev) {
                this.ev = ev;
            } else {
                throw new Exception("Server received unknown object!");
            }
            this.serverClient = serverClient;
            this.serverHac = serverHac;            
        }        

        public bool Do()
        {
            if (message != null)
            {
                WWContext context = (WWContext)senderCon.Context;
                if (context.HacID == null)
                {
                    int controller_id = -1;
                    if ((controller_id = CheckHac()) > 0)
                    {
                        ((WWContext)senderCon.Context).HacID = message.DeviceId;
                        ((WWContext)senderCon.Context).ControllerID = controller_id;
                        ReportHacConnections(serverHac, serverClient);
                    }
                    else
                        return false;                    
                }                
                ProcessMessage();                
            }
            else if (ev != null)
            {
                ProcessEvent();                
            }
            return true;
        }
         
        static private WWConnection GetConnection(WWServer serverHac, int controller_id)
        {
            foreach (WWConnection con in serverHac.Connections.ToArray())
                if (((WWContext)con.Context).ControllerID == controller_id)
                    return con;
            return null;
        }
        static public void DropHacConnection(WWServer serverHac, int controller_id = 0)
        {
            if (controller_id == 0)
            {
                DataTable controllers = WWQuery.GetControllers();
                WWConnection[] current_controllers = serverHac.Connections.ToArray();
                foreach (WWConnection con in current_controllers)
                    if (controllers.Select("id = " + ((WWContext)con.Context).ControllerID.ToString()).Length == 0)
                        con.Enqueue(new WWAction(ActionType.Close, true));
            }
            else
            {
                WWConnection con = GetConnection(serverHac, controller_id);
                if (con != null) con.Enqueue(new WWAction(ActionType.Close, true));
            }
        }
        static private bool EventToMessage(WWServer serverHac, WWServer serverClient, WWConnection senderCon, WWEvent ev, params WWPurpose[] answerType)
        {
            try
            {
                WWConnection receiverCon = null;
                Dictionary<string, object> dict = ((Dictionary<string, object>)ev.Data);
                if ((receiverCon = GetTargetHacConnection(serverHac, serverClient, senderCon, ev)) != null)
                {
                    WWMessage rmsg = new WWMessage(ev.Type, ((WWContext)receiverCon.Context).HacID);
                    foreach (string key in dict.Keys)
                        rmsg.Add(key, dict[key]);
                    WWMessageLib.Fill(rmsg);
                    WWBuffer.PutMessage(rmsg, receiverCon);
                    if (answerType != null && answerType.Length > 0)
                        ((WWContext)receiverCon.Context).Waiting.Add(senderCon, answerType);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                WWLogger.LogThis("WWProcessor", ex.Message, ex.StackTrace);
                WWLogger.ReportLive(ex.Message, ex.StackTrace);
                return false;
            }
        }
        static private WWConnection GetTargetHacConnection(WWServer serverHac, WWServer serverClient, WWConnection senderCon, WWEvent ev)
        {
            if (ev == null || ev.Data == null || !((Dictionary<string, object>)ev.Data).ContainsKey("controller_id"))
                throw new Exception("Event has no information about target controller!");
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;
            WWConnection receiverCon = GetConnection(serverHac, (int)dict["controller_id"]);
            if (receiverCon == null)
            {
                ev.MessageShort = "Target controller is not connected!";
                dict.Add("success", false);
                serverClient.Send(ev, senderCon);
            }
            return receiverCon;
        }
        static public void ReportHacConnections(WWServer _serverHac, WWServer _serverClient,WWConnection clientCon = null)
        {
            WWConnection[] hac_cons = _serverHac.Connections.ToArray();
            WWConnection[] client_cons = _serverClient.Connections.ToArray();
            List<string> currentHacs = new List<string>();
            List<WWConnection> currentClients = new List<WWConnection>();
            foreach (WWConnection con in hac_cons)
                currentHacs.Add(((WWContext)con.Context).ControllerID.ToString());
            foreach (WWConnection con in client_cons)
                if (con.Context == null || con.Context.ToString() != "_monitor")
                    currentClients.Add(con);
            object connections = GetCurrentConnections(currentHacs,
                (clientCon != null && clientCon.Context != null && clientCon.Context.ToString() == "_monitor") ? currentClients : null);
            WWEvent evHacList = new WWEvent()
            {
                Type = WWPurpose.EventArmHacList,
                Sender = WWEventSource.Server,
                Data = connections,
                MessageShort = "Controllers connected"
            };
            if (clientCon == null) _serverClient.Send(evHacList, currentClients.ToArray());
            else _serverClient.Send(evHacList, clientCon);
        }
        static public void LogHacConnetion(WWConnection con, bool connected)
        {
            DataRow controller = WWQuery.GetControllerByIp(con.RemoteIp);            
            string state = connected ? "is established" : "has been lost";
            string hac_ip = "($%" + con.RemoteIp + "%$) ";
            WWLogger logger = new WWLogger((UInt16)WWPurpose.EventHacConnect)
            {
                DateTimeOccured = DateTime.Now
            };
            if (controller == null)
            {
                logger.Message = "Connection between server and unknown controller " + state;
                logger.MessageDetailed = "Connection between server and unknown controller " + hac_ip + state;
            }
            else
            {
                logger.Message = "Connection between server and $%controller_name%$ " + state;
                logger.MessageDetailed = "Connection between server and $%controller_name%$ " + hac_ip + state;
                if (controller["id"] != null && controller["id"] != DBNull.Value)
                    logger.ControllerId = (int)controller["id"];
            }
            logger.DbReport();            
        }

        static private object GetCurrentConnections(List<string> currentHacs, List<WWConnection> currentClients = null)
        {
            DataTable dt = WWQuery.GetControllers();
            object connections = null;
            if (currentClients != null)
            {
                connections = new Dictionary<int, string[]>();
                foreach (DataRow row in dt.Rows)
                    ((Dictionary<int, string[]>)connections).Add((int)row["id"], new string[]
                        {
                            "0",
                            ((byte[])row["expected_ip"])[0].ToString() + "."
                                + ((byte[])row["expected_ip"])[1].ToString() + "."
                                + ((byte[])row["expected_ip"])[2].ToString() + "."
                                + ((byte[])row["expected_ip"])[3].ToString(),
                            row["name"].ToString(),
                            currentHacs.Contains(row["id"].ToString()).ToString()
                        });
                foreach (WWConnection con in currentClients)
                    ((Dictionary<int, string[]>)connections).Add(WW.IpStrToInt(con.Remote), new string[]
                        {
                            con.Remote.Substring(con.Remote.IndexOf(":")+1),
                            con.Remote,
                            con.Context == null ? "" : con.Context.ToString(),
                            "true"
                        });
            }
            else
            {
                connections = new Dictionary<string, object>();
                foreach (DataRow row in dt.Rows)
                    ((Dictionary<string, object>)connections).Add(row["id"].ToString(), currentHacs.Contains((row["id"].ToString())));
            }
            return connections;
        }

        private void PrepareAndSendFileToController(List<string> files) {
            WWLogger.LogThis(this, "Timestamp actualization...", "", LogLevel.Debug);
            DateTime timeStamp = DateTime.Now;
            foreach (WWConnection con in serverHac.Connections.ToArray()) {
                int controllerId = ((WWContext)con.Context).ControllerID;
                WWLogger.LogThis(this, "File generation for " + con.RemoteIp + " started.", "", LogLevel.Debug);
                foreach (string fileName in files) {
                    var generator = WWFileGeneratorFactory.Create(fileName, controllerId, timeStamp);
                    if (generator is null) continue;
                    WWLogger.LogThis(this, $"Generating {fileName}...", "", LogLevel.Debug);
                    WWQuery.SetFileTimeStamp(fileName, timeStamp);
                    byte[] fileBytes = generator.Generate();
                    SendFile(fileName, ref fileBytes, timeStamp, con);
                    WWLogger.LogThis(this, $"{fileName} generated and sent successfully.", "", LogLevel.Debug);
                }
            }
        }
        public static void SendFile(string filename, ref byte[] filedata, DateTime timestamp, params WWConnection[] cons) {
            if (filedata == null) return;
            using (Crc32 crc = new Crc32()) {
                WWMessage msg = new WWMessage(WWPurpose.SetHacFile) {
                    { "filename", filename },
                    { "name_length", Encoding.UTF8.GetBytes(filename).Length },
                    { "filesize", (uint)filedata.Length },
                    { "checksum", crc.ComputeHash(filedata) },
                    { "timestamp", timestamp },
                    { "filedata", filedata }
                };
                WWMessageLib.Fill(msg);
                WWBuffer.PutMessage(msg, cons);
            }
        }
        private void RenewHacCert(WWConnection con) {
            byte[] fileData = WWCertManager.GenerateServerCertFile(con.RemoteIp, out byte[] keyData);
            SendFile("ARMCERT", ref fileData, DateTime.Now, con);
            SendFile("ARMKEY", ref keyData, DateTime.Now, con);
            if (con != senderCon)
                ((WWContext)con.Context).Waiting.Add(senderCon, WWMessage.GetReceiptType(ev.Type));
        }
        private void RenewHacRootCert(WWConnection con) {
            byte[] fileData = WWCertManager.Serialize(WWCertManager.GetCurrentCACert());
            SendFile("ROOTCERT", ref fileData, DateTime.Now, con);
            if (con != senderCon)
                ((WWContext)con.Context).Waiting.Add(senderCon, WWMessage.GetReceiptType(ev.Type));
        }

    }
}
