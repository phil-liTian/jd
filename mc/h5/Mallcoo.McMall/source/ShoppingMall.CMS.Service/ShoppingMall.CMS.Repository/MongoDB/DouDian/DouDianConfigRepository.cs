using ShoppingMall.Entity.DouDian;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.DouDian
{
    /// <summary>
    /// 抖音的抖店配置仓储
    /// </summary>
    public class DouDianConfigRepository : ShoppingMallBaseRepository_Mongo<DouDianConfig, string>
    {
        /// <summary>
        /// 添加一条数据
        /// </summary>
        /// <param name="entity"></param>
        public void Add(DouDianConfig entity)
        {
            Insert(entity);
        }

        /// <summary>
        /// 获取对应商场和抖店的配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="douDianShopID"></param>
        /// <returns></returns>
        public DouDianConfig GetByDouDianShop(long mallID, long douDianShopID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.DouDianShopID == douDianShopID);
            return Get(filter);
        }
    }
}
