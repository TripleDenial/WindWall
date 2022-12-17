using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace WWCoreLib.DataStructures {
    public class WWStateCondition : IDataStructure {
        public int StructSize { get; } = 5;
        public WWVariable Variable { get; set; }
        public uint Value { get; set; }

        public WWStateCondition() {
        }

        public WWStateCondition(DataRow row) {
            Variable = new WWVariable(row);
        }

        public byte[] ToBytes() {
            byte[] bytes = new byte[StructSize];
            bytes[0] = Variable.Id;
            Buffer.BlockCopy(BitConverter.GetBytes(Value), 0, bytes, 1, 4);
            return bytes;
        }
    }
}
