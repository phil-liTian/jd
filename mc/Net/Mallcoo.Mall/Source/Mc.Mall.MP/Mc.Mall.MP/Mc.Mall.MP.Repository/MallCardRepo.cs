using Mc.Mall.MP.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class MallCardRepo : ClientUserBaseRepository_Mongo<Mc.ClientUser.Entity.MallCard, long>
    {
        /// <summary>
        /// 获取会员数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        public async Task<long> GetAmountByDate(long mallID, DateTime? startDate, DateTime? endDate)
        {
            var filter = GetFilter(mallID, startDate, endDate);
            var count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<Mc.ClientUser.Entity.MallCard> GetFilter(long mallID, DateTime? startDate, DateTime? endDate)
        {
            List<FilterDefinition<Mc.ClientUser.Entity.MallCard>> filterList = new List<FilterDefinition<Mc.ClientUser.Entity.MallCard>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));

            if (startDate.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, startDate.Value));
            }
            if (endDate.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.CreateTime, endDate.Value));
            }
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
