using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ClientApp.Repository
{
    /// <summary>
    /// 订单领取限制数量变更记录表 - 异步仓储
    /// </summary>
    public class OrderLimitCountRecordRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<OrderLimitCountRecord, long>
    {
        /// <summary>
        /// 新增一条记录
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public async Task Add(OrderLimitCountRecord record)
        {
            await InsertAsync(record);
        }

        /// <summary>
        /// 删除指定记录
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task DeleteByID(long id)
        {
            await DeleteOneAsync(x => x.ID == id);
        }
    }
}
