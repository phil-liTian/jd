using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    /// <summary>
    /// 商品上下架历史表
    /// </summary>
    public class ProductSkuHistoryRepository : ShoppingMallBaseRepository_Mongo<ProductSkuHistory, long>
    {

        public void SaveHistoryList(List<ProductSkuHistory> list)
        {
            if (list == null || list.Count == 0) { return; }

            this.InsertBatch(list);
        }
    }
}
