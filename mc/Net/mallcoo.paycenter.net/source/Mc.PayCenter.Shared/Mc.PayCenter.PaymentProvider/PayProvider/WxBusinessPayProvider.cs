using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Entity.PlatformAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.SDK.WxBusinessPay;
using Mc.PayCenter.SDK.WxBusinessPay.Response;
using Mc.PayCenter.Util;
using System.Security.Cryptography.X509Certificates;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.WxBusinessPay)]
    public class WxBusinessPayProvider : ProviderBase<WxBusinessPayAccount>
    {
        protected readonly IPayAccountService _payAccountService;

        protected readonly IRegionService _regionService;

        public WxBusinessPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(WxBusinessPayProvider)), _services)
        {
            _payAccountService = ObjectFactory.GetInstance<IPayAccountService>(_services);

            _regionService = ObjectFactory.GetInstance<IRegionService>(_services);
        }

        #region 不用

        protected override Task<RefundCreateResult> DoRefund(RefundOrder order, WxBusinessPayAccount account)
        {
            throw new NotImplementedException();
        }

        protected override Task DoRefundQuery(RefundOrder order, WxBusinessPayAccount account)
        {
            throw new NotImplementedException();
        }

        protected override Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, WxBusinessPayAccount account)
        {
            throw new NotImplementedException();
        }

        protected override IPayNotify GetPayNotify(string notify, int channel)
        {
            throw new NotImplementedException();
        }

        protected override Task<PayParams> GetPayParams(PaymentOrder order, WxBusinessPayAccount account, string openid, string returnUrl, string flowId)
        {
            throw new NotImplementedException();
        }

        protected override string Succuess(WxBusinessPayAccount account)
        {
            throw new NotImplementedException();
        }

        protected override bool ValidateRefundAccount(WxBusinessPayAccount account, WxBusinessPayAccount currentAccount, out ResponseCode code)
        {
            throw new NotImplementedException();
        }

        protected override bool ValidateSign(string notify, WxBusinessPayAccount account)
        {
            throw new NotImplementedException();
        }

        protected override bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg)
        {
            throw new NotImplementedException();
        }
        #endregion

        /// <summary>
        /// 获取支付平台证书列表
        /// </summary>
        /// <param name="x509"></param>
        /// <returns></returns>
        public async Task<GetPayPlatformCertListResponse> GetPayPlatformCertList(X509Certificate2 x509)
        {
            //调用微信接口获取支付平台证书列表
            var result = await WxBusinessPayUtil.GetPayPlatformCertList(x509);
            return result;
        }
        /// <summary>
        /// 查询进件状态
        /// </summary>
        /// <param name="x509"></param>
        /// <param name="outRequestNo"></param>
        /// <returns></returns>
        public async Task<ApplyMentStateQueryResponse> QueryApplyState(X509Certificate2 x509, string outRequestNo, PlatformAccount account)
        {
            //调用微信接口获取支付平台证书列表
            var result = await WxBusinessPayUtil.QueryApplyState(x509, outRequestNo, account);
            return result;
        }

        /// <summary>
        /// 创建进件工单
        /// </summary>
        /// <param name="x509"></param>
        /// <param name="applyMentInfo"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task<WxApplyMentOrderResponse> CreateApplyMentOrder(X509Certificate2 x509, ShopApplyMentsInfo applyMentInfo, PlatformAccount account)
        {
            var result = await WxBusinessPayUtil.CreateApplyMentOrder(x509, applyMentInfo, account);
            return result;
        }
        /// <summary>
        /// 微信图片上传
        /// </summary>
        /// <param name="x509"></param>
        /// <param name="imageUrl"></param>
        /// <returns></returns>
        public async Task<WxMediaUploadResponse> WxMediaUpload(X509Certificate2 x509, string imageUrl, PlatformAccount account)
        {
            var result = await WxBusinessPayUtil.WxMediaUpload(x509, imageUrl, account);
            return result;
        }

        /// <summary>
        /// 修改结算信息
        /// </summary>
        /// <param name="x509"></param>
        /// <param name="request"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task<WxModifySettleMentResponse> ModifySettlement(X509Certificate2 x509, Protocol.ModifySettleMentRequest request, PlatformAccount account)
        {
            var result = await WxBusinessPayUtil.ModifySettlement(x509, request, account);
            return result;
        }

        /// <summary>
        /// 修改结算信息Job执行方法
        /// </summary>
        /// <param name="x509"></param>
        /// <param name="request"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task<Tuple<WxModifySettleMentResponse, string, string>> ModifySettlementWithJob(X509Certificate2 x509, Protocol.ModifySettleMentRequest request, PlatformAccount account)
        {
            var result = await WxBusinessPayUtil.ModifySettlementWithJob(x509, request, account);
            return result;
        }
        /// <summary>
        /// 查询结算账户api
        /// </summary>
        /// <param name="x509"></param>
        /// <param name="subMchId"></param>
        /// <returns></returns>
        public async Task<ApplyMentQuerySettlementResponse> QuerySettlementInfo(X509Certificate2 x509, string subMchId, PlatformAccount account)
        {
            //调用微信接口获取支付平台证书列表
            var result = await WxBusinessPayUtil.QuerySettlementInfo(x509, subMchId, account);
            return result;
        }

    }
}
