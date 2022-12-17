namespace WWCoreLib
{
    /// <summary>
    /// Enumerates possible types of log records.
    /// </summary>
    public enum InfoMessageLevel { Debug = 0, Notification = 1, Warning = 2, Error = 3, Critical = 4 }

    /// <summary>
    /// Represents a log record.
    /// </summary>
    public class WWInfo
    {
        /// <summary>
        /// Type of the log recard defining level of urgency.
        /// </summary>
        public InfoMessageLevel Level { get; }

        /// <summary>
        /// Text of the log record.
        /// </summary>
        public string Message { get; }

        /// <summary>
        /// Standard constructor.
        /// </summary>
        /// <param name="lvl">Type of the log record.</param>
        /// <param name="msg">Text of the log record.</param>
        public WWInfo (InfoMessageLevel lvl,string msg)
        {
            Level = lvl;
            Message = msg;
        }
    }
}
