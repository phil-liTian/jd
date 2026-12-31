using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 批量定制 - 订单优惠明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BCOrderPromotionDetail : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        ///原订单ID
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 退款表ID
        /// </summary>
        public long ReturnOrderID { get; set; }
        /// <summary>
        /// 订单详情Id
        /// </summary>
        public long OrderDetailId { get; set; }
        /// <summary>
        /// 商品属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }
        /// <summary>
        /// 优惠明细类型 1 下单 2 退单
        /// </summary>
        public OrderPromotionDetailType Type { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单明细标识
        /// </summary>
        public  string OrderDetailNbr { get; set; }
        

        #region 商品积分金额换算比率
        /// <summary>
        /// 商品积分金额换算比率（金额）
        /// </summary>
        public decimal ProductMoney { get; set; }
        /// <summary>
        /// 商品积分金额换算比率（积分）
        /// </summary>
        public decimal ProductBonus { get; set; }
        #endregion

        /// <summary>
        /// 优惠明细
        /// </summary>
        public List<PromotionItem> PromotionItems { get; set; }

        /// <summary>
        /// 若是订单则为订单支付成功订单 若是退单 则是退款成功订单
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? OrderTime { get; set; } 

        #region other

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }


        /// <summary>
        /// 更新者ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新者姓名
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }


        #endregion

        /// <summary>
        /// 
        /// </summary>
        public BCOrderPromotionDetail()
        {
            PromotionItems = new List<PromotionItem>();
        }
    }

}
