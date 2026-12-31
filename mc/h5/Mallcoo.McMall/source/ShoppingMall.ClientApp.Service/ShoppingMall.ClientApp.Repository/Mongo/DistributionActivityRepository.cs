using Mallcoo.Lib.Enum;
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
    /// 分销活动表
    /// </summary>
    public class DistributionActivityRepository : ShoppingMallBaseRepository_Mongo<DistributionActivity, long>
    {
        /// <summary>
        /// 获取分销活动列表
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="now"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public List<DistributionActivity> GetList(long mid, DateTime now, int pi = 1, int ps = 10)
        {
            var filter = GetListFilter(mid, now);
            return this.GetPageList(filter, pi, ps, Sort.Ascending(t => t.STime));
        }

        private FilterDefinition<DistributionActivity> GetListFilter(long mid, DateTime now)
        {
            var filterList = new List<FilterDefinition<DistributionActivity>>();

            filterList.Add(Filter.Where(t => t.MallID == mid && t.DisActivityType == Enum.DisActivityType.Client && t.Status == Mallcoo.Lib.Enum.Status.Normal && t.IsOnLine == true));

            filterList.Add(Filter.Where(t => t.STime < now && t.ETime > now));//仅返回当前生效中的用户端分销活动

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
