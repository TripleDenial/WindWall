using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace WWVizirLib.DataStructures
{
    [DataContract]
    public class PropertyTemplateEntryValue
    {
        [DataMember] public string Value { get; set; }
        [DataMember] public bool IsNew { get; set; }
        [DataMember] public int PropertyTemplateEntryId { get; set; }
        [DataMember] public PropertyTemplateEntry PropertyTemplateEntry { get; set; }

    }
}
