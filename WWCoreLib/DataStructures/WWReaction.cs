using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WWCoreLib.DataStructures {
    public class WWReaction : IDataStructure {
        public int StructSize { get; } = 12;
        public short Id { get; set; }
        public int ControllerId { get; set; }
        public WWPurpose ActionType { get; set; }
        public uint ObjectId { get; set; }
        public uint ActionData { get; set; }
        public ushort Delay { get; set; }

        public WWReaction() {
        }

        public WWReaction(DataRow row) {
            Id = (short)WW.GetValue(row, "id", short.MinValue);
            ControllerId = (int)WW.GetValue(row, "controller_id", int.MinValue);
            ActionType = (WWPurpose)Convert.ToUInt16(WW.GetValue(row, "event_type_id", WWPurpose.EventHacStatus));
            WWLogger.LogThis(this, $"Basic stuff set for reaction {Id}", "", LogLevel.Debug);
            SetAction(row);
            WWLogger.LogThis(this, $"Action set for reaction {Id}", "", LogLevel.Debug);
            Delay = Convert.ToUInt16(WW.GetValue(row, "delay", 0));
            WWLogger.LogThis(this, $"Successfully created a reaction {Id}", "", LogLevel.Debug);
        }

        public byte[] ToBytes() {
            using (MemoryStream ms = new MemoryStream()) {
                ms.Write(BitConverter.GetBytes((ushort)ActionType), 0, 2);
                ms.Write(BitConverter.GetBytes(ObjectId), 0, 4);
                ms.Write(BitConverter.GetBytes(ActionData), 0, 4);
                ms.Write(BitConverter.GetBytes(Delay), 0, 2);
                return ms.ToArray();
            }
        }

        public void SetAction(DataRow row) {
            if (row is null) return; 
            Dictionary<string, string> parameters = WW.StringToDictionary(row["data"].ToString());
            switch (ActionType) {
                case WWPurpose.ControlHacPoint:
                    WWLogger.LogThis(this, $"Parsing object id for reaction {Id}", "", LogLevel.Debug);
                    ObjectId = Convert.ToUInt32(WW.GetValue(row, "point_on_hac", byte.MinValue));
                    WWLogger.LogThis(this, $"Object id defined for reaction {Id}", "", LogLevel.Debug);
                    if (uint.TryParse(parameters["action"], out uint actionData)) {
                        WWLogger.LogThis(this, $"Parsing of action data is successful for reaction {Id}", "", LogLevel.Debug);
                        ActionData = actionData;
                    }
                    break;
                default: break;
            }
        }
    }
}
