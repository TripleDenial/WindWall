using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Threading.Tasks;
using System.Data;

namespace WWCoreLib.DataStructures {
    public class WWProgram : IDataStructure {
        public int StructSize { get; } = 3158;
        public byte CheckSumByte { get; } = 0xAA;
        public short Id { get; set; }
        public string Name { get; set; }
        public WWRegularMode RegularMode { get; set; }
        public WWTrigger Trigger { get; set; }
        public WWCollection StateConditions { get; } = new WWCollection(16, new WWStateCondition().StructSize);
        public WWCollection Reactions { get; } = new WWCollection(256, new WWReaction().StructSize);
        public bool IsActive { get; set; }
        public bool ServerScope { get; set; }

        public WWProgram() {
        }

        public WWProgram(DataRow row) {
            if (row is null) return;
            Id = (short)WW.GetValue(row, "id", (short)0);
            Name = WW.GetValue(row, "name", string.Empty).ToString();
            RegularMode = new WWRegularMode() {
                Id = (byte)WW.GetValue(row, "regular_id", byte.MinValue),
                ModeIdOnHac = (byte)WW.GetValue(row, "regular_on_hac", byte.MinValue)
            };
            Trigger = new WWTrigger() {
                Id = (short)WW.GetValue(row, "trigger_event_id", (short)0),
                EventType = (WWPurpose)Convert.ToUInt16(WW.GetValue(row, "event_type_id", WWPurpose.EventHacStatus)),
            };
            IsActive = (bool)WW.GetValue(row, "active", false);
            ServerScope = (bool)WW.GetValue(row, "server_scope", false);
            SetStateConditions(row["conditions"].ToString());
        }

        public void SetStateConditions(string conditionsString) {
            if (string.IsNullOrEmpty(conditionsString)) return;
            Dictionary<string, string> conditions = WW.StringToDictionary(conditionsString);
            foreach (string conditionIdString in conditions.Keys) {
                byte conditionId = Convert.ToByte(conditionIdString);
                if(conditionId == 40) {
                    ulong cardnumber = Convert.ToUInt64(conditions[conditionIdString]);
                    byte[] cardnumberBytes = BitConverter.GetBytes(cardnumber);
                    WWStateCondition condition1 = new WWStateCondition() {
                        Variable = new WWVariable() { Id = conditionId },
                        Value = BitConverter.ToUInt32(cardnumberBytes, 0),
                    };
                    StateConditions.Add(condition1);
                    WWStateCondition condition2 = new WWStateCondition() {
                        Variable = new WWVariable() { Id = (byte)(conditionId+1) },
                        Value = BitConverter.ToUInt32(cardnumberBytes, 4),
                    };
                    StateConditions.Add(condition2);
                } else {
                    WWStateCondition condition = new WWStateCondition() {
                        Variable = new WWVariable() { Id = conditionId },
                        Value = Convert.ToUInt32(conditions[conditionIdString]),
                    };
                    StateConditions.Add(condition);
                }
            }
        }

        public void SetReactions(DataTable reactionsTable) {
            if (reactionsTable is null) return;
            foreach (DataRow reactionRow in reactionsTable.Select($"program_id = {Id}")) {
                WWReaction reaction = new WWReaction(reactionRow);
                Reactions.Add(reaction);
            }
        }

        public byte[] ToBytes() {
            using (MemoryStream ms = new MemoryStream()) {
                ms.WriteByte(RegularMode.ModeIdOnHac);
                ms.Write(Trigger.ToBytes(), 0, Trigger.StructSize);
                ms.WriteByte((byte)(StateConditions.Count > StateConditions.MaxCount ? StateConditions.MaxCount : StateConditions.Count));
                ms.Write(StateConditions.ToBytes(), 0, StateConditions.StructSize);
                ms.WriteByte((byte)(Reactions.Count > Reactions.MaxCount ? Reactions.MaxCount : Reactions.Count));
                ms.Write(Reactions.ToBytes(), 0, Reactions.StructSize);
                ms.WriteByte(CheckSumByte);
                return ms.ToArray();
            }
        }
    }
}
