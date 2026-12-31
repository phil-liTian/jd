using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    public class BonusLimitSettingRepo : BaseRepository<Mc.Park.Entity.BonusLimitSetting, string>
    {
        public BonusLimitSettingRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="parkId"></param>
        /// <returns></returns>
        public async Task<BonusLimitSetting> GetModel(long mallId, long parkId)
        {
            return await GetAsync(x => x.MallID == mallId && x.ParkID == parkId);
        }

        public async Task<List<BonusLimitSetting>> GetDZFRXTDBounsList(long mallId, long ParkID, int type = 0)
        {
            var filter = GetFilter(mallId, ParkID, type);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.MallID));
            return list;
        }

        public async Task<BonusLimitSetting> GetDycData(long mallId, long ParkID, int type = 0)
        {
            var filter = GetFilter(mallId, ParkID, type);
            var entity = await GetAsync(filter, null, Sort.Descending(x => x.MallID));
            return entity;
        }

        public FilterDefinition<BonusLimitSetting> GetFilter(long mallId, long ParkID, int type = 0)
        {
            List<FilterDefinition<BonusLimitSetting>> filterList = new List<FilterDefinition<BonusLimitSetting>>();

            filterList.Add(Filter.Where(x => x.MallID == mallId));
            filterList.Add(Filter.Where(x => x.ParkID == ParkID));
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
