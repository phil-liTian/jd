using Mc.Custom.Entity.Report;
using Mc.Custom.MP.Repository.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.Report
{
    public class TaikooLiQTMonthlyMemberReportBusiness
    {
        TaikooLiQTMonthMemberReportRepository taikooLiQTMonthMemberReportRepository => MongoDB.Repository.RepositoryContainer.Resolve<TaikooLiQTMonthMemberReportRepository>();
        public async Task<TaikooLiQTMonthlyMemberReport> GetReportAsync(long mallId, DateTime date)
        {
            var report = await taikooLiQTMonthMemberReportRepository.GetAsync(o => o.MallID == mallId && o.Year == date.Year && o.Month == date.Month);
            return report;
        }
        public async Task<TaikooLiQTMonthlyMemberReport> UpdateSumAndYTD(long mallId, int year, int month)
        {
            var reports = await taikooLiQTMonthMemberReportRepository.GetListAsync(o => o.MallID == mallId && o.Year == year && o.Month < month);
            var report = await taikooLiQTMonthMemberReportRepository.GetAsync(o => o.MallID == mallId && o.Year == year && o.Month == month);
            report.Total_CRM_Captured_Sales = report.Reports.Sum(o => o.Total_CRM_Captured_Sales);
            report.Total_CRM_Captured_Sales_YTD = report.Total_CRM_Captured_Sales + reports.Sum(o => o.Total_CRM_Captured_Sales);
            report.Total_Mall_Sales_YTD = report.Total_Mall_Sales + reports.Sum(o => o.Total_Mall_Sales);
            foreach (var item in report.Reports)
            {
                item.Total_CRM_Captured_Sales_YTD = item.Total_CRM_Captured_Sales + reports.Sum(o => o.Reports.FirstOrDefault(p => p.CardTypeID == item.CardTypeID)?.Total_CRM_Captured_Sales ?? 0);
                item.Total_Spending_By_Tier_YTD = item.Total_Spending_By_Tier + reports.Sum(o => o.Reports.FirstOrDefault(p => p.CardTypeID == item.CardTypeID)?.Total_Spending_By_Tier ?? 0);
            }
            await UpdateReportAsync(report);
            return report;
        }
        public async Task<Dictionary<int, TaikooLiQTMonthlyMemberReport>> GetYearReportAsync(long mallId, int year)
        {
            var reports = await taikooLiQTMonthMemberReportRepository.GetListAsync(o => o.MallID == mallId && o.Year == year);
            if (reports != null && reports.Count > 0)
            {
                reports.ForEach(o =>
                {
                    o.InitData();
                });
                var reportDic = reports.ToDictionary(o => o.Month);
                return reportDic;
            }
            return new Dictionary<int, TaikooLiQTMonthlyMemberReport>();
        }
        public async Task UpdateReportAsync(TaikooLiQTMonthlyMemberReport report)
        {
            report.UpdateTime = DateTime.Now;
            await taikooLiQTMonthMemberReportRepository.UpdateOneAsync(o => o.MallID == report.MallID && o.Year == report.Year && o.Month == report.Month, report);
        }
    }
}
