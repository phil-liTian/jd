using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 用户端商品分类
    /// </summary>
    public class CategoryCustomerRepository : ShoppingMallBaseRepository_Mongo<CustomerCategory, long>
    {
        /// <summary>
        /// 用户端商品分类
        /// </summary>
        /// <param name="mid">MallID</param>
        /// <param name="sid">ShopID</param>
        /// <returns></returns>
        public IEnumerable<CustomerCategory> GetList(long mid, long? sid)
        {
            var filter = Filter.Where(x => x.MallID == mid && x.ProductSource == Enum.ProductSource.SelfCreated && !x.IsParent && x.Status == Status.Normal);
            if (sid.HasValue && sid.Value > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.ShopID == sid.Value));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(x => x.ShopID.HasValue || x.ShopID.Value <= 0));
            }

            return base.GetList(filter: filter);
        }

        /// <summary>
        /// 获取商场的精选分类列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页展示条数</param>
        /// <returns></returns>
        public IEnumerable<CustomerCategory> GetChosenList(long mallID, Enum.DeliveryChannelType platform=0, int pageIndex = 1, int pageSize = 20)
        {
            var filter = GetChosenListFilter(mallID, (int)platform);

            int skipCount = (pageIndex - 1) * pageSize;
            return base.GetList(filter: filter, sort: Sort.Ascending(x => x.ChosenRank), limit: pageSize, skip: skipCount);
        }

        /// <summary>
        /// 获取商场下所有精选分类的ID集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public IEnumerable<long> GetChosenIDsForMall(long mallID)
        {
            var filter = GetChosenListFilter(mallID);
            var projection = Projection.Include(x => x.ID);

            var ccList = GetList(filter, projection);

            if (ccList.Count == 0) { return new List<long>(); }
            return ccList.Select(x => x.ID);
        }

        private FilterDefinition<CustomerCategory> GetChosenListFilter(long mallID, int platform=0)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ProductSource == Enum.ProductSource.SelfCreated && !x.IsParent && x.IsChosen
            && x.Status == Status.Normal);
            if (platform > 0) {
                filter &= Filter.Where(x => x.OpenDeliveryChannel && x.DeliveryChannels != null && x.DeliveryChannels.Contains(platform));
            }
            return filter;
        }

        /// <summary>
        /// 获取此商场下所有的 父级 商品分类
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public List<CustomerCategory> GetParentCategoryList(long mallID, int platform)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ProductSource == Enum.ProductSource.SelfCreated && x.IsParent && x.Status == Status.Normal);
            if (platform > 0) {
                filter &= Filter.Where(x => x.OpenDeliveryChannel && x.DeliveryChannels != null && x.DeliveryChannels.Contains(platform));
            }

            return base.GetList(filter: filter, sort: Sort.Descending(x => x.Rank));
        }

        /// <summary>
        /// 获取此商场下指定父级分类下的所有 子级商品分类
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="parentID">父级商品分类ID</param>
        /// <returns></returns>
        public IEnumerable<CustomerCategory> GetChildrenCategoryList(long mallID, long parentID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ProductSource == Enum.ProductSource.SelfCreated && !x.IsParent && x.ParentID == parentID && x.Status == Status.Normal);

            return base.GetList(filter: filter, sort: Sort.Descending(x => x.Rank));
        }

        #region 页面管理 精选分类 电商首页 

        /// <summary>
        /// 根据id集合获取聚合分类名称
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<CustomerCategory> GetByIds(long mallId ,List<long>ids) {
            if (ids == null | ids.Count == 0) {
                return new List<CustomerCategory>();
            }
            var filter = Filter.Where(x => x.MallID == mallId&&ids.Contains(x.ID) && x.ProductSource == Enum.ProductSource.SelfCreated && !x.IsParent && x.IsChosen
                && x.Status == Status.Normal);
            var projection = Projection.Exclude(x => x.IsChosen)
                .Exclude(x => x.IsParent).Exclude(x => x.IsSupportJumpOtherUrl)
                .Exclude(x => x.LinkedID).Exclude(x => x.Rank)
                .Exclude(x => x.SysfunctionResID).Exclude(x => x.ShopID)
                .Exclude(x => x.Status);

            return GetList(filter, projection);
        }
        #endregion
    }
}
