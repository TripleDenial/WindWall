using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;

namespace WWCoreLib
{
    /// <summary>
    /// Enumerates possible sources of events
    /// </summary>
    public enum WWEventSource { Server = 0, Hac = 1, Client = 2, Ims = 3, Point = 4 }

    /// <summary>
    /// Represents and event object which is a unit of exchange between server and client.
    /// Contains data, type and inforamtion about sender along with attached test messages.
    /// </summary>
    [Serializable]    
    public class WWEvent
    {
        #region Properties

        /// <summary>
        /// Local date and time when event has occured.
        /// </summary>
        public DateTime Time { get; }

        /// <summary>
        /// Type of event source. Server by default.
        /// </summary>
        public WWEventSource Sender { get; set; } = WWEventSource.Server;

        /// <summary>
        /// Type of event based on UInt16
        /// </summary>
        public WWPurpose Type { get; set; }

        /// <summary>
        /// Attached short message
        /// </summary>
        public string MessageShort { get; set; } = "";

        /// <summary>
        /// Message containing detailed information about the event.
        /// </summary>
        public string MessageLong { get; set; } = "";

        /// <summary>
        /// Represents the ID of operator or any other entity responsible for this event.
        /// </summary>
        public int OperatorId { get; set; } = 0;

        /// <summary>
        /// Payload of event
        /// </summary>
        public object Data { get; set; } = null;

        /// <summary>
        /// A connection associated with this event.
        /// </summary>
        public WWConnection SourceConnection { get { return sourceConnection; } set { sourceConnection = value; } }

        [NonSerialized]
        private WWConnection sourceConnection = null;

        #endregion


        /// <summary>
        /// Standart constructor setting event occurrence time.
        /// </summary>
        public WWEvent()
        {
            Time = DateTime.Now;
        }

        /// <summary>
        /// Copy constructor.
        /// </summary>
        /// <param name="ev"></param>
        public WWEvent(WWEvent ev)
        {
            Time = ev.Time;
            Sender = ev.Sender;
            Type = ev.Type;
            MessageShort = ev.MessageShort;
            MessageLong = ev.MessageLong;
            OperatorId = ev.OperatorId;
            Data = ev.Data;
        }
  
        /// <summary>
        /// Deserialization constructor.
        /// </summary>
        /// <param name="context"></param>
        [OnDeserialized()]
        internal void OnDeserializedMethod(StreamingContext context)
        {
            sourceConnection = null;
        }

        /// <summary>
        /// Overrides standart ToStrin method. Use only if Data property is Dictionary<string, object> type.
        /// </summary>
        /// <returns>String containing data of event.</returns>
        public override string ToString()
        {
            return ToString(false,false);
        }

        /// <summary>
        /// String representation of this event. Use only if Data property is Dictionary<string, object> type.
        /// </summary>
        /// <param name="only_data">Set FALSE if type type and source information should be included. </param>
        /// <param name="expand">Set TRUE if dictonary should be in expanded form.</param>
        /// <returns>String containing data of event.</returns>
        public string ToString(bool only_data, bool expand)
        {
            Dictionary<string, object> dict = (Dictionary<string, object>)Data;
            StringBuilder str = new StringBuilder();
            if(!only_data)                                      // include header information
                str.Append("Type: ").Append(Type.ToString()).Append(". From: ")
                    .Append(sourceConnection?.RemoteName.ToString() ?? "");
            if (dict != null && dict.Keys.Count > 0)
                if (expand)                                     // include expanded form of the dictionary
                    WW.DictionaryToString(dict, str);            
                else                                            // include short form of the dictionary
                {
                    bool empty = true;
                    foreach (string key in dict.Keys)
                    {
                        if(dict[key].GetType().Name == "Byte[]" && ((byte[])dict[key]).Length > 256)
                            str.Append(empty ? " [" : "|").Append("[" + ((byte[])dict[key]).Length.ToString() + "b]");
                        else str.Append(empty ? " [" : "|").Append(dict[key].ToString());                        
                        empty = false;
                    }
                    if (!empty) str.Append("]");                    
                }
            str.Append("\r\n");
            return str.ToString();
        }
      
    }
}
