namespace Mc.ClientUser.API.ContractModel.RiskCenter.Model;

public class RiskDispositionMQPayload
{
    /// <summary>
    /// 业务事件ID
    /// </summary>
    public string businessId { get; set; }

    /// <summary>
    /// 纯手机号
    /// </summary>
    public string phone { get; set; }

    /// <summary>
    /// 业务场景代码
    /// </summary>
    public string businessScene { get; set; }

    /// <summary>
    /// 事件发生时间
    /// </summary>
    public string event_time { get; set; }

    /// <summary>
    /// 处置类别（如 BLOCKED / VERIFY / ALLOWED）
    /// </summary>
    public string dispositionCategory { get; set; }

    /// <summary>
    /// 处置方式描述文本
    /// </summary>
    public string dispositionMethod { get; set; }

    /// <summary>
    /// 资损金额。处置类别为拦截时必传；核验未通过时传入拦截资损金额；未配置资损时无需传值
    /// </summary>
    public decimal? lossAmount { get; set; }

    /// <summary>
    /// 处置时间
    /// </summary>
    public string dispositionTime { get; set; }

    /// <summary>
    /// 核验结果（处置类别为核验时必传）：通过-PASS，未通过-FAIL
    /// </summary>
    public string verificationResult { get; set; }
}
