using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.DouDian
{
    /// <summary>
    /// 抖店售后单表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DouDianAfterOrder : Repository.IEntity.IAutoIncr<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 抖店订单表主键ID（DouDianOrder.ID）
        /// </summary>
        public string DDOrderID { get; set; }

        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 店铺ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 售后单ID
        /// </summary>
        public long AfterSaleID { get; set; }

        /// <summary>
        /// 售后状态：6-售后申请；7-售后退货中；8-【补寄\维修返回：售后待商家发货】；11-售后已发货；12-售后成功；13-【换货\补寄\维修返回：售后商家已发货，待用户收货】； 
        /// 14-【换货\补寄\维修返回：售后用户已收货】 ；27-拒绝售后申请；28-售后失败；29-售后退货拒绝；51-订单取消成功；53-逆向交易已完成；
        /// </summary>
        public int AfterSaleStatus { get; set; }

        /// <summary>
        /// 退款方式
        /// </summary>
        public int RefundType { get; set; }

        /// <summary>
        /// 退款状态;1-待退款;2-退款中;3-退款成功;4退款失败;5追缴成功;
        /// </summary>
        public int RefundStatus { get; set; }

        /// <summary>
        /// 售后总金额（含运费）
        /// </summary>
        public long RefundTotalAmount { get; set; }

        /// <summary>
        /// 售后运费
        /// </summary>
        public long RefundPostAmount { get; set; }

        /// <summary>
        /// 用户申请售后件数
        /// </summary>
        public int AfterSaleApplyCount { get; set; }

        /// <summary>
        /// 售后单关联订单信息
        /// </summary>
        public OrderInfo OrderInfo { get; set; }


        /// <summary>
        /// 售后单原始完整Json
        /// </summary>
        public string AfterOrderJson { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }

    /// <summary>
    /// 售后单关联订单信息
    /// </summary>
    public class OrderInfo
    {
        /// <summary>
        /// 店铺单ID
        /// </summary>
        public long ShopOrderID { get; set; }

        /// <summary>
        /// sku单信息
        /// </summary>
        public List<SkuOrderInfo> SkuOrderInfoList { get; set; }
    }

    /// <summary>
    /// sku单信息
    /// </summary>
    public class SkuOrderInfo
    {
        /// <summary>
        /// sku单ID
        /// </summary>
        public long SkuOrderID { get; set; }
        /// <summary>
        /// 对应猫酷退单ID（ReturnOrder.ID）
        /// </summary>
        public long McReturnOrderID { get; set; }

        /// <summary>
        /// 对应猫酷退单明细ID（OrderDetail.ID）
        /// </summary>
        public long McReturnOrderDetailID { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public int OrderStatus { get; set; }

        /// <summary>
        /// 买家实付金额（分）
        /// </summary>
        public long PayAmount { get; set; }

        /// <summary>
        /// 买家购买运费（分）
        /// </summary>
        public long PostAmount { get; set; }

        /// <summary>
        /// 订单件数
        /// </summary>
        public int ItemQuantity { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        #region 退款相关标志位
        /// <summary>
        /// 是否已申请退款（true：已申请退款，false：未申请退款，重试标志位）
        /// </summary>
        public bool IsApplyRefund { get; set; }

        /// <summary>
        /// 是否已退款（true：已退款，false：未退款，重试标志位）
        /// </summary>
        public bool IsRefund { get; set; }
        #endregion
    }
}
