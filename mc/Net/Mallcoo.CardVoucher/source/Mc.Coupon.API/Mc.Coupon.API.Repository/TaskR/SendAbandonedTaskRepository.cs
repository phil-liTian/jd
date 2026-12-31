using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository.TaskR
{
    /// <summary>
    /// 已发券删除任务 异步仓储
    /// </summary>
    public class SendAbandonedTaskRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<SendAbandonedTask, string>
    {
        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(SendAbandonedTask entity)
        {
            await InsertAsync(entity);
        }
    }
}
