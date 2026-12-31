using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Entity.Log
{
    /// <summary>
    /// 接口日志表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class APILog : IEntity<string>
    {
        /// <summary>
        /// 日志ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 接口名称
        /// </summary>
        public string APIName { get; set; }

        /// <summary>
        /// 应用ID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 公钥
        /// </summary>
        public string PublicKey { get; set; }

        /// <summary>
        /// 时间戳(格式yyyyMMddHHmmss)
        /// </summary>
        public string TimeStamp { get; set; }

        /// <summary>
        /// 签名字符串
        /// </summary>
        public string Sign { get; set; }

        /// <summary>
        /// 追踪ID【请求进入时生成的日志ID】
        /// </summary>
        public string TraceID { get; set; }

        /// <summary>
        /// [请求/返回/记录/错误]内容
        /// </summary>
        public string Context { get; set; }

        /// <summary>
        /// 请求接口的域名
        /// </summary>
        public string RequestHost { get; set; }

        /// <summary>
        /// [请求/返回/记录]时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Time { get; set; }

        /// <summary>
        /// 是否为报错日志
        /// </summary>
        public bool IsError { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ClientName { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public string HostName { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public APILog()
        {
            Time = DateTime.Now;
            IsError = false;
            ClientName = "OpenHost";
        }
    }
}
