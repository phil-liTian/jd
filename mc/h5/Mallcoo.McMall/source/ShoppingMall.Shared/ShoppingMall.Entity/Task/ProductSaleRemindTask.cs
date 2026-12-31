using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 商品开售用户提醒任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProductSaleRemindTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }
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
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 开售时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartSaleTime { get; set; }

        /// <summary>
        /// 提前多少分钟
        /// </summary>
        public int AdvanceMinutes { get; set; }

        /// <summary>
        /// 任务说明
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 任务状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        /// <summary>
        /// 提醒时间  会给一个默认值
        /// </summary>
       [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RemindTime { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public ProductSaleRemindTask() {
            Status = Mallcoo.Lib.Enum.Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            RemindTime = default(DateTime);
        }
    }
}
