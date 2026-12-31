using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Record;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 城市区域
    /// </summary>
    public class RegionRepository : ShoppingMallBaseRepository_Mongo<Region, int>
    {
        /// <summary>
        /// 获取区域列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public IEnumerable<Region> GetListByIds(IEnumerable<int> ids)
        {
            return this.GetList(x => ids.Contains(x.ID));
        }
    }
}
