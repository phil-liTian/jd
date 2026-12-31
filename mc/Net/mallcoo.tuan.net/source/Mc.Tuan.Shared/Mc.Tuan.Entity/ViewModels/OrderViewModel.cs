using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity.ViewModels
{
    [NotMapped]
    public class OrderViewModel : Order
    {
        /// <summary>
        /// 买家留言
        /// </summary>
        public string BuyerMessage { get; set; }
        /// <summary>
        /// 团购分类
        /// </summary>
        public string TuanCategoryName { get; set; }
        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 子订单编号
        /// </summary>
        public string OrderItemId { get; set; }
        /// <summary>
        /// 支付流水号
        /// </summary>
        public string OrderPayNumber { get; set; }

        /// <summary>
        /// 小计
        /// </summary>
        public decimal TotalAmount { get; set; }
        /// <summary>
        /// 拼单优惠
        /// </summary>
        public string GroupDiscount { get; set; }

        /// <summary>
        /// 拼单状态描述
        /// </summary>
        public string GroupStatusDesc { get; set; }

        /// <summary>
        /// 扣积分状态描述
        /// </summary>
        public string ScoreStatusDesc { get; set; }
        /// <summary>
        /// 订单状态描述
        /// </summary>
        public string OrderStatusDesc { get; set; }
        /// <summary>
        /// 是否拼主
        /// </summary>
        public bool IsGroupMaster { get; set; }
        /// <summary>
        /// 是否有退款
        /// </summary>
        public string RefundDesc { get; set; }
        /// <summary>
        /// 订单退款状态
        /// </summary>
        public OrderRefundStatus RefundStatus { get; set; }
        /// <summary>
        /// 退款状态
        /// </summary>
        public string RefundStatusDesc { get; set; }
        /// <summary>
        /// 退款现金【需求R2024080101579按子订单】
        /// </summary>
        public decimal RefundCash { get; set; }
        /// <summary>
        /// 退回积分【需求R2024080101579按子订单】
        /// </summary>
        public decimal ReturnScore { get; set; }
        /// <summary>
        /// 订单详情现金
        /// </summary>
        public decimal ItemCash { get; set; }
        /// <summary>
        /// 订单详情积分
        /// </summary>
        public decimal ItemScore { get; set; }

        /// <summary>
        /// 发券状态描述
        /// </summary>
        public string SendCouponStatusDesc { get; set; }
        /// <summary>
        /// 发券描述
        /// </summary>
        public string SendCouponDesc { get; set; }
        /// <summary>
        /// 会员等级优惠
        /// </summary>
        public string MemberLevelDiscount { get; set; }


        /// <summary>
        /// 支付渠道描述
        /// </summary>
        public string ChannelDesc { get; set; }

        /// <summary>
        /// 分账状态描述
        /// </summary>
        public string ShareStatusDesc { get; set; }






        public static OrderViewModel FromOrder(Order parent)
        {
            OrderViewModel child = new OrderViewModel();


            var parentType = typeof(Order);


            var properties = parentType.GetProperties();


            foreach (var propertie in properties)
            {
                if (propertie.CanRead && propertie.CanWrite)
                {
                    propertie.SetValue(child, propertie.GetValue(parent, null), null);
                }
            }


            return child;
        }
    }
}
