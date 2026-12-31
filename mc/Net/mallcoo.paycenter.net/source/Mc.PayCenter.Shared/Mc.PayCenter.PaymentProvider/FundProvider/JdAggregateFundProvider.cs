using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.PaymentProvider.FundProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.SDK;
using Mc.PayCenter.Util;
using MongoDB.Bson.Serialization;

namespace Mc.PayCenter.PaymentProvider
{
    /// <summary>
    /// 聚合资金管理相关实现
    /// </summary>
    [DependencyIoc(typeof(IFundProvider), (int)PayChannel.JdAggregate)]
    public class JdAggregateFundProvider : BaseFundProvider<JdaPayAccount>
    {

        public JdAggregateFundProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
                
        }


        /// <summary>
        /// 查询账户相关信息
        /// </summary>
        /// <param name="mchNo"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<FundBalance> FundBalanceQuery(string mchNo, JdaPayAccount account)
        {
            FundBalance result = new FundBalance();
            result.available_amount = 0;
            result.pending_amount = 0;
            result.CanGetAmount = false;
            result.CanGetFundDetail = true;
            result.CanWithdrawal = false;
            result.Remark = "账户资金会自动提现至进件时填写的银行卡内，白条分期、微信、支付宝T+1，POS机收款T+3";
            result.CanGetPaymentDetail = false;
            result.ReceivedAmount = 0;
            return result;
        }

        /// <summary>
        /// 查询账号资金相关信息
        /// </summary>
        /// <param name="config"></param>
        /// <param name="shopAccount"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<FundBalance> ShopFundRelevantInfoQuery(ApplyAccountConfig config, ShopAccount shopAccount, JdaPayAccount account)
        {
            FundBalance result = new FundBalance();
            result.available_amount = 0;
            result.pending_amount = 0;
            result.CanGetAmount = false;
            result.CanGetFundDetail = true;
            result.CanWithdrawal = false;
            result.Remark = "账户资金会自动提现至进件时填写的银行卡内，白条分期、微信、支付宝T+1，POS机收款T+3";
            result.CanGetPaymentDetail = false;
            result.ReceivedAmount = 0;

            result.CanGetFundOverseaDetail = false;
            //计算可出境金额
            result.FundOverseaAmount = 0;

            //获取聚合账号扩展信息
            var jdaAccount = BsonSerializer.Deserialize<JdaApplyAccountExtend>(config.ApplyAccountExtend);
            if (jdaAccount == null || string.IsNullOrEmpty(jdaAccount.BankAccountNum))
            {
                throw new McPayException(ResponseCode.CurrentShopAccountNotFoundOrComplete);
            }
            result.BankCardNo = jdaAccount.BankAccountNum;
            result.BankType = BankType.BCM;
            result.MchNo = config.ChannelMerchantNum;
            return result;
        }

        /// <summary>
        /// 提现功能
        /// </summary>
        /// <param name="withdraw"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override Task<FundWithdrawResult> FundWithdraw(FundWithdraw withdraw, JdaPayAccount account)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 提现状态不查询
        /// </summary>
        /// <param name="withdraw"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override Task<FundWithdrawStateQueryResult> FundWithdrawStateQuery(FundWithdraw withdraw, JdaPayAccount account)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 服务商账单信息
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public override Task<string> MerchantFundBalanceQuery(JdaPayAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ShopAccountFundBalance> GetShopAccountFundBalance(ApplyAccountConfig config, ShopAccount shopAccount, JdaPayAccount account)
        {
            throw new NotImplementedException();
        }
    }
}
