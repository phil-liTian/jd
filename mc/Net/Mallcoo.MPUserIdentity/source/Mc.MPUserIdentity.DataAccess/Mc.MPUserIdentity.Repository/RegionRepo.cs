using Mc.MPUserIdentity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Repository
{
    public class RegionRepo : BaseRepo_SP_Mall_Mongo<Region, Int32>
    {
        /// <summary>
        /// 获取城市
        /// </summary>
        /// <returns></returns>
        public List<Region> GetRegionList()
        {
            return GetList(x => x.Depth == 2 && x.HasDeveloped == true, sortExp: x => x.Name, sortType: MongoDB.Repository.SortType.Ascending).ToList();
        }
    }
}
