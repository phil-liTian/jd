using Mc.Incentive.Entity.Taskz;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.Repository.Taskz
{
    /// <summary>
    /// 满赠推送队列任务仓储
    /// </summary>
    public class IncentivePushMqTaskRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<IncentivePushMqTask, string>
    {
        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(IncentivePushMqTask entity)
        {
            await InsertAsync(entity);
        }
    }
}
