using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace WWCoreLib.DataStructures {
    public class WWVariable : IDataStructure {
        public int StructSize { get; } = 1;
        public byte Id { get; set; }
        public string Name { get; set; }
        public string Group { get; set; }
        public string Description { get; set; }

        public WWVariable() {
        }

        public WWVariable(DataRow row) {
            Id = Convert.ToByte(WW.GetValue(row, "id", 0));
            Name = WW.GetValue(row, "name", string.Empty).ToString();
            Group = WW.GetValue(row, "parent", string.Empty).ToString();
            Description = WW.GetValue(row, "description", string.Empty).ToString();
        }

        public byte[] ToBytes() {
            return new byte[1] { Id };
        }
    }
}
