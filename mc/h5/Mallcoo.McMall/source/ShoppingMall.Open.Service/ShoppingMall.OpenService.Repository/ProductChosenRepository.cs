using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.OpenService.Repository
{
    public class ProductChosenRepository : ShoppingMallBaseRepository_Mongo<ProductChosen, long>
    {
        /// <summary>
        /// 编辑商品时同步修改其对应的精选商品中的数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="productID">商品ID</param>
        /// <param name="code">商品编码</param>
        /// <param name="name">商品名</param>
        /// <param name="bonus">商品默认积分</param>
        /// <param name="marketPrice">商品默认市场价</param>
        /// <param name="price">商品默认价格</param>
        /// <param name="photo">商品默认图片</param>
        public void UpdateByProductInfo(long mallID, long productID, string code, string name, decimal? bonus, decimal marketPrice, decimal price, string photo = null)
        {
            decimal bonusDecimal = bonus.HasValue ? bonus.Value : 0;

            var filter = Filter.Where(x => x.MallID == mallID && x.ItemID == productID);

            //更新“商品编码”、“商品名称”、“市场价”、“价格”、“积分”、“标题”、“图片” 信息
            var updateBase = Update.Set(u => u.Code, code).Set(u => u.Name, name).Set(u => u.MarketPrice, marketPrice)
                .Set(u => u.Price, price).Set(u => u.Point, bonusDecimal).Set(u => u.Title, name);
            if (!string.IsNullOrWhiteSpace(photo))
            {
                updateBase = updateBase.Set(u => u.Photo, photo);
            }
            base.UpdateMany(filter, updateBase);
        }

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
