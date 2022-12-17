using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Runtime.Serialization;

namespace WWVizirLib.DataStructures
{
    [DataContract]
    public class UserInfo
    {
        [DataMember(Name = "Id")] public int Id { get; set; }
        [DataMember(Name = "Login")] public string Login { get; set; }
        [DataMember(Name = "PasswordHash")] public string PasswordHash { get; set; }
        [DataMember(Name = "application")] public string Application { get; set; }
        [DataMember(Name = "RoleId")] public int RoleId { get; set; }
        [DataMember(Name = "permissions")] public string Permissions { get; set; }
        [DataMember(Name = "UserGroupId")] public int GroupId { get; set; }
        [DataMember(Name = "DateCreated")] public string CreatedJson { get; set; }

        [IgnoreDataMember] public DateTime Created
        {
            get
            {
                string dt = CreatedJson.Substring(0, CreatedJson.IndexOf(".")) + "Z";
                return DateTime.ParseExact(dt, "yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
            }
        }
    }
}
