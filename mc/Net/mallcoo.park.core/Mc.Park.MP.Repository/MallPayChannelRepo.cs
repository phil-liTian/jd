using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class MallPayChannelRepo : ParkBaseRepository_Mongo<MallPayChannel, string>
    {

    }

    public class MallPayChannelOrderRepo : ParkBaseRepository_Mongo<MallPayChannelOrder, string>
    {
        public async Task<Tuple<List<MallPayChannelOrder>, long>> GetList(List<long> mallIdList, int type = 0, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallIdList, type);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<MallPayChannelOrder>, long>(list, count);
        }

        public FilterDefinition<MallPayChannelOrder> GetFilter(List<long> mallIdList, int type = 0)
        {
            List<FilterDefinition<MallPayChannelOrder>> filterList = new List<FilterDefinition<MallPayChannelOrder>>();
            if (mallIdList.Count > 0)
            {
                filterList.Add(Filter.Where(x => mallIdList.Contains(x.MallID)));
            }
            filterList.Add(Filter.Where(x => !x.IsDel && x.type == type));

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
