namespace Mc.ClientUser.MeiTuanOP.Client.DataContracts;

/// <summary>
/// 查询美团门店信息响应参数
/// </summary>
public class MeiTuanPoiMappingQueryItem
{
    /// <summary>
    /// 错误信息
    /// </summary>
    public string errMsg { get; set; }
    
    /// <summary>
    /// 门店混淆id
    /// </summary>
    public string opPoiId { get; set; }
    
    /// <summary>
    /// 门店ID
    /// </summary>
    public long poiId { get; set; }
}