namespace Mc.ClientUser.MP.WebSite.Models;

/// <summary>
/// 美团点评会员卡配置新增或更新
/// </summary>
public class MeiTuanMemberCardConfigUpsertSpec
{
    
    /// <summary>
    ///自增主键
    /// </summary>
    public long ID { get; set; }
        
    /// <summary>
    /// 商场ID
    /// </summary>
    public long MallID { get; set; }
        
    /// <summary>
    /// 美团店铺名称
    /// </summary>
    public string MeiTuanName { get; set; }

    /// <summary>
    /// 是否启用美团点评会员卡功能
    /// </summary>
    public bool IsEnabled { get; set; }
        
    /// <summary>
    /// 美团门店ID
    /// </summary>
    public string MeiTuanPoiId { get; set; }

    /// <summary>
    /// 点评门店ID
    /// </summary>
    public string DianPingPoiId { get; set; }

    /// <summary>
    /// 是否启用美团点评支付即积分
    /// </summary>
    public bool IsEnablePointAuth { get; set; }

}