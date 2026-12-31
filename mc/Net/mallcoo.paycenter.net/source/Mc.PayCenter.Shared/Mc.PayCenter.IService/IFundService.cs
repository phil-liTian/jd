using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IService
{

    public interface IFundService
    {
        /// <summary>
        /// 查询店铺相关情况
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<FundBalanceQueryResult>> FundBalanceQuery(FundBalanceQueryRequest request);

        /// <summary>
        /// 资金提现
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<FundWithdrawResult>> FundWithdraw(FundWithdrawRequest request);

        /// <summary>
        /// 提现记录，支持分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<FundWithDrawRecordResult>> FundWithDrawRecord(FundWithDrawRecordRequest request);

        /// <summary>
        /// 查询单次提现的明细数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<FundWithDrawRecordDetailResult>> FundWithDrawRecordDetail(FundWithDrawRecordDetailRequest request);

        /// <summary>
        /// 结算中心资金使用确认,本接口额外编写提供给结算中心
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<SettlementConfirmResult>> SettlementConfirm(SettlementConfirmRequest request);

        /// <summary>
        /// 查询电商平台账户实时余额API
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<string>> MerchantFundBalanceQuery(MerchantFundBalanceRequest request);

        /// <summary>
        /// 创建商户账单导出任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<bool>> CreateMerchantBillExportTask(BillExportRequest request);

        /// <summary>
        /// 资金账单获取记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<BillAcquireRecordResult>> GetBillAcquireRecord(BillRecordRequest request);


        /// <summary>
        /// 渠道账户信息查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<ChannelAccountInfoResult>> ChannelAccountInfoQuery(ChannelAccountInfoRequest request);

        /// <summary>
        /// 查询商户收支详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<FundReceiptExpenseQueryResult>> FundReceiptExpenseQuery(FundReceiptExpenseQueryRequest request);


        /// <summary>
        /// 查询商户收款详情（商圈收付通）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<ShopPaymentDetailResult>> GetShopPaymentDetail(ShopPaymentDetailRequest request);
    }
}
