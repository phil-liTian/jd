using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Lease;
using Mc.Custom.Util;
using MongoDB.Driver;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.Lease
{
    public class BookStatisticsRepository
    {
        private static CustomBaseRepository_Mongo<BookStatistics, string> bookStatisticsRepo
                            = ServiceContainer.Resolve<CustomBaseRepository_Mongo<BookStatistics, string>>();

        public CustomBaseRepository_Mongo<BookStatistics, string> Repository()
        {
            return bookStatisticsRepo;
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
    }
}
