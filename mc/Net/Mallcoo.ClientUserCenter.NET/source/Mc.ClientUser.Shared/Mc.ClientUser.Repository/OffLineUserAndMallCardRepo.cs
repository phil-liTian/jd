
using Mc.ClientUser.Entity;
using MongoDB.Driver;
using Mc.ClientUser.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Mc.ClientUser.Repository
{
    public class OffLineUserAndMallCardRepo : ClientUserBaseRepository_Mongo<OffLineUserAndMallCard, string>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<OffLineUserAndMallCard>> GetList(long? mallid, string userName, string cardno, string mobile, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallid, userName, cardno, mobile);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            var rlis = list.ToList();
            return rlis;
        }

        private FilterDefinition<OffLineUserAndMallCard> GetFilter(long? mallid, string userName, string cardno, string mobile)
        {
            List<FilterDefinition<OffLineUserAndMallCard>> filterList = new List<FilterDefinition<OffLineUserAndMallCard>>();
            if (mallid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallid.Value));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            }
            var filter = Filter.And(filterList);

            return filter;
        }
    }
}
