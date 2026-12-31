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
    /// 抖店订单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DouDianOrder : Repository.IEntity.IAutoIncr<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 店铺ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 店铺名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 抖音小程序ID
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// 用户唯一id，规则详见：https://op.jinritemai.com/docs/guide-docs/1368/4416
        /// </summary>
        public string DoudianOpenID { get; set; }

        /// <summary>
        /// 父订单ID
        /// </summary>
        public string OrderID { get; set; }

        /// <summary>
        /// 对应猫酷订单交易ID（OrderTrade.ID）
        /// </summary>
        public long McOrderTradeID { get; set; }

        /// <summary>
        /// 对应猫酷订单ID（Order.ID）
        /// </summary>
        public long McOrderID { get; set; }

        /// <summary>
        /// 订单状态1 待确认/待支付（订单创建完毕）105 已支付 2 备货中 101 部分发货 3 已发货（全部发货）4 已取消5 已完成（已收货）
        /// </summary>
        public int OrderStatus { get; set; }

        /// <summary>
        /// 主流程状态，1 待确认/待支付（订单创建完毕）103 部分支付105 已支付2 备货中101 部分发货3 已发货（全部发货）4 已取消5 已完成（已收货）21 发货前退款完结22 发货后退款完结39 收货后退款完结
        /// </summary>
        public int MainStatus { get; set; }

        /// <summary>
        /// 抖店订单创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OrderCreateTime { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PayTime { get; set; }

        /// <summary>
        /// 订单过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OrderExpireTime { get; set; }

        /// <summary>
        /// 订单完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FinishTime { get; set; }

        /// <summary>
        /// 订单详情信息，一个主订单下有可以最大返回40个子订单
        /// </summary>
        public List<DouDianSkuOrder> SkuOrderList { get; set; }

        /// <summary>
        /// 订单原始完整Json
        /// </summary>
        public string OrderJson { get; set; }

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
    /// 子订单
    /// </summary>
    public class DouDianSkuOrder
    {
        /// <summary>
        /// 店铺子订单号，抖店平台生成，平台下唯一；注意：一笔订单下有一个子订单和父订单单号相同。
        /// </summary>
        public string OrderID { get; set; }

        /// <summary>
        /// 对应猫酷订单明细ID（OrderDetail.ID）
        /// </summary>
        public long McOrderDetailID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductId { get; set; }

        /// <summary>
        /// 商品skuId
        /// </summary>
        public long SkuId { get; set; }

        /// <summary>
        /// 商品外部编码
        /// </summary>
        public string OutProductId { get; set; }

        /// <summary>
        /// 外部Skuid
        /// </summary>
        public string OutSkuId { get; set; }

        /// <summary>
        /// sku编码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 订单商品数量
        /// </summary>
        public int ItemNum { get; set; }
    }
}
