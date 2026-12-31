using Mc.Coupon.API.ClientCode;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupons.CouponPackage
{
    public class BuyCouponPackageModel
    {
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 支付订单ID
        /// </summary>
        public string PayOrderID { get; set; }
    }

    public class BuyCouponPackageOrderModel
    {
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 礼包金额
        /// </summary>
        public string Amount { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 状态(撤销|-1,待支付|1,已支付|2, 超时|-2)
        /// </summary>
        public PayOrderStatus PayOrderStatus { get; set; }

        public string PayOrderStatusName  { get{
                if (PayOrderStatus == PayOrderStatus.WaitPay )
                {
                    return "待支付";
                }
                if (PayOrderStatus == PayOrderStatus.Payed)
                {
                    return "已支付";
                }
                if (PayOrderStatus == PayOrderStatus.Cencel)
                {
                    return "已取消";
                }
                if (PayOrderStatus == PayOrderStatus.Out)
                {
                    return "超时取消";
                }
                if (PayOrderStatus == PayOrderStatus.RefundSuccess)
                {
                    return "退款成功";
                }
                if (PayOrderStatus == PayOrderStatus.Refunding)
                {
                    return "退款中";
                }
                return "";
            }
        }

        /// <summary>
        /// 支付订单ID
        /// </summary>
        public string PayOrderID { get; set; }

        /// <summary>
        /// 支付url
        /// </summary>
        public string PayUrl { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 礼包名称
        /// </summary>
        public string RuleName { get; set; }

        /// <summary>
        /// 当前时间
        /// </summary>
        public DateTime CurrentTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime ExpiredTime { get; set; }
    }
}
