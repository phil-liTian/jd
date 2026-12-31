using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Newtonsoft.Json.Linq;
using Raven.Rpc.HttpProtocol;

namespace Mc.Mall.ClientApp.Service.Proxy;

/// <summary>西岸中环会员认证 service 查询，不执行认证或领券</summary>
public static class ZhongHuanIdentityClient
{
    private static RpcHttpClient? client;

    public static void Init(RpcHttpClient rpcClient)
    {
        client = rpcClient;
    }

    /// <summary>会员ID由调用方的既有登录鉴权取得</summary>
    public static async Task<ResponseModel<PromotionIdentityStatusModel>> GetStatusAsync(long mallId, long userId)
    {
        if (mallId <= 0 || userId <= 0)
        {
            return new ResponseModel<PromotionIdentityStatusModel>
            {
                Code = CodeEnum.ParamsError.GetValue(),
                Message = CodeEnum.ParamsError.GetDesc()
            };
        }

        if (client == null)
        {
            return QueryFailed();
        }

        JObject? response;
        try
        {
            response = await client.PostAsync<object, JObject>("/zhongHuan/identity/getStatus", new { mallId, userId });
        }
        catch (Exception)
        {
            // RPC Trace 记录原始异常，接口统一返回会员认证状态查询失败。
            return QueryFailed();
        }

        return ParseResponse(response);
    }

    private static ResponseModel<PromotionIdentityStatusModel> ParseResponse(JObject? response)
    {
        var business = response?["d"] as JObject;
        var data = business?["data"] as JObject;
        if (response?["m"]?.Type != JTokenType.Integer || response["m"]!.Value<long>() != 1 ||
            business?["bizCode"]?.Type != JTokenType.Integer || business["bizCode"]!.Value<long>() != 1 ||
            data?["apartmentAuthenticated"]?.Type != JTokenType.Boolean ||
            data["officeAuthenticated"]?.Type != JTokenType.Boolean)
        {
            return QueryFailed();
        }

        return new ResponseModel<PromotionIdentityStatusModel>
        {
            Data = new PromotionIdentityStatusModel
            {
                ApartmentAuthenticated = data["apartmentAuthenticated"]!.Value<bool>(),
                OfficeAuthenticated = data["officeAuthenticated"]!.Value<bool>()
            }
        };
    }

    private static ResponseModel<PromotionIdentityStatusModel> QueryFailed()
    {
        return new ResponseModel<PromotionIdentityStatusModel>
        {
            Code = CodeEnum.Error.GetValue(),
            Message = "会员认证状态查询失败，请稍后重试"
        };
    }
}
