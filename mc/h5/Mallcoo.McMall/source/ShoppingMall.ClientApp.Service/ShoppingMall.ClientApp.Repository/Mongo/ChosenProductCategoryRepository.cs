using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 首页--精选商品分类
    /// </summary>
    public class ChosenProductCategoryRepository : ShoppingMallBaseRepository_Mongo<ProductChosenCategory, long>
    {
        #region 获取首页--精选商品分类
        /// <summary>
        /// 首页--精选商品分类
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public List<ProductChosenCategory> GetList(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.IsDisplayOnIndex && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var projection = Projection.Exclude(x => x.Creator).Exclude(x => x.CreatorID).Exclude(x => x.CreateTime)
                .Exclude(x => x.Updator).Exclude(x => x.UpdatorID).Exclude(x => x.UpdateTime);
            var sort = Sort.Ascending(x => x.Rank);

            return GetList(filter, projection, sort);

            //return base.GetList(x => x.MallID == mid && x.IsDisplayOnIndex && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }
        #endregion

        #region 首页聚合分类 
        /// <summary>
        /// 根据Id 获取聚合分类信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public ProductChosenCategory GetById(long id, long mallId)
        {
            var filter = Filter.Where(x => x.MallID == mallId && x.ID == id && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var projection = Projection.Exclude(x => x.Creator).Exclude(x => x.CreatorID).Exclude(x => x.CreateTime)
                .Exclude(x => x.Updator).Exclude(x => x.UpdatorID).Exclude(x => x.UpdateTime);
            return Get(filter, projection);
        }

        #endregion

        #region 页面管理 电商首页

        /// <summary>
        /// 根据id集合获取分类名称
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<ProductChosenCategory> GetByIds(List<long> ids, long mallId)
        {
            if (ids == null || ids.Count == 0)
            {
                return new List<ProductChosenCategory>();
            }
            var filter = Filter.Where(x => x.MallID == mallId && ids.Contains(x.ID) && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var projection = Projection.Exclude(x => x.Creator)
                .Exclude(x => x.CreatorID).Exclude(x => x.CreateTime)
                .Exclude(x => x.Updator).Exclude(x => x.UpdatorID)
                .Exclude(x => x.UpdateTime).Exclude(x => x.IsDisplayOnIndex)
                .Exclude(x => x.IsSmallest).Exclude(x => x.Status)
                .Exclude(x => x.Rank).Exclude(x => x.LinkedID);
            return GetList(filter, projection);
        }

        #endregion
    }
}
