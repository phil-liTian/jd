using Mallcoo.LiteApp.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models.Params.LiteApp
{
    /// <summary>
    /// 更新小程序的状态
    /// </summary>
    public class UpdateMiniAppStateRequest
    {
        public long MiniAppId { get; set; }
        public ReleaseState oldState { get; set; }
    }
}