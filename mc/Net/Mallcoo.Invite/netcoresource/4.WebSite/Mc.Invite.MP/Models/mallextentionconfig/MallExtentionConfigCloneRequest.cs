using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.MP.WebSite.Models.MallExtentionConfig
{
    /// <summary>
    /// 
    /// </summary>
    public class MallExtentionConfigCloneRequest
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Keyword { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ToMid { get; set; }

    }
}
