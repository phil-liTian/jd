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
    /// 停车减免统计任务
    /// </summary>
    public class ShopReductionStatisticTaskRepo : BaseRepository<ShopReductionStatisticTask, string>
    {
        public ShopReductionStatisticTaskRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        public async Task<List<ShopReductionStatisticTask>> GetWaitList()
        {
            var filter = GetWaitListFilter();
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime));
            return list;
        }

        public FilterDefinition<ShopReductionStatisticTask> GetWaitListFilter()
        {
            List<FilterDefinition<ShopReductionStatisticTask>> filterList = new List<FilterDefinition<ShopReductionStatisticTask>>();

            List<ProcessState> stateList = new List<ProcessState>() { ProcessState.Wait, ProcessState.NeedRetry };

            filterList.Add(Filter.Where(x => x.CreateTime > DateTime.Now.AddDays(-2)
            && stateList.Contains(x.ProcessState)));

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
