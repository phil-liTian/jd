using Mallcoo.Lib.Enum;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Inventory.Model
{
    public class Tender
    {
        /// <summary>
        /// 支付方式代码
        /// </summary>
        public TenderEnum TenderCode { get; set; }

        /// <summary>
        /// 付款金额（用积分支付时，此处为支付的积分）
        /// </summary>
        public decimal PayAmount { get; set; }

        /// <summary>
        /// 找零金额（默认0）
        /// </summary>
        public decimal ChangeAmount { get; set; }

        /// <summary>
        /// 多付金额（默认0）
        /// </summary>
        public decimal ExcessAmount { get; set; }

        /// <summary>
        /// 根据订单支付方式获取第三方对应的支付代码
        /// </summary>
        /// <param name="payType"></param>
        public static TenderEnum GetTenderCode(PayType payType)
        {
            TenderEnum tc;
            switch (payType)
            {
                case PayType.AliPay:
                case PayType.AliPayWap:
                    tc = TenderEnum.ZF;
                    break;
                case PayType.MemberPoint:
                    tc = TenderEnum.JF;
                    break;
                case PayType.WeixinPay:
                case PayType.MpPay:
                    tc = TenderEnum.WX;
                    break;
                case PayType.Cash:
                    tc = TenderEnum.CH;
                    break;
                case PayType.EBank:
                case PayType.UnionPay:
                case PayType.UnionPayAllWay:
                case PayType.UnionPayControl:
                    tc = TenderEnum.CI;
                    break;
                default:
                    tc = TenderEnum.JF;
                    break;
            }
            return tc;
        }
    }

    public enum TenderEnum
    {
        /// <summary>
        /// 良币 | 1
        /// </summary>
        JF = 1,
        /// <summary>
        /// 现金 | 2
        /// </summary>
        CH = 2,
        /// <summary>
        /// 银行卡 | 3
        /// </summary>
        CI = 3,
        /// <summary>
        /// 支付宝 | 4
        /// </summary>
        ZF = 4,
        /// <summary>
        /// 微信 | 5
        /// </summary>
        WX = 5
    }
}
