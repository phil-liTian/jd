using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.AppStore.MP.WebSite.Util.Model
{
    public class ResultModel
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool success { get; set; }

        /// <summary>
        /// 消息
        /// </summary>
        public string message { get; set; }
    }
}