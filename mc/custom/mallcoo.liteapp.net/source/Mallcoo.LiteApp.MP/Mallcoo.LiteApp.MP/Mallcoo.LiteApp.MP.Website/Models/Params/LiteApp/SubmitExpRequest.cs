using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    /// <summary>
    /// 提交体验版
    /// </summary>
    public class SubmitExpRequest
    {
        /// <summary>
        /// 体验版
        /// </summary>
        public List<SubmitExpEntity> AppArray { get; set; }
    }


    public class SubmitExpEntity
    {
        public long MiniAppID { get; set; }

        public string AppId { get; set; }

        public string Version { get; set; }
        public string MallId { get; set; }
        public string StableVersion { get; set; }
      
    }
}