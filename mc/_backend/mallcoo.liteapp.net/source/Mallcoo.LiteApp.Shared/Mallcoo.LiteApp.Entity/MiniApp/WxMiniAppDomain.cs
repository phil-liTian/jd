using Mallcoo.LiteApp.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity
{
    /// <summary>
    /// 小程序通用域名
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxMiniAppDomain : BaseEntity, IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 小程序ID
        /// </summary>
        public long WxMiniAppID { get; set; }

        /// <summary>
        /// request 合法域名
        /// </summary>
        public List<string> RequestDomaines { get; set; }

        /// <summary>
        /// socket 合法域名
        /// </summary>
        public List<string> WsRequestDomaines { get; set; }

        /// <summary>
        /// uploadFile  合法域名
        /// </summary>
        public List<string> UploadDomaines { get; set; }

        /// <summary>
        /// downloadFile  合法域名
        /// </summary>
        public List<string> DownloadDomains { get; set; }

        /// <summary>
        /// 小程序业务域名
        /// </summary>
        public List<string> WebviewDomaines { get; set; }

        public WxMiniAppDomain()
        {
            RequestDomaines = new List<string>();
            WsRequestDomaines = new List<string>();
            UploadDomaines = new List<string>();
            DownloadDomains = new List<string>();
            WebviewDomaines = new List<string>();
        }

    }

}
