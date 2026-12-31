using Mc.Custom.Entity.Report.Seazen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Report
{
    /// <summary>
    /// 新城会员封存表
    /// </summary>
    public class SeazenWuyueReportRepo : Mc.Custom.MySQL.DataSyncRepository_MySQL<SeazenWuyueReport, long>
    {
        public async Task ConvertMallId(List<SeazenWuyueReport> entitys)
        {
            foreach (var item in entitys)
            {
                await UpdateAsync(item, new List<Expression<Func<SeazenWuyueReport, object>>>()
                {
                    o=>o.Mall_Id,
                }, o => o.MallID == item.MallID);
            }
        }
    }
}
