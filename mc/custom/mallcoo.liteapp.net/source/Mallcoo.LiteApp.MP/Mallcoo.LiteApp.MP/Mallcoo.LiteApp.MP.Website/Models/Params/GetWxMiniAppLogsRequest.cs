using Mallcoo.LiteApp.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class GetWxMiniAppLogsRequest
    {
        /// <summary>
        /// 
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

       
        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 页吗
        /// </summary>
        public int PageIndex { get; set; }
    }
}