using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 分账基础订单仓储
    /// </summary>
    [DependencyIoc(typeof(ISharingProfitBaseOrderRepository))]
    public class SharingProfitBaseOrderRepository : PayCenterBaseRepository<SharingProfitBaseOrder, long>, ISharingProfitBaseOrderRepository
    {
        /// <summary>
        /// 获取分账基础订单
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitBaseOrder>> GetOrdersByPayOrderId(string payOrderId)
        {
            var filter = Filter.Eq(nameof(SharingProfitBaseOrder.PayOrderId), payOrderId);
            return await this.GetListAsync(filter);
        }
    }
}
