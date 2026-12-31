using Mc.Incentive.Entity.Record;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Repository
{
    /// <summary>
    /// 满赠订单生命周期-异步仓储
    /// </summary>
    public class OrderLifeCycleRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<OrderLifeCycle, string>
    {
        /// <summary>
        /// 添加一条订单生命周期实体
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Insert(OrderLifeCycle entity)
        {
            if (entity == null)
            {
                return;
            }
            await InsertAsync(entity);
        }
    }
}
