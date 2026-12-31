using Mc.Custom.Entity.MallStatistics;
using Mc.Custom.MP.Repository.MallStatistics;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{

    public class MallcooStatisticsBusiness
    {
        private static WuYueReportDailyRepository wuYueReportDailyRepository => RepositoryContainer.Resolve<WuYueReportDailyRepository>();
        public async static Task<List<WuYueReport>> GetWuYueReportList(DateTime dateTime, int area, List<long> mallIds, bool isInnerUser)
        {
            var sort = WuYueReportDailyRepository.Sort.Ascending(o => o.MallID);
            var filter = WuYueReportDailyRepository.Filter.Empty;
            if (isInnerUser == false)
            {
                if (mallIds == null || mallIds.Count == 0)
                {
                    return new List<WuYueReport>();
                }
                var mallIdStrings = mallIds.Select(o => o.ToString());
                filter = WuYueReportDailyRepository.Filter.And(filter, WuYueReportDailyRepository.Filter.In(o => o.MallID, mallIdStrings));
            }
            //System.Linq.Expressions.Expression<Func<WuYueReport, object>> sortExp = o => o.MallID;
            if (area == 0)
            {
                //月度报表
                filter = WuYueReportDailyRepository.Filter.And(filter, WuYueReportDailyRepository.Filter.Where(x => x.Status == 2 && x.DAY == dateTime));
                //return await wuYueReportDailyRepository.GetListAsync(x => x.Status == 2 && x.DAY == dateTime && mallIds.Contains(x.MallID), sortExp: sortExp);
            }
            else if (area == 1)
            {
                ///北区
                filter = WuYueReportDailyRepository.Filter.And(filter, WuYueReportDailyRepository.Filter.Where(x => x.Status == 1 && x.ProjectID == "575" && x.DAY == dateTime));
                //return await wuYueReportDailyRepository.GetListAsync(x => x.Status == 1 && x.ProjectID == "575" && x.DAY == dateTime && mallIds.Contains(x.MallID), sortExp: sortExp);
            }
            else if (area == 2)
            {
                ///南区
                filter = WuYueReportDailyRepository.Filter.And(filter, WuYueReportDailyRepository.Filter.Where(x => x.Status == 1 && x.ProjectID == "574" && x.DAY == dateTime));
                //return await wuYueReportDailyRepository.GetListAsync(x => x.Status == 1 && x.ProjectID == "574" && x.DAY == dateTime && mallIds.Contains(x.MallID), sortExp: sortExp);
            }
            else
            {
                filter = WuYueReportDailyRepository.Filter.And(filter, WuYueReportDailyRepository.Filter.Where(x => x.Status == 1));
                //return await wuYueReportDailyRepository.GetListAsync(x => x.Status == 1 && mallIds.Contains(x.MallID), sortExp: sortExp);
            }
            return await wuYueReportDailyRepository.GetListAsync(filter: filter, sort: sort);
        }
    }
}
