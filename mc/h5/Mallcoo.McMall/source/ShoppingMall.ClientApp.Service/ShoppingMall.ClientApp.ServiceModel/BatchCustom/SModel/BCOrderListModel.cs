using Mallcoo.Lib.Enum;
using ShoppingMall.ClientApp.ServiceModel.Custom.Order;
using ShoppingMall.Enum;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.BatchCustom
{
    /// <summary>
    /// 批量定制单列表Model
    /// </summary>
    public class BCOrderListModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 订单流水号
        /// </summary>
        public string BCOrderNo { get; set; }

        /// <summary>
        /// 订单交易ID（支付用）
        /// </summary>
        public long OrderTradeID { get; set; }

        /// <summary>
        /// 分销单号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 订单总金额
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 订单总积分
        /// </summary>
        public decimal TotalPoints { get; set; }

        /// <summary>
        /// 订单总金额-退款金额
        /// </summary>
        public decimal TotalPrice2 { get; set; }

        /// <summary>
        /// 订单总积分-退款积分
        /// </summary>
        public decimal TotalPoints2 { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public BCOrderStatus BCOrderStatus { get; set; }

        /// <summary>
        /// 订单状态名称
        /// </summary>
        public string BCOrderStatusName { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        public DateTime OrderTime { get; set; }

        /// <summary>
        /// 支付剩余时间
        /// </summary>
        public DateTime? PayRemainTime { get; set; }

        /// <summary>
        /// 定制完成时间
        /// </summary>
        public DateTime CompleteTime { get; set; }

        /// <summary>
        /// 服务器时间
        /// </summary>
        public DateTime ServerTime { get; set; }

        /// <summary>
        /// 订单明细集合
        /// </summary>
        public List<BCustomOrderDetailListModel> OrderDetailList { get; set; }

        #region 可操作能力
        /// <summary>
        /// 订单可操作能力
        /// </summary>
        public OrderCanModel OrderCan { get; set; }
        #endregion

        #region 优惠金额
        /// <summary>
        /// 原始优惠金额
        /// </summary>
        public decimal PromotionPrice { get; set; }

        /// <summary>
        /// 退款过后的优惠金额 PromotionPrice-BackPromotionPrice
        /// </summary>
        public decimal SubPromotionPrice { get; set; }
        #endregion

        /// <summary>
        /// 退单状态 0 无退款 1 申请中 2 审核通过 3 打款中 4 驳回 5 退款完成
        /// </summary>
        public int ReturnStatus { get; set; }

        /// <summary>
        /// 退单ID
        /// </summary>
        public long BCOrderRefundID { get; set; }

    }

    /// <summary>
    /// 批量定制订单列表 订单详情Model
    /// </summary>
    public class BCustomOrderDetailListModel
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 订单总金额
        /// </summary>
        public decimal SubTotalPrice { get; set; }

        /// <summary>
        /// 订单总积分
        /// </summary>
        public decimal SubTotalPoints { get; set; }

        /// <summary>
        /// 订单总金额-退款金额
        /// </summary>
        public decimal SubTotalPrice2 { get; set; }

        /// <summary>
        /// 订单总积分-退款积分
        /// </summary>
        public decimal SubTotalPoints2 { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }


        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 属性值名称 | 红色,170
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 属性1名称
        /// </summary>
        public string Property1ValueName { get; set; }

        /// <summary>
        /// 属性2名称
        /// </summary>
        public string Property2ValueName { get; set; }

        /// <summary>
        /// 数量 Quantity 
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 商品原价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 商品售卖单价
        /// </summary>
        public decimal SalePrice { get; set; }

        /// <summary>
        /// 该商品对应的默认封面图片
        /// </summary>
        public string Photo { get; set; }
    }

}
