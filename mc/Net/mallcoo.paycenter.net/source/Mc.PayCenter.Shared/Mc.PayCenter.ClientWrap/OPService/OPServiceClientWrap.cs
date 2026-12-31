using Mc.PayCenter.Data;
using Mc.PayCenter.Util;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;

namespace Mc.PayCenter.ClientWrap
{
    /// <summary>
    /// 封装OPService相关客户端方法
    /// </summary>
    [DependencyIoc(typeof(IOPServiceClientWrap))]
    public class OPServiceClientWrap : IOPServiceClientWrap
    {
        static OPServiceClientWrap()
        {

            string systemId = GlobalConfigContainerUtil.Instance().Tracing.SystemID;
            string systemname = GlobalConfigContainerUtil.Instance().Tracing.SystemName;
            string environmentType = GlobalConfigContainerUtil.Instance().Tracing.Environment;
            //用户中心client
            string opServiceUrl = GlobalConfigContainerUtil.Instance().OpService;
            var opService = new RpcHttpClient(opServiceUrl);
            //注册tracing
            opService.RegistTracing(systemId, systemname, environmentType);
            Mc.OPService.Client.APIClient.Init(opService);
        }

        public async Task<string> GetAppIdByMallId(long mallId)
        {
            string appId = "";
            //通过支付商户号查询商场mallId
            var getAppIdResult = await Mc.OPService.Client.APIClient.GetInstance.GetMPAppIDAsync(new OPService.ContractModel.MPConfigRequest()
            {
                MallID = mallId,
                PlatForm = OPService.Enum.PlatForm.WeiXin
            });
            if (getAppIdResult != null && getAppIdResult.Code == OPService.Code.CodeEnum.Success)
            {
                appId = getAppIdResult.Data;
            }
            return appId;
        }
    }
}
