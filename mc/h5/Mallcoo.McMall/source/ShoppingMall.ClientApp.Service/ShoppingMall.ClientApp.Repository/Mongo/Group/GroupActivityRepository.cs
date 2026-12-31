using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 拼团活动
    /// </summary>
    public class GroupActivityRepository : ShoppingMallBaseRepository_Mongo<GroupActivity, long>
    {
        /// <summary>
        /// 获取拼团活动列表
        /// 仅获取生效中、即将生效的拼团活动
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="now"></param>
        /// <param name="isPre">是否包含预热的拼团活动</param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public List<GroupActivity> GetList(long mid, DateTime now, bool isPre =false, int pi = 1, int ps = 10)
        {
            var filter = GetListFilter(mid, isPre, now);
            return this.GetPageList(filter, pi, ps, Sort.Descending(t => t.Rank).Ascending(t=>t.STime));
        }

        private FilterDefinition<GroupActivity> GetListFilter(long mid, bool isPre, DateTime now)
        {
            var filterList = new List<FilterDefinition<GroupActivity>>();
            
            filterList.Add(Filter.Where(t => t.MallID == mid && t.Status == Mallcoo.Lib.Enum.Status.Normal && t.IsOnLine == true));

            if (isPre)
            {
                //获取当前生效中或还未开始的活动
                filterList.Add(Filter.Where(t => t.ETime > now));
            }
            else
            {
                //获取当前生效的活动
                filterList.Add(Filter.Where(t => t.STime < now && t.ETime > now));
            }
            
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
