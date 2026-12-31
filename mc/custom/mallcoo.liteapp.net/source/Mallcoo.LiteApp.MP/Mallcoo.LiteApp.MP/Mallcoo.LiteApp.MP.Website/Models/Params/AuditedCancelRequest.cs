using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models.Params
{
    public class AuditedCancelRequest
    {
        public List<AuditedCancelEntity> AppArray { get; set; }
    }

    public class AuditedCancelEntity
    {
        /// <summary>
        /// 小程序的appid
        /// </summary>
        public long MiniAppId { get; set; }

        /// <summary>
        /// 小程序AppId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 需要退回的版本号
        /// </summary>
        public string AppVersion { get; set; }
    }
}