using Mc.HF.ContractModels;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.PointsCash;
using ShoppingMall.Inventory.Helper;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.PointsCash;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.PointsCash
{
    /// <summary>
    /// 积分抵现
    /// </summary>
    public class PointsCashService
    {
        #region GetInstance
        private static Lazy<PointsCashService> _instance = new Lazy<PointsCashService>(() => new PointsCashService());
        public static PointsCashService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        private PointsCashBudgetReturnTaskRepository pointsCashBudgetReturnTaskRep => RepositoryContainer.Resolve<PointsCashBudgetReturnTaskRepository>();
        private PointsCashActivityRepository pointsCashActivityRep => RepositoryContainer.Resolve<PointsCashActivityRepository>();
        private PointsCashUserRecordRepository pointsCashUserRecordRep => RepositoryContainer.Resolve<PointsCashUserRecordRepository>();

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
        /// 预算退还
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> ReturnBudget()
        {

            var list = pointsCashBudgetReturnTaskRep.GetList(COUNT, MAX_EXECUTE_COUNT);
            if (list.Count == 0)
            {
                return JobResponse<string>.Ok("暂无数据");
            }
            foreach (var task in list)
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
                    pointsCashBudgetReturnTaskRep.Finish(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, jobResponse.Data);
                }
                else
                {
                    pointsCashBudgetReturnTaskRep.Finish(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, jobResponse.Data);
                }
            }
            return JobResponse<string>.Ok("");
        }

        /// <summary>
        /// 退单 退预算
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private JobResponse<string> ReturnOrderBack(PointsCashBudgetReturnTask task)
        {
            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.ID == task.OrderID);
            }
            if (order == null)
            {
                return JobResponse<string>.Ok("未查询到订单信息");
            }
            var record = pointsCashUserRecordRep.Get(x => x.OrderTradeNo == task.OrderTradeNo && x.OrderNoList.Contains(order.OrderNo) && x.Status == Mc.Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (record == null)
            {
                return JobResponse<string>.Ok("该订单未使用预算");
            }
            var orderPromotionDetail = orderPromotionDetailRep.Get(x => x.MallID == task.MallID && x.ReturnOrderID == task.ReturnOrderID && x.Type == Enum.OrderPromotionDetailType.OrderBack);
            if (orderPromotionDetail == null)
            {
                return JobResponse<string>.Ok("该订单无优惠信息");
            }
            var promotionItems = orderPromotionDetail.PromotionItems.Where(x => x.Type == Enum.PromotionType.PointsCash).ToList();
            if (promotionItems.Count() == 0)
            {
                return JobResponse<string>.Ok("该订单无积分抵现优惠信息");
            }
            foreach (var item in promotionItems)
            {
                var budget = item.BackPromotionPrice;
                var budgetLong = Convert.ToInt64(budget * 100);
                pointsCashActivityRep.UpdateOne(x => x.ID == item.RefId && x.OpenBudget, x => x.Inc(t => t.RemainBudget, budgetLong)
                .Set(t => t.UpdateTime, DateTime.Now)
                .Set(t => t.Updator, "预算回退任务")
                .Set(t => t.UpdatorID, 0));

                pointsCashUserRecordRep.FindOneAndUpdate(x => x.ID == record.ID, x => x
               .Inc(t => t.RemainDiscount, -budgetLong)
                .Set(t => t.UpdateTime, DateTime.Now)
                .Set(t => t.Updator, "预算回退任务")
                .Set(t => t.UpdatorID, 0));

                pointsCashUserRecordRep.FindOneAndUpdate(x => x.ID == record.ID && x.RemainDiscount <= 0, x => x
               .Inc(t => t.Status, Mc.Mall.Enum.Status.Deleted)
                .Set(t => t.UpdateTime, DateTime.Now)
                .Set(t => t.Updator, "预算回退任务1")
                .Set(t => t.UpdatorID, 0));
            }
            return JobResponse<string>.Ok("退还成功");

        }

        /// <summary>
        /// 订单取消
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private JobResponse<string> OrderBack(PointsCashBudgetReturnTask task)
        {
            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.ID == task.OrderID);
            }
            if (order == null)
            {
                return JobResponse<string>.Ok("未查询到订单信息");
            }
            var record = pointsCashUserRecordRep.Get(x => x.OrderTradeNo == task.OrderTradeNo && x.OrderNoList.Contains(order.OrderNo)  && x.Status == Mc.Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (record == null)
            {
                return JobResponse<string>.Ok("无可退扣减记录");
            }
            var orderPromotionDetails = orderPromotionDetailRep.GetList(x => x.MallID == task.MallID && x.OrderID == task.OrderID && x.Type == Enum.OrderPromotionDetailType.Order);
            if (orderPromotionDetails.Count == 0)
            {
                return JobResponse<string>.Ok("该订单无优惠信息");
            }
            var promotionItems = orderPromotionDetails.SelectMany(x => x.PromotionItems).Where(x => x.Type == Enum.PromotionType.PointsCash).ToList();
            if (promotionItems.Count() == 0)
            {
                return JobResponse<string>.Ok("该订单无积分抵现优惠信息");
            }
            foreach (var item in promotionItems)
            {
                var budget = item.PromotionPrice;
                var budgetLong = Convert.ToInt64(budget * 100);
                pointsCashActivityRep.UpdateOne(x => x.ID == item.RefId && x.OpenBudget, x => x.Inc(t => t.RemainBudget, budgetLong)
                .Set(t => t.UpdateTime, DateTime.Now)
                .Set(t => t.Updator, "预算回退任务")
                .Set(t => t.UpdatorID, 0));
                pointsCashUserRecordRep.FindOneAndUpdate(x => x.ID == record.ID, x => x
               .Inc(t => t.RemainDiscount, -budgetLong)
                .Set(t => t.UpdateTime, DateTime.Now)
                .Set(t => t.Updator, "预算回退任务")
                .Set(t => t.UpdatorID, 0));

                pointsCashUserRecordRep.FindOneAndUpdate(x => x.ID == record.ID && x.RemainDiscount <= 0, x => x
               .Inc(t => t.Status, Mc.Mall.Enum.Status.Deleted)
                .Set(t => t.UpdateTime, DateTime.Now)
                .Set(t => t.Updator, "预算回退任务1")
                .Set(t => t.UpdatorID, 0));


            }
            return JobResponse<string>.Ok("退还成功");
        }

        /// <summary>
        /// 整笔交易单退还
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private JobResponse<string> OrderTradeBack(PointsCashBudgetReturnTask task)
        {
            var records = pointsCashUserRecordRep.GetList(x => x.OrderTradeNo == task.OrderTradeNo && x.Status == Mc.Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (records.Count == 0)
            {
                return JobResponse<string>.Ok("无可退扣减记录");
            }

            var dict = records.GroupBy(x => x.PointsCashActID).ToDictionary(x => x.Key, x => x.Select(x => x).ToList());

            foreach (var item in dict)
            {
                var budget = item.Value.Sum(x => x.UseDiscount);
                var recordIds = item.Value.Select(x => x.ID).ToList();
                var budgetLong = Convert.ToInt64(budget * 100);

                pointsCashActivityRep.UpdateOne(x => x.ID == item.Key && x.OpenBudget, x => x.Inc(t => t.RemainBudget, budgetLong)
                 .Set(t => t.UpdateTime, DateTime.Now)
                 .Set(t => t.Updator, "预算回退任务")
                 .Set(t => t.UpdatorID, 0));

                pointsCashUserRecordRep.UpdateMany(x => recordIds.Contains(x.ID), x => x.Set(t => t.Status, Mc.Mall.Enum.Status.Deleted)
                .Inc(t => t.RemainDiscount, -budgetLong)
                 .Set(t => t.UpdateTime, DateTime.Now)
                 .Set(t => t.Updator, "预算回退任务")
                 .Set(t => t.UpdatorID, 0));

            }


            return JobResponse<string>.Ok("退还成功");
        }
    }
}
