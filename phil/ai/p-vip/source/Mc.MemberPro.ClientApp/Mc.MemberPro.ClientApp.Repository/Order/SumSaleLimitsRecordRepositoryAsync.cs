using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ClientApp.Repository
{
    /// <summary>
    /// 总限购次数记录-异步仓储
    /// </summary>
    public class SumSaleLimitsRecordRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<SumSaleLimitsRecord, long>
    {
        /// <summary>
        /// 增加领取数量限制
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="specId"></param>
        /// <param name="maxCount"></param>
        /// <returns></returns>
        public async Task<SumSaleLimitsRecord> UpdateGetCount(long mallId, long specId, int maxCount)
        {
            var filter = GetFilter(mallId, specId);
            SumSaleLimitsRecord record = await GetAsync(filter);

            #region 当前没有时，新增一条记录
            if (record == null)
            {
                record = new SumSaleLimitsRecord()
                {
                    MallID = mallId,
                    SpecID = specId,
                    Count = 1
                };
                try
                {
                    await InsertAsync(record, writeConcern: WriteConcern.Acknowledged);
                    return record;
                }
                catch
                {
                    //一般是因为并发触发了唯一索引报错，所以此处再获取一次
                    record = await GetAsync(filter, readPreference: ReadPreference.PrimaryPreferred);
                }
            }
            #endregion

            if (record == null)
            {
                return null;
            }

            if (record.Count >= maxCount)
            {
                return null;
            }

            filter = Filter.And(filter, Filter.Where(x => x.Count < maxCount));
            var update = Update.Inc(x => x.Count, 1).Set(x => x.UpdateTime, DateTime.Now);
            return await FindOneAndUpdateAsync(filter, update);
        }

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

        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="specId"></param>
        /// <returns></returns>
        private FilterDefinition<SumSaleLimitsRecord> GetFilter(long mallId, long specId)
        {
            return Filter.Where(A => A.MallID == mallId && A.SpecID == specId);
        }


        /// <summary>
        /// 获取限购次数记录
        /// </summary>
        /// <param name="mallId">Mall Id</param>
        /// <param name="specId">Spec Id</param>
        /// <returns></returns>
        public async Task<SumSaleLimitsRecord> Get(long mallId, long specId)
        {
            return await base.GetAsync(GetFilter(mallId, specId));
        }
    }
}
