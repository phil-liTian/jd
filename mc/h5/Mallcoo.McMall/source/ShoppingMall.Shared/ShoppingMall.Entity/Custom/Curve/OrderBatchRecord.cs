using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.Curve
{
    /// <summary>
    /// 下单是酒批次号记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderBatchRecord : Repository.IEntity.IAutoIncr<long>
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
        /// 定制单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 目标ID  COrderDetailID 
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// sku id
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// 批次号 
        /// </summary>
        public string Batch { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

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

        public OrderBatchRecord() {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }

        public OrderBatchRecord(long mallID, long cOrderID, long cOrderDetailID, string skuID, string batch)
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            MallID = mallID;
            COrderID = cOrderID;
            COrderDetailID = cOrderDetailID;
            SkuID = skuID;
            Batch = batch;
        }
    }
}
