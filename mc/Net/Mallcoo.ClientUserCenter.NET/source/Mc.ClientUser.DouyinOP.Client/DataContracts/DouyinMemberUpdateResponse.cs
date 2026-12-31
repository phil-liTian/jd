using System.Runtime.Serialization;
using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.MeiTuanOP.Client.DataContracts;


 [DataContract]
public class DouyinMemberUpdateResponse : ResponseModel<int>
{
    /// <summary>
    /// 
    /// </summary>
    public DouyinMemberUpdateResponse()
    {
        // 默认为成功
        Code = 1;
    }

    [DataMember(Name = "bizCode")]
    public override int Code { get; set; }

    [DataMember(Name = "msg")]
    public override string Message { get; set; }
}
