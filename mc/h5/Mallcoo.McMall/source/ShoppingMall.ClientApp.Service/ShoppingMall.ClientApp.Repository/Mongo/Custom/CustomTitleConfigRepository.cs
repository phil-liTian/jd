using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    public class CustomTitleConfigRepository : ShoppingMallCustomBaseRep_Mongo<CustomTitleConfig, long>
    {


        /// <summary>
        /// 获取所有的主题
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public List<CustomTitleConfig> GetList(long mid, long productId, int pi = 1, int ps = 10)
        {
            var filter = GetListFilter(mid, productId);
            return this.GetPageList(filter, pi, ps, Sort.Descending(t => t.Sort));
        }

        public long GetCount(long mid, long productId)
        {
            var filter = GetListFilter(mid, productId);
            return this.Count(filter);
        }


        private FilterDefinition<CustomTitleConfig> GetListFilter(long mid, long productId)
        {
            var filterList = new List<FilterDefinition<CustomTitleConfig>>();

            filterList.Add(Filter.Where(t => t.MallID == mid && t.ProductID == productId && t.ConfigStatus == Enum.Custom.CustomTitleConfigStatus.OnLine && t.Status == Status.Normal));
            var filter = Filter.And(filterList);
            return filter;
        }

    }
}
