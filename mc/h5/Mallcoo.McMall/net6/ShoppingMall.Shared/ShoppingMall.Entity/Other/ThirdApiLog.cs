using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 新第三方接口调用日志
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ThirdApiLog : Repository.IEntity.IAutoIncr<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 接口类型
        /// </summary>
        public ThirdApiType ApiType { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 追踪ID（与tracing调用链中一致）
        /// </summary>
        public string TraceID { get; set; }

        /// <summary>
        /// 访问url
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 接口名
        /// </summary>
        public string Method { get; set; }

        /// <summary>
        /// 查询标识
        /// </summary>
        public string SearchID { get; set; }

        /// <summary>
        /// 请求入参（json字符串）
        /// </summary>
        public string Request { get; set; }

        /// <summary>
        /// 请求回参
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// 返回状态码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 接口请求耗时（单位：毫秒）
        /// </summary>
        public double Time { get; set; }

        /// <summary>
        /// 请求异常（true：异常，false：正常）
        /// </summary>
        public bool IsError { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

    }
}
