using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace WWVizirLib.DataStructures
{
    [DataContract]
    public class PhotoSample
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public string PhotoData { get; set; }

        [DataMember]
        public int Size { get; set; }

        [DataMember]
        public string Md5Hash { get; set; }
    }
}
