using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Mall.Code;
using Raven.Rpc.HttpProtocol;

namespace Mc.ClientUser.Service.Client;

public class OpenPlatformServiceClient
{
    private static OpenPlatformServiceClient _instance = null;
    private readonly RpcHttpClient _client;

    /// <summary>
    /// 获取实例
    /// </summary>
    public static OpenPlatformServiceClient GetInstance
    {
        get
        {
            if (_instance == null)
            {
                throw new Exception("请先执行APIClient.Init初始化方法");
            }
            return _instance;
        }
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="client"></param>
    private OpenPlatformServiceClient(RpcHttpClient client)
    {
        _client = client;
    }

    /// <summary>
    /// 初始化
    /// </summary>
    /// <param name="client"></param>
    public static void Init(RpcHttpClient client)
    {
        _instance = new OpenPlatformServiceClient(client);
    }
    
    
    /// <summary>
    /// 获取开发者公私密钥
    /// </summary>
    /// <param name="appId">开发者应用ID</param>
    /// <returns></returns>
    public async Task<(string PublicKey, string PrivateKey)> GetAppSecretInfoAsync(string appId)
    {
        var parameters = new Dictionary<string, string>()
        {
            { "appId", appId }
        };
        var response = await _client.PostAsync<object, OpenPlatformResponse<GetSecretInfoAppByAppIdModel>>("/app/GetApp", null, urlParameters: parameters);
        if (response != null && response.Code == CodeEnum.Success.GetValue() && response.Data?.KeyList != null && response.Data.KeyList.Any())
        {
            var keyInfo = response.Data.KeyList.FirstOrDefault();
            return (keyInfo?.PublicKey ?? string.Empty, keyInfo?.PrivateKey ?? string.Empty);
        }
        return (string.Empty, string.Empty);
    }

}