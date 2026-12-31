using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.Logs
{
    /// <summary>
    /// 调用日志
    /// </summary>
    [BsonIgnoreExtraElements]
    public class HttpLog: IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 订单编号
        /// </summary>
        public string UniqueNo { get; set; }
       
        /// <summary>
        /// 事件发生时间
        /// </summary>
        public HttpType HttpType { get; set; }
        /// <summary>
        /// 请求信息
        /// </summary>
        public string RequestString { get; set; }

        /// <summary>
        /// 返回内容
        /// </summary>
        public string ResponseString { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 日志记录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LogTime { get; set; }
    }
}
