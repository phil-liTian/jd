using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Lease;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.Lease
{
    public class BookStatisticsRepository : CustomBaseRepository_Mongo<BookStatistics, string>
    {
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

        public async Task ChangeBookCount(long mid, string id, int count)
        {
            var query = Filter.Where(e => e.MallID == mid && e.ID == id);
            var update = Update.Set(s => s.Count, count);
            await FindOneAndUpdateAsync(query, update);
        }
    }
}
