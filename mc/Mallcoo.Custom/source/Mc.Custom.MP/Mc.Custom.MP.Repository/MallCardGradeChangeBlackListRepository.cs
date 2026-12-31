using Mc.Custom.BaseRepository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Entity.MallCard;

namespace Mc.Custom.MP.Repository
{
    public class MallCardGradeChangeBlackListRepository : CustomBaseRepository_Mongo<MallCardGradeChangeBlackList, long>
    {
        public async Task<Tuple<long, List<MallCardGradeChangeBlackList>>> GetListAsync(long mallId, long uid, string mobile, int pageIndex, int pageSize)
        {
            var where = Filter.Where(o => o.MallID == mallId);
            if (uid != 0)
            {
                where = Filter.And(where, Filter.Where(o => o.UID == uid));
            }
            if (!string.IsNullOrWhiteSpace(mobile))
            {
                where = Filter.And(where, Filter.Where(o => o.Mobile == mobile));
            }
            long count = await CountAsync(filter: where);
            var list = await GetListAsync(filter: where, sort: Sort.Descending(o => o.ID), limit: pageSize, skip: (pageSize * (pageIndex - 1)));
            return new Tuple<long, List<MallCardGradeChangeBlackList>>(count, list);
        }
    }
}
