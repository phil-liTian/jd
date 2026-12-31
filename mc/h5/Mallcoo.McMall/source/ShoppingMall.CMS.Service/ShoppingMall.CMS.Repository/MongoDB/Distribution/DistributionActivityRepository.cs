using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 分销活动仓储
    /// </summary>
    public class DistributionActivityRepository : ShoppingMallBaseLogRepository_Mongo<DistributionActivity, long>
    {
        /// <summary>
        /// 分销活动列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="name"></param>
        /// <param name="statTime"></param>
        /// <param name="endTime"></param>
        /// <param name="lineStatus"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<DistributionActivity> GetList(long mallId, string name, DateTime? statTime, DateTime? endTime, int lineStatus, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, name, statTime, endTime, lineStatus);
            return this.GetPageList(filter, pageIndex, pageSize, Sort.Descending(o => o.CreateTime));
        }

        /// <summary>
        /// 分销活动总数量
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="name"></param>
        /// <param name="statTime"></param>
        /// <param name="endTime"></param>
        /// <param name="lineStatus"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public long GetCount(long mallId, string name, DateTime? statTime, DateTime? endTime, int lineStatus, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, name, statTime, endTime, lineStatus);
            return this.Count(filter);
        }

        #region Private Methods

        /// <summary>
        ///  分销活动列表过滤Filter整理
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="name"></param>
        /// <param name="statTime"></param>
        /// <param name="endTime"></param>
        /// <param name="lineStatus"></param>
        /// <returns></returns>
        private FilterDefinition<DistributionActivity> GetFilter(long mallId, string name, DateTime? statTime, DateTime? endTime, int lineStatus)
        {
            var filterList = new List<FilterDefinition<DistributionActivity>>();
            filterList.Add(Filter.Where(x => x.MallID == mallId && x.Status == Status.Normal));

            if (!string.IsNullOrEmpty(name))
            {
                filterList.Add(Filter.Where(t => t.Name.Contains(name)));
            }

            if (statTime.HasValue)
            {
                filterList.Add(Filter.Where(t => t.STime >= statTime));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Where(t => t.ETime <= endTime));
            }
            if (lineStatus > -1)
            {
                filterList.Add(Filter.Where(t => t.IsOnLine == (lineStatus == 1)));
            }

            var filter = Filter.And(filterList);
            return filter;
        }
        
        #endregion
    }
}
