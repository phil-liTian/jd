using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Service.Repository
{
    /// <summary>
    /// 总限购次数记录-异步仓储
    /// </summary>
    public class SumSaleLimitsRecordRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<SumSaleLimitsRecord, long>
    {
        #region 重置统计数量(-1操作)
        /// <summary>
        /// 重置统计数量(-1操作)
        /// </summary>
        /// <param name="id">领取记录ID</param>
        /// <param name="count">领取数量</param>
        /// <returns></returns>
        public Task<SumSaleLimitsRecord> RestoreCount(long id, int count = 1)
        {
            var filter = Filter.Where(x => x.ID == id && x.Count > 0);
            var update = Update.Inc(x => x.Count, -Math.Abs(count)).Set(x => x.UpdateTime, DateTime.Now);

            return this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion
    }
}
