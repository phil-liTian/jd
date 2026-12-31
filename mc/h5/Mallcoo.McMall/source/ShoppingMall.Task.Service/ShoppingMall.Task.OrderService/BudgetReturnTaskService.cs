using Mc.HF.ContractModels;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.PackUp;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    /// <summary>
    /// 满减预算退还任务
    /// </summary>
    public class BudgetReturnTaskService
    {
        #region GetInstance
        private static Lazy<BudgetReturnTaskService> _instance = new Lazy<BudgetReturnTaskService>(() => new BudgetReturnTaskService());
        public static BudgetReturnTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 满减预算退还任务
        /// </summary>
        private MoneyOffBudgetReturnTaskRepository moneyOffBudgetReturnRep => RepositoryContainer.Resolve<MoneyOffBudgetReturnTaskRepository>();

        /// <summary>
        /// 满减预算扣减记录
        /// </summary>
        private MoneyOffBudgetRecordRepository moneyOffBudgetRecordRep => RepositoryContainer.Resolve<MoneyOffBudgetRecordRepository>();

        /// <summary>
        /// 满减预算
        /// </summary>
        private MoneyOffBudgetRepository moneyOffBudgetRep => RepositoryContainer.Resolve<MoneyOffBudgetRepository>();

        /// <summary>
        /// 满减活动
        /// </summary>
        private MoneyOffRepository moneyOffRep => RepositoryContainer.Resolve<MoneyOffRepository>();

        /// <summary>
        /// 优惠明细
        /// </summary>
        private OrderPromotionDetailRepository orderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        #endregion

        /// <summary>
        /// 获取任务数量
        /// </summary>
        private static int COUNT = 10;

        /// <summary>
        /// 最大执行次数
        /// </summary>
        private static int MAX_EXECUTE_COUNT = 3;

        /// <summary>
        /// 任务
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> Job()
        {
            List<MoneyOffBudgetReturnTask> tasks = moneyOffBudgetReturnRep.GetList(COUNT, MAX_EXECUTE_COUNT);
            foreach (var task in tasks)
            {
                JobResponse<string> jobResponse = new JobResponse<string>();
                switch (task.Type)
                {
                    case 1:
                        jobResponse = OrderTradeBack(task);
                        break;
                    case 2:
                        jobResponse = OrderBack(task);
                        break;
                    case 3:
                        jobResponse = ReturnOrderBack(task);
                        break;
                    default:
                        jobResponse = JobResponse<string>.Create("", -1, "任务类型错误");
                        break;
                }
                if (jobResponse.Code == 1)
                {
                    moneyOffBudgetReturnRep.Finish(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, jobResponse.Data);
                }
                else
                {
                    moneyOffBudgetReturnRep.Finish(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, jobResponse.Data);
                }
            }
            return JobResponse<string>.Ok("");
        }

        /// <summary>
        /// 整笔交易单退
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private JobResponse<string> OrderTradeBack(MoneyOffBudgetReturnTask task)
        {
            var records = moneyOffBudgetRecordRep.GetList(x => !x.IsReturned && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.OrderTradeNo == task.OrderTradeNo, readPreference: ReadPreference.PrimaryPreferred);
            if (records.Count == 0)
            {
                return JobResponse<string>.Ok("无可退扣减记录");
            }
            string errorMsg = "";
            foreach (var record in records)
            {
                BudgetReturn(record.MallID, record.MoneyOffID, record.BudgetID, record.Budget);
                moneyOffBudgetRecordRep.UpdateOne(x => x.ID == record.ID, x => x.Set(t => t.IsReturned, true)
                    .Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Updator, "预算回退任务")
                    .Set(t => t.UpdatorID, 0));
            }
            if (!string.IsNullOrEmpty(errorMsg))
            {
                return JobResponse<string>.Bad(errorMsg);
            }
            return JobResponse<string>.Ok("退还成功");
        }

        /// <summary>
        /// 订单退
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private JobResponse<string> OrderBack(MoneyOffBudgetReturnTask task)
        {
            var orderPromotionDetails = orderPromotionDetailRep.GetList(x => x.MallID == task.MallID && x.OrderID == task.OrderID && x.Type == Enum.OrderPromotionDetailType.Order);
            if (orderPromotionDetails.Count == 0)
            {
                return JobResponse<string>.Ok("该订单无优惠信息");
            }
            if (orderPromotionDetails.SelectMany(x => x.PromotionItems).Where(x => x.Type == Enum.PromotionType.FullMoney || x.Type == Enum.PromotionType.FullQuantity).Count() == 0)
            {
                return JobResponse<string>.Ok("该订单无满减优惠信息");
            }
            var promotionItems = orderPromotionDetails.SelectMany(x => x.PromotionItems).Where(x => x.Type == Enum.PromotionType.FullMoney || x.Type == Enum.PromotionType.FullQuantity && x.OpenBudget).ToList();
            foreach (var item in promotionItems)
            {
                BudgetReturn(task.MallID, item.RefId, item.RefItemId, Convert.ToInt64(item.SubPromotionPrice * 100));
            }
            return JobResponse<string>.Ok("退还成功");
        }

        /// <summary>
        /// 退单 退
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private JobResponse<string> ReturnOrderBack(MoneyOffBudgetReturnTask task)
        {
            var orderPromotionDetail = orderPromotionDetailRep.Get(x => x.MallID == task.MallID && x.ReturnOrderID == task.ReturnOrderID && x.Type == Enum.OrderPromotionDetailType.OrderBack);
            var records = moneyOffBudgetRecordRep.GetList(x => x.Status == Mallcoo.Lib.Enum.Status.Normal && x.OrderTradeNo == task.OrderTradeNo, readPreference: ReadPreference.PrimaryPreferred);
            if (records.Count == 0)
            {
                return JobResponse<string>.Ok("该订单未使用预算");
            }
            if (orderPromotionDetail == null)
            {
                return JobResponse<string>.Ok("该退单无优惠信息");
            }
            if (!(orderPromotionDetail.PromotionItems?.Exists(x => x.Type == Enum.PromotionType.FullMoney || x.Type == Enum.PromotionType.FullQuantity) ?? false))
            {
                return JobResponse<string>.Ok("该退单无满减优惠信息");
            }
            var promotionItems = orderPromotionDetail.PromotionItems.Where(x => x.Type == Enum.PromotionType.FullMoney || x.Type == Enum.PromotionType.FullQuantity).ToList();
            foreach (var item in promotionItems)
            {
                BudgetReturn(task.MallID, item.RefId, item.RefItemId, Convert.ToInt64(item.BackPromotionPrice * 100));
            }
            return JobResponse<string>.Ok("退还成功");
        }

        /// <summary>
        /// 预算退还
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="moneyOffId"></param>
        /// <param name="budgetId"></param>
        /// <param name="_budget"></param>
        private void BudgetReturn(long mallId, long moneyOffId, long budgetId, long _budget)
        {
            var budget = moneyOffBudgetRep.FindOneAndUpdate(x => x.MallID == mallId
                    && x.MoneyOffID == moneyOffId
                    && x.Status == Mallcoo.Lib.Enum.Status.Normal
                    && x.ID == budgetId, x => x
                    .Inc(t => t.RemainBudget, _budget)
                    .Inc(t => t.UsedBudget, -_budget)
                    .Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Updator, "预算回退任务")
                    .Set(t => t.UpdatorID, 0));
            //若商户预算数据不存在，则需要退还到活动上
            if (budget == null)
            {
                var moneyOff = moneyOffRep.FindOneAndUpdate(x => x.MallID == mallId
                 && x.ID == moneyOffId, x => x
                 .Inc(t => t.RemainBudget, _budget)
                 .Set(t => t.UpdateTime, DateTime.Now)
                 .Set(t => t.Updator, "预算回退任务")
                 .Set(t => t.UpdatorID, 0));
            }
        }
    }
}
