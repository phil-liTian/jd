using Mc.Custom.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.Report
{
    /// <summary>
    /// 存量积分统计（半月度）
    /// </summary>
    public class XTDPointClearStatisticsA
    {
        /// <summary>
        /// 记录ID
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 首次开卡商场
        /// </summary>
        [ExcelExportElement("首次开卡商场", 1, true)]
        public string MallName { get; set; }
        /// <summary>
        /// 卡级
        /// </summary>
        [ExcelExportElement("卡级", 2, true, "MallName")]
        public string CardLevel { get; set; }
        /// <summary>
        /// 积分区间
        /// </summary>

        [ExcelExportElement("存量积分区间", 3)]
        public string BonusRange { get; set; }
        /// <summary>
        /// 年消费金额区间
        /// </summary>
        public string YearlyConsumeRange { get; set; }
        /// <summary>
        /// 日消费金额区间
        /// </summary>
        public string DailyConsumeRange { get; set; }
        /// <summary>
        /// 最近一年销售额
        /// </summary>
        public double YearlyConsumeAmount { get; set; }
        /// <summary>
        /// 人数(年消费金额区间)
        /// </summary>
        public long YearlyUserCount { get; set; }
        /// <summary>
        /// 人数
        /// </summary>
        [ExcelExportElement("人数", 4)]
        public long MonthlyUserCount { get; set; }
        /// <summary>
        /// 人数(日消费金额区间)
        /// </summary>
        public long DailyUserCount { get; set; }
        /// <summary>
        /// 分数
        /// </summary>
        [ExcelExportElement("分数", 5)]
        public double StockBonus { get; set; }
        /// <summary>
        /// 待清零积分数	
        /// </summary>
        public double CleanBonus { get; set; }
        /// <summary>
        /// 清零后剩余积分量
        /// </summary>
        public double RemainingBonus { get; set; }
        /// <summary>
        /// 记录创建时间
        /// </summary>
        public string CreateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 报表类型1.存量积分统计（半月度），2.剩余待清零积分统计（半月度），3.卡级情况现状统计（日度）。
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 报表日期
        /// </summary>
        public string Day { get; set; }
    }

    /// <summary>
    /// 剩余待清零积分统计（半月度）
    /// </summary>
    public class XTDPointClearStatisticsB
    {
        /// <summary>
        /// 记录ID
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 首次开卡商场
        /// </summary>
        [ExcelExportElement("首次开卡商场", 1, true)]
        public string MallName { get; set; }
        /// <summary>
        /// 卡级
        /// </summary>
        [ExcelExportElement("卡级", 2, true, "MallName")]
        public string CardLevel { get; set; }
        /// <summary>
        /// 积分区间
        /// </summary>
        [ExcelExportElement("待清零积分区间	", 3)]
        public string BonusRange { get; set; }
        /// <summary>
        /// 年消费金额区间
        /// </summary>
        public string YearlyConsumeRange { get; set; }
        /// <summary>
        /// 日消费金额区间
        /// </summary>
        public string DailyConsumeRange { get; set; }
        /// <summary>
        /// 最近一年销售额
        /// </summary>
        public double YearlyConsumeAmount { get; set; }
        /// <summary>
        /// 人数(年消费金额区间)
        /// </summary>
        public long YearlyUserCount { get; set; }
        /// <summary>
        /// 人数
        /// </summary>
        [ExcelExportElement("人数", 4)]
        public long MonthlyUserCount { get; set; }
        /// <summary>
        /// 人数(日消费金额区间)
        /// </summary>
        public long DailyUserCount { get; set; }
        /// <summary>
        /// 分数
        /// </summary>
        public double StockBonus { get; set; }
        /// <summary>
        /// 待清零积分数	
        /// </summary>
        [ExcelExportElement("待清零积分数", 5)]
        public double CleanBonus { get; set; }
        /// <summary>
        /// 清零后剩余积分量
        /// </summary>
        [ExcelExportElement("清零后剩余积分量", 6)]
        public double RemainingBonus { get; set; }
        /// <summary>
        /// 记录创建时间
        /// </summary>
        public string CreateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 报表类型1.存量积分统计（半月度），2.剩余待清零积分统计（半月度），3.卡级情况现状统计（日度）。
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 报表日期
        /// </summary>
        public string Day { get; set; }
    }

    /// <summary>
    /// 卡级情况现状统计（日度）
    /// </summary>
    public class XTDPointClearStatisticsC
    {
        /// <summary>
        /// 记录ID
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 首次开卡商场
        /// </summary>
        [ExcelExportElement("首次开卡商场", 1, true)]
        public string MallName { get; set; }
        /// <summary>
        /// 卡级
        /// </summary>
        [ExcelExportElement("卡级", 2, true, "MallName")]
        public string CardLevel { get; set; }
        /// <summary>
        /// 积分区间
        /// </summary>
        public string BonusRange { get; set; }
        /// <summary>
        /// 年消费金额区间
        /// </summary>
        [ExcelExportElement("年消费金额区间", 3, true)]
        public string YearlyConsumeRange { get; set; }
        /// <summary>
        /// 日消费金额区间
        /// </summary>
        [ExcelExportElement("日消费金额区间", 5)]
        public string DailyConsumeRange { get; set; }
        /// <summary>
        /// 最近一年销售额
        /// </summary>
        [ExcelExportElement("最近一年销售额", 7)]
        public double YearlyConsumeAmount { get; set; }
        /// <summary>
        /// 人数(年消费金额区间)
        /// </summary>
        [ExcelExportElement("人数(年消费金额区间)", 4, true, "YearlyConsumeRange")]
        public long YearlyUserCount { get; set; }
        /// <summary>
        /// 人数
        /// </summary>
        public long MonthlyUserCount { get; set; }
        /// <summary>
        /// 人数(日消费金额区间)
        /// </summary>
        [ExcelExportElement("人数(日消费金额区间)", 6)]
        public long DailyUserCount { get; set; }
        /// <summary>
        /// 分数
        /// </summary>
        public double StockBonus { get; set; }
        /// <summary>
        /// 待清零积分数	
        /// </summary>
        [ExcelExportElement("待清零积分数", 8)]
        public double CleanBonus { get; set; }
        /// <summary>
        /// 清零后剩余积分量
        /// </summary>
        public double RemainingBonus { get; set; }
        /// <summary>
        /// 记录创建时间
        /// </summary>
        public string CreateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 报表类型1.存量积分统计（半月度），2.剩余待清零积分统计（半月度），3.卡级情况现状统计（日度）。
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 报表日期
        /// </summary>
        public string Day { get; set; }
    }
}