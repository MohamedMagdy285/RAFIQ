using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Domain.Enums
{
    public enum WorkPreference
    {
        [EnumMember(Value = "Remote")]
        Remote,
        [EnumMember(Value = "Onsite")]
        Onsite,
        [EnumMember(Value = "Hybrid")]
        Hybrid
    }
}
