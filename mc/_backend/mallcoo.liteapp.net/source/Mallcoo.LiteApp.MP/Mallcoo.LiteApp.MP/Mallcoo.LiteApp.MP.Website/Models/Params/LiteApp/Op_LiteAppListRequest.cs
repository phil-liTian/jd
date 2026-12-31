using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class Op_LiteAppListRequest
    {
        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }

        public long MallId { get; set; }

        public int PageSize { get; set; }
    }
}