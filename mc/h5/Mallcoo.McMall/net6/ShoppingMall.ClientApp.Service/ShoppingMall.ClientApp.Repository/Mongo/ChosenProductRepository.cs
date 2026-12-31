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
    /// 首页--精选商品
    /// </summary>
    public class ChosenProductRepository : ShoppingMallBaseRepository_Mongo<ProductChosen, long>
    {
        #region 获取首页--精选商品
        /// <summary>
        /// 首页--精选商品 单个分类
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public List<ProductChosen> GetList(long mid, long cid, bool isMore)
        {
            var filter = Filter.Where(x => x.MallID == mid && x.CategoryID == cid && x.IsDisplayOnIndex && x.Status == Mc.Mall.Enum.Status.Normal);
            var projection = GetProjectionForList();
            var sort = Sort.Ascending(x => x.Rank);

            return GetList(filter, projection, sort);
        }

        /// <summary>
        /// 首页--精选商品 多个分类
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public List<ProductChosen> GetList(long mallID, IEnumerable<long> cids, bool isMore)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.Status == Mc.Mall.Enum.Status.Normal && cids.Contains(x.CategoryID));

            if (!isMore)
            {
                filter = Filter.And(filter, Filter.Where(x => x.IsDisplayOnIndex));
            }

            var projection = GetProjectionForList();
            var sort = Sort.Ascending(x => x.Rank);

            return base.GetList(filter, projection, sort);
        }

        private ProjectionDefinition<ProductChosen> GetProjectionForList()
        {
            var projection = Projection.Exclude(x => x.CreatorID).Exclude(x => x.Creator).Exclude(x => x.CreateTime)
                .Exclude(x => x.UpdatorID).Exclude(x => x.Updator).Exclude(x => x.UpdateTime);

            return projection;
        }

        #endregion
        #region 首页聚合分类商品
        /// <summary>
        /// 获取聚合分类下的指定数量的商品
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="cId"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<ProductChosen> GetListByCId(long mid, long cId, int pageSize, int pageIndex)
        {
            var filter = Filter.Where(x => x.MallID == mid && x.CategoryID == cId && x.Status == Mc.Mall.Enum.Status.Normal && x.IsDisplayOnIndex);
            var projection = GetProjectionForList();
            var sort = Sort.Ascending(x => x.Rank);

            return GetList(filter, projection, sort: sort, skip: (pageIndex - 1) * pageSize, limit: pageSize);
        }
        #endregion
    }
}
