using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Domain.Enums
{
    public enum EnrollmentStatus
    {
        [EnumMember(Value ="Active")]
        Active,
        [EnumMember(Value ="Pending")]
        Pending,
        [EnumMember(Value ="Cancelled")]
        Cancelled,
        [EnumMember(Value ="Refunded")]
        Refunded,
        [EnumMember(Value ="Suspended")]
        Suspended
    }
}
