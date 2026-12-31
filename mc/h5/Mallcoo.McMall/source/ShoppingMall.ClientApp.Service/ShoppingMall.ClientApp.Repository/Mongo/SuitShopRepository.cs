using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 适用商户
    /// </summary>
    public class SuitShopRepository : ShoppingMallBaseRepository_Mongo<SuitShop, long>
    {

        /// <summary>
        /// 获取指定区域的TargetId集合
        /// </summary>
        /// <param name="prceId"></param>
        /// <param name="cityId"></param>
        /// <param name="areaId"></param>
        /// <param name="suitShopType"></param>
        /// <returns></returns>
        public List<long> GetTargetIds(int prceId,int cityId,int areaId, SuitShopType suitShopType=SuitShopType.XKCUN) {
            var filter = Filter.Where(x => x.TargetType == suitShopType);
            if (prceId > 0) {
                filter = Filter.And(filter, Filter.Where(x => x.ProvinceCode == prceId + ""));
            }
            if (cityId > 0) {
                filter = Filter.And(filter, Filter.Where(x => x.CityCode == cityId + ""));
            }
            if (areaId > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.AreaCode == areaId + ""));
            }
            var project = Projection.Include(x => x.TargetId);
            return GetList(filter: filter, projection: project).Select(x=>x.TargetId).Distinct().ToList();
        }
    }
}
