using System;

namespace Mc.ClientUser.MQ.Model.PubModel;

/// <summary>
/// 抖音无感用户授权事件
/// </summary>
public class MQDouyinUserAuth
{
    /// <summary>
    /// 授权/取消授权时间
    /// </summary>
    public DateTime EventTime { get; set; }

    /// <summary>
    /// 集团Id
    /// </summary>
    public long GroupID { get; set; }

    /// <summary>
    /// 会员池id
    /// </summary>
    public long UserBusinessID { get; set; }

    /// <summary>
    /// 商场ID
    /// </summary>
    public long MallID { get; set; }

    /// <summary>
    /// 抖音商家账号ID
    /// </summary>
    public string AccountId { get; set; }

    /// <summary>
    /// 用户UserID
    /// </summary>
    public long UserID { get; set; }

    /// <summary>
    /// 抖音openid
    /// </summary>
    public string OpenID { get; set; }

    /// <summary>
    /// 动作code。1 用户授权。2 用户主动取消 3 用户解绑/退会
    /// </summary>
    public int ActionCode { get; set; }

    /// <summary>
    /// 1 授权。2 取消
    /// </summary>
    public int AuthStatus { get; set; }

    /// <summary>
    /// 是否首次授权：1 首次，0 再次（按历史是否存在过已授权记录区分；取消场景固定为 0）
    /// </summary>
    public int FirstAuth { get; set; }
}