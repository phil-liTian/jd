using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    public class MoneyOffRepository : ShoppingMallBaseRepository_Mongo<MoneyOff, long>
    {
        #region 获取指定满减的活动集合【获取商品列表接口专用】
        /// <summary>
        /// 获取指定满减的活动集合【获取商品列表接口专用】
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<MoneyOff> GetDiscountListByIDs(List<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.MoneyOffDiscountList);

            return GetList(filter, projection);
        }
        #endregion
    }
}
