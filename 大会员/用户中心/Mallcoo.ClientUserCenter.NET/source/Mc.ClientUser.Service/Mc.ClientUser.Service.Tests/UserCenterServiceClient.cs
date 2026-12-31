using System;
using Mc.ClientUser.Service.ContractModel;
using Raven.Rpc.HttpProtocol;

namespace Mc.ClientUser.Service.Tests;

/// <summary>
/// 用户中心服务客户端（仿 UserRiskControlClient 模式），对接本地启动的 Service.HostWeb。
/// 当前仅包含美团点评通知接口，后续可在此扩展其他业务接口。
/// </summary>
public class UserCenterServiceClient
{
    #region init

    private static readonly string CreateMemberUrl = "/MeiTuanNotify/CreateMember";
    private static readonly string MemberPointAuthUrl = "/MeiTuanNotify/MemberPointAuth";
    private static readonly string CancelMemberUrl = "/MeiTuanNotify/CancelMember";

    private static UserCenterServiceClient _instance = null;
    private RpcHttpClient _client;

    /// <summary>
    /// 获取实例
    /// </summary>
    public static UserCenterServiceClient GetInstance
    {
        get
        {
            if (_instance == null)
            {
                throw new Exception("请先执行UserCenterServiceClient.Init初始化方法");
            }
            return _instance;
        }
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="client"></param>
    private UserCenterServiceClient(RpcHttpClient client)
    {
        _client = client;
    }

    /// <summary>
    /// 初始化
    /// </summary>
    /// <param name="client"></param>
    public static void Init(RpcHttpClient client)
    {
        _instance = new UserCenterServiceClient(client);
    }

    #endregion

    /// <summary>
    /// 美团点评开卡
    /// </summary>
    public ResponseModel<MeiTuanMemberCardCreateModel> CreateMember(MeiTuanMemberCardCreateRequest request)
        => _client.Post<MeiTuanMemberCardCreateRequest, ResponseModel<MeiTuanMemberCardCreateModel>>(CreateMemberUrl, request);

    /// <summary>
    /// 美团点评无感积分授权
    /// </summary>
    public ResponseModel<MeiTuanMemberPointAuthModel> MemberPointAuth(MeiTuanMemberPointAuthRequest request)
        => _client.Post<MeiTuanMemberPointAuthRequest, ResponseModel<MeiTuanMemberPointAuthModel>>(MemberPointAuthUrl, request);

    /// <summary>
    /// 美团点评注销解绑
    /// </summary>
    public ResponseModel CancelMember(MeiTuanMemberCardCancelRequest request)
        => _client.Post<MeiTuanMemberCardCancelRequest, ResponseModel>(CancelMemberUrl, request);
}
