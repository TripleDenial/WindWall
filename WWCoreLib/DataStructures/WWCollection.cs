using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace WWCoreLib.DataStructures {
    public class WWCollection : List<IDataStructure>, IDataStructure {
        public int StructSize {
            get {
                if(Count >= MaxCount) 
                    return this.Take(MaxCount).Sum(item => item.StructSize);                
                int sumOfPlaceholders = PlaceholderSize * (MaxCount - Count);
                return this.Sum(item => item.StructSize) + sumOfPlaceholders;
            }
        }
        public int MaxCount { get; } = 0;

        public int PlaceholderSize { get; } = 0;

        public WWCollection(int maxCount, int placeholderSize) : base(maxCount) {
            MaxCount = maxCount;
            PlaceholderSize = placeholderSize;
        }

        public byte[] ToBytes() {
            byte[] result = new byte[StructSize];
            int offset = 0;            
            for (int i = 0; i < MaxCount && i < Count; i++) {                
                Buffer.BlockCopy(this[i].ToBytes(), 0, result, offset, this[i].StructSize);
                offset += this[i].StructSize;
            }            
            return result;
        }    
    }
}
