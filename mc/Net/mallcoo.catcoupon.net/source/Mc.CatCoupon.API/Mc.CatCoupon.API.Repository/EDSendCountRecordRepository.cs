using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CatCoupon.API.Repository
{
    /// <summary>
    /// 每日发放数量记录表仓储
    /// </summary>
    [DependencyIoc(typeof(EDSendCountRecordRepository))]
    public class EDSendCountRecordRepository : CatCouponBaseRepositoryAsync_Mongo<EDSendCountRecord, string>
    {
        /// <summary>
        /// 获取指定发券规则在指定天的发券数量信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="catSendIDList">发券规则ID集合</param>
        /// <param name="dailyInt"></param>
        /// <returns></returns>
        public async Task<List<EDSendCountRecord>> GetByCatSendsAndDay(long mallID, List<long> catSendIDList, long dailyInt)
        {
            var filter = Filter.Where(x => x.MallID == mallID && catSendIDList.Contains(x.CatSendID) && x.DailyInt == dailyInt);
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 更新当日领取数量（+count 操作）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="catSendID"></param>
        /// <param name="dailyInt"></param>
        /// <param name="count"></param>
        /// <param name="maxCount"></param>
        /// <returns></returns>
        public async Task<EDSendCountRecord> UpdateGetCount(long mallID, long catSendID, long dailyInt, int count, int? maxCount)
        {
            count = Math.Abs(count);

            var filter = Filter.Where(x => x.MallID == mallID && x.CatSendID == catSendID && x.DailyInt == dailyInt);
            var edRecord = await GetAsync(filter);

            #region 当前没有时新增一条数据
            if (edRecord == null)
            {
                edRecord = new EDSendCountRecord()
                {
                    MallID = mallID,
                    CatSendID = catSendID,
                    DailyInt = dailyInt,
                    Count = count,
                    UpdateTime = DateTime.Now
                };
                try
                {
                    await InsertAsync(edRecord, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                    return edRecord;
                }
                catch
                {
                    //一般是因为并发触发了唯一索引报错，所以此处再获取一次
                    edRecord = await GetAsync(filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
            }
            if (edRecord == null) { return null; }
            #endregion

            if (maxCount != null && maxCount.Value > 0 && edRecord.Count > maxCount)
            {
                return null;
            }
            //有设置发券数量限制时，才需要maxCount当作查询条件
            if (maxCount != null && maxCount.Value > 0)
            {
                int filterMaxCount = maxCount.Value - count;
                filter &= Filter.Where(x => x.Count <= filterMaxCount);
            }

            var update = Update.Inc(x => x.Count, count).Set(x => x.UpdateTime, DateTime.Now);
            return await FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 重置每日统计数量(-count 操作)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="catSendID"></param>
        /// <param name="dailyInt"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<EDSendCountRecord> RestoreCount(long mallID, long catSendID, long dailyInt, int count)
        {
            count = Math.Abs(count);
            var filter = Filter.Where(x => x.MallID == mallID && x.CatSendID == catSendID && x.DailyInt == dailyInt && x.Count >= count);
            var update = Update.Inc(x => x.Count, -count).Set(x => x.UpdateTime, DateTime.Now);

            return await FindOneAndUpdateAsync(filter, update);
        }
    }
}
