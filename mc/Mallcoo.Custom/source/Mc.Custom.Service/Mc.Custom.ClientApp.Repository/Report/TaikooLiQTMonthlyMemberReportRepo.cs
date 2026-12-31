using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Report
{
    public class TaikooLiQTMonthlyMemberReportRepo : CustomBaseRepository_Mongo<TaikooLiQTMonthlyMemberReport, long>
    {
        public async Task Save(TaikooLiQTMonthlyMemberReport entity)
        {
            var filter = Filter.Where(o => o.MallID == entity.MallID && o.Year == entity.Year && o.Month == entity.Month);
            var oldEntity = await GetAsync(filter);
            if (oldEntity == null)
            {
                entity.CreateTime = DateTime.Now;
                await InsertAsync(entity);
            }
            else
            {
                entity.ID = oldEntity.ID;
                entity.CreateTime = oldEntity.CreateTime;
                entity.UpdateTime = DateTime.Now;
                await UpdateOneAsync(filter, entity);
            }
        }
    }
}
