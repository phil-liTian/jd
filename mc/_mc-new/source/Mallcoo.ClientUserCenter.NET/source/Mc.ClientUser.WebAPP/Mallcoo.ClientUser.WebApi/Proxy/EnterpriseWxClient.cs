using Mallcoo.ClientUser.WebApi.Models.EnterpriseWX;
using Raven.Rpc.HttpProtocol;

namespace Mc.ClientUser.API.HostCore.Proxy;

/// <summary>
/// 企微Service接口
/// </summary>
public class EnterpriseWxApiClient
{
    /// <summary>
    /// 根据猫酷用户ID和二维码配置ID取企微客户信息
    /// </summary>
    private static readonly string CorpUserCheckMcUserIdFollower = "/corpUser/checkMcUserIsFollower";
    
    private static EnterpriseWxApiClient _instance = null;
    private RpcHttpClient _client;

    /// <summary>
    /// 获取实例
    /// </summary>
    public static EnterpriseWxApiClient GetInstance
    {
        get
        {
            if (_instance == null)
            {
                throw new Exception("请先执行EnterpriseWxApiClient.Init初始化方法");
            }
            return _instance;
        }
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="client"></param>
    private EnterpriseWxApiClient(RpcHttpClient client)
    {
        _client = client;
    }

    /// <summary>
    /// 初始化
    /// </summary>
    /// <param name="client"></param>
    public static void Init(RpcHttpClient client)
    {
        _instance = new EnterpriseWxApiClient(client);
    }

    #region {  }
    
    /// <summary>
    /// 根据猫酷用户ID和二维码配置ID取企微客户信息
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public async Task<EnterpriseWxCheckMcUserIsFollowerResponse> CheckFollowedAsync(EnterpriseWxCheckMcUserIsFollowerRequest request)
    {
        return await _client.PostAsync<EnterpriseWxCheckMcUserIsFollowerRequest, EnterpriseWxCheckMcUserIsFollowerResponse>("/corpUser/checkMcUserIsFollower", request);
    }

    /// <summary>
    /// 根据猫酷用户ID和商场ID取企微客户信息
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public async Task<EnterpriseWxCheckMcUserIsFollowerResponse> CheckFollowedAsync(EnterpriseWxCheckByMcUserIsFollowerRequest request)
    {
        return await _client.PostAsync<EnterpriseWxCheckByMcUserIsFollowerRequest, EnterpriseWxCheckMcUserIsFollowerResponse>("/corpCustomer/getCorpCustomerByMcUserId", request);
    }

    #endregion
}