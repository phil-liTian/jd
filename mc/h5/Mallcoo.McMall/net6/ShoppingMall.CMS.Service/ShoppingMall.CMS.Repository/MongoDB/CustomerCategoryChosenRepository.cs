using MongoDB.Driver.Builders;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 分类精选首页
    /// </summary>
    public class CustomerCategoryChosenRepository : ShoppingMallBaseRepository_Mongo<CustomerCategoryChosen, long>
    {
        /// <summary>
        /// 获取指定商场配置的 精选分组
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public CustomerCategoryChosen GetByMallID(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID);

            return base.Get(filter, readPreference: ReadPreference.PrimaryPreferred);
        }
    }
}
