using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WWCoreLib.DataStructures {
    public interface IDataStructure {
        int StructSize { get; }
        byte[] ToBytes();
    }
}
