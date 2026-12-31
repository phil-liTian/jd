using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository
{
    public class ShopActivityRepo : MallSPBaseRepository_Mongo<ShopActivity, string>
    {
        /// <summary>
        /// 获取所有可用的活动与商户对应关系
        /// </summary>
        /// <returns></returns>
        public async Task<List<ShopActivity>> GetSAList()
        {
            List<FilterDefinition<ShopActivity>> filterList = new List<FilterDefinition<ShopActivity>>();
            var filter = Filter.And(filterList);
            var result = await GetListAsync(filter);
            return result;
        }
    }
}
