using Mallcoo.LiteApp.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class PluginListRequest
    {
        public string AppId { get; set; }

        public long WxMiniAppId { get; set; }
    }
}