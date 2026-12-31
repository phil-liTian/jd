using Mallcoo.ClientUser.WebApi.Models.EnterpriseWX;
using Mallcoo.ClientUser.WebApi.UserRiskControl.Model;
using Mc.ClientUser.API.ContractModel;
using Raven.Rpc.HttpProtocol;

namespace Mallcoo.ClientUser.WebApi.UserRiskControl;

/// <summary>
/// 用户中心黑名单接口
/// </summary>
public class UserRiskControlClient
{
    #region init

    /// <summary>
    /// 黑名单拦截接口
    /// </summary>
    private static readonly string UserInterceptUrl = "/user/intercept";

    private static UserRiskControlClient _instance = null;
    private RpcHttpClient _client;

    /// <summary>
    /// 获取实例
    /// </summary>
    public static UserRiskControlClient GetInstance
    {
        get
        {
            if (_instance == null)
            {
                throw new Exception("请先执行UserRiskControlClient.Init初始化方法");
            }
            return _instance;
        }
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="client"></param>
    private UserRiskControlClient(RpcHttpClient client)
    {
        _client = client;
    }

    /// <summary>
    /// 初始化
    /// </summary>
    /// <param name="client"></param>
    public static void Init(RpcHttpClient client)
    {
        _instance = new UserRiskControlClient(client);
    }


    #endregion

    #region {  }


    /// <summary>
    /// 注册拦截
    /// </summary>
    /// <param name="mallId"></param>
    /// <param name="mobile"></param>
    /// <param name="useComponent"></param>
    /// <param name="snsType"></param>
    /// <returns></returns>
    public UserInterceptResponse InterceptRegister(long mallId, string mobile, bool useComponent = false, int snsType = 0)
    {
        return  _client.Post<UserInterceptRequest, UserInterceptResponse>(UserInterceptUrl, new UserInterceptRequest()
        {
            MallID = mallId,
            Mobile = mobile,
            SNSType = snsType,
            UseComponent = useComponent,
            InterceptPoint = 1
        }); ;
    }

    /// <summary>
    /// 登录拦截
    /// </summary>
    /// <param name="mallId"></param>
    /// <param name="mobile"></param>
    /// <param name="useComponent"></param>
    /// <param name="snsType"></param>
    /// <param name="cardNo"></param>
    /// <returns></returns>
    public UserInterceptResponse InterceptLogin(long mallId, string mobile, bool useComponent = false, int snsType = 0, string cardNo = "")
    {
        return _client.Post<UserInterceptRequest, UserInterceptResponse>(UserInterceptUrl, new UserInterceptRequest()
        {
            MallID = mallId,
            Mobile = mobile,
            SNSType = snsType,
            UseComponent = useComponent,
            InterceptPoint = 2,
            CardNo = cardNo
        }); ;
    }

    #endregion
}