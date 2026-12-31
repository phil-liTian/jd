using System.Threading.Tasks;
using Mc.Incentive.Entity.Other;
using Mc.Incentive.Repository.Mongo;

namespace Mc.Incentive.ClientApp.Repository.Log
{
    /// <summary>
    /// 订单日志表-异步仓储
    /// </summary>
    public class OrderLogRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<OrderLog, string>
    {
        /// <summary>
        /// 新增一条订单日志
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task InsertLog(OrderLog entity)
        {
            await InsertAsync(entity);
        }
    }
}
