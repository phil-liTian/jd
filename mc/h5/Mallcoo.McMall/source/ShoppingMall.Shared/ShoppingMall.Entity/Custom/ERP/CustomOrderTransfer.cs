using Mallcoo.Lib.Enum;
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
    /// 移库单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomOrderTransfer :  Repository.IEntity.IAutoIncr<long>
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
        /// 关联转库单ID
        /// </summary>
        public long RenewOrderID { get; set; }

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
        /// 原酒窖ID
        /// </summary>
        public long OriginalCellarID { get; set; }

        /// <summary>
        /// 原酒窖寄存方式
        /// </summary>
        public string OriginalDepositName { get; set; }

        /// <summary>
        /// 移库酒窖ID
        /// </summary>
        public long CellarID { get; set; }

        /// <summary>
        /// 新寄存配置ID
        /// </summary>
        public long DepositID { get; set; }

        /// <summary>
        /// 新寄存配置唯一标识
        /// </summary>
        public string DUniqueID { get; set; }

        /// <summary>
        /// 新寄存方式名称
        /// </summary>
        public string DepositName { get; set; }

        /// <summary>
        /// 移库数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品图片
        /// </summary>
        public string ProductPhoto { get; set; }

        /// <summary>
        /// 商品属性值Ids
        /// </summary>
        public string PropertyValuIds { get; set; }

        /// <summary>
        /// 商品SKU编号
        /// </summary>
        public string ProductSpecCode { get; set; }

        /// <summary>
        /// 移库单状态
        /// </summary>
        public TransferStatusEnum TransferStatus { get; set; }

        /// <summary>
        /// 生产车间
        /// </summary>
        public WorkShopEnum WorkShopType { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperateID { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperateTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CustomOrderTransfer() {
            CreateTime = DateTime.Now;
            OperateTime = DateTime.Now;
        }
    }
}
