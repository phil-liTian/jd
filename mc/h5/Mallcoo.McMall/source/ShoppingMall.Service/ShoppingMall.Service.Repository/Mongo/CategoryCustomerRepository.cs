using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository
{
    public class CategoryCustomerRepository : ShoppingMallBaseRepository_Mongo<CustomerCategory, long>
    {

        /// <summary>
        /// 获取商场 一级分类
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<CustomerCategory> GetParentCategoryList(long mallId)
        {
            var filter = Filter.Where(x => x.MallID == mallId && x.ProductSource == Enum.ProductSource.SelfCreated && x.IsParent && x.Status == Status.Normal);
            var project = Projection.Exclude(x => x.IsChosen).Exclude(x => x.IsParent).Exclude(x => x.ShopID).Exclude(x => x.Status);
            var sort = Sort.Descending(x => x.Rank);
            return this.GetList(filter:filter,projection:project,sort:sort);
        }

        /// <summary>
        /// 获取商场 二级分类
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="parentId"></param>
        /// <returns></returns>
        public List<CustomerCategory> GetChildrenCategoryList(long mallId,long parentId) {

            var filter = Filter.Where(x => x.MallID == mallId && x.ProductSource == Enum.ProductSource.SelfCreated && !x.IsParent && x.Status == Status.Normal);
            if (parentId > 0) {
                filter = Filter.And(filter, Filter.Where(x => x.ParentID == parentId));
            }
            var project = Projection.Exclude(x => x.IsParent).Exclude(x => x.ShopID).Exclude(x => x.Status);
            var sort = Sort.Descending(x => x.Rank);
            return this.GetList(filter: filter, projection: project, sort: sort);
        }
    }
}
