using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.OpenService.Repository
{
    public class CustomerCategoryRepository : ShoppingMallBaseRepository_Mongo<CustomerCategory, long>
    {
        /// <summary>
        /// 获取某个公共库中的商品分类列表在此商场下对应的分类列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="linkedIDs"></param>
        /// <returns></returns>
        public List<CustomerCategory> GetListByLinkIDs(long mallID, IEnumerable<long> linkedIDs)
        {
            var filter = Filter.Where(x => linkedIDs.Contains(x.LinkedID) && x.MallID == mallID && x.ProductSource == Enum.ProductSource.SelfCreated);

            return GetList(filter, readPreference: ReadPreference.PrimaryPreferred);
        }
    }
}
