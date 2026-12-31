using Mc.PayCenter.ClientWrap.UserCenter.Request;
using Mc.PayCenter.ClientWrap.UserCenter.Response;
using Mc.PayCenter.Data.ClientWraper;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Raven.Rpc.HttpProtocol;

namespace Mc.PayCenter.ClientWrap.UserCenter
{
    /// <summary>
    /// 封装用户中心相关客户端方法
    /// </summary>
    [DependencyIoc(typeof(IUserCenterConfigClientWrap))]
    public class UserCenterConfigClientWrap : IUserCenterConfigClientWrap
    {

        private static RpcHttpClient _client;

        static UserCenterConfigClientWrap()
        {
            string systemId = GlobalConfigContainerUtil.Instance().Tracing.SystemID;
            string systemname = GlobalConfigContainerUtil.Instance().Tracing.SystemName;
            string environmentType = GlobalConfigContainerUtil.Instance().Tracing.Environment;
            //用户中心服务client
            string emailServiceDomain = GlobalConfigContainerUtil.Instance().UserService;
            _client = new RpcHttpClient(emailServiceDomain);
        }

        /// <summary>
        /// 获取灭美团会员卡业务配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<ClientWrapResponse<bool>> GetMeiTuanConfigByMallId(long mallID)
        {
            ClientWrapResponse<bool> result = new ClientWrapResponse<bool>()
            {
                Data = false
            };

            string methodPath = "/MeiTuanMemberCard/GetConfig";
            MeiTuanMemberCardConfigRequest request = new MeiTuanMemberCardConfigRequest()
            {
                MallId = mallID
            };
            var sendResponse = await _client.PostAsync<MeiTuanMemberCardConfigRequest, ChannelPayResponse<MeiTuanMemberCardConfigResponse>>(methodPath, request);
            result.Code = sendResponse.Code;
            result.Message = sendResponse.Message;
            if (sendResponse.Code == 1)
            {
                result.Data = sendResponse.Data.IsEnablePointAuth;
            }
            return result;
        }
    }
}
