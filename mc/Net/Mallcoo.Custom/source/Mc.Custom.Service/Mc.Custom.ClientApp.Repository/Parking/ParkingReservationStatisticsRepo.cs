using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Parking;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Parking
{
    public class ParkingReservationStatisticsRepo : CustomBaseRepository_Mongo<ParkingReservationStatistics, string>
    {
        public async Task UpdateReservationCount(long mallid, long areaId, long uid, int num)
        {
            var query = Filter.Where(e => e.MallID == mallid && e.UID == uid && e.AreaID == areaId);
            var update = Update.Inc(s => s.Count, num).Set(g => g.ReservationTime, DateTime.Now);
            await FindOneAndUpdateAsync(query, update, true);
        }
    }
}
