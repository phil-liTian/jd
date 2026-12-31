using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.ChannelPay;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Service.ChannelPay
{
    /// <summary>
    /// pay channel service
    /// </summary>
    public partial class ChannelPayService
    {
        private static RpcHttpClient _client;

        /// <summary>
        /// 初始化支付中心
        /// </summary>
        public static void Init(RpcHttpClient client)
        {
            _instance = new ChannelPayService(client);
        }
        private ChannelPayService(RpcHttpClient client)
        {
            _client = client;
        }

        private static ChannelPayService _instance;

        /// <summary>
        /// 单例
        /// </summary>
        public static ChannelPayService Instance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行ChannelPayService.Init()初始化");
                }
                return _instance;
            }
        }


        /// <summary>
        /// 获取通联账户余额
        /// </summary>
        /// <returns></returns>
        public async Task<ChannelPayResponse<GetAllInPayBalanceResponse>> GetAllInPayBalance(string cusId,string orgId)
        {
            GetAllInPayBalanceRequest request = new GetAllInPayBalanceRequest();
            request.OrgId = orgId;
            request.CusId = cusId;
            return await _client.PostAsync<GetAllInPayBalanceRequest, ChannelPayResponse<GetAllInPayBalanceResponse>>(UrlConfig.GetAllInPayBalance, request);
        }

    }
}
