using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Entity
{
    /// <summary>
    /// 礼品兑换单日志
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class AIGCLog : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 请求入参
        /// </summary>
        public string Request { get; set; }

        /// <summary>
        /// 请求出参
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// 错误日志
        /// </summary>
        public string Exception { get; set; }

        /// <summary>
        ///创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
}
