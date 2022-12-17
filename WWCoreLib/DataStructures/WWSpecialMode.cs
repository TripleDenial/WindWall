using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.IO;

namespace WWCoreLib.DataStructures {
    public class WWSpecialMode : WWMode {
        public DateTime SpecialStart { get; set; } = WW.BaseDateTime;
        public DateTime SpecialEnd { get; set; } = WW.BaseDateTime;

        public WWSpecialMode() : base() {
            Type = ModeType.Special;
        }

        public WWSpecialMode(DataRow row) : base (row) {
            Type = ModeType.Special;
            SpecialStart = (DateTime)WW.GetValue(row, "active_from", WW.BaseDateTime);
            SpecialEnd = (DateTime)WW.GetValue(row, "active_to", WW.BaseDateTime);
        }

        public override byte[] ToBytes() {
            using (MemoryStream ms = new MemoryStream()) {
                ms.Write(BitConverter.GetBytes(WW.DateTimeToSeconds(StartDate)), 0, 4);
                ms.Write(BitConverter.GetBytes(WW.DateTimeToSeconds(EndDate)), 0, 4);
                ms.Write(BitConverter.GetBytes(WW.DateTimeToSeconds(SpecialStart)), 0, 4);
                ms.Write(BitConverter.GetBytes(WW.DateTimeToSeconds(SpecialEnd)), 0, 4);

                ms.Write(new byte[28], 0, 28);

                ms.WriteByte(CheckSumByte);
                return ms.ToArray();
            }
        }
    }
}
