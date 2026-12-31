using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class CommonDomainesModel
    {
        /// <summary>
        /// request 合法域名
        /// </summary>
        public List<CommonDomaine> RequestDomaines { get; set; }

        /// <summary>
        /// socket 合法域名
        /// </summary>
        public List<CommonDomaine> WsRequestDomaines { get; set; }

        /// <summary>
        /// uploadFile  合法域名
        /// </summary>
        public List<CommonDomaine> UploadDomaines { get; set; }

        /// <summary>
        /// downloadFile  合法域名
        /// </summary>
        public List<CommonDomaine> DownloadDomains { get; set; }

        /// <summary>
        /// 小程序业务域名
        /// </summary>
        public List<CommonDomaine> WebviewDomaines { get; set; }
    }

    public class CommonDomaine
    {
        public long ID { get; set; }
        public string DomainName { get; set; }
    }
}