using Mc.Mall.GeneralEntity;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IRegionRepository))]
    public class RegionRepository : SpMallBaseRepository<Region, int>, IRegionRepository
    {
        /// <summary>
        /// 获取父级邮编
        /// </summary>
        /// <param name="regionId"></param>
        /// <returns></returns>
        public async Task<int> GetParentRegionCode(int regionId)
        {
            var region = await GetAsync(x => x.ID == regionId && x.Status == 1);
            return region!=null && region.ParentID>0 ?region.ParentID:0;
        }
    }
}
