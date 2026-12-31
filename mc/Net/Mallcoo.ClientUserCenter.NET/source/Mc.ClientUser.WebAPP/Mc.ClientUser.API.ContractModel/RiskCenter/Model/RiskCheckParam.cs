namespace Mc.ClientUser.API.ContractModel.RiskCenter.Model;

public class RiskCheckParam
{
    /// <summary>
    /// 商场ID（即 projectId）
    /// </summary>
    public long MallId { get; set; }

    /// <summary>
    /// 用户ID（静默登录有值，注册场景可为null）
    /// </summary>
    public string UserId { get; set; }

    /// <summary>
    /// 手机号（注册场景必传，静默登录可为null）
    /// </summary>
    public string Phone { get; set; }

    /// <summary>
    /// 业务事件：LOGIN_SILENT / LOGIN_ONE_CLICK / LOGIN_SMS_CODE / REGISTER
    /// </summary>
    public string BusinessScene { get; set; }
}
