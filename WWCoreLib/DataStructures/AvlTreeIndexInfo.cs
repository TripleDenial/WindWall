using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WWCoreLib.DataStructures {
    public class AvlTreeIndexInfo : IDataStructure {
        public int StructSize { get; } = 9;
        public int Index { get; } = -1; 
        public sbyte HeightDifference { get; set; }
        public int Left { get; set; } = int.MinValue;
        public int Right { get; set; } = int.MinValue;
        public ulong Data { get; set; }

        public AvlTreeIndexInfo(int index, sbyte balance, int left, int right) {
            Index = index;
            HeightDifference = balance;
            Left = left;
            Right = right;
        }

        public byte[] ToBytes() {
            byte[] result = new byte[StructSize];
            int i = 0;
            foreach (byte b in BitConverter.GetBytes(Left))
                result[i++] = b;
            foreach (byte b in BitConverter.GetBytes(Right))
                result[i++] = b;
            result[i++] = (byte)HeightDifference;            
            return result;
        }
    }
}
