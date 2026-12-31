using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.DYC;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Home
{
    public class ModuleContentRepo : CustomBaseRepository_Mongo<ModuleContent, long>
    {
        public async Task<List<ModuleContent>> GetContentList(long mallID, List<string> tags, int pageIndex=0, int pageSize=0, long cID=0, List<long> ignoreID=null)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.Status == Enum.DYC.Status.Normal);
            if (tags != null && tags.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(o => o.TagList.Any(e => tags.Contains(e.ID))));
            }
            if (cID>0)
            {
                filter = Filter.And(filter, Filter.Where(o => o.CID== cID));
            }
            if (ignoreID!=null&& ignoreID.Count > 0) {
                filter = Filter.And(filter, Filter.Where(o =>! ignoreID.Contains(o.ID)));
            }
            var sort = Sort.Descending(x => x.Rank);
            if (pageIndex==0|| pageSize==0) {
                return await base.GetListAsync(filter, sort: sort);
            }
            return await base.GetListAsync(filter, sort:sort,limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }

    }

}
