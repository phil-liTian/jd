using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.MeiTuanOP.Client.DataContracts;

/// <summary>
/// 查询美团门店信息请求参数
/// </summary>
public class MeiTuanPoiMappingQueryRequest : RequestModel
{
    /// <summary>
    /// 商场ID
    /// </summary>
    public long MallID { get; set; }
    
    /// <summary>
    /// 美团和大众点评的门店ID
    /// </summary>
    public List<long> PoiIds { get; set; }
}