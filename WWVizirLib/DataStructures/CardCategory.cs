using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace WWVizirLib.DataStructures
{
    [DataContract]
    public class CardCategory
    {
        [DataMember]public int Id { get; set; }
        [DataMember]public string AlternateId { get; set; }
        [DataMember]public int UserGroupId { get; set; }
        [DataMember]public string Name { get; set; }
        [DataMember]public string Description { get; set; }
        [DataMember]public object Settings { get; set; }
        [DataMember]public bool IsSystem { get; set; }
        [DataMember]public bool IsDeleted { get; set; }

    }
}
