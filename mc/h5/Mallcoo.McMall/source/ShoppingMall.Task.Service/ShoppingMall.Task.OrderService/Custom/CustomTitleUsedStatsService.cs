using Mc.HF.ContractModels;
using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Custom
{
    /// <summary>
    /// 定制主题、模板使用次数统计任务
    /// </summary>
    public class CustomTitleUsedStatsService
    {
        #region GetInstance
        private static Lazy<CustomTitleUsedStatsService> _instance = new Lazy<CustomTitleUsedStatsService>(() => new CustomTitleUsedStatsService());
        public static CustomTitleUsedStatsService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        CustomTitleUsedStatsTaskRepository titleUsedStatsTaskRep => RepositoryContainer.Resolve<CustomTitleUsedStatsTaskRepository>();

        CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        OrderCustomizeDetailRepository orderCustomizeDetailRep => RepositoryContainer.Resolve<OrderCustomizeDetailRepository>();

        CustomTitleConfigRepository customTitleConfigRep => RepositoryContainer.Resolve<CustomTitleConfigRepository>();
        CustomTitleTemplateRepository customTitleTemplateRep => RepositoryContainer.Resolve<CustomTitleTemplateRepository>();
        #endregion

        /// <summary>
        /// 获取数量
        /// </summary>
        private readonly int LIMIT = 50;

        /// <summary>
        /// 最大执行次数
        /// </summary>
        private readonly int MAX_EXECUTE_COUNT = 5;


        public JobResponse<string> Job()
        {
            var tasks = titleUsedStatsTaskRep.GetList(LIMIT, MAX_EXECUTE_COUNT);
            if (tasks.Count == 0) { return JobResponse<string>.Ok("暂无可执行数据"); }
            var orderIds = tasks.Select(x => x.TargetID).ToList();
            var customOrders = customOrderRep.GetList(x => orderIds.Contains(x.OrderID) && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var orderCustomizeList = orderCustomizeDetailRep.GetList(customOrders.Select(x => x.ID).ToList(), CustomConfigType.WineLabel);
            List<OrderCustomizeDetail> allOrderCustomize = new List<OrderCustomizeDetail>();
            var taskIds = new List<long>();
            foreach (var task in tasks)
            {
                var customOrder = customOrders.FirstOrDefault(x => x.OrderID == task.TargetID);
                if (customOrder == null)
                {
                    UpdateTask(task.ID, ExecuteStatusEnum.ExecuteFail, "订单数据不存在");
                    continue;
                }
                var orderCustomizes = orderCustomizeList.Where(x => x.COrderID == customOrder.ID&&x.Type==CustomConfigType.WineLabel && x.TitleConfigID > 0).ToList();
                if (orderCustomizes.Count == 0)
                {
                    UpdateTask(task.ID, ExecuteStatusEnum.ExecuteSuccess, "该订单无主题信息");
                    continue;
                }
                allOrderCustomize.AddRange(orderCustomizes);
                taskIds.Add(task.ID);
            }
            StatsTitleConfigCount(allOrderCustomize);
            StatsTitleTemplateConfigCount(allOrderCustomize);
            UpdateTask(taskIds, ExecuteStatusEnum.ExecuteSuccess, "执行成功");
            return JobResponse.Ok("");
        }

        /// <summary>
        /// 更新任务
        /// </summary>
        /// <param name="taskIds"></param>
        /// <param name="executeSuccess"></param>
        /// <param name="v"></param>
        private void UpdateTask(List<long> taskIds, ExecuteStatusEnum executeStatus, string msg)
        {
            if (taskIds.Count == 0) { return; }
            titleUsedStatsTaskRep.UpdateMany(x => taskIds.Contains(x.ID), x => x.Set(t => t.ExecuteStatus, executeStatus).Inc(t => t.ExecuteCount, 1).Set(t => t.Msg, msg));
        }


        /// <summary>
        /// 更新任务
        /// </summary>
        /// <param name="iD"></param>
        /// <param name="executeFail"></param>
        /// <param name="v"></param>
        private void UpdateTask(long taskId, ExecuteStatusEnum executeStatus, string msg)
        {
            titleUsedStatsTaskRep.UpdateOne(x => x.ID == taskId, x => x.Set(t => t.ExecuteStatus, executeStatus).Inc(t => t.ExecuteCount, 1).Set(t => t.Msg, msg));
        }

        /// <summary>
        /// 定制主题模板使用次数统计
        /// </summary>
        /// <param name="orderCustomizes"></param>
        private void StatsTitleTemplateConfigCount(List<Entity.Custom.OrderCustomizeDetail> orderCustomizes)
        {
            var query = (from a in orderCustomizes
                         where a.TitleConfigID > 0
                         group new { a.COrderDetailID, a.TitleTemplateID } by a into gp
                         select new
                         {
                             TitleTemplateID = gp.Key.TitleTemplateID,
                             Count = gp.Count()
                         }).ToList();

            if (query.Count == 0) { return; }
            foreach (var item in query)
            {
                customTitleTemplateRep.UpdateOne(x => x.ID == item.TitleTemplateID, x => x.Inc(t => t.UsedCount, item.Count));
            }
        }

        /// <summary>
        /// 统计主题配置使用次数
        /// </summary>
        /// <param name="orderCustomizes"></param>
        private void StatsTitleConfigCount(List<Entity.Custom.OrderCustomizeDetail> orderCustomizes)
        {
            var query = (from a in orderCustomizes
                         where a.TitleConfigID > 0
                         group new { a.COrderDetailID, a.TitleConfigID } by a into gp
                         select new
                         {
                             TitleConfigID = gp.Key.TitleConfigID,
                             Count = gp.Count()
                         }).ToList();

            if (query.Count == 0) { return; }
            foreach (var item in query)
            {
                customTitleConfigRep.UpdateOne(x => x.ID == item.TitleConfigID, x => x.Inc(t => t.UsedCount, item.Count));
            }
        }
    }
}
