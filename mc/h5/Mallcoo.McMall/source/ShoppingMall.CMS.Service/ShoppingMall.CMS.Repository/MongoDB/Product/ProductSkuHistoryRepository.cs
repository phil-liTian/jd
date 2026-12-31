using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 商品上下架历史表
    /// </summary>
    public class ProductSkuHistoryRepository : ShoppingMallBaseLogRepository_Mongo<ProductSkuHistory, long>
    {

        public void SaveHistoryList(List<ProductSkuHistory> list) {
            if (list == null || list.Count == 0) { return; }

            this.InsertBatch(list);
        }
    }
}
