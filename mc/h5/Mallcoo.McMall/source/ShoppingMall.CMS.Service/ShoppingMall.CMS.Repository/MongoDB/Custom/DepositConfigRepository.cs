using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 寄存配置活动
    /// </summary>
    public class DepositConfigRepository : ShoppingMallCustomBaseRep_Mongo<DepositConfig, long>
    {

        public long GetCount(long mallId, long? shopId, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, shopId);
            return this.Count(filter);
        }

        public List<DepositConfig> GetList(long mallId, long? shopId, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, shopId);
            return this.GetPageList(filter, pageIndex, pageSize, Sort.Descending(x => x.ID));
        }


        private FilterDefinition<DepositConfig> GetFilter(long mallId, long? shopId)
        {
            var filterList = new List<FilterDefinition<DepositConfig>>();
            filterList.Add(Filter.Where(x => x.MallID == mallId && x.Status == Status.Normal));

            if (shopId.HasValue && shopId.Value>0)
            {
                filterList.Add(Filter.Where(t => t.ShopID == shopId.Value));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        public void InsertOne(DepositConfig entity)
        {
            base.Insert(entity);
        }
    }
}
