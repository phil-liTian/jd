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
    public class ProductChosenRepository : ShoppingMallBaseRepository_Mongo<ProductChosen, long>
    {

        /// <summary>
        /// 批量更新商品对应的所有精选商品的“是否在首页展示”
        /// </summary>
        /// <param name="productID">商品ID</param>
        /// <param name="isDisplayOnIndex">是否在首页展示</param>
        public void UpdateIsDisplayByProductID(long productID, bool isDisplayOnIndex)
        {
            var filter = Filter.Where(x => x.ItemID == productID);
            var update = Update.Set(x => x.IsDisplayOnIndex, isDisplayOnIndex);

            base.UpdateMany(filter: filter, update: update);
        }
    }
}
