using System.Runtime.Serialization;
using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.Service.Client;

/// <summary>
/// 后台接口结果返回
/// </summary>
[DataContract]
public class OpenPlatformResponse<T> : ResponseModel<T, int>
{
    /// <summary>
    /// 返回代码
    /// </summary>        
    [DataMember(Order = 0)]
    public override int Code { get; set; }

    /// <summary>
    /// 返回描述
    /// </summary>
    [DataMember(Order = 1)]
    public override string Message { get; set; }

    /// <summary>
    /// 返回数据
    /// </summary>
    [DataMember(Order = 2)]
    public override T Data
    {
        get { return base.Data; }

        set { base.Data = value; }
    }

    /// <summary>
    /// 当前条件下数据的数量
    /// </summary>
    [DataMember(Order = 3)]
    public long Count { get; set; }

    /// <summary>
    /// 分页信息
    /// </summary>
    [DataMember(Order = 4)]
    public string Page { get; set; }
}