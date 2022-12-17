using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace WWVizirLib.DataStructures
{
    [DataContract]
    public class ModelSample
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public string ModelData { get; set; }

        [DataMember]
        public ModelVersion ModelVersion { get; set; }

        [DataMember]
        public int Size { get; set; }

        [DataMember]
        public string Md5Hash { get; set; }

        [DataMember]
        public bool IsComposite { get; set; }

        [DataMember]
        public int ModelVersionId { get; set; }
    }
}
