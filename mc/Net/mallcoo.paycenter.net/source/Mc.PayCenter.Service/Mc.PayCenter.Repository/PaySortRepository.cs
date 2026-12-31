using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IPaySortRepository))]
    public class PaySortRepository:PayCenterBaseRepository<PaySort,String>,IPaySortRepository
    {
        public async Task<PaySort> GetByMallId(long mallId)
        {
            var filter = Filter.Eq(nameof(PaySort.MallId), mallId);
            var sort = await GetAsync(filter);
            //sort = sort ?? new PaySort();
            //sort.ChannelInfoList = sort.ChannelInfoList ?? new List<ChannelSort>();
            //foreach (var channel in PayChanelAll.All)
            //{
            //    if (sort.ChannelInfoList.All(a => a.Channel != channel))
            //    {
            //        sort.ChannelInfoList.Add(new ChannelSort {Channel = channel,SortID = 100});
            //    }
            //}
            return sort;
        }
    }
}
