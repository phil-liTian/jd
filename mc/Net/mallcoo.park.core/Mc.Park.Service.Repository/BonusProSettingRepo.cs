using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Enum;
using Mc.Park.Enum.EventUnit;
using Mc.Park.Enum.Task;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    /// <summary>
    /// 新能源配置信息
    /// </summary>
    public class BonusProSettingRepo : BaseRepository<BonusProSetting, long>
    {
        public BonusProSettingRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        public async Task<BonusProSetting> GetModel(long mallID, long parkID)
        {
            var filter = GetFilter(mallID, parkID);
            var list = await GetAsync(filter, null);
            return list;
        }

        public FilterDefinition<BonusProSetting> GetFilter(long mallID, long parkID)
        {
            List<FilterDefinition<BonusProSetting>> filterList = new List<FilterDefinition<BonusProSetting>>();

            if (mallID > 0)
            {
                filterList.Add(Filter.Where(x => x.MallID == mallID));
            }
            if (parkID > 0)
            {
                filterList.Add(Filter.Where(x => x.ParkID == parkID));
            }
            filterList.Add(Filter.Where(x => x.Status == Enum.Status.Normal));
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
