using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ServerHost.Controllers
{
    /// <summary>
    /// 资金相关请求的controller
    /// </summary>
    [Route("[controller]/[action]")]
    public class FundController : ApiControllerBase
    {
        readonly IFundService _fundService;



        public FundController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _fundService = ObjectFactory.GetInstance<IFundService>(_services);
        }

        /// <summary>
        /// 查询店铺相关情况
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<FundBalanceQueryResult>> FundBalanceQuery(FundBalanceQueryRequest request)
        {
            return await _fundService.FundBalanceQuery(request);
        }

        /// <summary>
        /// 资金提现
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<FundWithdrawResult>> FundWithdraw(FundWithdrawRequest request)
        {
            return await _fundService.FundWithdraw(request);
        }

        /// <summary>
        /// 提现记录，支持分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<FundWithDrawRecordResult>> FundWithDrawRecord(FundWithDrawRecordRequest request)
        {
            return await _fundService.FundWithDrawRecord(request);
        }

        /// <summary>
        /// 查询单次提现的明细数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<FundWithDrawRecordDetailResult>> FundWithDrawRecordDetail(FundWithDrawRecordDetailRequest request)
        {
            return await _fundService.FundWithDrawRecordDetail(request);
        }

        /// <summary>
        /// 查询电商平台账户实时余额API
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<string>> MerchantFundBalanceQuery(MerchantFundBalanceRequest request)
        {
            return await _fundService.MerchantFundBalanceQuery(request);
        }

        /// <summary>
        /// 结算中心资金使用确认,本接口额外编写提供给结算中心
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<SettlePayResponse<int>> SettlementConfirm(SettlementConfirmRequest request)
        {
            var response = await _fundService.SettlementConfirm(request);
            var result = new SettlePayResponse<int>()
            {
                Code = response.Code,
                Data = (int)response.Data.SettlementTransaction
            };
            return result;
        }

        /// <summary>
        /// 创建交易账单导出任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<bool>> CreateBillExportTask(BillExportRequest request)
        {
            return await _fundService.CreateMerchantBillExportTask(request);
        }

        /// <summary>
        /// 交易账单获取记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<BillAcquireRecordResult>> GetBillAcquireRecord(BillRecordRequest request)
        {
            return await _fundService.GetBillAcquireRecord(request);
        }
        /// <summary>
        /// 渠道账号信息查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<ChannelAccountInfoResult>> ChannelAccountInfoQuery(ChannelAccountInfoRequest request)
        {
            return await _fundService.ChannelAccountInfoQuery(request);
        }


        /// <summary>
        /// 查询店铺收支详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<FundReceiptExpenseQueryResult>> FundReceiptExpenseQuery(FundReceiptExpenseQueryRequest request)
        {
            return await _fundService.FundReceiptExpenseQuery(request);
        }

        /// <summary>
        /// 查询商户收款详情（商圈收付通）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<ShopPaymentDetailResult>>ShopPaymentDetailQuery(ShopPaymentDetailRequest request)
        {
            return await _fundService.GetShopPaymentDetail(request);
        }

    }
}
