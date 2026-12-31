using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Apply;
using Mc.Custom.Entity.Lease;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Lease
{
    /// <summary>
    /// 预约统计
    /// </summary>
    public class BookStatisticsRepo : CustomBaseRepository_Mongo<BookStatistics, string>
    {
        /// <summary>
        /// 物品兑换数目控制
        /// </summary>
        /// <param name="lid"></param>
        /// <param name="uid"></param>
        /// <param name="count"></param>
        /// <param name="maxCount"></param>
        /// <returns></returns>
        public async Task<BookStatistics> UpdateBookCount(long mid,long lid, long uid, int count, int maxCount)
        {
            var query = Filter.Where(e => e.LID == lid && e.UID == uid);

            var statics = await base.GetAsync(query);
            if (statics != null)
            {
                query = Filter.And(query, Filter.Where(e => e.Count <= (maxCount - count)));
                var update = Update.Inc(s => s.Count, count).Set(g => g.BookTime, DateTime.Now);
                statics = await FindOneAndUpdateAsync(query, update);
                return statics;
            }
            else
            {
                var insert = Builders<BookStatistics>.Update.Set(g => g.UID, uid)
                    .Set(g => g.LID, lid)
                    .Set(g=> g.MallID,mid)
                    .Inc(s => s.Count, count)
                    .Set(g => g.BookTime, DateTime.Now);

                statics = await FindOneAndUpdateAsync(query, insert, true);
                if (statics.Count > maxCount)
                {                  
                    //还原库存
                    await UpdateBookCount(mid, lid, uid, -count);
                    return null;
                }
                return statics;
            }
        }

        /// <summary>
        /// 总数兑换控制
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="count"></param>
        /// <param name="maxCount"></param>
        /// <returns></returns>
        public async Task<BookStatistics> UpdateAllBookCount(long mid,  long uid, int count, int maxCount)
        {
            var query = Filter.Where(e => e.MallID == mid && e.UID == uid && e.LID == 0);

            var statics = await base.GetAsync(query);
            if (statics != null)
            {
                query = Filter.And(query, Filter.Where(e => e.Count <= (maxCount - count)));
                var update = Update.Inc(s => s.Count, count).Set(g => g.BookTime, DateTime.Now);
                statics = await FindOneAndUpdateAsync(query, update);
                return statics;
            }
            else
            {
                var insert = Builders<BookStatistics>.Update.Set(g => g.UID, uid)
                    .Set(g => g.LID, 0)
                    .Set(g => g.MallID, mid)
                    .Inc(s => s.Count, count)
                    .Set(g => g.BookTime, DateTime.Now);

                statics = await FindOneAndUpdateAsync(query, insert, true);
                if (statics.Count > maxCount)
                {
                    //还原库存
                    await UpdateAllBookCount(mid, uid, -count);
                    return null;
                }
                return statics;
            }
        }

        public async Task UpdateAllBookCount(long mid, long uid, int count)
        {
            var query = Filter.Where(e => e.MallID == mid && e.UID == uid && e.LID == 0);
            var update = Update.Inc(s => s.Count, count).Set(g => g.BookTime, DateTime.Now);
            await FindOneAndUpdateAsync(query, update);
        }

        public async Task UpdateBookCount(long mid, long lid, long uid, int count)
        {
            var query = Filter.Where(e => e.MallID == mid && e.UID == uid && e.LID == lid);
            var update = Update.Inc(s => s.Count, count).Set(g => g.BookTime, DateTime.Now);
            await FindOneAndUpdateAsync(query, update);
        }

        public async Task<int> GetAllBookCount(long mid, long uid)
        {
            var query = Filter.Where(e => e.MallID == mid && e.UID == uid && e.LID == 0);
            var bookStatistics = await GetAsync(query);
            if (bookStatistics!=null)
            {
                return bookStatistics.Count;
            }
            return 0;
        }

        public async Task<int> getBoookCount(long mid, long uid, long lid)
        {
            var query = Filter.Where(e => e.MallID == mid && e.UID == uid&&e.LID== lid);
            var bookStatistics = await GetAsync(query);
            if (bookStatistics!=null)
            {
                return bookStatistics.Count;
            }
            return 0;
        }
    }
}
