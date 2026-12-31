using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class GetWxMiniAppRequest
    {
        /// <summary>
        /// 小程序ID
        /// </summary>
        public long MiniAppId { get; set; }
    }

    public class GetAliMiniAppRequest 
    {
        /// <summary>
        /// 小程序ID
        /// </summary>
        public long MiniAppId { get; set; }
    }

    public class GetYunshanfuMiniAppRequest
    {
        /// <summary>
        /// 小程序ID
        /// </summary>
        public long MiniAppId { get; set; }
    }
}