using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace WWCoreLib.DataStructures {
    public class WWTrigger : IDataStructure {
        public int StructSize { get; } = 2;
        public short Id { get; set; }
        public string Name { get; set; }
        public WWPurpose EventType { get; set; }
        public short ControllerId { get; set; }

        public WWTrigger() {
        }

        public WWTrigger(DataRow row) {
            Id = (short)WW.GetValue(row, "id", (short)0);
            Name = WW.GetValue(row, "name", string.Empty).ToString();
            EventType = (WWPurpose)Convert.ToUInt16(WW.GetValue(row, "event_type_id", WWPurpose.EventHacStatus));
            ControllerId = (short)WW.GetValue(row, "controller_id", (short)0);
        }

        public byte[] ToBytes() {
            return BitConverter.GetBytes((ushort)EventType);
        }

        
    }
}
