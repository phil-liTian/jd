using Mc.BI.Library.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;

namespace Mc.BI.Library.Repository
{
    public class AppUserRegisterDailyCountRepository : BIBaseRepositoryAsync_Mongo<AppUserRegisterDailyCount, string>
    {

        /// <summary>
        /// GetListByDate
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        public async Task<List<AppUserRegisterDailyCount>> GetListByDate(long mallID, DateTime? startDate = null, DateTime? endDate = null)
        {
            var filter = Filter.Where(x=>x.MallID==mallID && x.Type==2 && x.FollowCount!=null);

            if (startDate.HasValue)
            {
                filter = filter & Filter.Where(x => x.Date >= startDate.Value);
            }
            if (endDate.HasValue)
            {
                filter = filter & Filter.Where(x => x.Date <= endDate.Value);
            }

            return await base.GetListAsync(filter);
        }


        /// <summary>
        /// GetByDate
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="lastDate"></param>
        /// <returns></returns>
        public async Task<AppUserRegisterDailyCount> GetByDate(long mallID, DateTime lastDate )
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.Date == lastDate && x.Type==2);
          
            return await base.GetAsync(filter);
        }



    }
}
