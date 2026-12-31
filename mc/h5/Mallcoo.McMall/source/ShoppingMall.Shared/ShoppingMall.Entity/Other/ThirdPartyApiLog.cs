using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Other
{
    /// <summary>
    /// 第三方接口调用日志
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ThirdPartyApiLog : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 请求标识
        /// </summary>
        public string RequestID { get; set; }

        /// <summary>
        /// 请求的数据
        /// </summary>
        public string RequestInfo { get; set; }

        /// <summary>
        /// 返回的数据
        /// </summary>
        public string ResponseInfo { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public ThirdPartyApiLog()
        {
            CreateTime = DateTime.Now;
        }
    }
}
