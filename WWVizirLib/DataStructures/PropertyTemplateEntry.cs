using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace WWVizirLib.DataStructures
{
    [DataContract]
    public class PropertyTemplateEntry
    {
        [DataMember]public int Id { get; set; }
        [DataMember]public int PropertyTemplateId { get; set; }
        [DataMember]public string Name { get; set; }
        [DataMember]public string DisplayName { get; set; }
        [DataMember]public int PropertyTypeId { get; set; }
        [DataMember]public PropertyType PropertyType { get; set; }
        //[DataMember]public List<string> AllowedValues { get; set; }
        [DataMember]public bool AllowEdit { get; set; }
        [DataMember]public bool AllowCustomValue { get; set; }
        [DataMember]public bool IsDeleted { get; set; }

    }
}
