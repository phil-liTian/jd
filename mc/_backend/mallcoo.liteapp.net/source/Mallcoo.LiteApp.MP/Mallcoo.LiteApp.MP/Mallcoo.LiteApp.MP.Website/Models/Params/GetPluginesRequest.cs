using Mallcoo.LiteApp.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class GetPluginesRequest
    {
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