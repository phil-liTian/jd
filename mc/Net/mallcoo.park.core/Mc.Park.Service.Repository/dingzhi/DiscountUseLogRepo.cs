using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Enum;
using MongoDB.Driver;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MongoDB.Driver.WriteConcern;

namespace Mc.Park.Service.Repository
{
    public class DiscountUseLogRepo : BaseRepository<DiscountUseLog, string>
    {
        public DiscountUseLogRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }

        public async Task<DiscountUseLog> GetDiscountUseLog(long mallID, long parkID, string plateNo, DateTime startTime, DateTime endTime, string type)
        {
            var filter = GetRecordByTimeFilter(mallID, parkID, startTime, endTime, plateNo, type);
            return await GetAsync(filter);
        }


        public async Task<DiscountUseLog> AddLogAmount(long mallID, long parkID, string plateNo, DateTime startTime, DateTime endTime, string type, int amount, bool isRollBack = false)
        {
            var filter = Filter.And(Filter.Eq(x => x.PlateNo, plateNo), Filter.Eq(x => x.MallID, mallID)
                , Filter.Eq(x => x.ParkID, parkID)
                , Filter.Eq(x => x.Type, type));
            filter &= Filter.Gte(x => x.CreateTime, startTime);
            filter &= Filter.Lte(x => x.CreateTime, endTime);
            var update = Update.Inc(x => x.Amount, amount).Set(x => x.UpdateTime, DateTime.Now);
            if (isRollBack)
            {
                filter &= Filter.Gte(x => x.Amount, amount);
                update = Update.Inc(x => x.Amount, -amount).Set(x => x.UpdateTime, DateTime.Now);
            }
            
            var r = await FindOneAndUpdateAsync(filter, update);
            return r;
        }

        public async Task<DiscountUseLog> ChangeLogAmount(string id, int amount, bool isRollBack = true)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Inc(x => x.Amount, amount).Set(x => x.UpdateTime, DateTime.Now);
            if (isRollBack)
            {
                filter &= Filter.Gte(x => x.Amount, amount);
                update = Update.Inc(x => x.Amount, -amount).Set(x => x.UpdateTime, DateTime.Now);
            }
            var r = await FindOneAndUpdateAsync(filter, update);
            return r;
        }

        /// <summary>
        ///  
        /// </summary>
        /// <returns></returns>
        public async Task<List<DiscountUseLog>> GetRecordByTime(long mallID, long parkID, string plateNo, DateTime startTime, DateTime endTime, string type)
        {
            var filter = GetRecordByTimeFilter(mallID, parkID, startTime, endTime, plateNo, type);
            var list = await GetListAsync(filter: filter);
            return list;
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<DiscountUseLog> GetRecordByTimeFilter(long mallID, long parkID, DateTime startTime, DateTime endTime, string plateNo = "", string type = "")
        {
            List<FilterDefinition<DiscountUseLog>> filterList = new List<FilterDefinition<DiscountUseLog>>();
            filterList.Add(Filter.Where(x => x.PlateNo == plateNo && x.MallID == mallID));
            filterList.Add(Filter.Where(x => x.CreateTime >= startTime && x.CreateTime <= endTime));
            if (parkID > 0)
            {
                filterList.Add(Filter.Where(x => x.ParkID == parkID));
            }
            if (!string.IsNullOrEmpty(type))
            {
                filterList.Add(Filter.Where(x => x.Type == type));
            }
            var filter = Filter.And(filterList);
            return filter;
        }

    }
}
