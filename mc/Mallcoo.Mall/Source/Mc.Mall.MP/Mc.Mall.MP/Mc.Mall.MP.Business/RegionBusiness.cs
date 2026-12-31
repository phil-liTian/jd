using Mc.Mall.Entity;
using Mc.Mall.GeneralEntity;
using Mc.Mall.MP.Repository;
using Mc.Mall.SharedRepository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business
{
    public static class RegionBusiness
    {
        private static RegionRepo regionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RegionRepo>();
            }
        }
        /// <summary>
        /// 获取已开发城市
        /// </summary>
        /// <returns></returns>
        public static List<GeneralEntity.Region> GetDevelopedCitys()
        {
            List<GeneralEntity.Region> list = regionRepo.GetList(t => t.Depth == 2, sortExp: t => t.Depth, sortType: MongoDB.Repository.SortType.Ascending);
            
            return list;
        }
    }
}
