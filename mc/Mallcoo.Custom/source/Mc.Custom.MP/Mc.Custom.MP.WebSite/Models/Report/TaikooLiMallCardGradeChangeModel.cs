using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.Report
{
    public class TaikooLiMallCardGradeChangeModel
    {
        /// <summary>
        /// 当前等级
        /// </summary>
        public string Now { get; set; }
        /// <summary>
        /// 旧等级
        /// </summary>
        public string Before { get; set; }
        /// <summary>
        /// 升级数
        /// </summary>
        public long Up { get; set; }
        /// <summary>
        /// 降级数
        /// </summary>
        public long Down { get; set; }

        public int NowCardLevel { get; set; }
        public int BeforeCardLevel { get; set; }
    }
}