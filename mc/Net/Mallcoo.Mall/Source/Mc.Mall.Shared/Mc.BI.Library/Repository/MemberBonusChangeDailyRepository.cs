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
    public class MemberBonusChangeDailyRepository : BIBaseRepositoryAsync_Mongo<MemberBonusChangeDaily, string>
    {

        /// <summary>
        /// GetListByDate
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        public async Task<List<MemberBonusChangeDaily>> GetListByDate(long mallID, DateTime? startDate = null, DateTime? endDate = null)
        {
            var filter = Filter.Where(x=>x.MallID==mallID && x.AddBonus!=null &&x.UseBonus!=null);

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
