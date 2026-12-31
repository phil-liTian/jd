using Mc.CardVoucher.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 微信修改审核状态任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WXUpdateCheckStateTask : IEntity<string>
    {
        /// <summary>
        /// 微信回调ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 微信card_id
        /// </summary>
        public string WXCardID { get; set; }

        /// <summary>
        /// 微信审核状态
        /// </summary>
        public CheckState WXCheckState { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 完成时间
        /// </summary>
        public DateTime CompletionTime { get; set; }

        /// <summary>
        /// 完成状态
        /// </summary>
        public CompletionStatus State { get; set; }
    }
}
