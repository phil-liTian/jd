using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    [BsonIgnoreExtraElements]
    public class WxBusinessLog : IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 进件工单Id
        /// </summary>
        public string ApplyMentOrderId { get; set; }
        /// <summary>
        /// 进件渠道
        /// </summary>
        public ApplyMentChannel ApplyChannel { get; set; }
        /// <summary>
        /// 请求类型
        /// </summary>
        public BusinessRequestType RequestType { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 报文
        /// </summary>
        public string RequestInfo { get; set; }
        /// <summary>
        /// 返回信息
        /// </summary>
        public string ResponseInfo { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 结果
        /// </summary>
        public string Result { get; set; }
    }
}
