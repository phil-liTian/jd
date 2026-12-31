using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CatCoupon.Job.Repository
{
    /// <summary>
    /// 每日发放数量记录表仓储
    /// </summary>
    [DependencyIoc(typeof(EDSendCountRecordRepository))]
    public class EDSendCountRecordRepository : CatCouponBaseRepositoryAsync_Mongo<EDSendCountRecord, string>
    {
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
