using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models.Params.Code
{
    /// <summary>
    /// 设置通用码
    /// </summary>
    public class SetAliCommonCodeRequest
    {
        public long MiniAppId { get; set; }
        public long WxMiniAppId { get; set; }
    }
}