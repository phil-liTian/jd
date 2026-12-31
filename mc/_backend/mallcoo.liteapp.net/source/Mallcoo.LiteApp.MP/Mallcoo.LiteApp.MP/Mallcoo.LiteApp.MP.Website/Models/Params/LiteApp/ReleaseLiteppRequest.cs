using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class ReleaseLiteppRequest
    {
        public List<ReleaseLiteppEntity> AppArray { get; set; }
    }

    public class ReleaseLiteppEntity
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
        /// 小程序AppName
        /// </summary>
        public string AppName { get; set; }
    }
}