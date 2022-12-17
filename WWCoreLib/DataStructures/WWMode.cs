using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading.Tasks;

namespace WWCoreLib.DataStructures
{
    public enum ModeType { Regular = 0, Special = 1 }
    public abstract class WWMode : IDataStructure {        
        public int StructSize { get; } = 45;
        public byte CheckSumByte { get; } = 0xAA;

        public ModeType Type { get; protected set; }
        public byte Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public byte ModeIdOnHac { get; set; }

        public DateTime StartDate { get; set; } = WW.BaseDateTime;
        public DateTime EndDate { get; set; } = WW.BaseDateTime;

        protected WWMode() {
        } 

        protected WWMode(DataRow row) {
            if (row == null) throw new ArgumentNullException(nameof(row), "Source row for Mode creation is null!");
            if (row.Table.Columns.Contains("id") && row["id"] != DBNull.Value) Id = Convert.ToByte(row["id"]);
            if (row.Table.Columns.Contains("name") && row["name"] != DBNull.Value) Name = row["name"].ToString();
            if (row.Table.Columns.Contains("active_from") && row["active_from"] != DBNull.Value) StartDate = DateTime.Parse(row["active_from"].ToString());
            if (row.Table.Columns.Contains("active_to") && row["active_to"] != DBNull.Value) EndDate = DateTime.Parse(row["active_to"].ToString());
            ModeIdOnHac = (byte)WW.GetValue(row, "mode_on_hac", byte.MinValue);
        }

        public abstract byte[] ToBytes();                    
    }
}
