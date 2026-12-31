using ShoppingMall.Entity.Inventory;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 销售单推送任务表
    /// </summary>
    public class PostSalesTaskRepository: ShoppingMallBaseRepository_Mongo<PostSalesTask,string>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="orderNo"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <param name="psCount"></param>
        /// <returns></returns>
        public List<PostSalesTask> GetList_Search(long mid,DateTime? startTime, DateTime? endTime, string orderNo, int pageSize, int pageIndex, out long psCount)
        {
            var filter = Filter.Where(x => x.MallID == mid && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ExecuteCount > 0);
            if (startTime.HasValue)
            {
                filter = Filter.And(Filter.Where(x => x.CreateTime >= startTime));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(Filter.Where(x => x.CreateTime <= endTime));
            }
            if (!string.IsNullOrWhiteSpace(orderNo))
            {
                filter = Filter.And(Filter.Where(x => x.OrderNo == orderNo));
            }
            psCount = this.Count(filter: filter);
            var sort = Sort.Descending(x => x.CreateTime);
            return this.GetList(filter: filter, sort: sort, limit: pageSize, skip: ((pageIndex - 1) * pageSize));
        }

        public void Send(string id)
        {
            this.UpdateOne(r => r.ID == id, r => r.Set(t => t.ExecuteCount, 0));
        }
    }
}
