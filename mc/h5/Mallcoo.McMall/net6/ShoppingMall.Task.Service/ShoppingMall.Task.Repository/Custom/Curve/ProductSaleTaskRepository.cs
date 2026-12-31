using MongoDB.Driver;
using ShoppingMall.Entity.Custom.Curve;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom.Curve
{
    /// <summary>
    /// 商品销量统计任务
    /// </summary>
    public class ProductSaleTaskRepository : ShoppingMallCustomBaseRep_Mongo<ProductSaleTask, long>
    {
        public List<ProductSaleTask> GetList(int limit = 100)
        {
            var filter = Filter.Where(x => x.ExecuteStatus == 1 && x.ExecuteTime<DateTime.Now);
            var sort = Sort.Ascending(x => x.ID);

            return this.GetList(filter: filter, sort: sort, limit: limit);
        }

        /// <summary>
        /// 任务更新
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="msg"></param>
        public void UpdateTask(long id, int status, string msg)
        {
            this.UpdateOne(x => x.ID == id, x => x.Set(t => t.ExecuteStatus, status).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Msg, msg));
        }
    }
}
