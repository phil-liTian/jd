using System;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using Mc.Mall.Code;
using Raven.Rpc.HttpProtocol;

namespace Mc.ClientUser.Service.Client;

/// <summary>
/// 开放平台用户服务客户端（open2，OpenUserID 换 UserID）
/// </summary>
public class OpenUserServiceClient
{
    private static OpenUserServiceClient _instance = null;
    private readonly RpcHttpClient _client;

    /// <summary>
    /// 获取实例
    /// </summary>
    public static OpenUserServiceClient GetInstance
    {
        get
        {
            if (_instance == null)
            {
                throw new Exception("请先执行OpenUserServiceClient.Init初始化方法");
            }
            return _instance;
        }
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="client"></param>
    private OpenUserServiceClient(RpcHttpClient client)
    {
        _client = client;
    }

    /// <summary>
    /// 初始化
    /// </summary>
    /// <param name="client"></param>
    public static void Init(RpcHttpClient client)
    {
        _instance = new OpenUserServiceClient(client);
    }

    /// <summary>
    /// open2 /openUser/getUserIdByOpenUserId。两个方向共用：传 openUserId 换 userId，或传 mallId + userId 换 openUserId。失败返回 null。
    /// </summary>
    public async Task<OpenUserIdGetModel> GetUserIdByOpenUserIdAsync(OpenUserIdGetRequest request)
    {
        if (request == null)
        {
            return null;
        }
        var response = await _client.PostAsync<OpenUserIdGetRequest, OpenPlatformResponse<OpenUserIdGetModel>>("/openUser/getUserIdByOpenUserId", request);
        if (response != null && response.Code == CodeEnum.Success.GetValue() && response.Data != null)
        {
            return response.Data;
        }
        return null;
    }
}

/// <summary>
/// open2 /openUser/getUserIdByOpenUserId 入参。换 UserID 时传 openUserId；换 OpenUserID 时传 mallId、userId。
/// </summary>
[DataContract]
public class OpenUserIdGetRequest
{
    /// <summary>
    /// 开放平台唯一ID
    /// </summary>
    [DataMember(Name = "openUserId", EmitDefaultValue = false)]
    public string OpenUserId { get; set; }

    /// <summary>
    /// 商场ID
    /// </summary>
    [DataMember(Name = "mallId", EmitDefaultValue = false)]
    public long? MallId { get; set; }

    /// <summary>
    /// 用户中心用户ID
    /// </summary>
    [DataMember(Name = "userId", EmitDefaultValue = false)]
    public long? UserId { get; set; }
}

/// <summary>
/// open2 /openUser/getUserIdByOpenUserId 返回。字段为 camelCase。
/// </summary>
[DataContract]
public class OpenUserIdGetModel
{
    /// <summary>
    /// 用户中心用户ID
    /// </summary>
    [DataMember(Name = "userId")]
    public long UserID { get; set; }

    /// <summary>
    /// 开放平台唯一ID
    /// </summary>
    [DataMember(Name = "openUserId", EmitDefaultValue = false)]
    public string OpenUserId { get; set; }
}
