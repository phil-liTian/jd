namespace Mc.ClientUser.API.ContractModel.RiskCenter.Model;

public class RiskQueryRequest
{
    /// <summary>
    /// 项目ID（必填）
    /// </summary>
    public long projectId { get; set; }

    /// <summary>
    /// 用户ID（注册场景可不传）
    /// </summary>
    public string userId { get; set; }

    /// <summary>
    /// 手机号（注册场景必传）
    /// </summary>
    public string phone { get; set; }

    /// <summary>
    /// 业务事件ID（必填，后端生成）
    /// </summary>
    public string businessId { get; set; }

    /// <summary>
    /// 业务类型：固定 MEMBER
    /// </summary>
    public string businessType { get; set; }

    /// <summary>
    /// 业务场景：固定 IDENTITY
    /// </summary>
    public string businessScene { get; set; }

    /// <summary>
    /// 安全等级：固定 LOW
    /// </summary>
    public string securityLevel { get; set; }

    /// <summary>
    /// 从 TD 终端安全 SDK 获取
    /// </summary>
    public string blackBox { get; set; }

    /// <summary>
    /// 事件时间 yyyy-MM-dd HH:mm:ss
    /// </summary>
    public string eventTime { get; set; }
}
