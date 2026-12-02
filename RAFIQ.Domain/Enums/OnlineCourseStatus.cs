using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Domain.Enums
{
    public enum OnlineCourseStatus
    {
        [EnumMember(Value = "Availabe")]
        Available,
        [EnumMember(Value = "NotAvailable")]
        NotAvailable,
        [EnumMember(Value = "Canceled")]
        Canceled,
    }
}
