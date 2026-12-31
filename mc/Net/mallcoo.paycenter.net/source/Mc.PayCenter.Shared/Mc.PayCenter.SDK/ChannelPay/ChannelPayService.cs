using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Entity.Subsidies;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.ChannelPay;
using Mc.PayCenter.SDK.AllInPay.Request.Subsidy;
using Mc.PayCenter.SDK.AllInPay.Response.Subsidy;
using Raven.Rpc.HttpProtocol;

namespace Mc.PayCenter.SDK.ChannelPay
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
        public async Task<ChannelPayResponse<GetAllInPayBalanceResponse>> GetAllInPayBalance(string cusId,string orgId,string channel)
        {
            GetAllInPayBalanceRequest request = new GetAllInPayBalanceRequest();
            request.OrgId = orgId;
            request.CusId = cusId;
            request.Channel = channel;
            return await _client.PostAsync<GetAllInPayBalanceRequest, ChannelPayResponse<GetAllInPayBalanceResponse>>(UrlConfig.GetAllInPayBalance, request);
        }

        /// <summary>
        /// 请求补差
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="mchNo"></param>
        /// <param name="recMchNo"></param>
        /// <returns></returns>
        public async Task<Tuple<AllInSubsidyCreateRequest, ChannelPayResponse<AllInSubsidyCreateResponse>>> SubsidyCreate(SubsidyCombineOrder order, AllInSharingAccount account, string mchNo, string recMchNo)
        {
            AllInSubsidyCreateRequest request = new AllInSubsidyCreateRequest(order, account)
            {
                MerchantId = mchNo,
                RecMchId = recMchNo,
            };
            var channelPayResponse = await _client.PostAsync<AllInSubsidyCreateRequest, ChannelPayResponse<AllInSubsidyCreateResponse>>(UrlConfig.Transfer, request);
            return new Tuple<AllInSubsidyCreateRequest, ChannelPayResponse<AllInSubsidyCreateResponse>>(request, channelPayResponse);
        }

        /// <summary>
        /// 补差结果查询
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<AllInSubsidyCreateRequest, ChannelPayResponse<AllInSubsidyCreateResponse>>> SubsidyQuery(SubsidyCombineOrder order, AllInSharingAccount account)
        {
            AllInSubsidyCreateRequest request = new AllInSubsidyCreateRequest(account)
            {
                MerchantId = order.SPMchNo,
                FlowId = order.SubsidyProfitFlowId,
                Channel = order.SharingChannel.ToString(),
            };
            var channelPayResponse = await _client.PostAsync<AllInSubsidyCreateRequest, ChannelPayResponse<AllInSubsidyCreateResponse>>(UrlConfig.TransferQuery, request);
            return new Tuple<AllInSubsidyCreateRequest, ChannelPayResponse<AllInSubsidyCreateResponse>>(request, channelPayResponse);
        }

        /// <summary>
        /// 执行分账任务
        /// </summary>
        /// <param name="shareOrder"></param>
        /// <param name="account"></param>
        /// <param name="subMchNo">分账出资方商户号</param>
        /// <param name="receiveMchNo">分账接收方商户号</param>
        /// <param name="shareFlowId">分账流水单号</param>
        /// <returns></returns>
        public async Task<Tuple<AllInSharingCreateRequest, ChannelPayResponse<AllInSharingCreateResponse>>> OrderSharingExcute(SharingCombineProfitOrder shareOrder, AllInSharingAccount account, string subMchNo, string receiveMchNo, string shareFlowId = "")
        {
            AllInSharingCreateRequest request = new AllInSharingCreateRequest(shareOrder, account)
            {
                MerchantId = subMchNo,
                RecMchId = receiveMchNo,
                FlowId = shareFlowId,
            };
            var channelPayResponse = await _client.PostAsync<AllInSharingCreateRequest, ChannelPayResponse<AllInSharingCreateResponse>>(UrlConfig.Transfer, request);
            return new Tuple<AllInSharingCreateRequest, ChannelPayResponse<AllInSharingCreateResponse>>(request, channelPayResponse);
        }

        /// <summary>
        /// 执行分账查询任务
        /// </summary>
        /// <param name="shareOrder"></param>
        /// <param name="financedMchNo"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task<Tuple<AllInSharingCreateRequest, ChannelPayResponse<AllInSharingCreateResponse>>> OrderSharingQuery(SharingCombineProfitOrder shareOrder, string financedMchNo, AllInSharingAccount account)
        {
            AllInSharingCreateRequest request = new AllInSharingCreateRequest(account)
            {
                MerchantId = financedMchNo,
                FlowId = shareOrder.ShareFlowId,
                Channel = shareOrder.SharingChannel.ToString(),
            };
            var channelPayResponse = await _client.PostAsync<AllInSharingCreateRequest, ChannelPayResponse<AllInSharingCreateResponse>>(UrlConfig.TransferQuery, request);
            return new Tuple<AllInSharingCreateRequest, ChannelPayResponse<AllInSharingCreateResponse>>(request, channelPayResponse);
        }

        /// <summary>
        /// 提现
        /// </summary>
        /// <param name="withdraw"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task<Tuple<AllInFundWithdrawRequest, ChannelPayResponse<AllInFundWithdrawResponse>>> FundWithdraw(FundWithdraw withdraw, AllInSharingAccount account) {

            AllInFundWithdrawRequest request=new AllInFundWithdrawRequest();
            request.AppId = "";
            request.Summary = "";
            request.OrgId = account.OrgId;
            request.Cusid = withdraw.MchNo;
            request.FlowId = withdraw.ID;
            request.Channel = ((PayChannel)withdraw.Channel).ToString();
            request.WithdrawAmount = Convert.ToInt64(withdraw.Amount * 100);
            var channelPayResponse = await _client.PostAsync<AllInFundWithdrawRequest, ChannelPayResponse<AllInFundWithdrawResponse>>(UrlConfig.FundWithdraw, request);
            return new Tuple<AllInFundWithdrawRequest, ChannelPayResponse<AllInFundWithdrawResponse>>(request, channelPayResponse);

        }

        /// <summary>
        /// 提现查询
        /// </summary>
        /// <param name="withdraw"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task<Tuple<AllInFundWithDrawQueryRequest, ChannelPayResponse<AllInFundWithDrawQueryResponse>>> FundWithDrawQuery(FundWithdraw withdraw, AllInSharingAccount account) {
            AllInFundWithDrawQueryRequest request=new AllInFundWithDrawQueryRequest();
            request.AppId = "";
            request.Cusid = withdraw.MchNo;
            request.FlowId = withdraw.ID;
            request.OrgId= account.OrgId;
            request.Channel = ((PayChannel)withdraw.Channel).ToString();
            var channelPayResponse = await _client.PostAsync<AllInFundWithDrawQueryRequest, ChannelPayResponse<AllInFundWithDrawQueryResponse>>(UrlConfig.FundWithdrawQuery, request);
            return new Tuple<AllInFundWithDrawQueryRequest, ChannelPayResponse<AllInFundWithDrawQueryResponse>>(request, channelPayResponse);
        }

    }
}
