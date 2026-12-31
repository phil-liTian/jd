using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 提货券
    /// </summary>
    public class CouponResponse
    {
        public DeliveryCouponSModel Coupon { get; set; }

        public List<OrderDetailSModel> OrderDetailSModelList;
    }

    #region 提货券 DeliveryCouponSModel
    /// <summary>
    /// 提货券
    /// </summary>
    public class DeliveryCouponSModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 提货券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单总价
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 订单总积分
        /// </summary>
        public decimal? TotalPoint { get; set; }

        /// <summary>
        /// 订单支付方式
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        /// 是否积分抵扣
        /// </summary>
        public bool MemberPay { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }

        #region 下单用户
        /// <summary>
        /// 下单用户ID
        /// </summary>
        public long UseID { get; set; }

        /// <summary>
        /// 下单用户名称
        /// </summary>
        public string UseName { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string UseMobile { get; set; }
        #endregion

        /// <summary>
        /// 服务费率(%)
        /// </summary>
        public int SettlementRate { get; set; }

        /// <summary>
        /// 提货卷使用状态(-2：不可用,-1：已过期,1:未使用,2：已使用,5：申请退款中,6：退款已审核,7：退款已完成)
        /// </summary>
        public DeliveryCouponUseStatus UseStatus { get; set; }

        /// <summary>
        /// 提货卷付款状态
        /// </summary>
        public DeliveryCouponPayStatus PayStatus { get; set; }

        /// <summary>
        /// 状态修改时间
        /// </summary>
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 提货卷有限期开始时间
        /// </summary>
        public DateTime StartValidityTime { get; set; }

        /// <summary>
        /// 提货卷有限期结束时间
        /// </summary>
        public DateTime? EndValidityTime { get; set; }

        /// <summary>
        /// 验证码,支付成功后赋值
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 验证码,支付成功后赋值
        /// </summary>
        public string VCode_Split { get; set; }

        /// <summary>
        /// 验证码,支付成功后赋值，可被猫管家核销的完整路径
        /// </summary>
        public string VCode_href { get; set; }

        /// <summary>
        /// 使用提货券的商户ID
        /// </summary>
        public long? UsedShopID { get; set; }

        /// <summary>
        /// 使用时间
        /// </summary>
        public DateTime? UsedTime { get; set; }
    }
    #endregion
}
