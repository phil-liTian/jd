using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class GetWxMiniAppWxaCodePathRequest
    {
        public string MiniAppId { get; set; }
        public string Path { get; set; }
        public long MallId { get; set; }
    }
}