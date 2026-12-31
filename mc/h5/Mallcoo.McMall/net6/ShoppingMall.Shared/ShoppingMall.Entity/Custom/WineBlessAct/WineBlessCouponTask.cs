using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 送祝福活动送券任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WineBlessCouponTask : IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 祝福活动DetailID（WineBlessActivityDetails.ID）
        /// </summary>
        public string WaBlessActDetailID { get; set; }
        /// <summary>
        /// 祝福首次收下时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FirstAcceptTime { get; set; }

        /// <summary>
        /// 送券人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 任务是否执行成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 任务执行次数
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }


    }
}
