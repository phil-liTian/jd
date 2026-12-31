using MallCoo.Framework.MongoDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.SharedRepository
{
    public class RegionRepo : MallBaseRepository_Mongo<GeneralEntity.Region, int>
    {
        /// <summary>
        /// 获取城市
        /// </summary>
        /// <returns></returns>
        public List<GeneralEntity.Region> GetRegionList()
        {
            
            return base.GetList(x => x.Depth == 2 , sortExp: x => x.Name, sortType: SortType.Ascending).ToList();
        }
        /// <summary>
        /// 获得省市区
        /// </summary>
        /// <param name="depTh">级|省=1，市=2，区=3</param>
        /// <returns></returns>
        public List<GeneralEntity.Region> GetProvincialCity( int depTh)
        {
            return base.GetList(x => x.Depth == depTh, sortExp: x => x.Name, sortType: SortType.Ascending).ToList();
        }

    }
}
