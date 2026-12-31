using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Parking;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.Parking
{
    public class ParkingReservationStatisticsRepository : CustomBaseRepository_Mongo<ParkingReservationStatistics, string>
    {
        //public async Task UpdateAllReservationCount(long mid, long uid, int count)
        //{
        //    var query = Filter.Where(e => e.MallID == mid && e.UID == uid);
        //    var update = Update.Inc(s => s.Count, count).Set(g => g.ReservationTime, DateTime.Now);
        //    await FindOneAndUpdateAsync(query, update);
        //}

        public async Task UpdateReservationCount(long mid, long lid, long uid, int count)
        {
            var query = Filter.Where(e => e.MallID == mid && e.UID == uid && e.AreaID == lid);
            var update = Update.Inc(s => s.Count, count).Set(g => g.ReservationTime, DateTime.Now);
            await FindOneAndUpdateAsync(query, update);
        }
    }
}
