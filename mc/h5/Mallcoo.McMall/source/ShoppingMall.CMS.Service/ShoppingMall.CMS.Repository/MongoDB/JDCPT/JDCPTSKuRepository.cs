using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    public class JDCPTSKuRepository : ShoppingMallBaseRepository_Mongo<JDCPTSku, string>
    {
        /// <summary>
        /// 查询条件
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        private FilterDefinition<JDCPTSku> GetFilter(string name, string sku, int status)
        {
            var filterList = new List<FilterDefinition<JDCPTSku>>();
           
            if (status > -1)
            {
                filterList.Add(Filter.Where(t => t.Status ==(Status)status));
            }

            if (!string.IsNullOrWhiteSpace(name)) {
                filterList.Add(Filter.Where(t => t.skuName.Contains(name)));
            }
            if (!string.IsNullOrWhiteSpace(sku))
            {
                filterList.Add(Filter.Where(t => t.skuId== sku));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        public List<JDCPTSku> GetList(string name, string sku, int status = 1, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(name,sku,status);
            return this.GetPageList(filter, pageIndex, pageSize, Sort.Descending(x => x.ID));
        }

        public long GetCount(string name, string sku, int status=1)
        {
            var filter = GetFilter(name, sku, status);
            return this.Count(filter);
        }
    }
}
