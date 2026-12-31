using Mc.MessageCenter.Client.Std;
using Raven.Rpc.HttpProtocol;

namespace Mc.CardVoucher.TaskService
{
    public class Startup
    {
        public static void Init()
        {
            //初始化[消息中心服务]
            TemplateMessageService.Init(new RpcHttpClient(ConfigHelper.Service_MessageCenter));
            //初始化[Vcode获取服务]
            Mc.UniqueCode.Client.UniqueCodeAPIClient.Init(new RpcHttpClient(ConfigHelper.Service_UCode));
            //初始化[OPService服务]
            var opServiceRhc = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigHelper.Service_OPService);
            Mc.OPService.Client.APIClient.Init(opServiceRhc);
            //初始化[用户中心接口服务]
            var userRpc = new RpcHttpClient(ConfigHelper.Service_User);
            Mc.ClientUser.Service.Client.APIClient.Init(userRpc);
            //初始化[团购接口服务]
            var tuanServiceRpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigHelper.Service_Tuan);
            Mc.Tuan.Service.Client.APIClient.Init(tuanServiceRpc);

            // TODO: 
            // Mallcoo.BI.API.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigHelper.Service_eyes + "api/", timeout: 60000));
            //卡券初始化
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(new RpcHttpClient(ConfigHelper.Service_Coupon2));
            // TODO: Mc.CardVoucher.Service.Client.APIClient.Init(new RpcHttpClient(ConfigHelper.Service_Coupon));

            //消息中心
            var msgServiceRpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigHelper.Service_MessageCenter);
            Mc.MessageCenter.Client.Std.NewsMessageService.Init(msgServiceRpc);

            //授权登陆初始化
            MPUserIdentity.AuthService.Client.AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigHelper.Service_MPAuth));

        }
    }
}
