using System.Runtime.Serialization;

namespace RAFIQ.Domain.Enums
{
    public enum BatchStatus
    {
        [EnumMember(Value = "Availabe")]
        Available,
        [EnumMember(Value ="OnGoing")]
        OnGoing,
        [EnumMember(Value = "NotAvailable")]
        NotAvailable,
    }
}