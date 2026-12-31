using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Report
{
    public class OrderStatistics
    {
        public long MallID { get; set; }

        public long ShopID { get; set; }

        public string ShopName { get; set; }
        /// <summary>
        /// 订单实付金额（下单实际支付金额，包含退款，含运费）
        /// </summary>
        public decimal TotalPrice { get; set; }
        /// <summary>
        /// 订单实付积分（下单实际支付积分，包含退款，含运费）
        /// </summary>
        public decimal TotalPoints { get; set; }
        /// <summary>
        /// 订单人数（去重且不包含取消订单与超时订单）
        /// </summary>
        public long OrderPerson { get; set; }
        /// <summary>
        /// 订单笔数（不包含取消订单和超时自动关闭订单）
        /// </summary>
        public int OrderCount { get; set; }
        /// <summary>
        /// 订单总额（下单实际支付金额，不包含退款，含运费）
        /// </summary>
        public decimal OrderPrice { get; set; }
        /// <summary>
        /// 订单积分（下单实际支付积分，不包含退款，含运费）
        /// </summary>
        public decimal OrderPoints { get; set; }
        /// <summary>
        /// 退款金额（仅限退款 完成的金额）
        /// </summary>
        public decimal ReturnTotalPrice { get; set; }
        /// <summary>
        /// 退款积分（仅限退款 完成的积分）
        /// </summary>
        public decimal ReturnTotalPoints { get; set; }
        /// <summary>
        /// 退款人数（去重仅限退款成功）
        /// </summary>
        public decimal ReturnOrderPerson { get; set; }
        /// <summary>
        /// 退单笔数（仅限退款成功的订单）
        /// </summary>
        public int ReturnOrderCount { get; set; }
        /// <summary>
        /// 商户实收（商户账户实收金额）
        /// </summary>
        public decimal ShopTotalPrice { get; set; }
        /// <summary>
        /// 京东速配运费——应付金额
        /// </summary>
        public decimal JDPostFee { get; set; }
        /// <summary>
        /// 京东速配运费——用户实付运费
        /// </summary>
        public decimal JDPaidPostFee { get; set; }
        /// <summary>
        /// 普通运费——应付
        /// </summary>
        public decimal PostFee { get; set; }
        /// <summary>
        /// 普通运费——实付
        /// </summary>
        public decimal PaidPostFee { get; set; }

        /// <summary>
        /// 退款运费
        /// </summary>
        public decimal ReturnPostFee { get; set; }

        /// <summary>
        /// 会员折扣优惠金额
        /// </summary>
        public decimal MemberPromotion_Price { get; set; }
        /// <summary>
        /// 会员折扣优惠积分
        /// </summary>
        public decimal MemberPromotion_Ponts { get; set; }

        /// <summary>
        /// 优惠券优惠金额
        /// </summary>
        public decimal CouponPromotion_Price { get; set; }

        /// <summary>
        /// 所有补差
        /// </summary>
        public decimal SC_Price { get; set; }

        /// <summary>
        /// 满减优惠金额
        /// </summary>
        public decimal MoneyOffPromotion_Price { get; set; }

        /// <summary>
        /// 秒杀优惠金额
        /// </summary>
        public decimal SeckillPromotion_Price { get; set; }

        /// <summary>
        /// 拼团优惠金额
        /// </summary>
        public decimal GroupPromotion_Price { get; set; }

        /// <summary>
        /// 勋章优惠金额
        /// </summary>
        public decimal MedalPromotion_Price { get; set; }

        /// <summary>
        /// 抖音活动优惠金额
        /// </summary>
        public decimal TiktokPromotion_Price { get; set; }

        /// <summary>
        /// 积分抵现优惠金额
        /// </summary>
        public decimal PointsCashPromotion_Price { get; set; }

        /// <summary>
        /// 成本价
        /// </summary>
        public decimal CostPrice { get; set; }

        /// <summary>
        /// 总优惠
        /// </summary>
        public decimal TotalPrmotionPrice { get; set; }

    }

    public class OrderMv
    {
        public long ID { get; set; }

        public long GroupID { get; set; }
        public long ShopID { get; set; }

        public decimal TotalPoints { get; set; }
        public decimal TotalPoints2 { get; set; }
        public decimal? TotalPoints3 { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalPrice2 { get; set; }
        public decimal TotalPrice3 { get; set; }
        public decimal PostFee { get; set; }
        public decimal BackPostFee { get; set; }
        public decimal JDSendPostFee { get; set; }
        public Enum.TransportFormType TransportFormType { get; set; }
        public Enum.ProductSource3TP ProductSource3TP { get; set; }
        public long UID { get; set; }
    }

    public class ReturnOrderMv {
        public long ID { get; set; }
        public long GroupID { get; set; }
        public long ShopID { get; set; }
        public Enum.ReturnOrderStatus ReturnOrderStatus { get; set; }
        public decimal ReturnAmount { get; set; }
        public decimal ReturnBonus { get; set; }

        public long UID { get; set; }
    }
}
