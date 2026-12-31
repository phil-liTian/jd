using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class JDWorldwideSkuRepository : ShoppingMallBaseRepository_Mongo<JDWorldwideSku, string>
    {
        /// <summary>
        /// 获取本地sku记录，不校验状态获取
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="executeCount"></param>
        /// <returns></returns>
        public List<JDWorldwideSku> GetList(List<string> skuIds)
        {
            return this.GetList(x => skuIds.Contains(x.skuId));
        }

        /// <summary>
        /// 查询条件
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        private FilterDefinition<JDWorldwideSku> GetFilter(int status)
        {
            var filterList = new List<FilterDefinition<JDWorldwideSku>>();

            if (status > -1)
            {
                filterList.Add(Filter.Where(t => t.Status == (Status)status));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        public List<JDWorldwideSku> GetList(int status = 1, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(status);
            return this.GetPageList(filter, pageIndex, pageSize, Sort.Descending(x => x.ID));
        }

        public long GetCount(int status = 1)
        {
            var filter = GetFilter(status);
            return this.Count(filter);
        }

        /// <summary>
        /// 获取京东开普勒sku 中间库 skuId
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<string> GetSkuIds(int pageIndex = 1, int pageSize = 20)
        {

            var filter = Filter.Where(x => x.Status == Status.Normal);
            var sort = Sort.Descending(x => x.ID);
            var project = Projection.Include(x => x.skuId);
            var list = base.GetList(filter, projection: project, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return list.Select(x => x.skuId).ToList();
        }
    }
}
