using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.ERP
{

    /// <summary>
    /// 移库单明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomOrderTransferDetail:BaseEntity, Repository.IEntity.IAutoIncr<long>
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
        /// 移库单单号
        /// </summary>
        public string TransferNo { get; set; }

        /// <summary>
        /// 定制单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 定制单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 移库单ID
        /// </summary>
        public long OrderTransferID { get; set; }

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
        /// 订单商品明细ID
        /// </summary>
        public long CustomOrderSkuID { get; set; }

        /// <summary>
        /// 原对应仓库编号
        /// </summary>
        public string OriginalWareHouseNum { get; set; }

        /// <summary>
        /// 原对应仓库货架编号
        /// </summary>
        public string OriginalShelfNum { get; set; }

        /// <summary>
        /// 原对应仓库货架网格编号
        /// </summary>
        public string OriginalGridNum { get; set; }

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
        /// 移库单明细状态
        /// </summary>
        public int TransferDetailStatus { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CustomOrderTransferDetail() {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
