using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.ClientMessage.SDK.Service;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    /// <summary>
    /// 商品开售提醒任务
    /// </summary>
    public static class ProductSaleRemindService
    {
        #region 仓储
        /// <summary>
        /// 商品开售提醒任务
        /// </summary>
        private static ProductSaleRemindTaskRepository productSaleRemindTaskRep => RepositoryContainer.Resolve<ProductSaleRemindTaskRepository>();

        #endregion

       
        public static void Job()
        {
            List<ProductSaleRemindTask> tasks = GetTasks();

            if (tasks.Count == 0) {
                return;
            }
            var service = new ProductSaleRemindMessageService();
            foreach (var task in tasks)
            {
                service.GetParam(task);
                service.SendClientMessage();
            }

        }

        private static List<ProductSaleRemindTask> GetTasks() {
            return productSaleRemindTaskRep.GetTasks();
        }
    }
}
