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
    /// 享道出行 接口日志
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class XDCXInterfaceLog : IEntity<string>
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
        /// 关键字
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 请求方式(Post/Get)
        /// </summary>
        public string RequestType { get; set; }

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
        /// 备注
        /// </summary>
        public string Memo { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public XDCXInterfaceLog()
        {
            RequestType = "POST";
            CreateTime = DateTime.Now;
        }
    }
}
