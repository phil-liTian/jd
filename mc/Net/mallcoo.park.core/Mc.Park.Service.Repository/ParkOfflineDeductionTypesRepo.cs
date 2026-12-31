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
    /// 商场无感停车权益
    /// </summary>
    public class ParkOfflineDeductionTypesRepo : BaseRepository<Entity.ParkOfflineDeductionTypes, string>
    {
        public ParkOfflineDeductionTypesRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        public async Task<Entity.ParkOfflineDeductionTypes> GetByMallID(long mallId)
        {
            var filter = GetFilter(mallId);
            var list = await GetAsync(filter, null, Sort.Descending(x => x.CreateTime));
            return list;
        }

        public FilterDefinition<Entity.ParkOfflineDeductionTypes> GetFilter(long mallId)
        {
            List<FilterDefinition<Entity.ParkOfflineDeductionTypes>> filterList = new List<FilterDefinition<Mc.Park.Entity.ParkOfflineDeductionTypes>>();

            filterList.Add(Filter.Where(x => x.MallID == mallId));

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
