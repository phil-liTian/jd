using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models
{
    public class RelationStartTimeRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MID { get; set; }

        /// <summary>
        /// 是否关联维保开始时间
        /// </summary>
        public bool IsNotRelationStartTime { get; set; }
    }
}