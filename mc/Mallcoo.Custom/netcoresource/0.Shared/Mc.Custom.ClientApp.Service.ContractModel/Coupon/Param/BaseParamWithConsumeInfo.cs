using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Param
{
    public class BaseParamWithConsumeInfo : BaseParamWithShopId
    {
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 消费时间
        /// </summary>
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 本次消费总金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        public override bool Verify()
        {
            if (base.Verify() == true)
            {
                if (string.IsNullOrWhiteSpace(Mobile) && string.IsNullOrWhiteSpace(CardNo) || string.IsNullOrWhiteSpace(TradeSerialNo) || Amount <= 0)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            return false;
        }
    }
}
