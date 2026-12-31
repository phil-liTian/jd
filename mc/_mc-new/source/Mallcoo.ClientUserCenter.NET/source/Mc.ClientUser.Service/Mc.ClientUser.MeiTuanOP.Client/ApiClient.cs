using Mc.ClientUser.MeiTuanOP.Client.DataContracts;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.MeiTuanOP.Client;

public class ApiClient
{
    #region { 初始化 }

    private static ApiClient _instance = null;
    private readonly RpcHttpClient _client;
    //private Func<string> tokenFunc;

    /// <summary>
    /// 获取实例
    /// </summary>
    public static ApiClient GetInstance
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
    private ApiClient(RpcHttpClient client)
    {
        _client = client;
    }

    /// <summary>
    /// 初始化
    /// </summary>
    /// <param name="client"></param>
    public static void Init(RpcHttpClient client)
    {
        _instance = new ApiClient(client);
    }

    #endregion

    #region { 获取门店信息 }

    /// <summary>
    /// 获取门店信息
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public async Task<MeiTuanPoiMappingQueryResponse> QueryPoiMappingAsync(MeiTuanPoiMappingQueryRequest request)
    {
        return await _client.PostAsync<MeiTuanPoiMappingQueryRequest, MeiTuanPoiMappingQueryResponse>("/meituan/poimapping/query", request);
    }

    #endregion
    
    #region { 更新会员信息 }

    /// <summary>
    /// 更新会员信息
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public async Task<MeiTuanMemberUpdateResponse> UpdateMemberAsync(MeiTuanMemberUpdateRequest request)
    {
        return await _client.PostAsync<MeiTuanMemberUpdateRequest, MeiTuanMemberUpdateResponse>("/meituan/member/update", request);
    }

    /// <summary>
    /// 会员积分总数更新
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public async Task<MeiTuanMemberUpdateResponse> UpdateTotalAsyncPoint(MeiTuanBonusUpdateTotalRequest request)
    {
        return await _client.PostAsync<MeiTuanBonusUpdateTotalRequest, MeiTuanMemberUpdateResponse>("/meituan/member/point/total/update", request);
    }

    /// <summary>
    /// 更新积分事务
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public async Task<MeiTuanMemberUpdateResponse> UpdateTransactionAsyncPoint(MeiTuanBonusTransactionlRequest request)
    {
        return await _client.PostAsync<MeiTuanBonusTransactionlRequest, MeiTuanMemberUpdateResponse>("/meituan/member/point/transaction/update", request);
    }

    #endregion
}