using System;
using System.Text;
using System.IO;

namespace WWCoreLib
{
    public enum LogLevel { Base = 10, Debug = 5, FullDebug = 1, CardDebug = 0 }
    
    /// <summary>
    /// Delegate used receive live messages from WWLogger
    /// </summary>
    /// <param name="msg">Text of message.</param>
    /// <param name="st">Text representing detailed information.</param>
    /// <param name="data">Attached object.</param>
    public delegate void LiveReport(string msg, string st, object data = null);    

    /// <summary>
    /// Provides logging functionality.
    /// </summary>
    public class WWLogger
    {
        #region Static-stuff

        /// <summary>
        /// Method used to send live messages. 
        /// </summary>
        public static LiveReport ReportLive { get; set; } = null;

        /// <summary>
        /// Logging level defines wat kind of events will be written into log file.
        /// </summary>
        public static LogLevel Level { get; set; } = LogLevel.Base;

        /// <summary>
        /// Path to log file.
        /// </summary>
        public static string LogFilePath { get; set; } = "";

        /// <summary>
        /// Path to XML log file.
        /// </summary>
        public static string XmlFilePath { get; set; } = "";

        /// <summary>
        /// Connector used for interaction with database.
        /// </summary>
        public static SqlConnector DbConnector { get; set; } = null;

        /// <summary>
        /// Performs logging into log-file.
        /// </summary>
        /// <param name="_sender">Object that has initiated logging.</param>
        /// <param name="_msg">Text message to log.</param>
        /// <param name="_st">Detailed information in text form.</param>
        /// <param name="_msgLevel">Defines level of the message.</param>
        public static void LogThis(object _sender, string _msg, string _st = "", LogLevel _msgLevel = LogLevel.Base)
        {
            try
            {
                if (LogFilePath == "" || _msgLevel < Level) return;                
                using (StreamWriter file = new StreamWriter(LogFilePath, true, Encoding.UTF8)) 
                {
                    StringBuilder sb = new StringBuilder("[ ");
                    sb.Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")).Append(" ");
                    if (_sender.GetType().Name == "String")
                        sb.Append(_sender.ToString());
                    else
                        sb.Append(_sender.GetType().Name);
                    sb.Append(" ] ").Append(_msg);
                    if (_st.Length > 0) sb.Append("\r\n").Append(_st);
                    file.WriteLine(sb.ToString());                                      
                }
            }
            catch(Exception ex)
            {
                ex.Source = ex.Source;
            }            
        }

        #endregion

        #region Non-Static Properties

        public DateTime DateTimeOccured { get; set; } = DateTime.Now;
        public DateTime DateTimeRegistered { get; set; } = DateTime.Now;
        public UInt16 EventType { get; set; } = 0;
        public String Message { get; set; } = "";
        public String MessageDetailed { get; set; } = "";
        public UInt16 OperatorId { get; set; } = 0;
        public String OperatorName { get; set; } = "";
        public UInt16 PlaceId { get; set; } = 0;
        public String PlaceName { get; set; } = "";
        public int ControllerId { get; set; } = 0;
        public String ControllerName { get; set; } = "";
        public int PointId { get; set; } = 0;
        public String PointName { get; set; } = "";
        public byte PointState { get; set; } = 0;
        public UInt32 CardholderId { get; set; } = 0;
        public String FirstName { get; set; } = "";
        public String LastName { get; set; } = "";
        public String MiddleName { get; set; } = "";
        public UInt64 CardNumber { get; set; } = 0;
        public UInt16 ServiceId { get; set; } = 0;
        public String ServiceName { get; set; } = "";
        public UInt16 DepartmentId { get; set; } = 0;
        public String DepartmentName { get; set; } = "";

        #endregion
        
        /// <summary>
        /// Standart constructor.
        /// </summary>
        /// <param name="_event_type">Type of an event to log.</param>
        /// <param name="_message">Attached text message.</param>
        /// <param name="_messageDetailed">Detailed information in text form.</param>
        public WWLogger(UInt16 _event_type = 0, string _message = "", string _messageDetailed = "")
        {
            EventType = _event_type;
            Message = _message;
            MessageDetailed = _messageDetailed;
        }    
        
        /// <summary>
        /// Performs event logging into database.
        /// </summary>
        public void DbReport()
        {
            if (DbConnector == null) return;
            StringBuilder query = new StringBuilder("INSERT INTO [skd].[eventlog] ([event_type_id],[datetime_occured]");
            query.Append(",[message],[message_detailed],[operator_id],[operator_name],[place_id],[place_name],[controller_id]")
                .Append(",[controller_name],[point_id],[point_name],[cardholder_id],[firstname],[lastname],[middlename]")
                .Append(",[cardnumber],[service_id],[service_shortname],[department_id],[department_shortname])  VALUES (")                
                .Append(EventType.ToString())
                .Append(",Convert(datetime, \'").Append(DateTimeOccured.ToString("yyyy-MM-dd HH:mm:ss:sss")).Append("\', 21)")
                .Append(",").Append(Message == "" ? "NULL" : "\'" + Message + "\'")
                .Append(",").Append(MessageDetailed == "" ? "NULL" : "\'" + MessageDetailed + "\'")
                .Append(",").Append(OperatorId == 0 ? "NULL" : OperatorId.ToString())
                .Append(",").Append(OperatorName == "" ? "NULL" : "\'"+OperatorName+"\'")
                .Append(",").Append(PlaceId == 0 ? "NULL" : PlaceId.ToString())
                .Append(",").Append(PlaceName == "" ? "NULL" : "\'" + PlaceName + "\'")
                .Append(",").Append(ControllerId == 0 ? "NULL" : ControllerId.ToString())
                .Append(",").Append(ControllerName == "" ? "NULL" : "\'" + ControllerName + "\'")
                .Append(",").Append(PointId == 0 ? "NULL" : PointId.ToString())
                .Append(",").Append(PointName == "" ? "NULL" : "\'" + PointName + "\'")
                .Append(",").Append(CardholderId == 0 ? "NULL" : CardholderId.ToString())
                .Append(",").Append(FirstName == "" ? "NULL" : "\'" + FirstName + "\'")
                .Append(",").Append(LastName == "" ? "NULL" : "\'" + LastName + "\'")
                .Append(",").Append(MiddleName == "" ? "NULL" : "\'" + MiddleName + "\'")
                .Append(",").Append(CardNumber == 0 ? "NULL" : CardNumber.ToString())
                .Append(",").Append(ServiceId == 0 ? "NULL" : ServiceId.ToString())
                .Append(",").Append(ServiceName == "" ? "NULL" : "\'" + ServiceName + "\'")
                .Append(",").Append(DepartmentId == 0 ? "NULL" : DepartmentId.ToString())
                .Append(",").Append(DepartmentName == "" ? "NULL" : "\'" + DepartmentName + "\'")
                .Append(");");
            DbConnector.Request(query.ToString());
            LogToXml();
        }

        /// <summary>
        /// Performs event logging into XML-file.
        /// </summary>
        private void LogToXml()
        {
            try
            {
                if (XmlFilePath == "") return;
                bool new_file = !File.Exists(XmlFilePath);
                using (StreamWriter file = new StreamWriter(XmlFilePath, true, Encoding.UTF8))
                {
                    if (new_file) file.WriteLine("<?xml version=\"1.1\" encoding=\"UTF-8\"?>");
                    StringBuilder sb = new StringBuilder();
                    sb.Append("<record>");
                    sb.Append("<datetime_occured>").Append(DateTimeOccured.ToString("yyyy-MM-dd HH:mm:ss.sss")).Append("</datetime_occured>");
                    sb.Append("<datetime_registered>").Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.sss")).Append("</datetime_registered>");
                    sb.Append("<event_type_id>").Append(EventType.ToString()).Append("</event_type_id>");
                    sb.Append("<message>").Append(Message).Append("</message>");
                    sb.Append("<message_detailed>").Append(MessageDetailed).Append("</message_detailed>");
                    sb.Append("<operator_id>").Append(OperatorId.ToString()).Append("</operator_id>");
                    sb.Append("<operator_name>").Append(OperatorName).Append("</operator_name>");
                    sb.Append("<place_id>").Append(PlaceId.ToString()).Append("</place_id>");
                    sb.Append("<place_name>").Append(PlaceName).Append("</place_name>");
                    sb.Append("<controller_id>").Append(ControllerId.ToString()).Append("</controller_id>");
                    sb.Append("<controller_name>").Append(ControllerName).Append("</controller_name>");
                    sb.Append("<point_id>").Append(PointId.ToString()).Append("</point_id>");
                    sb.Append("<point_name>").Append(PointName).Append("</point_name>");
                    sb.Append("<point_state>").Append(PointState.ToString()).Append("</point_state>");
                    sb.Append("<cardholder_id>").Append(CardholderId.ToString()).Append("</cardholder_id>");
                    sb.Append("<firstname>").Append(FirstName).Append("</firstname>");
                    sb.Append("<lastname>").Append(LastName).Append("</lastname>");
                    sb.Append("<middlename>").Append(MiddleName).Append("</middlename>");
                    sb.Append("<cardnumber>").Append(CardNumber.ToString()).Append("</cardnumber>");
                    sb.Append("<service_id>").Append(ServiceId.ToString()).Append("</service_id>");
                    sb.Append("<service_shortname>").Append(ServiceName).Append("</service_shortname>");
                    sb.Append("<department_id>").Append(DepartmentId.ToString()).Append("</department_id>");
                    sb.Append("<department_shortname>").Append(DepartmentName).Append("</department_shortname>");
                    sb.Append("</record>");
                    file.WriteLine(sb.ToString());
                }
            }
            catch (Exception ex)
            {
                LogThis(this, ex.Message, ex.StackTrace);
            }
        }
    }
}
