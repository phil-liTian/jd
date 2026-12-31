using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity
{
    /// <summary>
    /// 累计参与统计
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TotalStatisice : IEntity<string>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 参与数量
        /// </summary>
        public int JoinCount { get; set; }

        /// <summary>
        /// 退单数量
        /// </summary>
        public int ReturnCount { get; set; }

        /// <summary>
        /// 日期的天数
        /// </summary>
        public long CreateDay { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public TotalStatisice()
        {
        }
    }
}
