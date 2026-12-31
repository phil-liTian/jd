using Mc.ClientUser.API.ContractModel.RiskCenter.Model;
using Raven.Rpc.HttpProtocol;

namespace Mallcoo.ClientUser.WebApi.RiskCenter;

public class RiskCenterClient
{
    private static readonly string QueryUrl = "/api/risk/query";
    private static RiskCenterClient _instance;
    private readonly RpcHttpClient _client;

    public static RiskCenterClient GetInstance
    {
        get
        {
            if (_instance == null)
                throw new Exception("请先执行 RiskCenterClient.Init 初始化方法");
            return _instance;
        }
    }

    private RiskCenterClient(RpcHttpClient client)
    {
        _client = client;
    }

    public static void Init(RpcHttpClient client)
    {
        _instance = new RiskCenterClient(client);
    }

    public async Task<RiskQueryResponse> QueryAsync(RiskQueryRequest request)
    {
        try
        {
            return await _client.PostAsync<RiskQueryRequest, RiskQueryResponse>(QueryUrl, request);
        }
        catch
        {
            return null;
        }
    }
}
