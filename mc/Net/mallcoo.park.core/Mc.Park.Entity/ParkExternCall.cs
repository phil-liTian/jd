using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 车场接口调用记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ParkExternCall : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场的ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 接口Url
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 调用方法名
        /// </summary>
        public string Method { get; set; }

        /// <summary>
        /// 请求的参数
        /// </summary>
        public List<string> RequestObjs { get; set; }

        /// <summary>
        /// 关键字
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 请求方式(Post/Get)
        /// </summary>
        public string RequestType { get; set; }

        /// <summary>
        /// 接口类型(车场/会员)
        /// </summary>
        public string InterfaceType { get; set; }

        /// <summary>
        /// 请求头部
        /// </summary>
        public string Header { get; set; }

        /// <summary>
        /// 请求的消息 (传密文的时候可以拼接上明文)
        /// </summary>
        public string Request { get; set; }

        /// <summary>
        /// 返回的消息
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// 返回头
        /// </summary>
        public string ResContentType { get; set; }

        /// <summary>
        /// 异常
        /// </summary>
        public string Exceptions { get; set; }

        /// <summary>
        /// 异常代码
        /// </summary>
        public int ExCode { get; set; }

        /// <summary>
        /// 异常信息
        /// </summary>
        public string ExMessage { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }

        /// <summary>
        /// 调用开始时间
        /// </summary>
        public string StartTime { get; set; }

        /// <summary>
        /// 调用结束时间
        /// </summary>
        public string EndTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 调用总耗时
        /// </summary>
        public long Mills { get; set; }

        /// <summary>
        /// 是否超时
        /// </summary>
        public bool IsTimeout { get; set; }
    }



    /// <summary>
    /// 车场接口调用记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ParkExternCall_ES : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场的ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 接口Url
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 调用方法名
        /// </summary>
        public string Method { get; set; }

        /// <summary>
        /// 请求的参数
        /// </summary>
        public List<string> RequestObjs { get; set; }

        /// <summary>
        /// 关键字
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 请求方式(Post/Get)
        /// </summary>
        public string RequestType { get; set; }

        /// <summary>
        /// 接口类型(车场/会员)
        /// </summary>
        public string InterfaceType { get; set; }

        /// <summary>
        /// 请求头部
        /// </summary>
        public string Header { get; set; }

        /// <summary>
        /// 请求的消息
        /// </summary>
        public string Request { get; set; }

        /// <summary>
        /// 返回的消息
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// 返回头
        /// </summary>
        public string ResContentType { get; set; }

        /// <summary>
        /// 异常
        /// </summary>
        public string Exceptions { get; set; }

        /// <summary>
        /// 异常代码
        /// </summary>
        public int ExCode { get; set; }

        /// <summary>
        /// 异常信息
        /// </summary>
        public string ExMessage { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }

        /// <summary>
        /// 调用开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 调用结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 调用总耗时
        /// </summary>
        public long Mills { get; set; }

        /// <summary>
        /// 环境 0|测试  1|预发布  2|正式
        /// </summary>
        public long Environment { get; set; }
    }
}
