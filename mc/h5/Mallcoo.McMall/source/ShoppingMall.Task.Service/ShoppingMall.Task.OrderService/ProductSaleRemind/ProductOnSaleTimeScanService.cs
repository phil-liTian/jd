using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    /// <summary>
    /// 自动开启销售时间商品扫描  开始时间小于当前时间 则清除带执行任务数据
    /// </summary>
    public class ProductOnSaleTimeScanService
    {

        #region 仓储
        /// <summary>
        /// 商品开售提醒任务
        /// </summary>
        private static ProductSaleRemindTaskRepository productSaleRemindTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<ProductSaleRemindTaskRepository>();

        #endregion


        public static void Job()
        {
            var now = DateTime.Now.AddMinutes(-5);
            List<long> productIds = new List<long>();
            using (UnitOfWork work = new UnitOfWork())
            {
                productIds = work.ProductRep.GetList(x => x.Status == Mallcoo.Lib.Enum.Status.Normal && x.PutawayStartTime.HasValue && x.PutawayStartTime.Value <= now, readPreference: EntityFramework.Repository.ReadPreference.Secondary)
                    .Select(x => x.ID).ToList();
            }
            if (productIds.Count == 0) { return; }
            productSaleRemindTaskRep.UpdateMany(x => productIds.Contains(x.ProductID) && x.Status == Mallcoo.Lib.Enum.Status.Normal, x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Remark, "时间已过期"));
        }
    }
}
