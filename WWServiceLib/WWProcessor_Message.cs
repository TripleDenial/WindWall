using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using WWCoreLib;
using WWServiceLib.FileGeneration;
using WWCoreLib.HardwareAccessController;

namespace WWServiceLib
{
    enum ResponseCode : uint { OK = 200, NoResponse = 201, NotFound = 404, InternalError = 500, NoConnection = 501 }
    enum VerificationResult : byte { Granted = 1, Denied = 2, Failed = 3, NotFound = 4 }

    public partial class WWProcessor
    {
        private void ProcessMessage()
        {
            bool done = false;
            if (message.ContainsKey("request_type") &&
                            (WWPurpose)((UInt16)message["request_type"]) == WWPurpose.SetHacFile) {
                senderCon.TimeOut.Stop();
                senderCon.TimeOut.Interval = serverHac.ConnectionTimeout;
                senderCon.TimeOut.Start();
            }
                
            if (((WWContext)senderCon.Context).Waiting.Get(message.Type) != null)
                done = SatisfyWaiting(senderCon);
            if (!done || message.Type == WWPurpose.ReplyHacPointStatus)
            {
                switch (message.Type)
                {
                    case WWPurpose.EventHacAlarm: ProcessEventHacAlarm(); break;
                    case WWPurpose.EventHacBio: ProcessEventHacBio(); break;
                    case WWPurpose.EventHacConnect: ProcessEventHacConnect(); break;
                    case WWPurpose.EventHacInputs: ProcessEventHacInputs(); break;
                    case WWPurpose.EventHacPoint: ProcessEventHacPoint(); break;
                    case WWPurpose.EventHacProgram: ProcessEventHacProgram(); break;
                    case WWPurpose.EventHacStatus: ProcessEventHacPowerStatus(); break;
                    case WWPurpose.EventImsAlarm: ProcessEventImsAlarm(); break;
                    case WWPurpose.EventImsPowerOutput: ProcessEventImsPowerOutput(); break;
                    case WWPurpose.EventImsInputs: ProcessEventImsInputs(); break;
                    case WWPurpose.EventImsPass: ProcessEventImsPass(); break;
                    case WWPurpose.EventImsReader: ProcessEventImsReader(); break;
                    case WWPurpose.EventImsRelay: ProcessEventImsRelay(); break;
                    case WWPurpose.EventImsStatus: ProcessEventImsStatus(); break;
                    case WWPurpose.ReplyHacFirmware: ProcessReplyHacFirmware(); break;
                    case WWPurpose.ReplyHacPointStatus: ProcessReplyHacPointStatus(); break;
                    case WWPurpose.GetHacTask: ProcessGetHacTask(); break;
                    case WWPurpose.ReplyHacRunning: break;                 
                    case WWPurpose.ReplyImsFirmware: break;
                    default: break;
                }
            }
        }
        private bool SatisfyWaiting(WWConnection senderCon)
        {
            if (message.ContainsKey("info")
                && (WWPurpose)((UInt16)message["request_type"]) == WWPurpose.SetImsFirmware
                && (UInt16)message["info"] > 0)
            {
            }
            else
            {
                WWContext context = (WWContext)senderCon.Context;
                if (context == null) return false;
                WWEvent ev = new WWEvent
                {
                    Sender = WWEventSource.Hac,
                    SourceConnection = senderCon,
                    Data = message.CloneDictionary(),
                    Type = message.Type
                };
                ((Dictionary<string, object>)ev.Data).Add("controller_id", context.ControllerID);
                serverClient.Send(ev, context.Waiting.Get(message.Type));
                context.Waiting.Remove(message.Type);
            }
            return true /*msg.Type != WWPurpose.ReplyHacFirmware*/;
        }
        
        private void ProcessEventHacAlarm()
        {
            WWLogger logger = new WWLogger((UInt16)message.Type)
            {
                DateTimeOccured = (DateTime)message["registered_time"],
                ControllerId = ((WWContext)senderCon.Context).ControllerID,
                Message = "Controller has raised an alarm",
                MessageDetailed = "$%controller_name%$ ($%" + senderCon.RemoteIp + "%$) has raised an alarm $%" + message["alarm_type"].ToString() + "%$"
            };
            logger.DbReport();

            switch ((byte)message["alarm_type"])
            {
                case 249:
                    RenewHacRootCert(senderCon);
                    RenewHacCert(senderCon); break;
            }            
        }
        private void ProcessEventHacBio() {
            DataRow point = WWQuery.GetPointByInterface(((WWContext)senderCon.Context).ControllerID, (byte)message["bus"], (byte)message["ims"]);            
            WWLogger logger = new WWLogger((UInt16)message.Type) {
                DateTimeOccured = (DateTime)message["registered_time"],
                ControllerId = ((WWContext)senderCon.Context).ControllerID,
            };
            if (point != null) logger.PointId = (int)point["id"];
            ResponseCode rc = (ResponseCode)message["response_code"];
            switch ((byte)message["message_type"]) {
                case 1:
                    logger.Message = "Verification - " + rc.ToString();
                    switch (rc) {
                        case ResponseCode.OK:
                            DataRow cardholder = WWQuery.GetCardholderByCardnumber((ulong)message["card"]);
                            if (cardholder != null) logger.CardholderId = Convert.ToUInt32(cardholder["id"]);
                            logger.CardNumber = (ulong)message["card"];
                            logger.Message += " - " + ((VerificationResult)message["check_result"]).ToString();
                            switch (message["check_result"]) {
                                case VerificationResult.Granted:                                    
                                    logger.MessageDetailed = "Successful verification of $%lastname%$ $%firstname%$ $%middlename%$ at $%point_name%$, access granted."; break;
                                case VerificationResult.Denied:
                                    logger.MessageDetailed = "Successful verification of $%lastname%$ $%firstname%$ $%middlename%$ at $%point_name%$, access denied."; break;
                                case VerificationResult.Failed:
                                    logger.MessageDetailed = "Verification failed for $%lastname%$ $%firstname%$ $%middlename%$ at $%point_name%$."; break;
                                case VerificationResult.NotFound:
                                    logger.MessageDetailed = "Biometric data not found for $%lastname%$ $%firstname%$ $%middlename%$ at $%point_name%$."; break;
                            }                            
                            break;                        
                        case ResponseCode.NotFound:
                            logger.MessageDetailed = "Identification device not found for point $%point_name%$ request of biometric data verification."; break;
                        case ResponseCode.InternalError:
                            logger.MessageDetailed = "Internal server error for point $%point_name%$ request of biometric data verification."; break;
                        case ResponseCode.NoConnection:
                            logger.MessageDetailed = "No connection with server for point $%point_name%$ request of biometric data verification."; break;
                    }
                    logger.DbReport();
                    break;
                case 2:
                    logger.Message = "Points list transfer - " + rc.ToString();
                    switch (rc) {
                        case ResponseCode.OK:                            
                            logger.MessageDetailed = "Points list transfer successful for controller $%controller_name%$."; break;                        
                        case ResponseCode.InternalError:                            
                            logger.MessageDetailed = "Internal server error for controller $%controller_name%$ points list transfer."; break;
                        case ResponseCode.NoConnection:                            
                            logger.MessageDetailed = "No connection with server for controller $%controller_name%$ points list transfer."; break;
                    }
                    logger.DbReport();
                    break;
                case 3:
                    /*
                    logger.Message = "Connection test - " + rc.ToString();
                    switch (rc) {                        
                        case ResponseCode.OK:                            
                            logger.MessageDetailed = "Connection test with identification server successful for controller $%controller_name%$."; break;
                        case ResponseCode.NoResponse:                            
                            logger.MessageDetailed = "No response from identification server for controller $%controller_name%$ connection test."; break;                        
                        case ResponseCode.NoConnection:                            
                            logger.MessageDetailed = "No connection with identification server for controller $%controller_name%$."; break;
                    }*/                    
                    break;
            }            
        }
        private void ProcessEventHacConnect()
        {
            string descr, state;
            DataRow point;
            WWLogger logger = new WWLogger((UInt16)message.Type)
            {
                DateTimeOccured = (DateTime)message["registered_time"],
                ControllerId = ((WWContext)senderCon.Context).ControllerID                                
            };
            if (((BitArray)message["connection_type"])[0])
            {
                if (((BitArray)message["connection_server"])[2]) {                    
                    logger.Message = "Connection with server is unstable";
                    logger.MessageDetailed = "Connection between server and $%controller_name%$ ($%" + senderCon.RemoteIp + "%$) is unstable";
                    logger.DbReport();
                }               
                //ReportHacConnections(serverHac,serverClient);
            }
            else if (((BitArray)message["connection_type"])[1])
            {
                descr = "Connection with client ";
                if (((BitArray)message["connection_client"])[0])
                    state = "has been lost";
                else if (((BitArray)message["connection_client"])[1])
                    state = "is established";
                else if (((BitArray)message["connection_client"])[2])
                    state = "is unstable";
                else if (((BitArray)message["connection_client"])[3])
                    state = "has been dropped due to authentication fail";
                else return;
                logger.Message = descr + state;
                logger.MessageDetailed = descr + state + " by $%controller_name%$ ($%" + senderCon.RemoteIp + "%$)";
                logger.DbReport();
            }
            else if (((BitArray)message["connection_type"])[2])
            {
                descr = "Connection with interface ";
                if (((BitArray)message["connection_ims"])[0])
                    state = "has been lost";
                else if (((BitArray)message["connection_ims"])[1])
                    state = "is established";
                else if (((BitArray)message["connection_ims"])[2])
                    state = "is unstable";
                else return;
                point = WWQuery.GetPointByInterface(((WWContext)senderCon.Context).ControllerID, (byte)message["bus"], (byte)message["ims"]);
                logger.Message = descr + state;
                logger.MessageDetailed = descr + "$%" + point["interface_name"].ToString() + "%$ " + state + " by $%controller_name%$ ($%" + senderCon.RemoteIp + "%$)";
                if (point["id"] != DBNull.Value) logger.PointId = (int)point["id"];
                logger.DbReport();
            }
            else if (((BitArray)message["connection_type"])[3])
            {
                descr = "Connection with identification server ";
                if (((BitArray)message["connection_vizir"])[0])
                    state = "has been lost";
                else if (((BitArray)message["connection_vizir"])[1])
                    state = "is established";
                else if (((BitArray)message["connection_vizir"])[2])
                    state = "is unstable";
                else return;
                logger.Message = descr + state;
                logger.MessageDetailed = descr + state + " by $%controller_name%$ ($%" + senderCon.RemoteIp + "%$)";
                logger.DbReport();
            }
            else return;
        }
        private void ProcessEventHacInputs()
        {
            WWLogger logger;
            BitArray inputs = (BitArray)message["inputs"], state = (BitArray)message["state"];
            if (inputs[0]) logger = new WWLogger((UInt16)message.Type,"Power control 1 " + (state[0] ? "enabled" :"disabled"),
                    "$%controller_name%$ power control 1 has been " + (state[0] ? "enabled" : "disabled"));
            else if (inputs[1]) logger = new WWLogger((UInt16)message.Type, "Power control 2 " + (state[1] ? "enabled" : "disabled"),
                    "$%controller_name%$ power control 2 has been " + (state[1] ? "enabled" : "disabled"));
            else if (inputs[2]) logger = new WWLogger((UInt16)message.Type, "Door break alert " + (state[2] ? "raised" : "dropped"),
                    "$%controller_name%$ door break alert has been " + (state[2] ? "raised" : "dropped"));
            else if (inputs[3]) logger = new WWLogger((UInt16)message.Type, "Case break alert " + (state[3] ? "raised" : "dropped"),
                    "$%controller_name%$ case break alert has been " + (state[3] ? "raised" : "dropped"));
            else if (inputs[4]) logger = new WWLogger((UInt16)message.Type, "Emergency unlock " + (state[4] ? "pressed" : "released"),
                     "$%controller_name%$ emergency unlock has been " + (state[4] ? "pressed" : "released"));
            else if (inputs[5]) logger = new WWLogger((UInt16)message.Type, "Fire alarm 1 alert " + (state[5] ? "raised" : "dropped"),
                    "$%controller_name%$ fire alarm 1 alert has been " + (state[5] ? "raised" : "dropped"));
            else if (inputs[6]) logger = new WWLogger((UInt16)message.Type, "Fire alarm 2 alert " + (state[6] ? "raised" : "dropped"),
                    "$%controller_name%$ fire alarm 2 alert has been " + (state[6] ? "raised" : "dropped"));
            else if (inputs[7]) logger = new WWLogger((UInt16)message.Type, "Fire alarm 3 alert " + (state[7] ? "raised" : "dropped"),
                    "$%controller_name%$ fire alarm 3 alert has been " + (state[7] ? "raised" : "dropped"));
            else return;
            logger.DateTimeOccured = (DateTime)message["registered_time"];
            logger.ControllerId = ((WWContext)senderCon.Context).ControllerID;
            logger.DbReport();
        }
        private void ProcessEventHacPoint()
        {
            DataRow point = WWQuery.GetInterfaceByPoint(((WWContext)senderCon.Context).ControllerID, (byte)message["point"]);
            WWLogger logger = new WWLogger((ushort)WWMessage.ResolveType(message))
            {
                PointId = (int)point["id"],
                DateTimeOccured = (DateTime)message["registered_time"],
                ControllerId = ((WWContext)senderCon.Context).ControllerID
            };
            switch ((byte)message["event"])
            {
                case 1:
                    logger.Message = "Door locked";
                    logger.MessageDetailed = "Door at $%point_name%$ (ID $%point_id%$) has been locked";
                    break;
                case 2:
                    logger.Message = "Door unlocked";
                    logger.MessageDetailed = "Door at $%point_name%$ (ID $%point_id%$) has been unlocked";
                    break;
                case 3:
                    logger.Message = "Door is in normal state";
                    logger.MessageDetailed = "Door at $%point_name%$ (ID $%point_id%$) is in normal state";
                    break;
                case 4:
                    logger.Message = "Door has been unlocked by emergency";
                    logger.MessageDetailed = "Door at $%point_name%$ (ID $%point_id%$) has been unlocked by emergency";
                    break;
                case 5:
                    logger.Message = "Door has lock opened";
                    logger.MessageDetailed = "Door at $%point_name%$ (ID $%point_id%$) has lock opened";
                    break;
                case 6:
                    logger.Message = "Door has lock closed";
                    logger.MessageDetailed = "Door at $%point_name%$ (ID $%point_id%$) has lock closed";
                    break;
                case 7:
                    logger.Message = "Door has been broken down";
                    logger.MessageDetailed = "Door at $%point_name%$ (ID $%point_id%$) has been broken down";
                    break;
                case 8:
                    logger.Message = "Door has been held down";
                    logger.MessageDetailed = "Door at $%point_name%$ (ID $%point_id%$) has been held down";
                    break;
                case 9:
                    logger.Message = "Exit button has been pressed";
                    logger.MessageDetailed = "Exit button at $%point_name%$ (ID $%point_id%$) has been pressed";
                    break;
                case 10:
                    logger.Message = "Door has been set into guard mode";
                    logger.MessageDetailed = "Door at $%point_name%$ (ID $%point_id%$) has been set into guard mode";
                    break;
                case 11:
                    logger.Message = "Door is opened";
                    logger.MessageDetailed = "Door is opened at $%point_name%$ (ID $%point_id%$)";
                    break;
                case 12:
                    logger.Message = "Door is closed";
                    logger.MessageDetailed = "Door is closed at $%point_name%$ (ID $%point_id%$)";
                    break;
                case 13:
                    logger.Message = "Door pass allowed";
                    logger.MessageDetailed = "Door pass allowed at $%point_name%$ (ID $%point_id%$)";
                    break;
                case 14:
                    logger.Message = "Connection to point is lost";
                    logger.MessageDetailed = "Connection to point $%point_name%$ (ID $%point_id%$) is lost";
                    break;
                case 15:
                    logger.Message = "Connection to point is established";
                    logger.MessageDetailed = "Connection to point $%point_name%$ (ID $%point_id%$) is established";
                    break;
                case 16:
                    logger.Message = "Power output enabled";
                    logger.MessageDetailed = "Power output has been enabled at point $%point_name%$ (ID $%point_id%$)";
                    break;
                case 17:
                    logger.Message = "Power output disabled";
                    logger.MessageDetailed = "Power output has been disabled at point $%point_name%$ (ID $%point_id%$)";
                    break;
                default: break;
            }
                                  
            WWQuery.UpdatePointState((int)point["id"], WW.ToBytes((BitArray)message["point_state"])[0]);
            logger.PointState = WW.ToBytes((BitArray)message["point_state"])[0];
            logger.DbReport();

            if (logger.EventType == (UInt16)WWPurpose.EventArmPointBreak
                || logger.EventType == (UInt16)WWPurpose.EventArmPointHolddown)
                WWQuery.UpdateAlarmState((int)point["id"], logger.EventType);
        }
        private void ProcessEventHacProgram()
        {
            DataTable reactions = WWQuery.GetReactionsByProgramIdOnHac(((WWContext)senderCon.Context).ControllerID, (byte)message["program_id"]);
            WWLogger logger = new WWLogger((UInt16)WWPurpose.EventHacProgram, "Program executing");
            if (reactions.Rows.Count == 0)            
                logger.MessageDetailed = "Program $%" + message["program_id"].ToString() + "%$ starts execution";
            else if((bool)reactions.Rows[0]["server_scope"] == false)
                logger.MessageDetailed = "Program $%" + reactions.Rows[0]["program_name"].ToString() + "%$ starts execution"; 
            else
            {
                foreach (DataRow reaction in reactions.Rows)                
                    GenerateReaction(reaction);                
                logger.MessageDetailed = "Program $%" + reactions.Rows[0]["program_name"].ToString() + "%$ starts execution";
            }
            logger.ControllerId = ((WWContext)senderCon.Context).ControllerID;
            logger.DbReport();
        }
        private void ProcessEventHacPowerStatus()
        {
            WWLogger logger = new WWLogger((UInt16)message.Type)
            {
                DateTimeOccured = (DateTime)message["registered_time"],
                ControllerId = ((WWContext)senderCon.Context).ControllerID
            };
            BitArray inputs = (BitArray)message["event"];
            if (inputs[0])
            {
                logger.Message = "Power voltage threshold exceeded";
                logger.MessageDetailed = "Power voltage threshold at $%controller_name%$ ($%" + senderCon.RemoteIp + "%$) exceeded: $%" + WW.VoltageToString((UInt16)message["power"],32) + "%$";
            }
            else if (inputs[1])
            {
                logger.Message = "Temperature threshold exceeded";
                logger.MessageDetailed = "Temperature threshold at $%controller_name%$ ($%" + senderCon.RemoteIp + "%$) exceeded: $%" + WW.TemperatureToString((Int16)message["temperature"],50) + "%$";
            }
            else return;
            logger.DbReport();
        }
        private void ProcessEventImsAlarm()
        {
            DataRow point = WWQuery.GetPointByInterface(((WWContext)senderCon.Context).ControllerID, (byte)message["bus"], (byte)message["ims"]);
            WWLogger logger = new WWLogger((UInt16)message.Type)
            {
                PointId = (int)point["id"],
                DateTimeOccured = (DateTime)message["registered_time"],
                ControllerId = ((WWContext)senderCon.Context).ControllerID,
                Message = "Interface has raised an alarm",
                MessageDetailed = "Interface $%" + point["interface_name"] + "%$ of $%point_name%$ (ID $%point_on_hac%$) has raised an alarm $%" + message["alarm"].ToString() + "%$"
            };
            logger.DbReport();
        }
        private void ProcessEventImsPowerOutput()
        {
            WWLogger logger;
            DataRow point = WWQuery.GetPointByInterface(((WWContext)senderCon.Context).ControllerID, (byte)message["bus"], (byte)message["ims"]);
            string eventstr = (byte)message["event"] == 1 ? "enabled" : "disabled";
            logger = new WWLogger((UInt16)message.Type)
            {
                PointId = (int)point["id"],
                DateTimeOccured = (DateTime)message["registered_time"],
                ControllerId = ((WWContext)senderCon.Context).ControllerID,
                Message = "Interface power output " + eventstr,
                MessageDetailed = "Interface $%" + point["interface_name"] + "%$ power output has been " + eventstr,
            };
            logger.DbReport();            
        }
        private void ProcessEventImsInputs()
        {
            DataRow point = WWQuery.GetPointByInterface(((WWContext)senderCon.Context).ControllerID, (byte)message["bus"], (byte)message["ims"]);
            WWLogger logger;
            BitArray inputs = (BitArray)message["inputs"], state = (BitArray)message["state"];
            string in1str = WW.NoE(point["input_1"]) ? "Input 1" : point["input_1"].ToString();
            string in2str = WW.NoE(point["input_2"]) ? "Input 2" : point["input_2"].ToString();
            string in3str = WW.NoE(point["input_3"]) ? "Input 3" : point["input_3"].ToString();
            if (inputs[0]) logger = new WWLogger((UInt16)message.Type, "Power control signal " + (state[0] ? "established" : "lost"),
                    "$%" + point["interface_name"].ToString() + "%$ base power control $%1_0%$ has been " + (state[0] ? "established" : "lost"));
            else if (inputs[1]) logger = new WWLogger((UInt16)message.Type, "Power control signal " + (state[0] ? "established" : "lost"),
                    "$%" + point["interface_name"].ToString() + "%$ base power control $%1_1%$ has been " + (state[1] ? "established" : "lost"));
            else if (inputs[2]) logger = new WWLogger((UInt16)message.Type, "Power control signal " + (state[0] ? "established" : "lost"),
                    "$%" + point["interface_name"].ToString() + "%$ extra power control $%1_0%$ has been " + (state[2] ? "established" : "lost"));
            else if (inputs[3]) logger = new WWLogger((UInt16)message.Type, "Power control signal " + (state[0] ? "established" : "lost"),
                    "$%" + point["interface_name"].ToString() + "%$ extra power control $%1_1%$ has been " + (state[3] ? "established" : "lost"));
            else if (inputs[4]) logger = new WWLogger((UInt16)message.Type, "Door gerkon " + (state[4] ? "opened" : "closed"),
                    "$%" + point["interface_name"].ToString() + "%$ door gerkon has been " + (state[4] ? "opened" : "closed"));
            else if (inputs[5]) logger = new WWLogger((UInt16)message.Type, "REX " + (state[5] ? "pressed" : "released"),
                    "$%" + point["interface_name"].ToString() + "%$ REX has been " + (state[5] ? "pressed" : "released"));
            else if (inputs[6]) logger = new WWLogger((UInt16)message.Type, "$%" + in1str + "%$ signal " + (state[6] ? "raised" : "dropped"),
                    "$%" + point["interface_name"].ToString() + "%$ $%" + in1str + "%$ signal " + (state[6] ? "raised" : "dropped"));
            else if (inputs[7]) logger = new WWLogger((UInt16)message.Type, "$%" + in2str + "%$ signal " + (state[7] ? "raised" : "dropped"),
                    "$%" + point["interface_name"].ToString() + "%$ $%" + in2str + "%$ signal " + (state[7] ? "raised" : "dropped"));
            else if (inputs[8]) logger = new WWLogger((UInt16)message.Type, "$%" + in3str + "%$ signal " + (state[8] ? "raised" : "dropped"),
                    "$%" + point["interface_name"].ToString() + "%$ $%" + in3str + "%$ signal " + (state[8] ? "raised" : "dropped"));
            else return;
            logger.DateTimeOccured = (DateTime)message["registered_time"];
            logger.ControllerId = ((WWContext)senderCon.Context).ControllerID;
            logger.PointId = (int)point["id"];
            logger.DbReport();            
        }
        private void ProcessEventImsPass()
        {
            DataRow point = WWQuery.GetPointByInterface(((WWContext)senderCon.Context).ControllerID, (byte)message["bus"], (byte)message["ims"]);
            DataRow cardholder = WWQuery.GetCardholderByCardnumber((ulong)message["card"]);            
            BitArray flags = (BitArray)message["flags"];            
            string direction = flags[3] ? "Exit" : "Enter";
            ushort new_type = (ushort)WWMessage.ResolveType(message);

            WWLogger logger;
            if (cardholder == null)
                logger = new WWLogger(new_type,direction + " denied - unknown card", "Point $%point_name%$ has encountered an unknown card $%cardnumber%$ to " + direction.ToLower());
            else if (flags[4]) // guard mode
                logger = new WWLogger(new_type, "Double card application", "Double card application encountered at $%point_name%$ " + direction.ToLower() + " by $%lastname%$ $%firstname%$ $%middlename%$ ($%cardnumber%$)");
            else if (flags[0]) // door blocked
                logger = new WWLogger(new_type, direction + " denied - door is blocked", "Access denied to cardholder $%lastname%$ $%firstname%$ $%middlename%$ ($%cardnumber%$) to " + direction.ToLower() + " the $%point_name%$ due the door is blocked");
            else if (flags[1] && flags[2]) //wrong PIN
                logger = new WWLogger(new_type, direction + " denied - wrong PIN", "Access denied to cardholder $%lastname%$ $%firstname%$ $%middlename%$ ($%cardnumber%$) to " + direction.ToLower() + " the $%point_name%$ due wrong PIN");
            else if (flags[1]) // wrong access
                logger = new WWLogger(new_type, direction + " denied", "Access denied to cardholder $%lastname%$ $%firstname%$ $%middlename%$ ($%cardnumber%$) to " + direction.ToLower() + " the $%point_name%$");
            else //right access
                logger = new WWLogger(new_type, direction + " granted", "Access granted to cardholder $%lastname%$ $%firstname%$ $%middlename%$ ($%cardnumber%$) to " + direction.ToLower() + " the $%point_name%$");

            logger.CardNumber = (ulong)message["card"];
            if(cardholder != null) logger.CardholderId = Convert.ToUInt32(cardholder["id"]);
            logger.DateTimeOccured = (DateTime)message["registered_time"];
            logger.ControllerId = ((WWContext)senderCon.Context).ControllerID;
            logger.PointId = (int)point["id"];
            logger.DbReport();
            if (!flags[4]) ReportZoneEncounter(logger, cardholder == null);
        }
        private void ProcessEventImsReader()
        {
            DataRow point = WWQuery.GetPointByInterface(((WWContext)senderCon.Context).ControllerID, (byte)message["bus"], (byte)message["ims"]);
            WWLogger logger = new WWLogger((UInt16)message.Type)
            {
                DateTimeOccured = (DateTime)message["registered_time"],
                ControllerId = ((WWContext)senderCon.Context).ControllerID,
                PointId = (int)point["id"]
            };
            if ((byte)message["reader_state"] == 0)
            {
                logger.Message = "Reader wire is in normal state";
                logger.MessageDetailed = "Reader $%" + message["reader"].ToString() + "%$ wire is in normal state at $%point_name%$";
            }
            else if ((byte)message["reader_state"] == 1)
            {
                logger.Message = "Reader wire is broken down";
                logger.MessageDetailed = "Reader $%" + message["reader"].ToString() + "%$ wire is broken down at $%point_name%$";
            }
            logger.DbReport();
        }
        private void ProcessEventImsRelay()
        {
            DataRow point = WWQuery.GetPointByInterface(((WWContext)senderCon.Context).ControllerID, (byte)message["bus"], (byte)message["ims"]);
            WWLogger logger = new WWLogger((UInt16)message.Type)
            {
                DateTimeOccured = (DateTime)message["registered_time"],
                ControllerId = ((WWContext)senderCon.Context).ControllerID,
                PointId = (int)point["id"]
            };
            if ((byte)message["relay_state"] == 1)
            {
                logger.Message = "Relay is open";
                logger.MessageDetailed = "Relay $%" + message["relay"].ToString() + "%$ is open at $%point_name%$";
            }
            else if ((byte)message["relay_state"] == 2)
            {
                logger.Message = "Relay is closed";
                logger.MessageDetailed = "Relay $%" + message["relay"].ToString() + "%$ is closed at $%point_name%$";
            }
            logger.DbReport();            
        }
        private void ProcessEventImsStatus()
        {
            DataRow point = WWQuery.GetPointByInterface(((WWContext)senderCon.Context).ControllerID, (byte)message["bus"], (byte)message["ims"]);
            WWLogger logger = new WWLogger((UInt16)message.Type)
            {
                DateTimeOccured = (DateTime)message["registered_time"],
                ControllerId = ((WWContext)senderCon.Context).ControllerID,
                PointId = (point["id"] == DBNull.Value ? 0 : (int)point["id"])
            };
            string point_name = (logger.PointId == 0 ? point["interface_name"].ToString() : "point_name");
            if (((BitArray)message["power_type"])[0])
            {
                logger.Message = "Base power voltage exceeded threshold";
                logger.MessageDetailed = "Base power voltage of $%" + point_name + "%$ exceeded threshold: $%"+WW.VoltageToString((UInt16)message["power_base"],40).ToString()+"%$ V";
            }            
            else if (((BitArray)message["power_type"])[1])
            {
                logger.Message = "Extra power voltage exceeded threshold";
                logger.MessageDetailed = "Extra power voltage of $%" + point_name + "%$ exceeded threshold: $%" + WW.VoltageToString((UInt16)message["power_extra"], 20).ToString() + "%$ V";
            }
            else return;
            logger.DbReport();            
        }
        private void ProcessReplyHacFirmware()
        {
            if(((DateTime)message["registered_time"]).Subtract(DateTime.Now) > new TimeSpan(0,0,2) ||
                ((DateTime)message["registered_time"]).Subtract(DateTime.Now) < new TimeSpan(0, 0, -2))
            {
                WWMessage rmsg = new WWMessage(WWPurpose.SetHacDatetime, ((WWContext)senderCon.Context).HacID) { { "datetime", DateTime.Now } };
                WWMessageLib.Fill(rmsg);
                WWBuffer.PutMessage(rmsg, senderCon);
            }
            DataTable db = WWQuery.GetSettings();
            DateTime ts_bskfile = DateTime.Parse((string)db.Select("name = \'timestamp_BSKfile\'")[0]["value"]);
            DateTime ts_mdfile = DateTime.Parse((string)db.Select("name = \'timestamp_MDfile\'")[0]["value"]);
            DateTime ts_tdfile = DateTime.Parse((string)db.Select("name = \'timestamp_TDfile\'")[0]["value"]);
            DateTime ts_ldfile = DateTime.Parse((string)db.Select("name = \'timestamp_LDfile\'")[0]["value"]);
            DateTime ts_prfile = DateTime.Parse((string)db.Select("name = \'timestamp_PRfile\'")[0]["value"]);
            List<string> files = new List<string>();
            if ((DateTime)message["timestamp_modes"] != ts_mdfile || (DateTime)message["timestamp_points"] != ts_tdfile) {
                files.AddRange(new string[] { WWFileName.PointsFile, WWFileName.ModesFile, WWFileName.LevelsFile, WWFileName.CardsFile, WWFileName.ProgramsFile });
            } else if ((DateTime)message["timestamp_levels"] != ts_ldfile) {
                files.AddRange(new string[] { WWFileName.LevelsFile, WWFileName.CardsFile });
            } else if ((DateTime)message["timestamp_cards"] != ts_bskfile) {
                files.Add(WWFileName.CardsFile);
            }
            if ((DateTime)message["timestamp_programs"] != ts_prfile && !files.Contains(WWFileName.ProgramsFile)) {
                files.Add(WWFileName.ProgramsFile);
            }
            PrepareAndSendFileToController(files);
            PopulateKeyHac(((WWContext)senderCon.Context).ControllerID);
        }
        private void ProcessReplyHacPointStatus()
        {
            DataTable points = WWQuery.GetPointsByControllerId(((WWContext)senderCon.Context).ControllerID);
            foreach(DataRow point in points.Rows)
            {
                BitArray state = (BitArray)message[point["point_on_hac"].ToString()];
                WWQuery.UpdatePointState((int)point["id"], WW.ToBytes(state)[0]);                
            }
        }
        private void ProcessGetHacTask()
        {
            if (WWBuffer.IsBufferEmpty(senderCon))
            {                                
                WWMessage receipt = message.GetReceipt();
                receipt.Add("request_type",(UInt16)message.Type);
                receipt.Add("request_number", message.Number);
                receipt.Add("result_code", (Int16)0);
                receipt.Add("info", (UInt16)0);
                WWMessageLib.Fill(receipt);                                
                WWBuffer.PutMessage(receipt, senderCon);                
            }            
            WWBuffer.SendMessage(senderCon);
        }

        private void ReportZoneEncounter(WWLogger logger, bool unknown = false)
        {
            DataTable zones = WWQuery.GetZonesByPointId(logger.PointId);
            foreach (DataRow zone in zones.Rows)
            {
                logger.EventType = (ushort)((logger.EventType & (ushort)64511) ^ (ushort)((bool)zone["invert_direction"] ? 4096 : 0));                
                string encounter = (logger.EventType & 2048) == 0
                    ? "has not been allowed to " + ((logger.EventType & 4096) == 0 ? "enter" : "leave")
                    : "has " + ((logger.EventType & 4096) == 0 ? "entered" : "left");
                string cardholder = unknown ? "Unknown cardholder ($%%$) " : "Cardholder $%lastname%$ $%firstname%$ $%middlename%$ ($%cardnumber%$) ";
                logger.Message = "Cardholder " + encounter + " the zone";
                logger.MessageDetailed = cardholder + encounter + " the zone $%" + zone["name"].ToString() + "%$";
                logger.DbReport();
            }            
        }
                
        private void GenerateReaction(DataRow reaction)
        {
            if ((bool)reaction["server_to_hac"])
            {
                WWConnection receiverCon = GetConnection(serverHac, (int)reaction["controller_id"]);
                if (receiverCon == null) return;
                WWMessage rmsg = new WWMessage((WWPurpose)Enum.Parse(WWPurpose.GetHacAuth.GetType(), reaction["event_type_name"].ToString()))
                {
                    DeviceId = new WWHacId((byte[])reaction["hac_id"])
                };                
                if (reaction["source_id"] != DBNull.Value)
                {
                    DataRow point = WWQuery.GetPointById((int)reaction["source_id"]);
                    if (point == null) return;
                    byte point_id = (byte)point["point_on_hac"];
                    rmsg.Add("point_id", point_id);
                }
                Dictionary<String, string> parameters = WW.StringToDictionary((string)reaction["data"]);
                foreach (string key in parameters.Keys)
                    rmsg.Add(key, parameters[key]);
                WWMessageLib.Fill(rmsg);
                WWBuffer.PutMessage(rmsg, receiverCon);
            }
            else
            {
                /*WWEvent rev = new WWEvent();
                rev.Type = (WWPurpose)Enum.Parse(WWPurpose.ControlArmAuth.GetType(), (string)reaction["name"]);
                rev.Sender = WWEventSource.Server;
                rev.SourceConnection = senderCon;
                Dictionary<string, object> dict = new Dictionary<string, object>();
                Dictionary<String, string> parameters = ParseParameters((string)reaction["data"]);
                foreach (string key in parameters.Keys)
                    dict.Add(key, parameters[key]);
                rev.Data = dict;*/
            }            
        }
        private int CheckHac()
        {
            DataRow controller = WWQuery.GetControllerByHacId(message.DeviceId.ID);
            if (controller == null)
                return -1;
            //throw new Exception("Unknown controller!");
            //senderCon.Enqueue(new WWAction(ActionType.Close, true));

            byte[] eip = (byte[])controller["expected_ip"];
            string[] cip_str = senderCon.RemoteIp.Split('.');
            byte[] cip = new byte[] { byte.Parse(cip_str[0]), byte.Parse(cip_str[1]), byte.Parse(cip_str[2]), byte.Parse(cip_str[3]) };
            if (eip[0] != cip[0] || eip[1] != cip[1] || eip[2] != cip[2] || eip[3] != cip[3])
                return -1;
            //throw new Exception("Controller uses wrong IP!");
            return (int)controller["id"];
        }
        
    }
}