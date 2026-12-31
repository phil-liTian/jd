using Mc.MPUserIdentity.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.OAuthEntity
{
    /// <summary>
    /// Web应用表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WebApplication : IAutoIncr<long>
    {
        /// <summary>
        /// 应用ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// AppID
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 开发者ID
        /// </summary>
        [MongoDB.Bson.Serialization.Attributes.BsonElement("DIID")]
        public long DeveloperInfoID { get; set; }

        /// <summary>
        /// 应用名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 应用简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 应用图片(LOGO)
        /// </summary>
        public string ImgSrc { get; set; }

        /// <summary>
        /// 私钥
        /// </summary>
        public string PrivateKey { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 作用域集合
        /// </summary>
        public List<string> ScopeList { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public WebApplication()
        {
            Status = Enum.Status.Normal;
            CreateTime = DateTime.Now;
            ScopeList = new List<string>();
        }
    }
}
