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
    /// AliPay Task表
    /// </summary>
    public class AliPayOrderNodeTaskRepo : BaseRepository<AliPayOrderTask, string>
    {
        public AliPayOrderNodeTaskRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        public async Task<List<AliPayOrderTask>> GetClearOrderList(DateTime date, int pageIndex = 1, int pageSize = 1000)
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
        public FilterDefinition<AliPayOrderTask> GetClearOrderListFilter(DateTime date)
        {
            List<FilterDefinition<AliPayOrderTask>> filterList = new List<FilterDefinition<AliPayOrderTask>>();

            filterList.Add(Filter.Where(x => x.CreateTime <= date));

            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task<List<AliPayOrderTask>> GetOrderListByMallIDs(bool isProduct, List<long> mallIDlist, DateTime date, List<ProcessState> list, int pageIndex = 1, int pageSize = 1000)
        {
            var filter = GetOrderListByMallIDsFilter(mallIDlist, date, list);
            if (isProduct)
            {
                var listT = await GetListAsync(filter, null, Sort.Ascending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize, readPreference: ReadPreference.PrimaryPreferred);
                return listT;
            }
            else
            {
                // 预发布 按降序来做，数量过多的时候进行处理
                var listT = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize, readPreference: ReadPreference.PrimaryPreferred);
                return listT;
            }
        }

        public FilterDefinition<AliPayOrderTask> GetOrderListByMallIDsFilter(List<long> mallIDlist, DateTime date, List<ProcessState> list)
        {
            List<FilterDefinition<AliPayOrderTask>> filterList = new List<FilterDefinition<AliPayOrderTask>>();

            filterList.Add(Filter.Where(x => list.Contains(x.ProcessState) && x.CreateTime >= date && mallIDlist.Contains(x.MallID)));

            var filter = Filter.And(filterList);
            return filter;
        }


        public async Task<List<AliPayOrderTask>> GetOrderList(DateTime date, List<ProcessState> list, int pageIndex = 1, int pageSize = 1000)
        {
            var filter = GetOrderListFilter(date, list);
            var listT = await GetListAsync(filter, null, Sort.Ascending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return listT;
        }


        public FilterDefinition<AliPayOrderTask> GetOrderListFilter(DateTime date, List<ProcessState> list)
        {
            List<FilterDefinition<AliPayOrderTask>> filterList = new List<FilterDefinition<AliPayOrderTask>>();

            filterList.Add(Filter.Where(x => list.Contains(x.ProcessState) && x.CreateTime >= date));

            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task<bool> UpdateStatus(string ID, bool parkingPay, bool my)
        {
            var update = Builders<AliPayOrderTask>.Update;
            var updates = new List<UpdateDefinition<AliPayOrderTask>>();

            if (parkingPay)
            {
                updates.Add(update.Set(p => p.ParkingPayStatus, Enum.Status.Deleted));
            }

            if (my)
            {
                updates.Add(update.Set(p => p.MYStatus, Enum.Status.Deleted));
            }

            if (parkingPay && my)
            {
                updates.Add(update.Set(p => p.ProcessState, ProcessState.Completed));
            }

            var temp = await FindOneAndUpdateAsync(x => x.ID == ID, update.Combine(updates));
            return temp != null;
        }

    }
}
