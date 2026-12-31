
﻿using Mc.ClientUser.Entity;
using MongoDB.Driver;
using Mc.ClientUser.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Mc.ClientUser.Repository
{
    public class OffLineMallCardRepo : ClientUserBaseRepository_Mongo<OffLineMallCard, string>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<OffLineMallCard>> GetList(long? mallid, string userName, string cardno, string mobile, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallid, userName, cardno, mobile);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallid, string userName, string cardno, string mobile)
        {
            var filter = GetFilter(mallid, userName, cardno, mobile);

            long count = await CountAsync(filter);
            return count;
        }

        private FilterDefinition<OffLineMallCard> GetFilter(long? mallid, string userName, string cardno, string mobile)
        {
            List<FilterDefinition<OffLineMallCard>> filterList = new List<FilterDefinition<OffLineMallCard>>();
            if (mallid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallid.Value));
            }
            if (!string.IsNullOrEmpty(cardno))
            {
                filterList.Add(Filter.Eq(x => x.CardNO, cardno));
            }
            if (!string.IsNullOrEmpty(userName))
            {
                filterList.Add(Filter.Eq(x => x.UserName, userName));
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
