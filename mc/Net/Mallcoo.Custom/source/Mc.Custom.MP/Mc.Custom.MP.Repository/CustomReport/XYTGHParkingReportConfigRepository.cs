using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.CustomReport;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.CustomReport
{
    //public class XYTGHParkingReportConfigTRepository : CustomBaseRepository_Mongo<XYTGHParkingReportConfig_old, long>
    //{ }
    public class XYTGHParkingReportConfigRepository : CustomBaseRepository_Mongo<XYTGHParkingReportConfig, long>
    {
        public async Task<List<XYTGHParkingReportConfig>> GetListAsync(long mallId, DateTime startDate, DateTime endDate)
        {
            if (startDate <= endDate)
            {
                var filter = Filter.Where(o => o.MallID == mallId && o.IsDel == false && ((o.StartDate <= startDate && o.EndDate >= startDate) || (o.StartDate <= endDate && o.EndDate >= endDate) || (o.StartDate >= startDate && o.StartDate <= endDate) || (o.EndDate >= startDate && o.EndDate <= endDate)));
                return await GetListAsync(filter);
            }
            return new List<XYTGHParkingReportConfig>();
        }
        public async Task SaveOne(XYTGHParkingReportConfig entity)
        {
            entity.CreateTime = DateTime.Now;
            if (entity.ID == 0)
            {
                await InsertAsync(entity);
            }
            else
            {
                entity.UpdateTime = entity.CreateTime;
                entity.Updator = entity.Creator;
                entity.UpdatorID = entity.CreatorID;
                await UpdateOneAsync(o => o.ID == entity.ID && o.MallID == entity.MallID,
                    Update.Set(o => o.ConfigItems, entity.ConfigItems)
                    .Set(o => o.StartDate, entity.StartDate)
                    .Set(o => o.EndDate, entity.EndDate)
                    .Set(o => o.UpdateTime, entity.UpdateTime)
                    .Set(o => o.Updator, entity.Updator)
                    .Set(o => o.UpdatorID, entity.UpdatorID)
                    );
            }
        }

        public async Task DeleteOne(XYTGHParkingReportConfig entity)
        {
            entity.UpdateTime = DateTime.Now;
            entity.Updator = entity.Creator;
            entity.UpdatorID = entity.CreatorID;
            await UpdateOneAsync(o => o.ID == entity.ID && o.MallID == entity.MallID,
                Update.Set(o => o.IsDel, true)
                .Set(o => o.UpdateTime, entity.UpdateTime)
                .Set(o => o.Updator, entity.Updator)
                .Set(o => o.UpdatorID, entity.UpdatorID)
                );

        }

        //public async Task UpdateRank(long id, int rank)
        //{
        //    await UpdateOneAsync(o => o.ID == id, Update.Set(o => o.Rank, rank));
        //}
    }
}
