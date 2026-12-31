using MongoDB.Driver;
using ShoppingMall.Task.Repository.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Custom
{
    /// <summary>
    /// 定制商品数据统计任务
    /// </summary>
    public class CustomStatisticsTaskService
    {
        #region GetInstance
        private static Lazy<CustomStatisticsTaskService> _instance = new Lazy<CustomStatisticsTaskService>(() => new CustomStatisticsTaskService());
        public static CustomStatisticsTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        /// <summary>
        /// 订单数据统计任务
        /// </summary>
        private CustomStatisticsTaskRepository customStatisticsTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<CustomStatisticsTaskRepository>();

        /// <summary>
        /// 商品定制活动数据统计
        /// </summary>
        private CustomActStatisticsRepository customActStatisticsRep => MongoDB.Repository.RepositoryContainer.Resolve<CustomActStatisticsRepository>();

        /// <summary>
        /// 定制商品活动
        /// </summary>
        private CustomActivityRepository customActivityRep => MongoDB.Repository.RepositoryContainer.Resolve<CustomActivityRepository>();


        #endregion

        /// <summary>
        /// 活动数据统计任务
        /// </summary>
        public void StatisticsJob()
        {
            var now = DateTime.Now.AddDays(-1);
            var tasks = customStatisticsTaskRep.GetList(x => x.Status == Mallcoo.Lib.Enum.Status.Normal && x.CreateTime>= now);
            if (tasks.Count == 0) { return; }
            var actIds = tasks.Select(x => x.ActID).ToList();
            var acts = customActStatisticsRep.GetList(x => actIds.Contains(x.ActID));
            var list = (from a in tasks
                        group a by a.ActID into gp
                        select new
                        {
                            actId = gp.Key,
                            totalPrice = gp.Sum(x => Convert.ToDecimal(x.TotalPrice)),
                            totalPoints = gp.Sum(x => Convert.ToDecimal(x.TotalPoints)),
                            taskIds = gp.Select(x => x.ID).ToList(),
                            quantity = gp.Count(),
                        }).ToList();

            foreach (var item in list)
            {
                var act = acts.FirstOrDefault(x => x.ActID == item.actId);
                if (act == null)
                {
                    customStatisticsTaskRep.UpdateMany(x => item.taskIds.Contains(x.ID), x => x.Set(t => t.Msg, "活动数据不存在")
                  .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, "task任务").Set(t => t.UpdatorID, 0));
                    continue;
                }
                double totalPrice = Convert.ToDouble(item.totalPrice + Convert.ToDecimal(act.OrderAmount));
                customActStatisticsRep.UpdateOne(x => x.ActID == item.actId, x => x.Inc(t => t.OrderNumber, item.quantity)
                     .Set(t => t.OrderAmount, totalPrice)
                     .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, "task任务").Set(t => t.UpdatorID, 0));
                customStatisticsTaskRep.UpdateMany(x => item.taskIds.Contains(x.ID), x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted)
                   .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, "task任务").Set(t => t.UpdatorID, 0));
            }

        }
    }
}
