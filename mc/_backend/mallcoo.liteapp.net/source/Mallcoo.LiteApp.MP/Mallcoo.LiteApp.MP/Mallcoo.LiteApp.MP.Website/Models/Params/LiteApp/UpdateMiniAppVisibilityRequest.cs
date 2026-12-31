using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class UpdateMiniAppVisibilityRequest
    {
        /// <summary>
        /// 小程序ID
        /// </summary>
        public long MiniAppId { get; set; }

        public string AppID { get; set; }
    }
}