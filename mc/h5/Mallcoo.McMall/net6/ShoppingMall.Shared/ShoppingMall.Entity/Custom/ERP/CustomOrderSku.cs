using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.ERP
{
    /// <summary>
    /// 订单商品明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomOrderSku : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }


        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 定制单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 定制单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 当前酒窖ID
        /// </summary>
        public long CellarID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品属性值Ids
        /// </summary>
        public string PropertyValuIds { get; set; }

        /// <summary>
        /// 商品SKU编号
        /// </summary>
        public string ProductSpecCode { get; set; }

        /// <summary>
        /// 商品码
        /// </summary>
        public string BarCode { get; set; }

        /// <summary>
        /// 对应仓库编号
        /// </summary>
        public string WareHouseNum { get; set; }

        /// <summary>
        /// 对应仓库货架编号
        /// </summary>
        public string ShelfNum { get; set; }

        /// <summary>
        /// 对应仓库货架网格编号
        /// </summary>
        public string GridNum { get; set; }

        /// <summary>
        /// 订单商品状态
        /// </summary>
        public CustomOrderSkuStatus OrderSkuStatus { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperateTime { get; set; }
    }
}
