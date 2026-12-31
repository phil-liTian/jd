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
    public class ProductChosenCategoryRepository : ShoppingMallBaseRepository_Mongo<ProductChosenCategory, long>
    {
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallId"></param>
        /// <param name="ifPaging">是否分页true分页</param>
        /// <returns></returns>
        public List<ProductChosenCategory> GetList(out long count, long mallId, long? parentID, bool ifPaging = true, int pageIndex = 1, int pageSize = 10)
        {
            var filterList = new List<FilterDefinition<ProductChosenCategory>>();
            filterList.Add(Filter.Where(x => x.MallID == mallId && x.Status == Status.Normal));

            if (parentID.HasValue && parentID.Value > 0)
            {
                filterList.Add(Filter.Where(x => x.ParentID == parentID.Value));
            }
            var sort = Sort.Ascending(r => r.Rank);
            var filter = Filter.And(filterList);
            if (!ifPaging)
                pageSize = 0;
            List<ProductChosenCategory> pccList = this.GetPageList(filter, pageIndex, pageSize);
            count = pccList.Count;

            return pccList;
        }

        public void UpdateByEntity(ProductChosenCategory entity)
        {
            base.UpdateOne((x => x.ID == entity.ID),
                  u => u.Set(x => x.Desc, entity.Desc)
                      .Set(x => x.DisplayType, entity.DisplayType)
                      .Set(x => x.IsDisplayOnIndex, entity.IsDisplayOnIndex)
                      .Set(x => x.DisplayOnIndexCount, entity.DisplayOnIndexCount)
                      .Set(x => x.Photo_Decorate, entity.Photo_Decorate)
                      .Set(x => x.Name, entity.Name)
                      .Set(x => x.Photo, entity.Photo)
                      .Set(x => x.Rank, entity.Rank)
                      .Set(x => x.Status, entity.Status)
                      .Set(x => x.UpdateTime, entity.UpdateTime)
                      .Set(x => x.Updator, entity.Updator)
                      .Set(x => x.UpdatorID, entity.UpdatorID)
                  );
        }

        /// <summary>
        /// 更新在商场层的精选商品分类
        /// </summary>
        /// <param name="entity"></param>
        public void UpdateMallPCLCategory(ProductChosenCategory entity)
        {
            base.UpdateOne((x => x.ID == entity.ID),
                  u => u.Set(x => x.IsDisplayOnIndex, entity.IsDisplayOnIndex)
                        .Set(x => x.Rank, entity.Rank)
                        .Set(x => x.UpdateTime, entity.UpdateTime)
                        .Set(x => x.Updator, entity.Updator)
                        .Set(x => x.UpdatorID, entity.UpdatorID));
        }

        /// <summary>
        /// 获取公共库中所有的聚合分类
        /// </summary>
        /// <returns></returns>
        public List<ProductChosenCategory> GetByPublic()
        {
            var filter = Filter.Where(x => x.MallID == 0 && x.ProductSource == Enum.ProductSource.PublicProduct);

            return base.GetList(filter);
        }

        /// <summary>
        /// 获取商场下所有精选商品分类的排序信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public List<ProductChosenCategory> GetRankListByMallID(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.Status == Status.Normal);
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID).Include(x => x.Rank);

            return GetList(filter, projection);
        }

        /// <summary>
        /// 查找指定商场中 商场层 的精选商品分类
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns>精选商品分类实体</returns>
        public ProductChosenCategory GetSelfByLinkedID(long mallID, long linkedID)
        {
            return base.Get(x => x.MallID == mallID && x.LinkedID == linkedID && x.ProductSource == Enum.ProductSource.SelfCreated);
        }
    }
}
