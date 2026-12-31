using Mallcoo.Extensions;
using Mc.CardVoucher.MP.WebSite.Core;
using Mc.MPUserIdentity.AuthService.Client;
using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.CardVoucher.MP.WebSite
{
    public class GlobalService
    {
        public static void Init()
        {
            //初始化屈博用户中心接口
            Mc.ClientUser.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_User));
            //授权登陆初始化
            AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_MPAuth));
            //初始化OPService
            var opServiceRhc = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_OPService);
            //opServiceRhc.RegistTracing();
            Mc.OPService.Client.APIClient.Init(opServiceRhc);
            //初始化卡券客户端
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Coupon2));

            // TODO:
            // Mallcoo.BI.API.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_eyes + "api/"));


            //初始化券码导出客户端
            var couponcodeexportRpcClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_CouponCodeExport);
            //报错，暂时不加
            //couponcodeexportRpcClient.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.CouponCodeExport.Client.ApiClient.Init(couponcodeexportRpcClient);

            //mall service客户端初始化
            var mallServiceRpcClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Mall);
            Mc.Mall.Client.APIClient.Init(mallServiceRpcClient);

            //初始化日志中心RabbitMQ客户端
            Mallcoo.BzLog.RMQ.RabbitMQClient.Init("RabbitMq_Connection_String");

            // //删除无用的导出文件
            // FileDelete();
        }

        #region 删除无用的导出文件
        /// <summary>
        /// 删除无用的导出文件
        /// </summary>
        private static void FileDelete()
        {
            //检测文件夹是否存在，存在则删除。

            string folder = DateTime.Now.AddDays(-1).ToString("yyyyMMdd");

            var fileAddres = "~/ExportErrorList/" + folder + "/";

            if (Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(fileAddres)))
            {
                DirectoryInfo dir = new DirectoryInfo(System.Web.HttpContext.Current.Server.MapPath(fileAddres));
                if (dir.Exists)
                {
                    DirectoryInfo[] childs = dir.GetDirectories();
                    foreach (DirectoryInfo child in childs)
                    {
                        child.Delete(true);
                    }
                    dir.Delete(true);
                }
            }
        }
        #endregion
    }
}