using Mc.ClientUser.API.Business.Model.SlideCaptcha;
using Raven.Rpc.HttpProtocol;
using System;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.Business.Proxy;

/// <summary>
/// 滑块验证码Service接口
/// </summary>
public class SlideCaptchaClient
{
    private static readonly string VerifySlideTokenPath = "/vCode/verifySlideToken";
    private static readonly string GetSlideSessionIdPath = "/vCode/getSlideSessionId";
    private static readonly string GetCaptchaVersionPath = "/vCode/getCaptchaVersion";

    private static SlideCaptchaClient _instance = null;
    private RpcHttpClient _client;

    /// <summary>
    /// 获取实例
    /// </summary>
    public static SlideCaptchaClient GetInstance
    {
        get
        {
            if (_instance == null)
            {
                throw new Exception("请先执行SlideCaptchaClient.Init初始化方法");
            }
            return _instance;
        }
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="client"></param>
    private SlideCaptchaClient(RpcHttpClient client)
    {
        _client = client;
    }

    /// <summary>
    /// 初始化
    /// </summary>
    /// <param name="client"></param>
    public static void Init(RpcHttpClient client)
    {
        _instance = new SlideCaptchaClient(client);
    }

    /// <summary>
    /// 验证滑块验证码token
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public async Task<VerifySlideTokenResponse> VerifySlideTokenAsync(VerifySlideTokenRequest request)
    {
        return await _client.PostAsync<VerifySlideTokenRequest, VerifySlideTokenResponse>(VerifySlideTokenPath, request);
    }

    /// <summary>
    /// 获取滑块验证码会话ID
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public async Task<GetSlideSessionIdResponse> GetSlideSessionIdAsync(GetSlideSessionIdRequest request)
    {
        return await _client.PostAsync<GetSlideSessionIdRequest, GetSlideSessionIdResponse>(GetSlideSessionIdPath, request);
    }

    /// <summary>
    /// 获取验证码版本
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public async Task<GetCaptchaVersionResponse> GetCaptchaVersionAsync(GetCaptchaVersionRequest request)
    {
        GetCaptchaVersionResponse response = new GetCaptchaVersionResponse() { Data = 1 };

        try
        {
            var versionRes = await _client.PostAsync<GetCaptchaVersionRequest, GetCaptchaVersionResponse>(GetCaptchaVersionPath, request);
            response.Data = versionRes.Data;
        }
        catch (Exception ex)
        {
            //当slidecaptcha服务异常时，直接进行降级，避免业务影响
            System.Console.WriteLine(ex.Message);
        }

        return response;
       
    }
}
