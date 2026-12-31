using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 省市区2.0(标准版2.0)
    /// </summary>
    public class RegionV2Repo : MallSPBaseRepository_Mongo<Region, long>
    {
        public async Task<List<Region>> SearchRegion(string key, int depth, List<long> parentIds = null)
        {
            var filter = Filter.Where(x => x.Depth == depth && x.Name.Contains(key));
            if (parentIds != null && parentIds.Count > 0)
            {
                filter &= Filter.Where(x => parentIds.Contains(x.ParentID));
            }
            return await base.GetListAsync(filter);

        }
    }
}
