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
    /// 拼团
    /// </summary>
    public class GroupActivityRepository : ShoppingMallBaseLogRepository_Mongo<GroupActivity, long>
    {
        
        private FilterDefinition<GroupActivity> GetFilter(long mallId, string name, DateTime? statTime, DateTime? endTime, int lineStatus, int gaType)
        {
            var filterList = new List<FilterDefinition<GroupActivity>>();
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
            if (gaType > -1)
            {
                filterList.Add(Filter.Where(t => t.GAType == (GAType)gaType));
            }
            var filter = Filter.And(filterList);
            return filter;
        }

        public List<GroupActivity> GetList(long mallId, string name, DateTime? statTime, DateTime? endTime, int lineStatus, int gaType, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, name, statTime, endTime, lineStatus, gaType);
            return this.GetPageList(filter, pageIndex, pageSize, Sort.Descending(x=>x.ID));
        }

        public long GetCount(long mallId, string name, DateTime? statTime, DateTime? endTime, int lineStatus, int groupType, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, name, statTime, endTime, lineStatus, groupType);
            return this.Count(filter);
        }
    }
}
