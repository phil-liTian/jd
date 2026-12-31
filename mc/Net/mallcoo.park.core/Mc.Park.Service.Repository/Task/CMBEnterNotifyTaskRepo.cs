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
    /// 招行入场任务表
    /// </summary>
    public class CMBEnterNotifyTaskRepo : BaseRepository<CMBEnterNotifyTask, string>
    {
        public CMBEnterNotifyTaskRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        public async Task<List<CMBEnterNotifyTask>> GetOrderList(DateTime date, List<ProcessState> list, int pageIndex = 1, int pageSize = 1000)
        {
            var filter = GetOrderListFilter(date, list);
            var listT = await GetListAsync(filter, null, Sort.Ascending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return listT;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        public FilterDefinition<CMBEnterNotifyTask> GetOrderListFilter(DateTime date, List<ProcessState> list)
        {
            List<FilterDefinition<CMBEnterNotifyTask>> filterList = new List<FilterDefinition<CMBEnterNotifyTask>>();

            filterList.Add(Filter.Where(x => list.Contains(x.ProcessState) && x.CreateTime >= date));

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
