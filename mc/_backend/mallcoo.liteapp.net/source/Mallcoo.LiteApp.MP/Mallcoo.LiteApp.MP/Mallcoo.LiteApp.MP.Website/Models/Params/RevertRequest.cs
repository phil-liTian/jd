using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class RevertRequest
    {
        /// <summary>
        /// 商场的MallID
        /// </summary>
        public long MiniAppID { get; set; }

        /// <summary>
        /// 小程序的appid
        /// </summary>
        public string AppID { get; set; }
    }
}