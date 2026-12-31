using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    ///     满减/满折活动。
    /// </summary>
    public class MoneyOffRepository : ShoppingMallBaseLogRepository_Mongo<MoneyOff, long>
    {
        public List<MoneyOff> GetList(long mallId, string name, bool? isOnline, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, name, isOnline);
            return this.GetPageList(filter, pageIndex, pageSize, Sort.Descending(o => o.BeginTime));
        }

        public List<MoneyOff> GetList(MoneyOffType moneyOffType, long mallId, string name, bool? isOnline, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, name, isOnline, moneyOffType);
            return this.GetPageList(filter, pageIndex, pageSize, Sort.Descending(o => o.BeginTime));
        }

        public long GetCount(MoneyOffType moneyOffType, long mallId, string name, bool? isOnline)
        {
            var filter = GetFilter(mallId, name, isOnline, moneyOffType);
            return this.Count(filter);
        }

        private FilterDefinition<MoneyOff> GetFilter(long mallId, string name, bool? isOnline, MoneyOffType moneyOffType = MoneyOffType.FullMoney)
        {
            var filterList = new List<FilterDefinition<MoneyOff>>();
            filterList.Add(Filter.Where(x => x.MallID == mallId && x.MoneyOffType == moneyOffType && x.Status == Status.Normal));

            if (!string.IsNullOrEmpty(name))
            {
                filterList.Add(Filter.Where(t => t.Name.Contains(name)));
            }

            if (isOnline.HasValue)
            {
                filterList.Add(Filter.Where(t => t.IsOnline == isOnline));
            }

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
