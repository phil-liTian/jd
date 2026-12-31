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
    public class GrouponDailyCountV2Repository : BIBaseRepositoryAsync_Mongo<GrouponDailyCountV2, string>
    {

        /// <summary>
        /// GetListByDate
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        public async Task<List<GrouponDailyCountV2>> GetListByDate(long mallID, DateTime? startDate = null, DateTime? endDate = null)
        {
            var filter = Filter.Where(x=>x.MallID==mallID && x.GrouponID==null &&x.SaleCount!=null &&x.SaleAmount!=null);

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


    }
}
