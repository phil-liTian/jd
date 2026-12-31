using Mc.ClientUser.API.ContractModel;

namespace Mc.ClientUser.API.ContractModel.RiskCenter.Model;

public class RiskVerifyDto
{
    /// <summary>
    /// 图形验 Keyword
    /// </summary>
    public string Keyword { get; set; }

    /// <summary>
    /// 登录、注册、完善手机等场景（对应 MobileType 枚举值）
    /// </summary>
    public int? Scene { get; set; }

    /// <summary>
    /// 类型，短信：1，图形：2
    /// </summary>
    public int GraphicType { get; set; }

    /// <summary>
    /// 图形验证码
    /// </summary>
    public string GraphicVCode { get; set; }

    /// <summary>
    /// 京东滑块验证码验证所需参数
    /// </summary>
    public VerifySlideTokenCRequest VerifySlideTokenCRequest { get; set; }
}
