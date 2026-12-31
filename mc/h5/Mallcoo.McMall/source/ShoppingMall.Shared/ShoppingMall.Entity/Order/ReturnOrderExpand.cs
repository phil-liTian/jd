using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 退款拓展表 目前存放线下手动处理保存的相关数据
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ReturnOrderExpand : Repository.IEntity.IEntity<string>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShoppId { get; set; }
        /// <summary>
        /// 退款单ID
        /// </summary>
        public long ReturnOrderId { get; set; }

        /// <summary>
        /// 退款单号
        /// </summary>
        public string ReturnNo { get; set; }

        /// <summary>
        /// 下线处理方式
        /// </summary>
        public string DealMethod { get; set; }

        /// <summary>
        /// 是否支持申请退款后自动退款
        /// </summary>
        public bool AutoRefund { get; set; }

        /// <summary>
        /// 下线处理时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime DealTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public long CreatorId { get; set; }

        public string Creator { get; set; }

        public ReturnOrderExpand() {
            CreateTime = DateTime.Now;
        }
    }
}
