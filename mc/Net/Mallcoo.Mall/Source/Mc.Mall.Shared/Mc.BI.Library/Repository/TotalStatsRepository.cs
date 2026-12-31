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
    public class TotalStatsRepository : BIBaseRepositoryAsync_Mongo<TotalStats, string>
    {
        /// <summary>
        /// GetListByDate
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        public async Task<TotalStats> GetByMallID(long mallID)
        {
            var filter = Filter.Where(x=>x.MallID==mallID);

            return await base.GetAsync(filter);
        }


    }
}
