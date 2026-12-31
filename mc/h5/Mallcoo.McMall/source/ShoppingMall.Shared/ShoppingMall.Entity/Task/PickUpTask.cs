using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 自提订单，预期任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PickUpTask : IEntity<string>
    {
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        public long MallID { get; set; }

        public long ShopID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        public long OrderID { get; set; }

        public long OrderDetailID { get; set; }

        public long Quantity { get; set; }

        public PickUpOverDueType Type { get; set; }


        /// <summary>
        /// 重试次数
        /// </summary>
        public int Timce { get; set; }

        /// <summary>
        /// 校验时间
        /// </summary>
        public DateTime? VerifyTime { get; set; }
        /// <summary>
        /// 1表示可执行 -1表示已执行 0表示不需要执行
        /// </summary>
        public int Status { get; set; }
    }
}
