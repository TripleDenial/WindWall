using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace WWVizirLib.DataStructures
{
    [DataContract]
    public class PhotoPoint
    {
        [DataMember]
        public float X { get; set; }

        [DataMember]
        public float Y { get; set; }
    }
}
