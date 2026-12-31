using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.BaseRepository.Mongo;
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
    /// 订单生命周期日志
    /// </summary>
    public class ParkFeeOrderLogRepo_Backup : ExtParkBaseRepository_Backup_Mongo<ParkFeeOrderLog, string>
    {
        public async Task<List<ParkFeeOrderLog>> GetOrderLogList(string orderTradeNo)
        {
            var filter = GetListFilter(orderTradeNo);
            var list = await GetListAsync(filter, null, Sort.Ascending(x => x.CreateTime));
            return list;
        }

        public FilterDefinition<ParkFeeOrderLog> GetListFilter(string orderTradeNo)
        {
            List<FilterDefinition<ParkFeeOrderLog>> filterList = new List<FilterDefinition<ParkFeeOrderLog>>();
            filterList.Add(Filter.Where(x => (x.OrderTradeNo == orderTradeNo)));

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}