using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Service.Repository
{
    /// <summary>
    /// 订单领取限制数量变更记录表 - 异步仓储
    /// </summary>
    public class OrderLimitCountRecordRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<OrderLimitCountRecord, long>
    {
        /// <summary>
        /// 获取指定订单的领取数量变更记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<OrderLimitCountRecord> GetByID(long id)
        {
            return await GetAsync(id);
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
