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
    /// 发票状态修复任务表
    /// </summary>
    public class OrderInvoiceFixTaskRepo : BaseRepository<OrderInvoiceFixTask, string>
    {
        public OrderInvoiceFixTaskRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        public async Task<List<OrderInvoiceFixTask>> GetOrderList(DateTime date, List<ProcessState> list, int pageIndex = 1, int pageSize = 1000)
        {
            var filter = GetOrderListFilter(date, list);
            var listT = await GetListAsync(filter, null, Sort.Ascending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return listT;
        }


        public FilterDefinition<OrderInvoiceFixTask> GetOrderListFilter(DateTime date, List<ProcessState> list)
        {
            List<FilterDefinition<OrderInvoiceFixTask>> filterList = new List<FilterDefinition<OrderInvoiceFixTask>>();

            filterList.Add(Filter.Where(x => list.Contains(x.ProcessState) && x.CreateTime >= date));

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
