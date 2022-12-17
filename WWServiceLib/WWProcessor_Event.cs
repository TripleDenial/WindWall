using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.IO;
using System.Threading;
using WWCoreLib;
using WWCoreLib.Cryptography;
using WWCoreLib.HardwareAccessController;
using WWVizirLib;
using WWVizirLib.DataStructures;
using WWServiceLib.FileGeneration;

namespace WWServiceLib
{
    public partial class WWProcessor
    {
        static readonly byte[] DEFAULT_IMS_KEY = { 0x30, 0x31, 0x32, 0x33, 0x34, 0x35, 0x36, 0x37, 0x38, 0x39, 0x3A, 0x3B, 0x3C, 0x3D, 0x3E, 0x3F };

        private void ProcessEvent()
        {
            if (ev.OperatorId != 0 && senderCon.Context == null)
            {
                DataRow oper = WWQuery.GetOperatorById(ev.OperatorId);
                if (oper != null)
                {
                    if (oper["name"] == DBNull.Value || string.IsNullOrEmpty(oper["name"].ToString()))
                        senderCon.Context = oper["login"].ToString();
                    else
                        senderCon.Context = oper["name"].ToString();
                }                    
            }   
            switch (ev.Type)
            {
                case WWPurpose.ControlArmAlarmRelease: ProcessControlArmAlarmRelease(); break;
                case WWPurpose.ControlArmAlarmSuspend: break;
                case WWPurpose.ControlArmUpdateKey: ProcessControlArmUpdateKey(); break;
                case WWPurpose.EventArmHeartbeat: break;
                case WWPurpose.EventArmHacList: ProcessEventArmHacList(); break;
                case WWPurpose.ControlArmAuth: ProcessControlArmAuth(); break;
                case WWPurpose.EventArmNotification: ProcessEventArmNotification(); break;
                case WWPurpose.GetArmHacFirmwareList: ProcessGetArmHacFirmwareList(); break;
                case WWPurpose.GetArmImsFirmwareList: ProcessGetArmImsFirmwareList(); break;
                case WWPurpose.ControlHacFlush: ProcessControlHacFlush(); break;                
                case WWPurpose.ControlHacPoint: ProcessControlHacPoint(); break;
                case WWPurpose.ControlHacReboot: ProcessControlHacReboot(); break;                
                case WWPurpose.ControlImsFlush: ProcessControlImsFlush(); break;
                case WWPurpose.ControlImsReboot: ProcessControlImsReboot(); break;
                case WWPurpose.DelBioCard: ProcessDelBioCard(); break;
                case WWPurpose.DelHacCard: ProcessDelHacCard(); break;
                case WWPurpose.DelHacIms: ProcessDelHacIms(); break;
                case WWPurpose.DelHacProgram:  break;
                case WWPurpose.GetBioCard: ProcessGetBioCard(); break;
                case WWPurpose.GetHacFirmware: ProcessGetHacFirmware(); break;
                case WWPurpose.GetHacPointStatus: ProcessGetHacPointStatus();  break;
                case WWPurpose.GetHacRunning: ProcessGetHacRunning(); break;                
                case WWPurpose.GetHacStartup: ProcessGetHacStartup(); break;                
                case WWPurpose.GetHacVoltage: ProcessGetHacVoltage(); break;
                case WWPurpose.GetImsFirmware: ProcessGetImsFirmware(); break;
                case WWPurpose.GetImsRunning: ProcessGetImsRunning(); break;
                case WWPurpose.GetImsStartup: ProcessGetImsStartup(); break;
                case WWPurpose.GetImsVoltage: ProcessGetImsVoltage(); break;
                case WWPurpose.SetBioCard: ProcessSetBioCard(); break;
                case WWPurpose.SetBioCardNumber: ProcessSetBioCardNumber(); break;
                case WWPurpose.SetHacAuth: ProcessSetHacAuth(); break;
                case WWPurpose.SetHacCard: ProcessSetHacCard(); break;
                case WWPurpose.SetHacDatetime: ProcessSetHacDatetime(); break;
                case WWPurpose.SetHacFile: ProcessSetHacFile(); break;
                case WWPurpose.SetHacIms: ProcessSetHacIms(); break;
                case WWPurpose.SetHacProgram: break;
                case WWPurpose.SetHacRunning: ProcessSetHacRunning(); break;
                case WWPurpose.SetHacStartup: ProcessSetHacStartup(); break;
                case WWPurpose.SetImsFirmware: ProcessSetImsFirmware(); break;
                case WWPurpose.SetImsKey: ProcessSetImsKey(); break;
                case WWPurpose.SetImsRunning: ProcessSetImsRunning(); break;
                case WWPurpose.SetImsStartup: ProcessSetImsStartup(); break;
            }
        }
        
        private void PopulateKeys(short operator_id, int controller_id = 0)
        {
            DataTable permitted_controllers = WWQuery.GetControllersByOpeartorId(operator_id);
            foreach(DataRow controller in permitted_controllers.Rows)
            {
                WWConnection receiverCon = null;
                if ((receiverCon = GetConnection(serverHac, (int)controller["id"])) != null)
                {
                    byte[] key = WWKeyGenerator.Generate(20);
                    WWMessage rmsg = new WWMessage(WWPurpose.SetHacAuth) { { "auth_code", key } };
                    WWMessageLib.Fill(rmsg);
                    WWBuffer.PutMessage(rmsg, receiverCon);
                    WWQuery.UpdateHacClientKey((int)controller["id"], key);
                }
            }
        }
        private void PopulateEvent(WWEvent ev, bool exceptSender, bool setSilent)
        {
            Dictionary<string, object> dict = new Dictionary<string, object>();
            foreach(string key in ((Dictionary<string, object>)ev.Data).Keys)            
                dict.Add(key, ((Dictionary<string, object>)ev.Data)[key]);
            if (setSilent) dict.Add("silent", true);
            WWEvent newEvent = new WWEvent(ev) { Data = dict } ;            
            foreach (WWConnection con in serverClient.Connections.ToArray())
                if (con != senderCon || !exceptSender)
                    serverClient.Send(newEvent, con);
        }
        private void PopulateKeyHac(int controller_id)
        {
            byte[] key = WWQuery.GetHacClientKey(controller_id);
            WWConnection receiverCon = null;
            if (key != null && (receiverCon = GetConnection(serverHac, controller_id)) != null)
            {
                WWMessage rmsg = new WWMessage(WWPurpose.SetHacAuth) { { "auth_code", key } };
                WWMessageLib.Fill(rmsg);
                WWBuffer.PutMessage(rmsg, receiverCon);                
            }
        }

        private void ProcessControlArmAlarmRelease()
        {
            DataRow alarm = WWQuery.GetAlarmById((short)((Dictionary<string,object>)ev.Data)["alarm_id"]);
            if (alarm == null) return;
            WWLogger logger = new WWLogger((UInt16)ev.Type)
            {
                OperatorId = Convert.ToUInt16(alarm["operator"]),
                PointId = Convert.ToInt32(alarm["point_id"]),
                Message = "Alarm released",
                MessageDetailed = "Alarm release: $%" + alarm["conclusion"] + "%$ at $%point_name%$ of $%place_name%$"
            };
            logger.DbReport();
        }
        private void ProcessControlArmAuth()
        {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;
            DataRow oper = WWQuery.GetOperatorByCredentials((string)dict["login"], (string)dict["password"]);
            if (oper != null)
            {
                PopulateKeys(Convert.ToInt16(oper["id"]));
                string conn_str = "Data Source=tcp:" + WWServerSettings.DBServerAddress
                    + ";Initial Catalog=" + WWServerSettings.DBCatalog
                    + ";User id=" + (string)oper["login"]
                    + ";Password=%%password%%;Timeout=2;ConnectRetryCount=0;Pooling=true";
                dict.Add("connection_string", conn_str);
                dict.Add("success", true);
                dict.Add("operatorId", oper["id"]);
                dict.Add("permissions", oper["access"]);
                dict.Add("settings",oper["settings"]);
                dict.Add("timeout",oper["timeout"]);
                dict.Add("certificate", WWCertManager.Serialize(WWCertManager.GenerateSignedCert(WWCertManager.GetCurrentCACert(), senderCon.RemoteIp, out string pemPrivate, true)));
                ev.MessageShort = "Authentication accepted!";
                WWLogger logRequest = new WWLogger()
                {
                    EventType = (UInt16)ev.Type,
                    OperatorId = Convert.ToUInt16(oper["id"]),
                    OperatorName = (string)oper["name"],
                    Message = "Authentication success",
                    MessageDetailed = "User $%" + oper["name"].ToString() + "%$ ($%" + oper["id"].ToString() + "%$) successfully authenticated"
                };
                senderCon.Context = oper["name"].ToString().Length > 0 ? oper["name"].ToString() : oper["login"].ToString();
                logRequest.DbReport();
                serverClient.Send(ev, senderCon);
                ReportHacConnections(serverHac,serverClient,senderCon);
            }
            else
            {
                dict.Add("success", false);
                ev.MessageShort = "Authentication declined!";
                WWLogger logRequest = new WWLogger()
                {
                    EventType = (UInt16)ev.Type,
                    Message = "Authentication failed",
                    MessageDetailed = "User ($%" + senderCon.RemoteName + "%$) has failed authentication"
                };
                logRequest.DbReport();
                serverClient.Send(ev, senderCon);
            }            
            
        }
        private void ProcessControlArmUpdateKey()
        {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;
            byte[] key = WWKeyGenerator.Generate(20);
            WWQuery.UpdateHacClientKey((int)dict["controller_id"], key);            
            dict.Add("success", true);
            serverClient.Send(ev, senderCon);
        }
        private void ProcessEventArmNotification() {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;
            try {
                bool populate = false;
                List<string> files = new List<string>();
                switch ((string)dict["table"]) {
                    case "controller":
                        if (dict.ContainsKey("action") && dict["action"].ToString() == "delete")
                            DropHacConnection(serverHac);
                        break;
                    case "cardholder":
                    case "access_group":
                        files.Add(WWFileName.CardsFile);
                        break;
                    case "access_group_to_level": 
                    case "access_level": 
                    case "access_level_to_period":
                        files.AddRange(new string[] { WWFileName.PointsFile, WWFileName.ModesFile, WWFileName.LevelsFile, WWFileName.CardsFile });
                        break;
                    case "access_level_to_point":
                        files.AddRange(new string[] { WWFileName.PointsFile, WWFileName.ModesFile, WWFileName.LevelsFile, WWFileName.CardsFile });
                        populate = true;
                        break;
                    case "period_regular": 
                    case "period_special":
                        files.Add(WWFileName.ModesFile);
                        break;
                    case "point":
                        files.Add(WWFileName.PointsFile);
                        break;
                    case "point_group":
                    case "point_group_to_point":
                        files.AddRange(new string[] { WWFileName.PointsFile, WWFileName.ModesFile, WWFileName.LevelsFile }); 
                        break;
                    case "program": 
                    case "program_reaction":
                    case "reaction":
                        files.Add(WWFileName.ProgramsFile);
                        break;                    
                    case "all":
                        files.AddRange(new string[] { WWFileName.PointsFile, WWFileName.ModesFile, WWFileName.LevelsFile, WWFileName.CardsFile, WWFileName.ProgramsFile });
                        break;
                }
                PrepareAndSendFileToController(files);
                dict.Add("success", true);
                ev.MessageShort = "All files transfered successfully!";                
                serverClient.Send(ev, senderCon);
                if (populate) PopulateEvent(ev, true, true);
            } catch(Exception ex) {
                ev.MessageShort = ex.Message;
                ev.MessageLong = ex.StackTrace;
                dict.Add("success", false);
                serverClient.Send(ev, senderCon);
                throw new Exception("Notification processing failed!", ex);
            } 
        }
        private void ProcessEventArmHacList()
        {
            ReportHacConnections(serverHac,serverClient,senderCon);
        }
        private void ProcessGetArmHacFirmwareList()
        {
            DirectoryInfo di = new DirectoryInfo(WWServerSettings.InstallFolder + "\\Files\\Firmware\\Hac");            
            Dictionary<string,object> files = new Dictionary<string, object>();
            foreach (FileInfo file in di.GetFiles("*.wwf"))
                files.Add(file.Name,file.FullName);
            ev.Data = files;
            ev.MessageShort = "Success";
            serverClient.Send(ev,senderCon);
        }
        private void ProcessGetArmImsFirmwareList()
        {
            DirectoryInfo di = new DirectoryInfo(WWServerSettings.InstallFolder + "\\Files\\Firmware\\Ims");
            Dictionary<string, object> files = new Dictionary<string, object>();
            foreach (FileInfo file in di.GetFiles("*.wwf"))
                files.Add(file.Name, file.FullName);
            ev.Data = files;
            ev.MessageShort = "Success";
            serverClient.Send(ev, senderCon);
        }
        private void ProcessControlHacFlush()
        {
            EventToMessage(serverHac, serverClient, senderCon, ev, WWMessage.GetReceiptType(ev.Type));
        }
        private void ProcessControlHacPoint()
        {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;
            DataRow point = WWQuery.GetPointById((int)dict["point_id"]);
            if (point == null) throw new Exception("There is not point with such ID!");
            dict.Add("controller_id", point["controller_id"]);
            dict["point_id"] = (byte)point["point_on_hac"];
            EventToMessage(serverHac, serverClient, senderCon, ev);
        }
        private void ProcessControlHacReboot()
        {
            EventToMessage(serverHac, serverClient, senderCon, ev, WWMessage.GetReceiptType(ev.Type));
        }              
        private void ProcessControlImsFlush()
        {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;
            DataRow point = WWQuery.GetInterfaceById((int)dict["interface_id"]);
            dict.Add("bus", point["bus"]);
            dict.Add("ims", point["ims"]);
            EventToMessage(serverHac, serverClient, senderCon, ev, WWMessage.GetReceiptType(ev.Type));
        }
        private void ProcessControlImsReboot()
        {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;
            DataRow point = WWQuery.GetInterfaceById((int)dict["interface_id"]);
            dict.Add("bus", point["bus"]);
            dict.Add("ims", point["ims"]);
            EventToMessage(serverHac, serverClient, senderCon, ev, WWMessage.GetReceiptType(ev.Type));
        }
        private void ProcessDelBioCard()
        {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;
            WWRestConnector rc = new WWRestConnector(WWQuery.GetParameter("vizir_ip")
                , WW.ToUInt16(WWQuery.GetParameter("vizir_port"), true));
            rc.Credentials = WWQuery.GetParameter("vizir_credentials");
            try
            {
                VizirRequest.DeletePersonCard(rc, Convert.ToInt32(dict["bio_id"]));
                dict.Add("success", true);
            }
            catch(Exception ex)
            {
                dict.Add("success", false);
                dict.Add("description", ex.Message);
            }
            serverClient.Send(ev, senderCon);
        }
        private void ProcessDelHacIms()
        {
            EventToMessage(serverHac, serverClient, senderCon, ev, WWMessage.GetReceiptType(ev.Type));
        }
        private void ProcessDelHacCard()
        {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;            
            foreach (WWConnection con in serverHac.Connections.ToArray())
                if (con.IsConnected)
                {
                    if (dict.ContainsKey("controller_id")) dict["controller_id"] = ((WWContext)con.Context).ControllerID;
                    else dict.Add("controller_id", ((WWContext)con.Context).ControllerID);
                    EventToMessage(serverHac, serverClient, senderCon, ev);
                }
            dict.Add("success", true);
            ev.MessageShort = "Cardholder has been deleted!";
            serverClient.Send(ev, senderCon);
        }
        private void ProcessGetBioCard()
        {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;
            WWRestConnector rc = new WWRestConnector(WWQuery.GetParameter("vizir_ip")
                , WW.ToUInt16(WWQuery.GetParameter("vizir_port"), true));
            rc.Credentials = WWQuery.GetParameter("vizir_credentials");
            try
            {
                PersonCard pc = VizirRequest.GetPersonCard(rc, Convert.ToInt32(dict["bio_id"]));
                if(pc != null)
                    dict["bio_id"] = pc.Id;
                dict.Add("success", true);
            }
            catch (Exception ex)
            {
                dict.Add("success", false);
                dict.Add("description", ex.Message);
            }
            serverClient.Send(ev, senderCon);
        }
        private void ProcessGetHacFirmware()
        {
            EventToMessage(serverHac, serverClient, senderCon, ev, WWPurpose.ReplyHacFirmware, WWMessage.GetReceiptType(ev.Type));
        }
        private void ProcessGetHacPointStatus()
        {
            EventToMessage(serverHac, serverClient, senderCon, ev, WWPurpose.ReplyHacPointStatus, WWMessage.GetReceiptType(ev.Type));
        }
        private void ProcessGetHacRunning()
        {
            EventToMessage(serverHac, serverClient, senderCon, ev, WWPurpose.ReplyHacRunning, WWMessage.GetReceiptType(ev.Type));
        }
        private void ProcessGetHacStartup()
        {
            EventToMessage(serverHac, serverClient, senderCon, ev, WWPurpose.ReplyHacStartup, WWMessage.GetReceiptType(ev.Type));
        }
        private void ProcessGetHacVoltage()
        {
            EventToMessage(serverHac, serverClient, senderCon, ev, WWPurpose.ReplyHacVoltage, WWMessage.GetReceiptType(ev.Type));
        }
        private void ProcessGetImsFirmware()
        {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;
            DataRow point = WWQuery.GetInterfaceById((int)dict["interface_id"]);
            dict.Add("bus", point["bus"]);
            dict.Add("ims", point["ims"]);
            EventToMessage(serverHac, serverClient, senderCon, ev, WWPurpose.ReplyImsFirmware, WWMessage.GetReceiptType(ev.Type));
        }
        private void ProcessGetImsRunning()
        {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;
            DataRow point = WWQuery.GetInterfaceById((int)dict["interface_id"]);
            dict.Add("bus", point["bus"]);
            dict.Add("ims", point["ims"]);
            EventToMessage(serverHac, serverClient, senderCon, ev, WWPurpose.ReplyImsRunning, WWMessage.GetReceiptType(ev.Type));
        }
        private void ProcessGetImsStartup()
        {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;
            DataRow point = WWQuery.GetInterfaceById((int)dict["interface_id"]);
            dict.Add("bus", point["bus"]);
            dict.Add("ims", point["ims"]);
            EventToMessage(serverHac, serverClient, senderCon, ev, WWPurpose.ReplyImsStartup, WWMessage.GetReceiptType(ev.Type));
        }
        private void ProcessGetImsVoltage()
        {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;
            DataRow point = WWQuery.GetInterfaceById((int)dict["interface_id"]);
            dict.Add("bus", point["bus"]);
            dict.Add("ims", point["ims"]);
            EventToMessage(serverHac, serverClient, senderCon, ev, WWPurpose.ReplyImsVoltage, WWMessage.GetReceiptType(ev.Type));
        }
        private void ProcessSetBioCard() {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;
            WWRestConnector rc = new WWRestConnector(WWQuery.GetParameter("vizir_ip")
                , WW.ToUInt16(WWQuery.GetParameter("vizir_port"), true));
            rc.Credentials = WWQuery.GetParameter("vizir_credentials");
            try {
                PersonCard pc = VizirRequest.SavePersonCard(rc
                    , dict["cardnumber"].ToString()
                    , WW.ToInt32(WWQuery.GetParameter("vizir_template_id"),true)    // 4
                    , WW.ToInt32(WWQuery.GetParameter("vizir_category_id"), true)    // 1
                    , WW.ToInt32(WWQuery.GetParameter("vizir_usergroup_id"), true)   // 2
                    , (byte[])dict["photofile"]
                    , dict["filename"].ToString());
                dict.Add("bio_id",pc.Id);
                dict.Add("success", true);
            } catch (Exception ex) {
                dict.Add("success", false);
                dict.Add("description", ex.Message);
            }
            serverClient.Send(ev, senderCon);
        }
        private void ProcessSetBioCardNumber()
        {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;
            WWRestConnector rc = new WWRestConnector(WWQuery.GetParameter("vizir_ip")
                , WW.ToUInt16(WWQuery.GetParameter("vizir_port"), true));
            rc.Credentials = WWQuery.GetParameter("vizir_credentials");
            try
            {
                VizirRequest.EditPersonCardNumber(rc, Convert.ToInt32(dict["bio_id"]),dict["cardnumber"].ToString());
                dict.Add("success", true);
            }
            catch (Exception ex)
            {
                dict.Add("success", false);
                dict.Add("description", ex.Message);
            }
            serverClient.Send(ev, senderCon);
        }
        private void ProcessSetHacAuth()
        {
            EventToMessage(serverHac, serverClient, senderCon, ev, WWMessage.GetReceiptType(ev.Type));
        }
        private void ProcessSetHacCard()
        {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;
            DateTime timestamp = DateTime.Now;
            WWQuery.SetFileTimeStamp("BSKfile", timestamp);
            foreach (WWConnection con in serverHac.Connections.ToArray())
                if (con.IsConnected) {
                    if (dict.ContainsKey("controller_id")) dict["controller_id"] = ((WWContext)con.Context).ControllerID;
                    else dict.Add("controller_id", ((WWContext)con.Context).ControllerID);                    
                    dict.Remove("card");
                    dict.Remove("pin");
                    dict.Remove("pin_length");
                    dict.Remove("flags");
                    dict.Remove("access_levels");
                    dict.Remove("begin_time");
                    dict.Remove("end_time");
                    dict.Remove("timestamp");
                    DataTable cardholderTable = WWQuery.GetCardholdersById((int)dict["cardholder_id"], true);
                    if (cardholderTable.Rows.Count == 0)
                        throw new Exception("Active cardholder not found!");
                    DataRow cardholder = cardholderTable.Rows[0];
                    DataTable levels = WWQuery.GetCardholderLevelsByControllerId(((WWContext)con.Context).ControllerID,(int)dict["cardholder_id"]);                    
                    BitArray flags = new BitArray(8);
                    flags[2] = flags[3] = true;
                    flags[0] = (bool)cardholder["disabled"];
                    flags[4] = (bool)cardholder["use_biometrics"];
                    dict.Add("card", Convert.ToUInt64(cardholder["cardnumber"]));
                    if (cardholder["pin"] != DBNull.Value && (int)cardholder["pin"] > 0) {
                        dict.Add("pin", Convert.ToUInt32(cardholder["pin"]));
                        dict.Add("pin_length", (byte)Convert.ToUInt32(cardholder["pin"]).ToString().Length);
                        flags[1] = true;
                    } else {
                        dict.Add("pin", (uint)0);
                        dict.Add("pin_length", (byte)0);
                    }
                    dict.Add("flags", flags);                    
                    BitArray access_lvls = new BitArray(1000);
                    foreach (DataRow level in levels.Rows)
                        access_lvls[(short)level["level_on_hac"]] = true;
                    dict.Add("access_levels", access_lvls);
                    dict.Add("begin_time", (DateTime)cardholder["active_from"]);
                    dict.Add("end_time", (DateTime)cardholder["active_to"]);
                    dict.Add("timestamp", timestamp);
                    EventToMessage(serverHac, serverClient, senderCon, ev, WWPurpose.SetHacCard);                    
                }
        }
        private void ProcessSetHacDatetime()
        {
            ((Dictionary<string, object>)ev.Data).Add("datetime", DateTime.Now);
            EventToMessage(serverHac, serverClient, senderCon, ev, WWMessage.GetReceiptType(ev.Type));
        }
        private void ProcessSetHacFile()
        {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;
            if (!dict.ContainsKey("filename") || string.IsNullOrEmpty(dict["filename"].ToString())) return;
            byte[] fileData = null/*,certData = null*/;
            WWConnection receiverCon = null;
            if ((receiverCon = GetTargetHacConnection(serverHac,serverClient,senderCon, ev)) != null)
            {
                switch (dict["filename"])
                {
                    case "ROOTCERT": RenewHacRootCert(receiverCon); break;
                    case "ARMCERT": RenewHacCert(receiverCon); break;
                    case "AKD_FW":
                        fileData = File.ReadAllBytes(dict["filepath"].ToString());
                        SendFile((string)dict["filename"], ref fileData, DateTime.Now, receiverCon);
                        ((WWContext)receiverCon.Context).Waiting.Add(senderCon, WWMessage.GetReceiptType(ev.Type));
                        
                        break;
                    case "IMS_FW":
                        fileData = File.ReadAllBytes(dict["filepath"].ToString());
                        SendFile((string)dict["filename"], ref fileData, DateTime.Now, receiverCon);
                        ((WWContext)receiverCon.Context).Waiting.Add(senderCon, WWMessage.GetReceiptType(ev.Type));
                        break;
                    default:
                        fileData = (byte[])dict["filedata"];
                        SendFile((string)dict["filename"], ref fileData, DateTime.Now, receiverCon);
                        ((WWContext)receiverCon.Context).Waiting.Add(senderCon, WWMessage.GetReceiptType(ev.Type));
                        break;
                }                
            }
                
        }
        private void ProcessSetHacIms()
        {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;
            DataRow point = WWQuery.GetInterfaceById((int)dict["interface_id"]);
            dict.Add("controller_id", point["controller_id"]);
            dict.Add("bus", point["bus"]);
            dict.Add("ims", point["ims"]);
            EventToMessage(serverHac, serverClient, senderCon, ev, WWMessage.GetReceiptType(ev.Type));
        }
        private void ProcessSetHacRunning()
        {
            EventToMessage(serverHac, serverClient, senderCon, ev, WWMessage.GetReceiptType(ev.Type));
        }
        private void ProcessSetHacStartup()
        {
            EventToMessage(serverHac, serverClient, senderCon, ev, WWMessage.GetReceiptType(ev.Type));
        }
        private void ProcessSetImsFirmware()
        {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;
            DataRow point = WWQuery.GetInterfaceById((int)dict["interface_id"]);
            dict.Add("bus", point["bus"]);
            dict.Add("ims", point["ims"]);
            EventToMessage(serverHac, serverClient, senderCon, ev, WWMessage.GetReceiptType(ev.Type));
        }
        private void ProcessSetImsKey()
        {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;            
            switch((byte)dict["mode"])
            {
                case 1:
                    byte[] new_key = WWKeyGenerator.Generate(16);
                    dict.Add("key", new_key);
                    WWQuery.UpdateHacImsKey((int)dict["controller_id"],new_key);
                    break;
                case 2:
                    byte[] old_key = (bool)dict["default"] ? DEFAULT_IMS_KEY : WWQuery.GetHacImsKey((int)dict["controller_id"]);
                    if (old_key == null)
                    {
                        dict.Add("success","false");
                        ev.MessageShort = "THere is no key associated with this controller!";
                        serverClient.Send(ev, senderCon);
                    }
                    else                    
                        dict.Add("key", old_key);                
                    break;                
            }            
            if (dict.ContainsKey("key")) EventToMessage(serverHac, serverClient, senderCon, ev, WWMessage.GetReceiptType(ev.Type));
        }
        private void ProcessSetImsRunning()
        {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;
            DataRow point = WWQuery.GetInterfaceById((int)dict["interface_id"]);
            dict.Add("bus", point["bus"]);
            dict.Add("ims", point["ims"]);
            EventToMessage(serverHac, serverClient, senderCon, ev, WWMessage.GetReceiptType(ev.Type));        
        }
        private void ProcessSetImsStartup()
        {
            Dictionary<string, object> dict = (Dictionary<string, object>)ev.Data;
            DataRow point = WWQuery.GetInterfaceById((int)dict["interface_id"]);
            dict.Add("bus", point["bus"]);
            dict.Add("ims", point["ims"]);
            EventToMessage(serverHac, serverClient, senderCon, ev, WWMessage.GetReceiptType(ev.Type));
        }
                
    }
}