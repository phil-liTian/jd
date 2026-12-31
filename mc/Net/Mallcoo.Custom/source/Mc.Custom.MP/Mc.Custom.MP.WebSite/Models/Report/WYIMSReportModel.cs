using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.Report
{
    public class WYIMSReportModel
    {
        //public long MallID { get; set; }
        public string MallName { get; set; }
        public string IMSType { get; set; }

        public long Num { get; set; }
        public List<WYIMSReportItemModel> Items { get; set; }
    }

    public class WYIMSReportItemModel
    {
        public string MallName { get; set; }
        /// <summary>
        /// 营销类型
        /// </summary>
        public string IMSType { get; set; }
        /// <summary>
        /// 权益类型
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// 计划名
        /// </summary>
        public string PlanName { get; set; }
        /// <summary>
        /// 成功人数
        /// </summary>
        public long SuccessNum { get; set; }
        public string ItemName { get; set; }
    }
}