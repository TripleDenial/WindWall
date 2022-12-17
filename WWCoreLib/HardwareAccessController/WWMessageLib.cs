using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using WWCoreLib.Cryptography;
using System.Threading.Tasks;

namespace WWCoreLib.HardwareAccessController
{
    public class WWMessageLib
    {
        private uint offset;
        private byte[] src;
        private WWMessage msg;

        private WWMessageLib(WWMessage _msg, byte[] _src = null, uint _offset = 0)
        {
            msg = _msg;
            src = _src ?? (new byte[0]);
            offset = _offset == 0 ? WWMessage.HeaderSize : _offset;
        }

        public static void Fill(WWMessage msg)
        {
            WWMessageLib ml = new WWMessageLib(msg);
            ml.FillMessage();
            ml.src = null;
            ml.msg = null;
        }
        public static void Parse(WWMessage msg, byte[] _src)
        {
            WWMessageLib ml = new WWMessageLib(msg,_src);
            ml.FillMessage();
            ml.src = null;
            ml.msg = null;
        }        

        private void FillMessage()
        {
            switch (msg.Type)
            {
                case WWPurpose.ControlHacFlush: ControlHacFlush(); break;                
                case WWPurpose.ControlHacPoint: ControlHacPoint(); break;                
                case WWPurpose.ControlHacReboot: break;                
                case WWPurpose.ControlImsFlush: ControlImsFlush(); break;
                case WWPurpose.ControlImsReboot: Ims(); break;
                case WWPurpose.DelHacCard: DelHacCard(); break;
                case WWPurpose.DelHacIms: Ims(); break;
                case WWPurpose.DelHacProgram: DelHacProgram(); break;
                case WWPurpose.EventHacAlarm: EventHacAlarm(); break;
                case WWPurpose.EventHacBio: EventHacBio(); break;
                case WWPurpose.EventHacConnect: EventHacConnect(); break;
                case WWPurpose.EventHacInputs: EventHacInputs(); break;
                case WWPurpose.EventHacPoint: EventHacPoint(); break;
                case WWPurpose.EventHacProgram: EventHacProgram(); break;
                case WWPurpose.EventHacStatus: EventHacPowerStatus(); break;
                case WWPurpose.EventImsAlarm: EventImsAlarm(); break;
                case WWPurpose.EventImsPowerOutput: EventImsPowerOutput(); break;
                case WWPurpose.EventImsInputs: EventImsInputs(); break;
                case WWPurpose.EventImsPass: EventImsPass(); break;
                case WWPurpose.EventImsReader: EventImsReader(); break;
                case WWPurpose.EventImsRelay: EventImsRelay(); break;
                case WWPurpose.EventImsStatus: EventImsStatus(); break;
                case WWPurpose.GetHacAuth: SetHacAuth(); break;                
                case WWPurpose.GetHacFirmware: break;
                case WWPurpose.GetHacPointStatus: break;
                case WWPurpose.GetHacRunning: break;
                case WWPurpose.GetHacStartup: break;
                case WWPurpose.GetHacStatus: break;
                case WWPurpose.GetHacTask: break;
                case WWPurpose.GetHacVoltage: break;
                case WWPurpose.GetImsFirmware:
                case WWPurpose.GetImsRunning:
                case WWPurpose.GetImsStartup:
                case WWPurpose.GetImsVoltage: Ims(); break;                
                case WWPurpose.ReplyHacFirmware: ReplyHacFirmware(); break;
                case WWPurpose.ReplyHacPointStatus: ReplyHacPointStatus(); break;
                case WWPurpose.ReplyHacRunning:                
                case WWPurpose.ReplyHacStartup: ReplyHacRunningStartup(); break;
                case WWPurpose.ReplyHacVoltage: ReplyHacVoltage(); break;
                case WWPurpose.ReplyImsFirmware: ReplyImsFirmware(); break;
                case WWPurpose.ReplyImsRunning: 
                case WWPurpose.ReplyImsStartup: ReplyImsRunningStartup(); break;
                case WWPurpose.ReplyImsVoltage: ReplyImsVoltage(); break;
                case WWPurpose.SetHacAuth: SetHacAuth(); break;
                case WWPurpose.SetHacCard: SetHacCard(); break;
                case WWPurpose.SetHacDatetime: SetHacDatetime(); break;
                case WWPurpose.SetHacFile: SetHacFile(); break;                
                case WWPurpose.SetHacIms: Ims(); break;
                case WWPurpose.SetHacProgram: SetHacProgram(); break;
                case WWPurpose.SetHacRunning:
                case WWPurpose.SetHacStartup: SetHacRunningStartup(); break;
                case WWPurpose.SetImsFirmware: Ims(); break;
                case WWPurpose.SetImsKey: SetImsKey(); break;
                case WWPurpose.SetImsRunning:
                case WWPurpose.SetImsStartup: SetImsRunningStartup(); break;                
                default:
                    if ((((UInt16)msg.Type) & 28) == 16)
                        Receipt();
                    break;
            }
        }

        private void ControlHacFlush()
        {
            if (src.Length > offset) GetBitMask("parameters", 1);
            else SetBitMask("parameters");
        }
        private void ControlHacPoint()
        {
            if (src.Length > offset)
            {
                GetByte("point_id");
                GetByte("action");
            }
            else
            {
                SetByte("point_id");
                SetByte("action");
            }
        }              
        private void ControlImsFlush()
        {
            Ims();
            if (src.Length > offset) GetBitMask("parameters", 1);
            else SetBitMask("parameters");
        }
        private void DelHacCard()
        {
            if (src.Length > offset) GetUInt64("card");
            else SetUInt64("card");            
        }        
        private void DelHacProgram()
        {
            if (src.Length > offset) GetByte("program_id");            
            else SetByte("program_id");            
        }
        private void EventHacAlarm()
        {
            if (src.Length > offset)
            {
                GetByte("alarm_type");
                GetDateTime("registered_time");                
            }
            else
            {
                SetByte("alarm_type");
                SetDateTime("registered_time");                
            }
        }
        private void EventHacConnect()
        {
            if (src.Length > offset)
            {
                BitArray conn_type = GetBitMask("connection_type",1); 
                if (conn_type[2])
                {
                    GetByte("bus");
                    GetByte("ims");
                    GetBitMask("connection_ims", 1);
                }
                else
                {
                    if (conn_type[0]) GetBitMask("connection_server", 1);
                    else if (conn_type[1]) GetBitMask("connection_client", 1);
                    else if  (conn_type[3]) GetBitMask("connection_vizir", 1);
                    offset += 2;
                }
                GetDateTime("registered_time");                
            }
            else
            {
                SetBitMask("connection_type");
                if (((BitArray)msg["connection_type"])[2])
                {
                    SetByte("bus");
                    SetByte("ims");
                    SetBitMask("connection_ims");                    
                }
                else
                {
                    if (((BitArray)msg["connection_type"])[0]) SetBitMask("connection_server");
                    else if (((BitArray)msg["connection_type"])[1]) SetBitMask("connection_client");
                    else if (((BitArray)msg["connection_type"])[3]) SetBitMask("connection_vizir");
                    msg.AddData(new byte[] { 0, 0 });
                }
                SetDateTime("registered_time");                
            }
        }
        private void EventHacInputs()
        {
            if (src.Length > offset)
            {
                GetBitMask("inputs", 1);
                GetBitMask("state", 1);
                GetDateTime("registered_time");                
            }
            else
            {
                SetBitMask("inputs");
                SetBitMask("state");
                SetDateTime("registered_time");
            }
        }
        private void EventHacPoint()
        {
            if (src.Length > offset)
            {
                GetByte("point");
                GetByte("event");
                GetBitMask("point_state",1);
                GetDateTime("registered_time", true);                
            }
            else
            {
                SetByte("point");
                SetByte("event");
                SetBitMask("point_state");
                SetDateTime("registered_time", true);                
            }
        }
        private void EventHacPowerStatus()
        {
            if (src.Length > offset)
            {
                GetBitMask("event", 1);
                GetUInt16("power");
                GetInt16("temperature");
                GetDateTime("registered_time");                
            }
            else
            {
                SetBitMask("event");
                SetUInt16("power");
                SetInt16("temperature");
                SetDateTime("registered_time");
            }
        }
        private void EventHacProgram()
        {
            if (src.Length > offset)
            {
                GetByte("program_id");
                GetInt16("result");
                GetDateTime("registered_time");
            }
            else
            {
                SetByte("program_id");
                SetInt16("result");
                SetDateTime("registered_time");
            }
        }
        private void EventImsAlarm()
        {
            Ims();
            if (src.Length > offset)
            {
                GetDateTime("sender_time");
                GetByte("alarm");
                GetDateTime("registered_time",true);                
            }
            else
            {
                SetDateTime("sender_time");
                SetByte("alarm");
                SetDateTime("registered_time", true);
            }
        }
        private void EventImsPowerOutput()
        {
            Ims();            
            if (src.Length > offset)
            {
                GetDateTime("sender_time");
                GetByte("event");                
                GetDateTime("registered_time", true);
            }
            else
            {
                SetDateTime("sender_time");
                SetByte("event");                
                SetDateTime("registered_time", true);
            }
        }
        private void EventImsInputs()
        {
            Ims();            
            if (src.Length > offset)
            {
                GetDateTime("sender_time");
                GetBitMask("inputs", 2);
                GetBitMask("state", 2);
                GetDateTime("registered_time", true);
            }
            else
            {
                SetDateTime("sender_time");
                SetBitMask("inputs");
                SetBitMask("state");
                SetDateTime("registered_time", true);
            }
        }
        private void EventImsPass()
        {
            Ims();
            if (src.Length > offset)
            {
                GetDateTime("sender_time");
                GetUInt64("card");
                //GetBitMask("double",1);
                GetBitMask("flags", 1);
                GetByte("reader");
                //GetByte("reader_direction");                
                GetDateTime("registered_time", true);                      
            }
            else
            {
                SetDateTime("sender_time");
                SetUInt64("card");
                //SetBitMask("double");
                SetBitMask("flags");
                SetByte("reader");
                //SetByte("reader_direction");                
                SetDateTime("registered_time", true);
            }
        }
        private void EventHacBio()
        {
            Ims();
            if (src.Length > offset)
            {
                GetByte("reader");
                byte messageType = GetByte("message_type");
                uint responseCode = GetUInt32("response_code");
                if(messageType == 1 && responseCode == 200)
                {
                    GetUInt64("card");
                    GetByte("check_result");
                    GetByte("id_presence");
                }                
                GetDateTime("registered_time", false);
            }
            else
            {
                SetByte("reader");
                SetByte("message_type");
                SetUInt32("response_code");
                if ((byte)msg["messageType"] == 1 && (uint)msg["response_code"] == 200)
                {
                    SetUInt64("card");
                    SetByte("check_result");
                    SetByte("id_presence");
                }
                SetDateTime("registered_time", false);
            }
        }
        private void EventImsReader()
        {
            Ims();            
            if (src.Length > offset)
            {
                GetDateTime("sender_time");
                GetByte("reader");
                GetByte("reader_state");
                GetDateTime("registered_time", true);                
            }
            else
            {
                SetDateTime("sender_time");
                SetByte("reader");
                SetByte("reader_state");
                SetDateTime("registered_time", true);
            }
        }
        private void EventImsRelay()
        {
            Ims();            
            if (src.Length > offset)
            {
                GetDateTime("sender_time");
                GetByte("relay");
                GetByte("relay_state");                
                GetDateTime("registered_time", true);               
            }
            else
            {
                SetDateTime("sender_time");
                SetByte("relay");
                SetByte("relay_state");
                SetDateTime("registered_time", true);
            }
        }
        private void EventImsStatus()
        {
            Ims();            
            if (src.Length > offset)
            {
                GetDateTime("sender_time");
                GetBitMask("power_type",1);
                GetUInt16("power_base");
                GetUInt16("power_extra");                
                GetDateTime("registered_time", true);                
            }
            else
            {
                SetDateTime("sender_time");
                SetBitMask("power_type");
                SetUInt16("power_base");
                SetUInt16("power_extra");                
                SetDateTime("registered_time", true);
            }
        }                                              
        private void Ims()
        {
            if (src.Length > offset)
            {
                GetByte("bus");
                GetByte("ims");                
            }
            else
            {
                SetByte("bus");
                SetByte("ims");
            }
        }
        private void Receipt()
        {
            if (src.Length > offset)
            {
                GetUInt16("request_type");
                GetUInt32("request_number");
                GetInt16("result_code");
                GetUInt16("info");
            }
            else
            {
                SetUInt16("request_type");
                SetUInt32("request_number");
                SetInt16("result_code");
                SetUInt16("info");
            }
        }
        private void ReplyHacFirmware()
        {
            if (src.Length > offset)
            {
                GetUInt16("a");
                GetUInt16("b");
                GetUInt16("c");
                GetUInt16("d");
                GetUInt16("ims_a");
                GetUInt16("ims_b");
                GetUInt16("ims_c");
                GetUInt16("ims_d");
                GetDateTime("timestamp_cards");
                GetDateTime("timestamp_levels");
                GetDateTime("timestamp_points");
                GetDateTime("timestamp_modes");
                GetDateTime("timestamp_programs");
                GetDateTime("registered_time");
            }
            else
            {
                SetUInt16("a");
                SetUInt16("b");
                SetUInt16("c");
                SetUInt16("d");
                SetUInt16("ims_a");
                SetUInt16("ims_b");
                SetUInt16("ims_c");
                SetUInt16("ims_d");
                SetDateTime("timestamp_cards");
                SetDateTime("timestamp_levels");
                SetDateTime("timestamp_points");
                SetDateTime("timestamp_modes");
                SetDateTime("timestamp_programs");
                SetDateTime("registered_time");
            }
        }
        private void ReplyHacPointStatus()
        {
            if (src.Length > offset)
            {
                for (int i = 0; i < 120; i++)
                    GetBitMask(i.ToString(),1);
            }
            else
            {
                for (int i = 0; i < 120; i++)
                    SetBitMask(i.ToString());
            }
        }
        private void ReplyHacRunningStartup()
        {
            if (src.Length > offset)
            {
                GetBitMask("parameters", 2);
                GetBitMask("lines", 1);
                GetBitMask("line_0_ims", 4);
                GetBitMask("line_1_ims", 4);
                GetBitMask("line_2_ims", 4);
                GetBitMask("line_3_ims", 4);
                GetBitMask("line_4_ims", 4);
                GetBitMask("line_5_ims", 4);
                GetUInt16("base_power_max");
                GetUInt16("base_power_min");
                GetUInt16("emergency_btn_max");
                GetUInt16("emergency_btn_min");
                GetUInt16("fire_alarm_1_max");
                GetUInt16("fire_alarm_1_min");
                GetUInt16("fire_alarm_2_max");
                GetUInt16("fire_alarm_2_min");
                GetUInt16("fire_alarm_3_max");
                GetUInt16("fire_alarm_3_min");
                GetInt16("temperature_max");
                GetInt16("temperature_min");
                GetUInt16("unlock_time");
                GetByteArray("ipv4", 4);
                GetByteArray("mask", 4);
                GetByteArray("gateway", 4);
                GetByteArray("server", 4);
                GetUInt16("client_port");
                GetUInt16("server_port");
                GetByteArray("vizir_server", 4);
                GetUInt16("vizir_port");
                GetUInt16("poll_period");
                GetUInt16("log_package");
                GetDateTime("registered_time");
            }
            else
            {
                SetBitMask("parameters");
                SetBitMask("lines");
                SetBitMask("line_0_ims");
                SetBitMask("line_1_ims");
                SetBitMask("line_2_ims");
                SetBitMask("line_3_ims");
                SetBitMask("line_4_ims");
                SetBitMask("line_5_ims");
                SetUInt16("base_power_max");
                SetUInt16("base_power_min");
                SetUInt16("emergency_btn_max");
                SetUInt16("emergency_btn_min");
                SetUInt16("fire_alarm_1_max");
                SetUInt16("fire_alarm_1_min");
                SetUInt16("fire_alarm_2_max");
                SetUInt16("fire_alarm_2_min");
                SetUInt16("fire_alarm_3_max");
                SetUInt16("fire_alarm_3_min");
                SetInt16("temperature_max");
                SetInt16("temperature_min");
                SetUInt16("unlock_time");
                SetByteArray("ipv4");
                SetByteArray("mask");
                SetByteArray("gateway");
                SetByteArray("server");
                SetUInt16("client_port");
                SetUInt16("server_port");
                SetByteArray("vizir_server");
                SetUInt16("vizir_port");
                SetUInt16("poll_period");
                SetUInt16("log_package");
                SetDateTime("registered_time");
            }
        }        
        private void ReplyHacVoltage()
        {
            if (src.Length > offset)
            {
                GetUInt16("base_power");
                GetUInt16("emergency_btn");
                GetUInt16("fire_alarm_1");
                GetUInt16("fire_alarm_2");
                GetUInt16("fire_alarm_3");
                GetInt16("temperature");
            }
            else
            {
                SetUInt16("base_power");
                SetUInt16("emergency_btn");
                SetUInt16("fire_alarm_1");
                SetUInt16("fire_alarm_2");
                SetUInt16("fire_alarm_3");
                SetInt16("temperature");
            }
        }
        private void ReplyImsFirmware()
        {
            Ims();            
            if (src.Length > offset)
            {
                GetUInt16("a");
                GetUInt16("b");
                GetUInt16("c");
                GetUInt16("d");
            }
            else
            {
                SetUInt16("a");
                SetUInt16("b");
                SetUInt16("c");
                SetUInt16("d");
            }
        }
        private void ReplyImsRunningStartup()
        {
            Ims();
            if (src.Length > offset)
            {
                GetBitMask("parameters", 4);
                GetBool("relay_1_on");
                GetUInt16("relay_1_timeout");
                GetUInt16("relay_1_delay");
                GetBool("relay_2_on");
                GetUInt16("relay_2_timeout");
                GetUInt16("relay_2_delay");
                GetUInt16("base_power_max");
                GetUInt16("base_power_min");
                GetUInt16("extra_power_max");
                GetUInt16("extra_power_min");
                GetUInt16("door_gerkon_max");
                GetUInt16("door_gerkon_min");
                GetUInt16("rex_max");
                GetUInt16("rex_min");
                GetUInt16("extra_input_1_max");
                GetUInt16("extra_input_1_min");
                GetUInt16("extra_input_2_max");
                GetUInt16("extra_input_2_min");
                GetUInt16("extra_input_3_max");
                GetUInt16("extra_input_3_min");
                GetBool("power_output", 1);
            }
            else
            {
                SetBitMask("parameters");
                SetBool("relay_1_on");
                SetUInt16("relay_1_timeout");
                SetUInt16("relay_1_delay");
                SetBool("relay_2_on");
                SetUInt16("relay_2_timeout");
                SetUInt16("relay_2_delay");
                SetUInt16("base_power_max");
                SetUInt16("base_power_min");
                SetUInt16("extra_power_max");
                SetUInt16("extra_power_min");
                SetUInt16("door_gerkon_max");
                SetUInt16("door_gerkon_min");
                SetUInt16("rex_max");
                SetUInt16("rex_min");
                SetUInt16("extra_input_1_max");
                SetUInt16("extra_input_1_min");
                SetUInt16("extra_input_2_max");
                SetUInt16("extra_input_2_min");
                SetUInt16("extra_input_3_max");
                SetUInt16("extra_input_3_min");
                SetBool("power_output",1,2);
            }
        }
        private void ReplyImsVoltage()
        {
            Ims();            
            if (src.Length > offset)
            {
                GetUInt16("base_power");
                GetUInt16("extra_power");
                GetBitMask("power_control", 1);
                GetUInt16("door_gerkon");
                GetUInt16("rex");
                GetUInt16("extra_input_1");
                GetUInt16("extra_input_2");
                GetUInt16("extra_input_3");
                //GetInt16("temperature");
            }
            else
            {
                SetUInt16("base_power");
                SetUInt16("extra_power");
                SetBitMask("power_control");
                SetUInt16("door_gerkon");
                SetUInt16("rex");
                SetUInt16("extra_input_1");
                SetUInt16("extra_input_2");
                SetUInt16("extra_input_3");
                //SetInt16("temperature");
            }
        }
        private void SetHacAuth()
        {
            if (src.Length > offset) GetByteArray("auth_code", 20);
            else SetByteArray("auth_code");
        }
        private void SetHacCard()
        {
            if (src.Length > offset)
            {
                GetUInt64("card");
                GetUInt32("pin");
                GetByte("pin_length");
                GetBitMask("flags", 1);
                GetBitMask("access_levels", 125);
                GetDateTime("begin_time");
                GetDateTime("end_time");
                GetDateTime("timestamp");
            }
            else
            {
                SetUInt64("card");
                SetUInt32("pin");
                SetByte("pin_length");
                SetBitMask("flags");
                SetBitMask("access_levels");
                SetDateTime("begin_time");
                SetDateTime("end_time");
                SetDateTime("timestamp");
            }
        }
        private void SetHacDatetime()
        {
            if (src.Length > offset) GetBCDDateTime("datetime");            
            else SetBCDDateTime("datetime");            
        }
        private void SetHacFile()
        {
            if (src.Length > offset)
            {
                byte name_len = GetByte("name_length");
                UInt32 file_len = GetUInt32("filesize");                
                GetDateTime("timestamp");                
                GetString("filename", name_len);
                GetByteArray("filedata", file_len);
                GetByteArray("checksum", 4);
            }
            else
            {
                SetByte("name_length");
                SetUInt32("filesize");
                SetDateTime("timestamp");                
                SetString("filename");
                SetByteArray("filedata");
                SetByteArray("checksum");
            }
        }        
        private void SetHacMode()
        {
            if (src.Length > offset) GetByte("mode");
            else SetByte("mode");
        }
        private void SetHacProgram()
        {
            if (src.Length > offset)
            {
                GetByte("program_id");
                byte triggers_reaction = GetByte("triggers");
                for (int i = 0; i < triggers_reaction; i++)                
                    GetTrigger("trigger_" + i.ToString());                
                GetReaction();                
            }
            else
            {
                SetByte("program_id");
                SetByte("triggers");
                for(int i=0;i< (byte)msg["triggers"];i++)                
                    SetTrigger("trigger_" + i.ToString());
                SetReaction();                
            }
        }
        private void SetHacRunningStartup()
        {
            if (src.Length > offset)
            {
                GetBitMask("settings", 1);
                GetBitMask("parameters", 2);
                GetBitMask("lines", 1);
                GetBitMask("line_0_ims", 4);
                GetBitMask("line_1_ims", 4);
                GetBitMask("line_2_ims", 4);
                GetBitMask("line_3_ims", 4);
                GetBitMask("line_4_ims", 4);
                GetBitMask("line_5_ims", 4);
                GetUInt16("base_power_max");
                GetUInt16("base_power_min");
                GetUInt16("emergency_btn_max");
                GetUInt16("emergency_btn_min");
                GetUInt16("fire_alarm_1_max");
                GetUInt16("fire_alarm_1_min");
                GetUInt16("fire_alarm_2_max");
                GetUInt16("fire_alarm_2_min");
                GetUInt16("fire_alarm_3_max");
                GetUInt16("fire_alarm_3_min");
                GetInt16("temperature_max");
                GetInt16("temperature_min");
                GetUInt16("unlock_time");
                GetByteArray("ipv4",4);
                GetByteArray("mask", 4);
                GetByteArray("gateway", 4);
                GetByteArray("server", 4);
                GetUInt16("client_port");                
                GetUInt16("server_port");
                GetByteArray("vizir_server", 4);
                GetUInt16("vizir_port");
                GetUInt16("poll_period");
                GetUInt16("log_package");                
            }
            else
            {
                SetBitMask("settings");
                SetBitMask("parameters");
                SetBitMask("lines");
                SetBitMask("line_0_ims");
                SetBitMask("line_1_ims");
                SetBitMask("line_2_ims");
                SetBitMask("line_3_ims");
                SetBitMask("line_4_ims");
                SetBitMask("line_5_ims");
                SetUInt16("base_power_max");
                SetUInt16("base_power_min");
                SetUInt16("emergency_btn_max");
                SetUInt16("emergency_btn_min");
                SetUInt16("fire_alarm_1_max");
                SetUInt16("fire_alarm_1_min");
                SetUInt16("fire_alarm_2_max");
                SetUInt16("fire_alarm_2_min");
                SetUInt16("fire_alarm_3_max");
                SetUInt16("fire_alarm_3_min");
                SetInt16("temperature_max");
                SetInt16("temperature_min");
                SetUInt16("unlock_time");
                SetByteArray("ipv4");
                SetByteArray("mask");
                SetByteArray("gateway");
                SetByteArray("server");
                SetUInt16("client_port");                
                SetUInt16("server_port");
                SetByteArray("vizir_server");
                SetUInt16("vizir_port");
                SetUInt16("poll_period");
                SetUInt16("log_package");
            }
        }                
        private void SetImsKey()
        {
            if (src.Length > offset)
            {
                GetByte("mode");
                GetByteArray("key", 16);
            }
            else
            {
                SetByte("mode");
                SetByteArray("key");
            }
        }
        private void SetImsRunningStartup()
        {
            Ims();                       
            if (src.Length > offset)
            {
                GetBitMask("settings", 1);
                GetBitMask("parameters", 4);
                GetBool("relay_1_on");
                GetUInt16("relay_1_timeout");
                GetUInt16("relay_1_delay");
                GetBool("relay_2_on");
                GetUInt16("relay_2_timeout");
                GetUInt16("relay_2_delay");
                GetUInt16("base_power_max");
                GetUInt16("base_power_min");
                GetUInt16("extra_power_max");
                GetUInt16("extra_power_min");
                GetUInt16("door_gerkon_max");
                GetUInt16("door_gerkon_min");
                GetUInt16("rex_max");
                GetUInt16("rex_min");
                GetUInt16("extra_input_1_max");
                GetUInt16("extra_input_1_min");
                GetUInt16("extra_input_2_max");
                GetUInt16("extra_input_2_min");
                GetUInt16("extra_input_3_max");
                GetUInt16("extra_input_3_min");
                GetBool("power_output",1);
            }
            else
            {
                SetBitMask("settings");
                SetBitMask("parameters");
                SetBool("relay_1_on");
                SetUInt16("relay_1_timeout");
                SetUInt16("relay_1_delay");
                SetBool("relay_2_on");
                SetUInt16("relay_2_timeout");
                SetUInt16("relay_2_delay");
                SetUInt16("base_power_max");
                SetUInt16("base_power_min");
                SetUInt16("extra_power_max");
                SetUInt16("extra_power_min");
                SetUInt16("door_gerkon_max");
                SetUInt16("door_gerkon_min");
                SetUInt16("rex_max");
                SetUInt16("rex_min");
                SetUInt16("extra_input_1_max");
                SetUInt16("extra_input_1_min");
                SetUInt16("extra_input_2_max");
                SetUInt16("extra_input_2_min");
                SetUInt16("extra_input_3_max");
                SetUInt16("extra_input_3_min");
                SetBool("power_output", 1,2);
            }
        }                
        private void GetTrigger(string prefix)
        {
            byte trigger_type = GetByte(prefix);
            switch (trigger_type)
            {
                case 1: // time period
                    GetDateTime(prefix + "_begin");
                    GetDateTime(prefix + "_end");
                    break;
                case 2: // hac
                    GetBitMask(prefix + "_parameters", 2);
                    break;
                case 3: // ims
                    GetByte(prefix + "_bus");
                    GetByte(prefix + "_ims");
                    GetBitMask(prefix + "_parameters", 4);
                    break;
                case 4: // card
                    GetByteArray(prefix + "_card", 7);
                    GetBitMask(prefix + "_parameters", 4);
                    break;
                case 5: // point
                    GetByte(prefix + "_bus");
                    GetByte(prefix + "_ims");
                    GetBitMask(prefix + "_parameters", 4);
                    break;
                default: break;
            }
            GetByte(prefix + "_operator");
        }
        private void GetReaction()
        {
            byte reaction = GetByte("reaction");
            switch (reaction)
            {
                case 1: //point
                    GetByte("reaction_bus");
                    GetByte("reaction_ims");
                    GetBitMask("reaction_parameters", 4);
                    break;
                default: break;
            }
        }
        private void SetTrigger(string prefix)
        {
            SetByte(prefix);
            switch ((byte)msg[prefix])
            {
                case 1: // time period
                    SetDateTime(prefix + "_begin");
                    SetDateTime(prefix + "_end");
                    break;
                case 2: // hac
                    SetBitMask(prefix + "_parameters");
                    break;
                case 3: // ims
                    SetByte(prefix + "_bus");
                    SetByte(prefix + "_ims");
                    break;
                case 4: //card
                    SetByteArray(prefix + "_card");
                    SetBitMask(prefix + "_parameters");
                    break;
                case 5: // point
                    SetByte(prefix + "_bus");
                    SetByte(prefix + "_ims");
                    SetBitMask(prefix + "_parameters");
                    break;
                default: break;
            }
            SetByte(prefix + "_operator");
        }
        private void SetReaction()
        {
            SetByte("reaction");
            switch ((byte)msg["reaction"])
            {
                case 1:
                    SetByte("reaction_bus");
                    SetByte("reaction_ims");
                    SetBitMask("reaction_parameters");
                    break;
                default: break;
            }
        }

        private string GetString(string name, uint length)
        {
            msg.AddParameter(name, Encoding.UTF8.GetString(WW.SubArray(ref src, offset, length)), WW.SubArray(ref src, offset, length));
            offset += length;
            return (string)msg[name];
        }
        private DateTime GetBCDDateTime(string name)
        {
            msg.AddParameter(name, new DateTime(
                    (int)WW.ToUInt32(WW.SubArray(ref src, offset, 4)),
                    (int)WW.ToUInt32(WW.SubArray(ref src, offset + 4, 2)),
                    (int)WW.ToUInt32(WW.SubArray(ref src, offset + 6, 2)),
                    (int)WW.ToUInt32(WW.SubArray(ref src, offset + 8, 2)),
                    (int)WW.ToUInt32(WW.SubArray(ref src, offset + 10, 2)),
                    (int)WW.ToUInt32(WW.SubArray(ref src, offset + 12, 2))
                    ), WW.SubArray(ref src, offset, 7));
            offset += 7;
            return (DateTime)msg[name];
        }       
        private DateTime GetDateTime(string name, bool milliseconds = false)
        {
            msg.AddParameter(name, WW.SecondsToDateTime(WW.ToUInt32(WW.SubArray(ref src, offset, 4))), WW.SubArray(ref src, offset, 4));
            if(milliseconds)
            {
                offset += 6;
                return ((DateTime)msg[name]).AddMilliseconds(WW.ToUInt16(WW.SubArray(ref src, offset - 2, 2)));                
            }
            else
            {
                offset += 4;
                return (DateTime)msg[name];
            }            
        }
        private bool GetBool(string name, byte true_val = 1)
        {
            msg.AddParameter(name, src[offset] == true_val, src[offset]);
            offset++;
            return (bool)msg[name];
        }
        private BitArray GetBitMask(string name, uint length)
        {
            msg.AddParameter(name, WW.ToBitArray(WW.SubArray(ref src, offset, length)), WW.SubArray(ref src, offset, length));
            offset += length;
            return (BitArray)msg[name];
        }
        private byte[] GetByteArray(string name, uint length)
        {
            msg.AddParameter(name, WW.SubArray(ref src, offset, length), WW.SubArray(ref src, offset, length));
            offset += length;
            return (byte[])msg[name];
        }
        private byte GetByte(string name)
        {
            msg.AddParameter(name, src[offset], src[offset]);
            offset++;
            return (byte)msg[name];
        }
        private Int16 GetInt16(string name)
        {
            msg.AddParameter(name, WW.ToInt16(WW.SubArray(ref src, offset, 2)), WW.SubArray(ref src, offset, 2));
            offset += 2;
            return (Int16)msg[name];
        }
        private UInt16 GetUInt16(string name)
        {
            msg.AddParameter(name, WW.ToUInt16(WW.SubArray(ref src, offset, 2)), WW.SubArray(ref src, offset, 2));
            offset += 2;
            return (UInt16)msg[name];
        }
        private UInt32 GetUInt32(string name)
        {
            msg.AddParameter(name, WW.ToUInt32(WW.SubArray(ref src, offset, 4)), WW.SubArray(ref src, offset, 4));
            offset += 4;
            return (UInt32)msg[name];
        }
        private UInt64 GetUInt64(string name)
        {
            msg.AddParameter(name, WW.ToUInt64(WW.SubArray(ref src, offset, 8)), WW.SubArray(ref src, offset, 8));
            offset += 8;
            return (UInt64)msg[name];
        }
        private ulong GetCard(string name)
        {
            msg.AddParameter(name, WW.ToUInt64(WW.SubArray(ref src, offset, 7)), WW.SubArray(ref src, offset, 7));
            offset += 7;
            return (ulong)msg[name];
        }

        private int SetBCDDateTime(string name)
        {
            return msg.AddData(WW.ToBytes((DateTime)msg[name]));
        }
        private int SetBitMask(string name)
        {
            return msg.AddData(WW.ToBytes((BitArray)msg[name]));
        }
        private int SetBool(string name, byte true_val = 1, byte false_val = 0)
        {
            return msg.AddData((byte)((bool)msg[name] ? true_val : false_val));
        }
        private int SetByte(string name)
        {
            return msg.AddData(Convert.ToByte(msg[name]));
        }
        private int SetByteArray(string name)
        {
            return msg.AddData((byte[])msg[name]);
        }
        private int SetCard(string name)
        {
            byte[] card_number = WW.ToBigEndian((ulong)msg[name]);
            return msg.AddData(WW.SubArray(ref card_number, 1, 7));
        }
        private int SetDateTime(string name, bool milliseconds = false)
        {
            if (milliseconds)
            {
                msg.AddData(WW.ToBigEndian(WW.DateTimeToSeconds((DateTime)msg[name])));
                return msg.AddData(WW.ToBigEndian((UInt16)((DateTime)msg[name]).Millisecond));
            }
            else
                return msg.AddData(WW.ToBigEndian(WW.DateTimeToSeconds((DateTime)msg[name])));
        }
        private int SetString(string name)
        {
            return msg.AddData(Encoding.UTF8.GetBytes((string)msg[name]));
        }

        private int SetInt16(string name)
        {
            return msg.AddData(WW.ToBigEndian((Int16)msg[name]));
        }
        private int SetUInt16(string name)
        {
            return msg.AddData(WW.ToBigEndian((UInt16)msg[name]));
        }
        private int SetUInt32(string name)
        {
            return msg.AddData(WW.ToBigEndian((UInt32)msg[name]));
        }
        private int SetUInt64(string name)
        {
            return msg.AddData(WW.ToBigEndian((UInt64)msg[name]));
        }

    }
}
