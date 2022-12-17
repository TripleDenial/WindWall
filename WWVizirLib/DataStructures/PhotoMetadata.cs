using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace WWVizirLib.DataStructures
{
    [DataContract]
    public class PhotoMetadata
    {
        [DataMember] public int Id { get; set; }
        [DataMember] public PhotoPoint FacePoint0 { get; set; }
        [DataMember] public PhotoPoint FacePoint1 { get; set; }
        [DataMember] public PhotoPoint FacePoint2 { get; set; }
        [DataMember] public PhotoPoint FacePoint3 { get; set; }
        [DataMember] public PhotoPoint FaceCenter { get; set; }
        [DataMember] public PhotoPoint Eye0Position { get; set; }
        [DataMember] public PhotoPoint Eye1Position { get; set; }
        [DataMember] public float Quality { get; set; }
        [DataMember] public int ImageWidth { get; set; }
        [DataMember] public int ImageHeight { get; set; }
        [DataMember] public int HeadWidth { get; set; }
        [DataMember] public int HeadLength { get; set; }

    }
}
