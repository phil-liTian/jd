using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.Curve
{
    /// <summary>
    /// 商品销量统计任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProductSaleTask : Repository.IEntity.IAutoIncr<long>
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
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品销售量记录类型  1 下单新增  2 退款减少  3 寄送
        /// </summary>
        public SaleType Type { get; set; }

        /// <summary>
        /// 目标ID  sale_type 1 订单明细ID  2 退单明细ID 3 寄送单id
        /// </summary>
        public long TargetID { get; set; }

        /// <summary>
        /// sku id
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// 批次号 
        /// </summary>
        public string BarCode { get; set; }

        /// <summary>
        /// 执行状态 1 待执行  2 已完成  3 失败
        /// </summary>
        public int ExecuteStatus { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteTime { get; set; }

        /// <summary>
        /// 任务执行说明
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

       
        public ProductSaleTask()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
            ExecuteStatus = 1;
        }

    
        public ProductSaleTask(long mallID, long shopID, long productID, SaleType type, long targetID, string skuID, string barCode)
        {
            MallID = mallID;
            ShopID = shopID;
            ProductID = productID;
            Type = type;
            TargetID = targetID;
            SkuID = skuID;
            BarCode = barCode;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
            ExecuteStatus = 1;
        }
    }
}
