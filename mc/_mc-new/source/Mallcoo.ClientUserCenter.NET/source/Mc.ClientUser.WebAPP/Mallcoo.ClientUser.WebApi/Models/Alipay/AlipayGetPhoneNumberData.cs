using System.Runtime.Serialization;

namespace Mc.ClientUser.API.HostCore.Models.Alipay
{
    [DataContract]
    public sealed class AlipayGetPhoneNumberData
    {
        public bool IsSuccess() => Code == "10000" && Mobile.IsTruthy();
        
        [DataMember(Name = "code")] public string Code { get; set; }
        [DataMember(Name = "msg")] public string Message { get; set; }
        [DataMember(Name = "mobile")] public string Mobile { get; set; } = string.Empty;
        [DataMember(Name = "subCode")] public string SubCode { get; set; } = string.Empty;
        [DataMember(Name = "subMsg")] public string SubMessage { get; set; } = string.Empty;

        public override string ToString() => $"{Code}: {Message}, {SubCode ?? string.Empty}: {SubMessage ?? string.Empty}";
    }
}