using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity.General
{
    /// <summary>
    /// Js 日志
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JsLog : IEntity<string>
    {
        /// <summary>
        /// 日志ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 错误页面的完整地址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 错误行数
        /// </summary>
        public int LineNumber { get; set; }

        /// <summary>
        /// 错误列数
        /// </summary>
        public int ColumnNumber { get; set; }

        /// <summary>
        /// 错误创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public JsLog()
        {
            CreateTime = DateTime.Now;
        }
    }
}
