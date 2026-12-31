using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class DistributionSkuRepository : ShoppingMallBaseRepository_Mongo<DistributionSku, long>
    {
        /// <summary>
        /// 根据分销员编号_商品规格属性Ids获取分销商品统计信息
        /// </summary>
        /// <param name="distributerID"></param>
        /// <param name="propertyValueIds"></param>
        /// <returns></returns>
        public List<DistributionSku> GetDistributionSkus(List<string> distributerNos, List<string> propertyValueIds)
        {
            return base.GetList(x => distributerNos.Contains(x.DistributerNo) && propertyValueIds.Contains(x.PropertyValueIds));
        }

       
    }
}
