using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.Report
{
    public class WYMemberMonthReportModel
    {
        public long MallID { get; set; }
        public string MallName { get; set; }
        /// <summary>
        /// 累计会员数
        /// </summary>
        public long TotalNum { get; set; }
        public long LastMonthTotalNum { get; set; }
        public Dictionary<string, WYMemberMonthReportMonthModel> MonthDic { get; set; }
        public WYMemberMonthReportMonthModel MergeMonthData { get; set; }
        private List<WYMemberMonthReportMonthModel> _Months;
        public List<WYMemberMonthReportMonthModel> Months
        {
            get
            {
                if (_Months == null)
                {
                    _Months = MonthDic.Values.OrderBy(o => o.Month).ToList();
                }
                return _Months;
            }
        }

        public WYMemberMonthReportModel()
        {
            MonthDic = new Dictionary<string, WYMemberMonthReportMonthModel>();
        }
    }

    public class WYMemberMonthReportMonthModel
    {
        /// <summary>
        /// 月份
        /// </summary>
        public string Month { get; set; }
        public string MonthCN
        {
            get
            {
                return Month.Replace("-", "年") + "月";
            }
        }
        /// <summary>
        /// 新增会员数
        /// </summary>
        public long NewNum { get; set; }
        /// <summary>
        /// 活跃会员数
        /// </summary>
        public long ActiveNum { get; set; }
        /// <summary>
        /// 累计会员数
        /// </summary>
        public long TotalNum { get; set; }
        /// <summary>
        /// 会员活跃度（单月）
        /// </summary>
        public double ActiveRait { get; set; }
        /// <summary>
        /// 会员消费金额
        /// </summary>
        public double ConsumeMoney { get; set; }
        /// <summary>
        /// 会员购买人数
        /// </summary>
        public long ConsumeUserNum { get; set; }
        /// <summary>
        /// 会员消费笔数
        /// </summary>
        public long ConsumeNum { get; set; }
        /// <summary>
        /// 会员客单价
        /// </summary>
        public double ConsumePrice { get; set; }
        /// <summary>
        /// 会员消费笔单价
        /// </summary>
        public double ConsumeUserPrice { get; set; }
    }
}