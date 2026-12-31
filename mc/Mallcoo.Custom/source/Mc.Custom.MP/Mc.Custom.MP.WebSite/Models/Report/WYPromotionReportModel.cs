using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.Report
{
    public class WYPromotionReportModel
    {
        public long MallID { get; set; }
        public string MallName { get; set; }
        /// <summary>
        /// 促销类型
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public long Num { get; set; }
        /// <summary>
        /// 新增数量
        /// </summary>
        public long NewNum { get; set; }

        public Dictionary<long,WYPromotionReportItemModel> Items { get; set; } = new Dictionary<long, WYPromotionReportItemModel>();
    }

    public class WYPromotionReportItemModel
    {
        /// <summary>
        /// 项目ID
        /// </summary>
        public long ItemID { get; set; }
        /// <summary>
        /// 项目名
        /// </summary>
        public string ItemName { get; set; }
        /// <summary>
        /// 参与人数
        /// </summary>
        public long UserCount { get; set; }
        /// <summary>
        /// 总参加次数
        /// </summary>
        public long UserJoinCount { get; set; }
        /// <summary>
        /// 剩余库存
        /// </summary>
        public long Inventory { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? BeginTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
    }
}