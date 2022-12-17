using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace WWVizirLib.DataStructures
{
    [DataContract]
    public class ModelVersion
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public string Version { get; set; }

        [DataMember]
        public bool IsActive { get; set; }
    }
}
