using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Enum;
using Mc.Park.Enum.EventUnit;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    /// <summary>
    /// 订单任务表
    /// </summary>
    public class OrderNodeTaskRepo : BaseRepository<OrderNodeTask, string>
    {
        public OrderNodeTaskRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }

        public async Task<List<OrderNodeTask>> GetClearOrderList(DateTime date, int pageIndex = 1, int pageSize = 1000)
        {
            var project = Projection.Include(x => x.ID).Include(x => x.CreateTime);
            var filter = GetClearOrderListFilter(date);
            var list = await GetListAsync(filter, project, Sort.Ascending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        public FilterDefinition<OrderNodeTask> GetClearOrderListFilter(DateTime date)
        {
            List<FilterDefinition<OrderNodeTask>> filterList = new List<FilterDefinition<OrderNodeTask>>();

            filterList.Add(Filter.Where(x => x.CreateTime <= date));

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
