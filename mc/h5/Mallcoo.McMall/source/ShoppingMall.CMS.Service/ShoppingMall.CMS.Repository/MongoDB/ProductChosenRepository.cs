using Mallcoo.Lib.Enum;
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
    public class ProductChosenRepository : ShoppingMallBaseRepository_Mongo<ProductChosen, long>
    {
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallId">商场ID</param>
        /// <param name="categoryID">分类ID</param>
        /// <param name="ifPaging">是否分页默认true</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<ProductChosen> GetList(out long count, long mallId, long? categoryID, long? itemID, bool ifPaging = true, int pageIndex = 1, int pageSize = 10)
        {
            var filterList = new List<FilterDefinition<ProductChosen>>();
            filterList.Add(Filter.Where(x => x.MallID == mallId && x.Status == Status.Normal));

            if (categoryID.HasValue && categoryID.Value > 0)
            {
                filterList.Add(Filter.Where(x => x.CategoryID == categoryID.Value));
            }
            if (itemID.HasValue && itemID.Value > 0)
            {
                filterList.Add(Filter.Where(x => x.ItemID == itemID.Value));
            }
            var filter = Filter.And(filterList);
            List<ProductChosen> pcList = this.GetPageList(filter, pageIndex, pageSize);
            count = pcList.Count;

            return pcList;

        }

        /// <summary>
        /// 精选商品-编辑功能
        /// </summary>
        /// <param name="entity"></param>
        public void UpdateByEntity(ProductChosen entity)
        {
            base.UpdateOne((x => x.ID == entity.ID),
                  u => u.Set(x => x.Name, entity.Name)
                      .Set(x => x.CategoryID, entity.CategoryID)
                      .Set(x => x.Code, entity.Code)
                      .Set(x => x.EName, entity.EName)
                      .Set(x => x.IsDisplayOnIndex, entity.IsDisplayOnIndex)
                      .Set(x => x.IsFollowProduct, entity.IsFollowProduct)
                      .Set(x => x.ItemID, entity.ItemID)
                      .Set(x => x.ModelTitle, entity.ModelTitle)
                      .Set(x => x.Photo, entity.Photo)
                      .Set(x => x.Price, entity.Price)
                      .Set(x => x.Rank, entity.Rank)
                      .Set(x => x.Status, entity.Status)
                      .Set(x => x.Title, entity.Title)
                      .Set(x => x.UpdateTime, entity.UpdateTime)
                      .Set(x => x.Updator, entity.Updator)
                      .Set(x => x.UpdatorID, entity.UpdatorID)
                  );
        }

        /// <summary>
        /// 编辑商品时同步修改其对应的精选商品中的数据
        /// </summary>
        /// <param name="mallID">商场ID（注：如果是公共商品，则Product中没有MallID）</param>
        /// <param name="product">商品实体</param>
        /// <param name="photo">商品默认图片</param>
        public void UpdateByProduct(long mallID, Product product, string photo = null)
        {
            UpdateByProductInfo(mallID, product.ID, product.Code, product.Name, product.Bonus, product.MarketPrice, product.Price, photo);
        }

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
        public void UpdatePriceByProductID(long mallID, long productID, decimal? bonus, decimal marketPrice, decimal price)
        {
            decimal bonusDecimal = bonus.HasValue ? bonus.Value : 0;

            var filter = Filter.Where(x => x.MallID == mallID && x.ItemID == productID);

            //更新“市场价”、“价格”、“积分” 信息
            var updateBase = Update.Set(u => u.MarketPrice, marketPrice).Set(u => u.Price, price).Set(u => u.Point, bonusDecimal);
            base.UpdateMany(filter, updateBase);
        }

        /// <summary>
        /// 获取指定商场下，某个分类里面配置的精选商品信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="categoryID">分类ID</param>
        /// <param name="productID">商品ID</param>
        /// <returns></returns>
        public ProductChosen GetByCategoryIDAndProductID(long mallID, long categoryID, long productID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.CategoryID == categoryID && x.ItemID == productID);
            return base.Get(filter: filter);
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

        /// <summary>
        /// 根据关联ID集合获取其对应的商场里面的精选商品集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="linkedIDs">关联ID集合</param>
        /// <returns></returns>
        public List<ProductChosen> GetSelfListByLinkedIDs(long mallID, IEnumerable<long> linkedIDs)
        {
            return base.GetList(x => x.MallID == mallID && linkedIDs.Contains(x.LinkedID) && x.ProductSource == Enum.ProductSource.SelfCreated && x.Status == Status.Normal);
        }

        /// <summary>
        /// 获取公共库中所有的精选商品
        /// </summary>
        /// <returns></returns>
        public List<ProductChosen> GetPublic()
        {
            var filter = Filter.Where(x => x.MallID == 0 && x.ProductSource == Enum.ProductSource.PublicProduct);

            return base.GetList(filter: filter);
        }

        /// <summary>
        /// 获取所有精选商品
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="categoryID"></param>
        /// <returns></returns>
        public List<ProductChosen> GetAllList(long mallID, long categoryID) {
            var filter = Filter.Where(x => x.MallID == mallID && x.CategoryID == categoryID && x.Status == Status.Normal);
            return base.GetList(filter: filter);
        }
    }
}
