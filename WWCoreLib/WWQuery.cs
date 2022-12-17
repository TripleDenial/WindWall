using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;


namespace WWCoreLib
{
    public static class WWQuery
    {
        private static SqlConnector dbWindWall = null;
        public static SqlConnector DBWindWall { set { dbWindWall = value; } }

        public static string GetXmlFilePath()
        {
            DataTable dt = dbWindWall.Request("SELECT * FROM [skd].[settings] WHERE [name] = \'xml_file_path\'")[0];
            if (dt.Rows.Count == 0) throw new Exception("File path of XML-log is undefined!");
            return dt.Rows[0]["value"].ToString();            
        }
        
        public static byte[] GetHacImsKey(int controller_id)
        {
            DataTable dt = dbWindWall.Request("SELECT [ims_key] FROM [skd].[controller] WHERE [id] = " + controller_id.ToString() + ";")[0];
            if (dt.Rows.Count == 0 || dt.Rows[0]["ims_key"] == DBNull.Value)
                return null;
            return (byte[])dt.Rows[0]["ims_key"];
        }
        public static byte[] GetHacClientKey(int controller_id)
        {
            DataTable key = dbWindWall.Request("SELECT * FROM [skd].[controller]"
                //+ "\r\n\tLEFT JOIN [skd].[permitted_object] ON [permitted_object].[place_id] = [controller].[place_id]"
                + "\r\n\tWHERE [controller].[id] = " + controller_id.ToString() + ";")[0];
            if (key.Rows.Count == 0 || key.Rows[0]["client_auth_key"] == DBNull.Value) return null;
            return (byte[])key.Rows[0]["client_auth_key"];
        }
        public static byte GetHacRegularByControllerId(int controller_id, byte regular_id)
        {
            DataTable regulars = dbWindWall.Request("SELECT * FROM [skd].[hac_mode_regular] WHERE [controller_id] = "
                + controller_id.ToString() + " AND [regular_id] = " + regular_id.ToString() + ";")[0];
            if (regulars.Rows.Count == 0 || regulars.Rows[0]["regular_on_hac"] == DBNull.Value) return byte.MaxValue;
            return (byte)regulars.Rows[0]["regular_on_hac"];
        }
        public static DateTime GetFileTimeStamp(string filename)
        {
            string date_str = dbWindWall.Request("SELECT [value] FROM [skd].[settings] WHERE [name] = \'timestamp_" + filename + "\'")[0].Rows[0]["value"].ToString();
            return DateTime.Parse(date_str);
        }
        public static void SetFileTimeStamp(string filename, DateTime newTimeStamp)
        {
            dbWindWall.Request($"UPDATE [skd].[settings] SET [value] = \'{newTimeStamp:dd.MM.yyyy HH:mm:ss}\' WHERE [name] = \'timestamp_{filename}\'");            
        }
        public static string GetParameter(string _parameterName)
        {
            _parameterName = _parameterName.Trim();
            DataTable dtResult = dbWindWall.Request("SELECT [value] FROM [skd].[settings] WHERE [name] = \'" + _parameterName + "\';")[0];
            if (dtResult.Rows.Count == 0 || dtResult.Rows[0]["value"] == DBNull.Value)            
                 return "";
            return dtResult.Rows[0]["value"].ToString();            
        }
        public static void SetParameter(string _parameterName, string _parameterValue)
        {
            _parameterName = _parameterName.Trim();
            DataTable dtResult = dbWindWall.Request("SELECT [value] FROM [skd].[settings] WHERE [name] = \'" + _parameterName + "\';")[0];
            if (dtResult.Rows.Count == 0)
                dbWindWall.Request("INSERT INTO [skd].[settings] ([name],[value]) VALUES (\'" + _parameterName + "\', \'" + _parameterValue + "\');");
            else
                dbWindWall.Request("UPDATE [skd].[settings] SET [value] = \'" + _parameterValue + "\' WHERE [name] = \'" + _parameterName + "\';");            
        }

        public static void UpdatePointState(int point_id, byte new_state)
        {
            dbWindWall.Request("UPDATE [skd].[point] SET [current_state] = " + new_state.ToString() + " WHERE [id] = " + point_id.ToString() + ";");
        }
        public static void UpdateAlarmState(int point_id, UInt16 alarm_type)
        {
            DataTable existingAlarm = dbWindWall.Request("SELECT [alarmlist].[id],[alarmlist].[eventlog_id],[alarmlist].[count],[eventlog].[point_id] FROM [skd].[alarmlist] LEFT JOIN [skd].[eventlog] ON [eventlog].[id] = [alarmlist].[eventlog_id] WHERE [alarmlist].[active] = 1 AND [eventlog].[point_id] = " + point_id.ToString() + " AND [eventlog].[event_type_id] = " + alarm_type.ToString() + ";")[0];
            if (existingAlarm.Rows.Count > 0)
                dbWindWall.Request("UPDATE [skd].[alarmlist] SET [count] = " + ((int)existingAlarm.Rows[0]["count"] + 1).ToString() + " WHERE [id] = " + existingAlarm.Rows[0]["id"].ToString() + ";");
            else
            {
                long eventlog_id = long.Parse(dbWindWall.Request("SELECT IDENT_CURRENT (\'skd.eventlog\') AS [lastid];")[0].Rows[0]["lastid"].ToString());
                dbWindWall.Request("INSERT INTO [skd].[alarmlist] ([eventlog_id],[active],[count]) VALUES (" + eventlog_id.ToString() + ",1,0);");
            }
        }
        public static void UpdateHacImsKey(int controller_id, byte[] key)
        {
            dbWindWall.Request("UPDATE [skd].[controller] SET [ims_key] = 0x" + WW.ToString(key) + " WHERE [id] = " + controller_id.ToString() + ";");
        }
        public static void UpdateHacClientKey(int controller_id, byte[] key)
        {
            dbWindWall.Request("UPDATE [skd].[controller] SET [client_auth_key] = 0x" + WW.ToString(key) + " WHERE [id] = " + controller_id.ToString() + ";");
        }
        public static void UpdateHacProgram(short program_id, byte program_on_hac)
        {
            dbWindWall.Request("UPDATE [skd].[program] SET [program_id_on_hac] = " + program_on_hac.ToString() + " WHERE [id] = " + program_id.ToString() + ";");
        }
        public static void ClearExpiredCardholders()
        {
            dbWindWall.Request("DELETE FROM [skd].[cardholder] WHERE [access_type_id] > 1  AND [active_to] < Convert(datetime, \'"
                + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:sss") + "\', 21) AND [delete_on_expire] = 1;");
        }
        public static void ClearHacPoints(int controller_id)
        {
            dbWindWall.Request("DELETE FROM [skd].[hac_point] WHERE [controller_id] = " + controller_id.ToString() + ";");
        }
        public static void ClearHacRegular(int controller_id)
        {
            dbWindWall.Request("DELETE FROM [skd].[hac_mode_regular] WHERE [controller_id] = " + controller_id + ";");
        }
        public static void ClearHacSpecial(int controller_id)
        {
            dbWindWall.Request("DELETE FROM [skd].[hac_mode_special] WHERE [controller_id] = " + controller_id + ";");
        }
        public static void ClearHacLevels(int controller_id)
        {
            dbWindWall.Request("DELETE FROM [skd].[hac_level] WHERE [controller_id] = " + controller_id.ToString() + ";");
        }
        public static void AddHacPoint(int controller_id, int point_id, byte point_on_hac)
        {
            dbWindWall.Request("INSERT INTO [skd].[hac_point] ([controller_id],[point_id],[point_on_hac]) VALUES ("
                    + controller_id.ToString() + "," + point_id.ToString() + "," + point_on_hac + ");");
        }        
        public static void AddHacReqular(int controller_id, byte regular_id, byte regular_on_hac)
        {
            dbWindWall.Request("INSERT INTO [skd].[hac_mode_regular] ([controller_id],[regular_id],[regular_on_hac]) VALUES ("
                    + controller_id.ToString() + "," + regular_id.ToString() + "," + regular_on_hac.ToString() + ");");
        }        
        public static void AddHacSpecial(int controller_id, byte special_id, byte special_on_hac)
        {
            dbWindWall.Request($@"INSERT INTO [skd].[hac_mode_special] ([controller_id],[special_id],[special_on_hac])
                                    VALUES ({controller_id},{special_id},{special_on_hac});");
        }        
        public static void AddHacLevel(int controller_id, short level_id, short level_on_hac)
        {
            dbWindWall.Request("INSERT INTO [skd].[hac_level] ([controller_id],[level_id],[level_on_hac]) VALUES ("
                        + controller_id.ToString() + "," + level_id.ToString() + "," + level_on_hac.ToString() + ");");
        }        

        public static DataRow GetOperatorByCredentials(string login, string pass)
        {
            DataTable operators = dbWindWall.Request("SELECT [operator].*, [operator_group].[access] FROM [skd].[operator] LEFT JOIN [skd].[operator_group] ON [operator].[operator_group_id] = [operator_group].[id] WHERE [login] = '"
                + login + "' AND [password] = " + pass + ";")[0];
            if (operators.Rows.Count == 0) return null;
            return operators.Rows[0];
        }
        public static DataRow GetOperatorById(int operator_id)
        {
            List<DataTable> operators = dbWindWall.Request("SELECT * FROM [skd].[operator] WHERE [id] = " + operator_id.ToString() + ";");
            if (operators == null || operators.Count == 0 || operators[0] == null || operators[0].Rows.Count == 0) return null;
            return operators[0].Rows[0];
        }
        public static DataRow GetAlarmById(short alarm_id)
        {
            DataTable alarms = dbWindWall.Request("SELECT [alarmlist].[operator_id] AS [operator],[alarmlist].[conclusion]"
                + "\r\n\t,[eventlog].[point_id],[eventlog].[controller_id]"
                + "\r\nFROM [skd].[alarmlist]"
                + "\r\n\tLEFT JOIN [skd].[eventlog] ON [eventlog].[id] = [alarmlist].[eventlog_id]"
                + "\r\n\tWHERE [alarmlist].[id] = " + alarm_id.ToString() + ";")[0];
            if (alarms.Rows.Count == 0) return null;
            return alarms.Rows[0];
        }
        public static DataRow GetControllerByHacId(byte[] hacId)
        {
            DataTable dt = dbWindWall.Request("SELECT * FROM [skd].[controller] WHERE [hac_id] = 0x" + WW.ToString(hacId) + ";")[0];
            if (dt.Rows.Count == 0) return null;
            return dt.Rows[0];
        }
        public static DataRow GetControllerByIp(string ip)
        {
            string[] ipStr = ip.Split('.');
            byte[] ipBytes = new byte[] { byte.Parse(ipStr[0]), byte.Parse(ipStr[1]), byte.Parse(ipStr[2]), byte.Parse(ipStr[3]) };
            DataTable dt = dbWindWall.Request("SELECT * FROM [skd].[controller] WHERE [expected_ip] = 0x" + WW.ToString(ipBytes) + ";")[0];
            if (dt.Rows.Count == 0) return null;
            return dt.Rows[0];
        }
        public static DataRow GetInterfaceById(int interface_id)
        {
            return dbWindWall.Request("SELECT [interface].[name] AS [interface_name],[point].*, [controller].[id] AS [controller_id],"
                + "\r\n[chain].[number] AS [bus], [interface].[number] AS [ims], [hac_point].[point_on_hac] FROM [skd].[point]"
                + "\r\n\tRIGHT JOIN [skd].[interface] ON [point].[id] = [interface].[point_id]"
                + "\r\n\tLEFT JOIN [skd].[chain] ON [chain].[id] = [interface].[chain_id]"
                + "\r\n\tLEFT JOIN [skd].[controller] ON [controller].[id] = [chain].[controller_id]"
                + "\r\n\tLEFT JOIN [skd].[hac_point] ON [point].[id] = [hac_point].[point_id]"
                + "\r\nWHERE [interface].[id] = " + interface_id.ToString() + ";")[0].Rows[0];
        }
        public static DataRow GetInterfaceByPoint(int controller, byte point)
        {
            return dbWindWall.Request("SELECT [interface].[id] AS [interface_id], [interface].[name] AS [interface_name],[controller].[hac_id],[hac_point].[point_on_hac],[point].* FROM [skd].[point]"
                + "\r\n\tLEFT JOIN [skd].[interface] ON [point].[id] = [interface].[point_id]"
                + "\r\n\tLEFT JOIN [skd].[chain] ON [chain].[id] = [interface].[chain_id]"
                + "\r\n\tLEFT JOIN [skd].[controller] ON [controller].[id] = [chain].[controller_id]"
                + "\r\n\tLEFT JOIN [skd].[hac_point] ON [point].[id] = [hac_point].[point_id]"
                + "\r\nWHERE [chain].[controller_id] = " + controller.ToString()
                + "\r\n\tAND [hac_point].[point_on_hac] = " + point.ToString() + ";")[0].Rows[0];

        }
        public static DataRow GetPointById(int point_id)
        {
            DataTable dt = dbWindWall.Request("SELECT [chain].[controller_id],[controller].[hac_id],[interface].[id] AS [interface_id], [interface].[name] AS [interface_name],[hac_point].[point_on_hac],[point].* FROM [skd].[point]"
                + "\r\n\tLEFT JOIN [skd].[interface] ON [point].[id] = [interface].[point_id]"
                + "\r\n\tLEFT JOIN [skd].[chain] ON [chain].[id] = [interface].[chain_id]"
                + "\r\n\tLEFT JOIN [skd].[controller] ON [controller].[id] = [chain].[controller_id]"
                + "\r\n\tLEFT JOIN [skd].[hac_point] ON [point].[id] = [hac_point].[point_id]"
                + "\r\nWHERE [point].[id] = " + point_id.ToString() + ";")[0];
            if (dt.Rows.Count == 0) return null;
            else return dt.Rows[0];
        }
        public static DataRow GetPointByInterface(int controller, byte bus, byte ims)
        {
            DataTable dt = dbWindWall.Request("SELECT [interface].[id] AS [interface_id], [interface].[name] AS [interface_name], [point].* FROM [skd].[interface]"
                + "\r\n\tLEFT JOIN [skd].[point] ON [point].[id] = [interface].[point_id]"
                + "\r\n\tLEFT JOIN [skd].[chain] ON [chain].[id] = [interface].[chain_id]"
                + "\r\nWHERE [chain].[controller_id] = " + controller.ToString()
                + "\r\n\tAND [chain].[number] = " + bus.ToString()
                + "\r\n\tAND [interface].[number] = " + ims.ToString() + ";")[0];
            if (dt.Rows.Count == 0) return null;
            else return dt.Rows[0];            
        }
        public static DataRow GetCardholderByCardnumber(ulong card, bool only_active = true)
        {
            DataTable cardholders = dbWindWall.Request("SELECT * FROM [skd].[cardholder] WHERE [cardnumber] = " + card.ToString()
                + (only_active ? " AND [blocked] = 0;" : ";"))[0];
            if (cardholders.Rows.Count == 0) return null;
            return cardholders.Rows[0];
        }

        public static DataTable GetSettings()
        {
            return dbWindWall.Request("SELECT *  FROM [AspectSKD].[skd].[settings]")[0];
        }
        public static DataTable GetControllers()
        {
            return dbWindWall.Request("SELECT * FROM [skd].[controller];")[0];
        }
        public static DataTable GetPointsOnHacByControllerId(int controller_id)
        {
            return dbWindWall.Request("SELECT * FROM [skd].[hac_point]"
                + "\r\n\tWHERE [controller_id] = " + controller_id.ToString() + ";")[0];
        }
        public static DataTable GetPointsByControllerId(int controllerId = 0) {
            string controllerCondition = controllerId == 0 ? string.Empty : $"AND [chain].[controller_id] = {controllerId}";
            string queryString = $@"SELECT DISTINCT [chain].[controller_id], [hac_point].[point_on_hac], [point].*,
                    [interface].[number] AS [ims_num], [chain].[number] AS [chain_num]
                FROM [skd].[point]
                    LEFT JOIN [skd].[interface] ON [point].[id] = [interface].[point_id]
                    LEFT JOIN [skd].[chain] ON [interface].[chain_id] = [chain].[id]
                    LEFT JOIN [skd].[hac_point] ON [hac_point].[point_id] = [point].[id]
                WHERE [interface].[id] IS NOT NULL {controllerCondition}
                ORDER BY [chain].[controller_id] ASC, [point].[id] ASC;";
            return dbWindWall.Request(queryString)[0];
        }
        public static DataTable GetControllersByOpeartorId(short operator_id)
        {
            return dbWindWall.Request("SELECT [controller].* FROM [skd].[controller]"
                + "\r\n\tLEFT JOIN [skd].[permitted_object] ON [permitted_object].[place_id] = [controller].[place_id]"
                + "\r\n\tWHERE [permitted_object].[operator_id] = " + operator_id.ToString() + ";")[0];
        }
        
        public static DataTable GetZonesByPointId(int point_id)
        {
            return dbWindWall.Request("SELECT [point_group].*, [point_group_to_point].[invert_direction]"
                + "\r\n\tFROM [skd].[point_group_to_point]"
                + "\r\n\t LEFT JOIN [skd].[point_group] ON [point_group].[id] = [point_group_to_point].[point_group_id]"
                + "\r\n\tWHERE [point_group].[zone] = 1 AND [point_group_to_point].[point_id] = " + point_id.ToString() + ";")[0];
        }
        public static DataTable GetRegularsByControllerId(int controller_id = 0) {
            string controllerFilter = controller_id == 0 ? string.Empty : $"AND [chain].[controller_id] = {controller_id}";
            string queryString = $@"SELECT DISTINCT [period_regular].[id], [period_regular].[name], [active_from], [active_to],
                    [mon_from], [mon_to],[tue_from], [tue_to],[wed_from], [wed_to], [thu_from],
                    [thu_to],[fri_from], [fri_to],[sat_from], [sat_to], [sun_from], [sun_to]
                FROM [skd].[interface]
                    LEFT JOIN [skd].[chain] ON [chain].[id] = [interface].[chain_id]
                    LEFT JOIN [skd].[point_group_to_point] ON [point_group_to_point].[point_id] = [interface].[point_id]
                    LEFT JOIN [skd].[access_level_to_point] ON [access_level_to_point].[point_group_id] = [point_group_to_point].[point_group_id]
                    LEFT JOIN [skd].[access_level] ON [access_level].[id] = [access_level_to_point].[access_level_id]
                    LEFT JOIN [skd].[period_regular] ON [period_regular].[id] = [access_level].[regular_id]
                WHERE [access_level].[regular_id] IS NOT NULL {controllerFilter}
                UNION
                SELECT DISTINCT [period_regular].[id], [period_regular].[name], [active_from], [active_to],
                    [mon_from], [mon_to],[tue_from], [tue_to],[wed_from], [wed_to], [thu_from],
                    [thu_to],[fri_from], [fri_to],[sat_from], [sat_to], [sun_from], [sun_to]
                FROM [skd].[interface]
                    LEFT JOIN [skd].[chain] ON [chain].[id] = [interface].[chain_id]
                    LEFT JOIN [skd].[access_level_to_point] ON [access_level_to_point].[point_id] = [interface].[point_id]
                    LEFT JOIN [skd].[access_level] ON [access_level].[id] = [access_level_to_point].[access_level_id]
                    LEFT JOIN [skd].[period_regular] ON [period_regular].[id] = [access_level].[regular_id]
                WHERE [access_level].[regular_id] IS NOT NULL {controllerFilter}
                ORDER BY [period_regular].[id] ASC;";
            return dbWindWall.Request(queryString)[0];
        }
        public static DataTable GetSpecialsByControllerId(int controller_id = 0)
        {
            string controllerFilter = controller_id == 0 ? string.Empty : $"AND [chain].[controller_id] = {controller_id}";
            string queryString = $@"SELECT DISTINCT [period_special].[id], [period_special].[name], [active_from], [active_to]
                FROM [skd].[interface]
                    LEFT JOIN [skd].[chain] ON [chain].[id] = [interface].[chain_id]
                    LEFT JOIN [skd].[point_group_to_point] ON [point_group_to_point].[point_id] = [interface].[point_id]
                    LEFT JOIN [skd].[access_level_to_point] ON [access_level_to_point].[point_group_id] = [point_group_to_point].[point_group_id]
                    LEFT JOIN [skd].[access_level_to_special] ON [access_level_to_special].[access_level_id] = [access_level_to_point].[access_level_id]
                    LEFT JOIN [skd].[period_special] ON [period_special].[id] = [access_level_to_special].[special_id]
                WHERE [access_level_to_special].[special_id] IS NOT NULL {controllerFilter}                
                UNION
                SELECT DISTINCT [period_special].[id], [period_special].[name], [active_from], [active_to]
                FROM [skd].[interface]
                    LEFT JOIN [skd].[chain] ON [chain].[id] = [interface].[chain_id]
                    LEFT JOIN [skd].[access_level_to_point] ON [access_level_to_point].[point_id] = [interface].[point_id]
                    LEFT JOIN [skd].[access_level_to_special] ON[access_level_to_special].[access_level_id] = [access_level_to_point].[access_level_id]
                    LEFT JOIN [skd].[period_special] ON[period_special].[id] = [access_level_to_special].[special_id]
                WHERE [access_level_to_special].[special_id] IS NOT NULL {controllerFilter}                
                ORDER BY [period_special].[id] ASC;";
            return dbWindWall.Request(queryString)[0];
        }
        public static DataTable GetSpecialsByControllerLevelId(int controller_id, int access_level_id)
        {
            return dbWindWall.Request("SELECT DISTINCT [access_level_to_point].[access_level_id],[access_level_to_special].[special_id], [hac_mode_special].[special_on_hac], [active_from], [active_to]"
                + "\r\n\tFROM [skd].[point_group_to_point]"
                + "\r\n\tLEFT JOIN [skd].[hac_point] ON [point_group_to_point].[point_id] = [hac_point].[point_id]"
                + "\r\n\tLEFT JOIN [skd].[access_level_to_point] ON [access_level_to_point].[point_group_id] = [point_group_to_point].[point_group_id]"
                + "\r\n\tLEFT JOIN [skd].[access_level_to_special] ON [access_level_to_special].[access_level_id] = [access_level_to_point].[access_level_id]"
                + "\r\n\tLEFT JOIN [skd].[period_special] ON [period_special].[id] = [access_level_to_special].[special_id]"
                + "\r\n\tLEFT JOIN [skd].[hac_mode_special] ON [hac_mode_special].[special_id] = [period_special].[id]"
                + (controller_id == 0 ? "" : "\r\n\tWHERE [hac_point].[controller_id] = " + controller_id.ToString())
                + (access_level_id == 0 ? "" : "\r\n\tAND [access_level_to_point].[access_level_id] = " + access_level_id.ToString())
                + "\r\n\t\tAND [access_level_to_special].[special_id] IS NOT NULL"
                + "\r\n\tUNION"
                + "\r\n\tSELECT DISTINCT [access_level_to_point].[access_level_id], [access_level_to_special].[special_id], [hac_mode_special].[special_on_hac], [active_from], [active_to]"
                + "\r\n\tFROM [skd].[hac_point]"
                + "\r\n\tLEFT JOIN [skd].[access_level_to_point]  ON [access_level_to_point].[point_id] = [hac_point].[point_id]"
                + "\r\n\tLEFT JOIN [skd].[access_level_to_special] ON [access_level_to_special].[access_level_id] = [access_level_to_point].[access_level_id]"
                + "\r\n\tLEFT JOIN [skd].[period_special] ON [period_special].[id] = [access_level_to_special].[special_id]"
                + "\r\n\tLEFT JOIN [skd].[hac_mode_special] ON [hac_mode_special].[special_id] = [period_special].[id]"
                + (controller_id == 0 ? "" : "\r\n\tWHERE [hac_point].[controller_id] = " + controller_id.ToString())
                + (access_level_id == 0 ? "" : "\r\n\tAND [access_level_to_point].[access_level_id] = " + access_level_id.ToString())
                + "\r\n\t\tAND [access_level_to_special].[special_id] IS NOT NULL"
                + "\r\n\tORDER BY [access_level_to_point].[access_level_id] ASC, [access_level_to_special].[special_id] ASC;")[0];
        }
        public static DataTable GetLevelsByControllerId(int controller_id = 0)
        {
            return dbWindWall.Request("SELECT [access_level_to_point].[access_level_id], [access_level].[guard], [hac_point].[point_id], [hac_point].[point_on_hac], [access_level].[regular_id], [hac_mode_regular].[regular_on_hac],"
                + "\r\n\t[mon_from], [mon_to],[tue_from], [tue_to],[wed_from], [wed_to], [thu_from], [thu_to],[fri_from], [fri_to],[sat_from], [sat_to], [sun_from], [sun_to]"
                + "\r\n\tFROM [skd].[point_group_to_point]"
                + "\r\n\t\tLEFT JOIN [skd].[hac_point] ON [point_group_to_point].[point_id] = [hac_point].[point_id]"
                + "\r\n\t\tRIGHT JOIN [skd].[access_level_to_point] ON [access_level_to_point].[point_group_id] = [point_group_to_point].[point_group_id]"
                + "\r\n\t\tLEFT JOIN [skd].[access_level] ON [access_level].[id] = [access_level_to_point].[access_level_id]"
                + "\r\n\t\tLEFT JOIN [skd].[period_regular] ON [period_regular].[id] = [access_level].[regular_id]"
                + "\r\n\t\tLEFT JOIN [skd].[hac_mode_regular] ON [hac_mode_regular].[regular_id] = [period_regular].[id]"
                + (controller_id == 0 ? "" : "\r\n\tWHERE [hac_point].[controller_id] = " + controller_id.ToString())
                + "\r\nUNION"
                + "\r\nSELECT [access_level_to_point].[access_level_id], [access_level].[guard], [hac_point].[point_id], [hac_point].[point_on_hac], [access_level].[regular_id], [hac_mode_regular].[regular_on_hac],"
                + "\r\n\t[mon_from], [mon_to],[tue_from], [tue_to],[wed_from], [wed_to], [thu_from], [thu_to],[fri_from], [fri_to],[sat_from], [sat_to], [sun_from], [sun_to]"
                + "\r\n\tFROM [skd].[hac_point]"
                + "\r\n\t\tRIGHT JOIN [skd].[access_level_to_point]  ON [access_level_to_point].[point_id] = [hac_point].[point_id]"
                + "\r\n\t\tLEFT JOIN [skd].[access_level] ON [access_level].[id] = [access_level_to_point].[access_level_id]"
                + "\r\n\t\tLEFT JOIN [skd].[period_regular] ON [period_regular].[id] = [access_level].[regular_id]"
                + "\r\n\t\tLEFT JOIN [skd].[hac_mode_regular] ON [hac_mode_regular].[regular_id] = [period_regular].[id]"
                + (controller_id == 0 ? "" : "\r\n\tWHERE [hac_point].[controller_id] = " + controller_id.ToString())
                + "\r\n\tORDER BY [access_level_to_point].[access_level_id] ASC, [hac_point].[point_id] ASC; ")[0];
        }        
        public static DataTable GetLevelsForController(int controllerId) {
            string queryString = $@"SELECT DISTINCT [access_level].[id], [access_level].[name], [access_level].[guard],
                    [access_level].[regular_id], [hac_mode_regular].[regular_on_hac]
                FROM [skd].[access_level]
                    LEFT JOIN [skd].[access_level_to_point] ON [access_level_to_point].[access_level_id] = [access_level].[id]
                    LEFT JOIN [skd].[hac_point] ON [hac_point].[point_id] = [access_level_to_point].[point_id]
                    LEFT JOIN [skd].[hac_mode_regular] ON [hac_mode_regular].[regular_id] = [access_level].[regular_id]                    
                WHERE [hac_point].[controller_id] = {controllerId}
                UNION
                SELECT DISTINCT [access_level].[id], [access_level].[name], [access_level].[guard],
                    [access_level].[regular_id], [hac_mode_regular].[regular_on_hac]
                FROM [skd].[access_level]
                    LEFT JOIN [skd].[access_level_to_point] ON [access_level_to_point].[access_level_id] = [access_level].[id]
                    LEFT JOIN [skd].[point_group_to_point] ON [point_group_to_point].[point_group_id] = [access_level_to_point].[point_group_id]
                    LEFT JOIN [skd].[hac_point] ON [hac_point].[point_id] = [point_group_to_point].[point_id]
                    LEFT JOIN [skd].[hac_mode_regular] ON [hac_mode_regular].[regular_id] = [access_level].[regular_id]
                WHERE [hac_point].[controller_id] = {controllerId}
                ORDER BY [access_level].[id] ASC;";
            return dbWindWall.Request(queryString)[0];
        }
        public static DataTable GetPointsOfLevelsForController(int controllerId) {
            string queryString = $@"SELECT DISTINCT [access_level_to_point].[access_level_id], [hac_point].[point_id] AS [id], [hac_point].[point_on_hac]
                FROM [skd].[hac_point]
                    LEFT JOIN [skd].[access_level_to_point] ON [access_level_to_point].[point_id] = [hac_point].[point_id]
                WHERE [hac_point].[controller_id] = {controllerId} AND [access_level_to_point].[access_level_id] IS NOT NULL
                UNION
                SELECT DISTINCT [access_level_to_point].[access_level_id], [hac_point].[point_id] AS [id], [hac_point].[point_on_hac]
                FROM [skd].[hac_point]
                    LEFT JOIN [skd].[point_group_to_point] ON [point_group_to_point].[point_id] = [hac_point].[point_id]
                    LEFT JOIN [skd].[access_level_to_point] ON [access_level_to_point].[point_group_id] = [point_group_to_point].[point_group_id]
                WHERE [hac_point].[controller_id] = {controllerId} AND [access_level_to_point].[access_level_id] IS NOT NULL
                ORDER BY [access_level_to_point].[access_level_id] ASC;";            
            return dbWindWall.Request(queryString)[0];
        }
        public static DataTable GetSpecialsOfLevelsForController(int controllerId) {
            string queryString = $@"SELECT DISTINCT [access_level_to_special].[access_level_id],
                    [hac_mode_special].[special_id] AS [id],
                    [hac_mode_special].[special_on_hac] AS [mode_on_hac]
                FROM [skd].[hac_mode_special]
                    LEFT JOIN [skd].[access_level_to_special] ON [access_level_to_special].[special_id] = [hac_mode_special].[special_id]
                WHERE [hac_mode_special].[controller_id] = {controllerId} AND [access_level_to_special].[access_level_id] IS NOT NULL
                ORDER BY [access_level_to_special].[access_level_id] ASC;";
            return dbWindWall.Request(queryString)[0];
        }
        public static DataTable GetLevelsWithGroupsByControllerId(int _controllerId) {            
            string queryString = $@"SELECT [access_level].[id], [access_level].[name], [access_level].[regular_id],
                    [access_level].[guard], [hac_level].[level_on_hac], [access_group_to_level].[access_group_id]
                FROM [skd].[access_level]
	                LEFT JOIN [skd].[hac_level] ON [hac_level].[level_id] = [access_level].[id]
	                RIGHT JOIN [skd].[access_group_to_level] ON [access_group_to_level].[access_level_id] = [access_level].[id] 
                WHERE [hac_level].[controller_id] = {_controllerId}
                ORDER BY [access_group_to_level].[access_group_id] ASC, [hac_level].[id] ASC;";
            return dbWindWall.Request(queryString)[0];
        }
        public static DataTable GetCardholderLevelsByControllerId(int controller_id, int cardholder_id = 0) {
            return dbWindWall.Request("SELECT DISTINCT [cardholder].*, [hac_level].[controller_id],[hac_level].[level_id],[hac_level].[level_on_hac]"
                + "\r\nFROM [skd].[cardholder]"
                + "\r\nLEFT JOIN [skd].[access_group_to_level] ON [access_group_to_level].[access_group_id] = [cardholder].[access_group_id]"
                + "\r\nLEFT JOIN [skd].[hac_level] ON [hac_level].[level_id] = [access_group_to_level].[access_level_id]"
                + "\r\nWHERE [hac_level].[controller_id] = " + controller_id.ToString()
                + (cardholder_id == 0 ? "" : "\r\n\tAND [cardholder].[id] = " + cardholder_id.ToString())
                + "\r\nORDER BY [cardholder].[id] ASC, [hac_level].[level_on_hac] ASC;")[0];
        }
        public static DataTable GetCardholdersById(int cardholder_id = 0, bool only_active = false) {
            string nonBlockedCondition = only_active ? "AND [blocked] = 0" : string.Empty;
            string idFilter = cardholder_id != 0 ? $"AND [id] = {cardholder_id}" : string.Empty;
            string queryString = $@"SELECT * FROM [skd].[cardholder] WHERE [cardnumber] IS NOT NULL {nonBlockedCondition} {idFilter}";
            return dbWindWall.Request(queryString)[0];
        }
        
        
        public static DataTable GetReactionsByProgramIdOnHac(int controller_id,byte program_id_on_hac)
        {
            return dbWindWall.Request("SELECT [reaction].*,[event_type].[name] AS [event_type_name],[event_type].[server_to_hac],[program_reaction].[program_id],"
                + "[program].[name] AS [program_name],[program].[program_id_on_hac],[program].[server_scope], [controller].[hac_id]"
                + "\r\n\tFROM [skd].[reaction]"
                + "\r\n\tLEFT JOIN [skd].[event_type] ON [reaction].[event_type_id] = [event_type].[id]"
                + "\r\n\tLEFT JOIN [skd].[program_reaction] ON [program_reaction].[reaction_id] = [reaction].[id]"
                + "\r\n\tLEFT JOIN [skd].[program] ON [program].[id] = [program_reaction].[program_id]"
                + "\r\n\tLEFT JOIN [skd].[event] ON [program].[trigger_event_id] = [event].[id]"
                + "\r\n\tLEFT JOIN [skd].[controller] ON [reaction].[controller_id] = [controller].[id]"
                + "\r\n\tWHERE [event].[controller_id] = " + controller_id.ToString()
                + "\r\n\t\tAND [program].[program_id_on_hac] = " + program_id_on_hac.ToString()
                + "\r\n\tORDER BY [program_reaction].[program_id] ASC, [program_reaction].[position] ASC")[0];
        }
        public static DataTable GetProgramsForController(int controllerId) {
            string queryString = $@"SELECT [program].[id], [program].[name], [event].[controller_id], [trigger_event_id], [event].[event_type_id],
                    [hac_mode_regular].[regular_id], [hac_mode_regular].[regular_on_hac], [conditions], [active], [server_scope]
                FROM [skd].[program]
	                LEFT JOIN [skd].[event] ON [event].[id] = [program].[trigger_event_id]
	                LEFT JOIN [skd].[hac_mode_regular] ON [hac_mode_regular].[regular_id] = [program].[period_id]
                WHERE [active] = 1 AND [event].[controller_id] = {controllerId};";
            return dbWindWall.Request(queryString)[0];
        }
        public static DataTable GetReactionsForController(int controllerId) {
            string queryString = $@"SELECT [reaction].[id], [program_reaction].[program_id], [reaction].[controller_id], [reaction].[event_type_id],
	                [reaction].[data], [reaction].[source_id], [hac_point].[point_on_hac], [reaction].[delay]
                FROM [skd].[reaction]
	                LEFT JOIN [skd].[program_reaction] ON [reaction].[id] = [program_reaction].[reaction_id]
	                LEFT JOIN [skd].[hac_point] ON [hac_point].[point_id] = [reaction].[source_id]
                WHERE [reaction].[controller_id] = {controllerId};";
            return dbWindWall.Request(queryString)[0];
        }
        
    }
}
