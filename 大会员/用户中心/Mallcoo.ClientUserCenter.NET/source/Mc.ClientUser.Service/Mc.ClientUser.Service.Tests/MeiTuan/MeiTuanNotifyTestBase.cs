using System;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Repository;
using Raven.Rpc.HttpProtocol;
using Xunit;

namespace Mc.ClientUser.Service.Tests.MeiTuan;

[CollectionDefinition("MeiTuanNotify", DisableParallelization = true)]
public class MeiTuanNotifyCollection
{
}

/// <summary>
/// 美团点评测试基类：本地启动 Service.HostWeb（test 配置）后，经 UserCenterServiceClient 走真实 HTTP 入口，
/// 测试进程仅保留只读仓储断言。只经业务接口产数据、不直改库，数据统一 AUTOTEST_ 前缀标记。
/// 启动命令（先 build HostWeb）：
///   cd source\Mc.ClientUser.Service\Mc.ClientUser.Service.HostWeb
///   $env:ASPNETCORE_ENVIRONMENT='test'
///   $env:ASPNETCORE_URLS='http://127.0.0.1:5890'
///   dotnet bin\Debug\net6.0\Mc.ClientUser.Service.HostWeb.dll
/// </summary>
public abstract class MeiTuanNotifyTestBase
{
    public static readonly long MallId = TestSettings.TestMallId;
    public const string TestMarker = "AUTOTEST_";

    private static readonly Random Random = new();

    protected static readonly UserCenterServiceClient Client;
    protected static readonly UserRepo UserRepo;
    protected static readonly UserSNSInfoRepo UserSnsInfoRepo;
    protected static readonly MallCardDistributeRecordRepo MallCardDistributeRecordRepo;
    protected static readonly MeiTuanMemberPointAuthHisRepo MeiTuanPointAuthHisRepo;
    protected static readonly AddMemberRepo AddMemberRepo;

    static MeiTuanNotifyTestBase()
    {
        // 只读断言仓储的连接串来自 testsettings.json（仅测试/开发环境），业务侧配置由 HostWeb 进程内加载
        TestSettings.ApplyToAppSettings();
        new ServiceCollection().AddRepositoryContainer();

        UserRepo = RepositoryContainer.Resolve<UserRepo>();
        UserSnsInfoRepo = RepositoryContainer.Resolve<UserSNSInfoRepo>();
        MallCardDistributeRecordRepo = RepositoryContainer.Resolve<MallCardDistributeRecordRepo>();
        MeiTuanPointAuthHisRepo = RepositoryContainer.Resolve<MeiTuanMemberPointAuthHisRepo>();
        AddMemberRepo = RepositoryContainer.Resolve<AddMemberRepo>();

        UserCenterServiceClient.Init(new RpcHttpClient(TestSettings.UserCenterServiceUrl, timeout: 30000));
        Client = UserCenterServiceClient.GetInstance;
    }

    protected static string RandomPhone()
    {
        var digits = new char[11];
        digits[0] = '1';
        digits[1] = "3456789"[Random.Next(7)];
        for (var i = 2; i < 11; i++)
        {
            digits[i] = (char)('0' + Random.Next(10));
        }
        return new string(digits);
    }

    protected static string RandomOpUserId() => TestMarker + Guid.NewGuid().ToString("N");

    /// <summary>
    /// 随机用户经真实 HTTP 入口开卡
    /// </summary>
    protected static (ResponseModel<MeiTuanMemberCardCreateModel> Response, string Phone, string OpUserId) OpenMallCard(string source)
    {
        var phone = RandomPhone();
        var opUserId = RandomOpUserId();
        var response = Client.CreateMember(new MeiTuanMemberCardCreateRequest
        {
            UniqueId = Guid.NewGuid().ToString("N"),
            MallId = MallId,
            OpUserId = opUserId,
            Phone = phone,
            Source = source,
            Name = TestMarker + "MeiTuanSync"
        });
        return (response, phone, opUserId);
    }
}
