using Mc.Invite.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Invite.MP.WebSite.Models.Coupon
{
    public class CouponPackageOrderExportModel
    {
        /// <summary>
        /// 礼包名称
        /// </summary>
        [SubDisplayName("礼包名称", 1)]
        public string RuleName { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        [SubDisplayName("订单编号", 2)]
        public string OrderNo { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        [SubDisplayName("下单时间", 3)]
        public string CreateTime { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        [SubDisplayName("支付时间", 4)]
        public string PayTime { get; set; }

        /// <summary>
        /// 礼包金额
        /// </summary>
        [SubDisplayName("礼包金额", 5)]
        public double Amount { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        [SubDisplayName("用户ID", 6)]
        public long UID { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        [SubDisplayName("用户姓名",7)]
        public string UserName { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        [SubDisplayName("用户手机号", 8)]
        public string Mobile { get; set; }

        /// <summary>
        /// 券发放状态
        /// </summary>
        [SubDisplayName("券发放状态", 11)]
        public string SendCouponStatus { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        [SubDisplayName("支付方式", 10)]
        public string PayType { get; set; }

        /// <summary>
        /// 状态(撤销|-1,待支付|1,已支付|2, 超时|-2)
        /// </summary>
        [SubDisplayName("订单状态", 9)]
        public string PayOrderStatus { get; set; }
    }
}