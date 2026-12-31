using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.API.ContractModel;

/// <summary>
/// 滑块验证码模型
/// </summary>
public class SlideCaptchaCModel
{
    /// <summary>
    /// AppId
    /// </summary>
    public long AppId { get; set; }

    /// <summary>
    /// 场景ID
    /// </summary>
    public long SceneId { get; set; }


    /// <summary>
    /// 会话ID
    /// </summary>
    public string SessionId { get; set; }

    /// <summary>
    /// 响应码
    /// </summary>
    public string Code { get; set; }
}

/// <summary>
/// 获取滑块会话ID请求
/// </summary>
public class GetSlideSessionIdCRequest : RequestModel
{
    public string UserAgent { get; set; }
    public string ClientType { get; set; }
    public string ClientVersion { get; set; }
    public string Uuid { get; set; }
    public string FingerPrint { get; set; }

    public string IP { get; set; }

}

/// <summary>
/// 获取滑块会话ID响应
/// </summary>
public class GetSlideSessionIdCResponse : ResponseModel<SlideCaptchaCModel>
{
}

/// <summary>
/// 验证滑块token请求
/// </summary>
public class VerifySlideTokenCRequest
{
    public string VerifyToken { get; set; }
    public string SessionId { get; set; }
    public long AppId { get; set; }
    public long SceneId { get; set; }
    public string IP { get; set; }
    public string UserAgent { get; set; }
    public string ClientType { get; set; }
    public string ClientVersion { get; set; }
}

/// <summary>
/// 验证滑块token响应
/// </summary>
public class VerifySlideTokenCResponse : ResponseModel<SlideCaptchaCModel>
{
}


/// <summary>
/// 获取验证码版本请求
/// </summary>
public class GetCaptchaVersionCRequest
{
    public string Scene { get; set; }
}

/// <summary>
/// 获取验证码版本响应
/// </summary>
public class GetCaptchaVersionCResponse : ResponseModel<int>
{
}
