using Mc.Custom.Entity.Lease;
using Mc.Custom.BaseRepository.Mongo;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Lease
{
    /// <summary>
    /// 预约统计
    /// </summary>
    public class BookStatisticsRepo
    {
        private static CustomBaseRepository_Mongo<BookStatistics, string> bookStatisticsRepo;
        public BookStatisticsRepo(CustomBaseRepository_Mongo<BookStatistics, string> _bookStatisticsRepo)
        {
            bookStatisticsRepo = _bookStatisticsRepo;
        }

        public CustomBaseRepository_Mongo<BookStatistics, string> Repository()
        {
            return bookStatisticsRepo;
        }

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
            var query = Builders<BookStatistics>.Filter.Where(e => e.LID == lid && e.UID == uid);

            var statics = await bookStatisticsRepo.GetAsync(query);
            if (statics != null)
            {
                query = Builders<BookStatistics>.Filter.And(query, Builders<BookStatistics>.Filter.Where(e => e.Count <= (maxCount - count)));
                var update = Builders<BookStatistics>.Update.Inc(s => s.Count, count).Set(g => g.BookTime, DateTime.Now);
                statics = await bookStatisticsRepo.FindOneAndUpdateAsync(query, update);
                return statics;
            }
            else
            {
                var insert = Builders<BookStatistics>.Update.Set(g => g.UID, uid)
                    .Set(g => g.LID, lid)
                    .Set(g=> g.MallID,mid)
                    .Inc(s => s.Count, count)
                    .Set(g => g.BookTime, DateTime.Now);

                statics = await bookStatisticsRepo.FindOneAndUpdateAsync(query, insert, true);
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
            var query = Builders<BookStatistics>.Filter.Where(e => e.MallID == mid && e.UID == uid && e.LID == 0);

            var statics = await bookStatisticsRepo.GetAsync(query);
            if (statics != null)
            {
                query = Builders<BookStatistics>.Filter.And(query, Builders<BookStatistics>.Filter.Where(e => e.Count <= (maxCount - count)));
                var update = Builders<BookStatistics>.Update.Inc(s => s.Count, count).Set(g => g.BookTime, DateTime.Now);
                statics = await bookStatisticsRepo.FindOneAndUpdateAsync(query, update);
                return statics;
            }
            else
            {
                var insert = Builders<BookStatistics>.Update.Set(g => g.UID, uid)
                    .Set(g => g.LID, 0)
                    .Set(g => g.MallID, mid)
                    .Inc(s => s.Count, count)
                    .Set(g => g.BookTime, DateTime.Now);

                statics = await bookStatisticsRepo.FindOneAndUpdateAsync(query, insert, true);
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
            var query = Builders<BookStatistics>.Filter.Where(e => e.MallID == mid && e.UID == uid && e.LID == 0);
            var update = Builders<BookStatistics>.Update.Inc(s => s.Count, count).Set(g => g.BookTime, DateTime.Now);
            await bookStatisticsRepo.FindOneAndUpdateAsync(query, update);
        }

        public async Task UpdateBookCount(long mid, long lid, long uid, int count)
        {
            var query = Builders<BookStatistics>.Filter.Where(e => e.MallID == mid && e.UID == uid && e.LID == lid);
            var update = Builders<BookStatistics>.Update.Inc(s => s.Count, count).Set(g => g.BookTime, DateTime.Now);
            await bookStatisticsRepo.FindOneAndUpdateAsync(query, update);
        }

        public async Task<int> GetAllBookCount(long mid, long uid)
        {
            var query = Builders<BookStatistics>.Filter.Where(e => e.MallID == mid && e.UID == uid && e.LID == 0);
            var bookStatistics = await bookStatisticsRepo.GetAsync(query);
            if (bookStatistics!=null)
            {
                return bookStatistics.Count;
            }
            return 0;
        }

        public async Task<int> getBoookCount(long mid, long uid, long lid)
        {
            var query = Builders<BookStatistics>.Filter.Where(e => e.MallID == mid && e.UID == uid&&e.LID== lid);
            var bookStatistics = await bookStatisticsRepo.GetAsync(query);
            if (bookStatistics!=null)
            {
                return bookStatistics.Count;
            }
            return 0;
        }
    }
}
