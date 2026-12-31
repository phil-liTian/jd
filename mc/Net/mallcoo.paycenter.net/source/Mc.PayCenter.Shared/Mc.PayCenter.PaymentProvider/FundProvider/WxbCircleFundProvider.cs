using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.SDK;
using Mc.PayCenter.Util;
using MongoDB.Bson.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.PaymentProvider.FundProvider
{
    /// <summary>
    /// 商圈收付通资金管理相关实现
    /// </summary>
    [DependencyIoc(typeof(IFundProvider), (int)PayChannel.WxBusinessCirclePay)]
    public class WxbCircleFundProvider : BaseFundProvider<WxPayNewAccount>
    {

        public WxbCircleFundProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            
        }

        public override Task<FundBalance> FundBalanceQuery(string mchNo, WxPayNewAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<FundWithdrawResult> FundWithdraw(FundWithdraw withdraw, WxPayNewAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<FundWithdrawStateQueryResult> FundWithdrawStateQuery(FundWithdraw withdraw, WxPayNewAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ShopAccountFundBalance> GetShopAccountFundBalance(ApplyAccountConfig config, ShopAccount shopAccount, WxPayNewAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<string> MerchantFundBalanceQuery(WxPayNewAccount account)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// 查询账号资金相关信息
        /// </summary>
        /// <param name="config"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<FundBalance> ShopFundRelevantInfoQuery(ApplyAccountConfig config, ShopAccount shopAccount, WxPayNewAccount account)
        {
            FundBalance result = new FundBalance();
            result.available_amount = 0;
            result.pending_amount = 0;
            result.CanGetAmount = false;
            result.CanGetFundDetail = false;
            result.CanWithdrawal = false;
            result.Remark = "交易成功后资金会自动分账至绑定的微信收款账号内";
            result.CanGetPaymentDetail = true;
            result.CanGetReceivedAmount = true;
            result.CanGetInvoiceDetail = true;

            result.CanGetFundOverseaDetail = false;
            //计算可出境金额
            result.FundOverseaAmount = 0;

            //获取分账完成的分账单
            var shareOrders = await _sharingProfitOrderRep.GetOrdersByMchIdAndChannel(shopAccount.ID, (int)PayChannel.WxBusinessCirclePay);
            //获取回退成功的分账回退单
            var shareReturnOrders = await _sharingProfitReturnOrderRep.GetReturnOrdersByMchIdAndChannel(shopAccount.ID, (int)PayChannel.WxBusinessCirclePay);
            var receiptAmount = shareOrders != null && shareOrders.Count > 0 ? shareOrders.Sum(p => p.Amount) : 0;
            var expenseAmount = shareReturnOrders != null && shareReturnOrders.Count > 0 ? shareReturnOrders.Sum(p => p.ReturnAmount) : 0;
            //到账金额，以分为单位
            var receiveAmount = receiptAmount - expenseAmount;
            result.ReceivedAmount = receiveAmount > 0 ? Convert.ToDecimal(receiveAmount / 100.0) : 0;
            result.BankCardNo = "";
            result.BankType = BankType.BCM;
            result.MchNo = config.ChannelMerchantNum;
            return result;
        }
    }
}
