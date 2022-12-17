using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading.Tasks;

namespace WWCoreLib.DataStructures
{
    [Flags] public enum AccessLevelFlags { Guard = 1 }

    public class WWAccessLevel : IDataStructure {
        public int StructSize { get; } = 25;
        public byte CheckSumByte { get; } = 0xAA;
        public short Id { get; set; }
        public short LevelIdOnHac { get; set; } = short.MinValue; 
        public string Name { get; set; } = "";
        public WWRegularMode RegularMode { get; set; }
        public AccessLevelFlags Flags { get; set; }
        public WWCollection Points { get; } = new WWCollection(120, new WWPoint().StructSize);
        public WWCollection SpecialModes { get; } = new WWCollection(56, new WWSpecialMode().StructSize);

        public WWAccessLevel () {
        }

        public WWAccessLevel (DataRow row) {
            Id = (short)WW.GetValue(row, "id", 0);
            Name = WW.GetValue(row, "name", string.Empty).ToString();
            RegularMode = new WWRegularMode() {
                Id = (byte)WW.GetValue(row, "regular_id", byte.MinValue),
                ModeIdOnHac = (byte)WW.GetValue(row, "regular_on_hac", byte.MinValue),
            };
            if((bool)WW.GetValue(row,"guard",false)) Flags |= AccessLevelFlags.Guard;
            LevelIdOnHac = (short)WW.GetValue(row, "level_on_hac", short.MinValue);
        }

        public void SetPoints(DataTable pointsTable) {
            if (pointsTable == null) return;
            foreach(DataRow pointRow in pointsTable.Select($"access_level_id = {Id}")) {
                WWPoint point = new WWPoint(pointRow);
                Points.Add(point);
            }
        }

        public void SetSpecials(DataTable specialsTable) {
            if (specialsTable == null) return;
            foreach (DataRow specialRow in specialsTable.Select($"access_level_id = {Id}")) {
                WWSpecialMode special = new WWSpecialMode(specialRow);
                SpecialModes.Add(special);
            }
        }

        public byte[] ToBytes() {
            BitArray pointBits = new BitArray(Points.MaxCount);
            foreach(WWPoint point in Points) {
                pointBits[point.PointIdOnHac] = true;
            }

            BitArray specialBits = new BitArray(SpecialModes.MaxCount);
            foreach (WWSpecialMode special in SpecialModes) {
                specialBits[special.ModeIdOnHac] = true;
            }

            using (MemoryStream ms = new MemoryStream()) {
                ms.Write(WW.ToBytes(pointBits, true), 0, pointBits.Length / 8);
                ms.WriteByte(RegularMode.ModeIdOnHac);
                ms.Write(WW.ToBytes(specialBits, true), 0, specialBits.Length / 8);
                ms.WriteByte((byte)Flags);
                ms.WriteByte(CheckSumByte);
                return ms.ToArray();
            }
        }
    }
}
