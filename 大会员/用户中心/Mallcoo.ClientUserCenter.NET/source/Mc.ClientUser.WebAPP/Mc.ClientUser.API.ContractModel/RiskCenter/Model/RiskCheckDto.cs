namespace Mc.ClientUser.API.ContractModel.RiskCenter.Model;

public class RiskCheckDto
{
    /// <summary>
    /// 验证类型 1|常规风控校验 2|复核核验且通过
    /// </summary>
    public int VerifyType { get; set; } = 1;

    /// <summary>
    /// 风控核验模式（353=行为验证码（简单）, 354=行为验证码（复杂））
    /// </summary>
    public int? RiskVerifyMode { get; set; }

    /// <summary>
    /// 仅支付宝场景需要
    /// </summary>
    public string OpenID { get; set; }

    /// <summary>
    /// 仅支付宝场景需要
    /// </summary>
    public string SignID { get; set; }
}
