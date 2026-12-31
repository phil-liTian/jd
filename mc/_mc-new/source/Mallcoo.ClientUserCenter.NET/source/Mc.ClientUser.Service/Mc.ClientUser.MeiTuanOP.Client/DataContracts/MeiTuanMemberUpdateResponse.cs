using System.Runtime.Serialization;
using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.MeiTuanOP.Client.DataContracts;

[DataContract]
public class MeiTuanMemberUpdateResponse : ResponseModel<int>
{
    /// <summary>
    /// 
    /// </summary>
    public MeiTuanMemberUpdateResponse()
    {
        // 默认为成功
        Code = 1;
    }

    [DataMember(Name = "m")]
    public override int Code { get; set; }

    [DataMember(Name = "e")]
    public override string Message { get; set; }
}