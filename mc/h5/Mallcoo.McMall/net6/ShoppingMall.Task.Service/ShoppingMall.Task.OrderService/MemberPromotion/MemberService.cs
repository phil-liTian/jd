using Mc.HF.ContractModels;
using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.MemberPromotion;
using ShoppingMall.Entity.PointsCash;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.MemberPromotion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.MemberPromotion
{
    /// <summary>
    ///会员权益相关
    /// </summary>
    public class MemberService
    {
        #region GetInstance
        private static Lazy<MemberService> _instance = new Lazy<MemberService>(() => new MemberService());
        public static MemberService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        private MemberBudgetReturnTaskRepository memberBudgetReturnTaskRep => RepositoryContainer.Resolve<MemberBudgetReturnTaskRepository>();

        private MemberActivityRepository memberActivityRep => RepositoryContainer.Resolve<MemberActivityRepository>();

        private MemberBudgetRecordRepository memberBudgetRecordRep => RepositoryContainer.Resolve<MemberBudgetRecordRepository>();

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

            var list = memberBudgetReturnTaskRep.GetList(COUNT, MAX_EXECUTE_COUNT);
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
                    memberBudgetReturnTaskRep.Finish(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, jobResponse.Data);
                }
                else
                {
                    memberBudgetReturnTaskRep.Finish(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, jobResponse.Data);
                }
            }
            return JobResponse<string>.Ok("");
        }

        /// <summary>
        /// 整笔交易单退
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private JobResponse<string> OrderTradeBack(MemberBudgetReturnTask task)
        {
            var records = memberBudgetRecordRep.GetList(x => !x.IsReturned && x.Status == Status.Normal && x.OrderTradeNo == task.OrderTradeNo, readPreference: ReadPreference.PrimaryPreferred);
            if (records.Count == 0)
            {
                return JobResponse<string>.Ok("无可退扣减记录");
            }
            string errorMsg = "";
            foreach (var record in records)
            {
                BudgetReturn(record.MallID, record.ActID, record.Budget);
                memberBudgetRecordRep.UpdateOne(x => x.ID == record.ID, x => x.Set(t => t.IsReturned, true)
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
        private JobResponse<string> OrderBack(MemberBudgetReturnTask task)
        {
            var orderPromotionDetails = orderPromotionDetailRep.GetList(x => x.MallID == task.MallID && x.OrderID == task.OrderID && x.Type == Enum.OrderPromotionDetailType.Order);
            if (orderPromotionDetails.Count == 0)
            {
                return JobResponse<string>.Ok("该订单无优惠信息");
            }
            if (orderPromotionDetails.SelectMany(x => x.PromotionItems).Where(x => x.Type == Enum.PromotionType.MemberPromotion).Count() == 0)
            {
                return JobResponse<string>.Ok("该订单会员优惠信息");
            }
            var promotionItems = orderPromotionDetails.SelectMany(x => x.PromotionItems).Where(x => x.Type == Enum.PromotionType.MemberPromotion && x.OpenBudget).ToList();
            foreach (var item in promotionItems)
            {
                BudgetReturn(task.MallID, item.RefId, Convert.ToInt64(item.SubPromotionPrice * 100));
            }
            return JobResponse<string>.Ok("退还成功");
        }

        /// <summary>
        /// 退单 退
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private JobResponse<string> ReturnOrderBack(MemberBudgetReturnTask task)
        {
            var orderPromotionDetail = orderPromotionDetailRep.Get(x => x.MallID == task.MallID && x.ReturnOrderID == task.ReturnOrderID && x.Type == Enum.OrderPromotionDetailType.OrderBack);
            var records = memberBudgetRecordRep.GetList(x => x.Status == Status.Normal && x.OrderTradeNo == task.OrderTradeNo, readPreference: ReadPreference.PrimaryPreferred);
            if (records.Count == 0)
            {
                return JobResponse<string>.Ok("该订单未使用预算");
            }
            if (orderPromotionDetail == null)
            {
                return JobResponse<string>.Ok("该退单无优惠信息");
            }
            if (!(orderPromotionDetail.PromotionItems?.Exists(x => x.Type == Enum.PromotionType.MemberPromotion) ?? false))
            {
                return JobResponse<string>.Ok("该退单无满减优惠信息");
            }
            var promotionItems = orderPromotionDetail.PromotionItems.Where(x => x.Type == Enum.PromotionType.MemberPromotion).ToList();
            foreach (var item in promotionItems)
            {
                BudgetReturn(task.MallID, item.RefId, Convert.ToInt64(item.BackPromotionPrice * 100));
            }
            return JobResponse<string>.Ok("退还成功");
        }

        /// <summary>
        /// 预算退还
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="actId"></param>
        /// <param name="_budget"></param>
        private void BudgetReturn(long mallId, long actId, long _budget)
        {
            var moneyOff = memberActivityRep.FindOneAndUpdate(x => x.MallID == mallId && x.OpenBudget
                  && x.ID == actId, x => x
                  .Inc(t => t.RemainBudget, _budget)
                  .Set(t => t.UpdateTime, DateTime.Now)
                  .Set(t => t.Updator, "预算回退任务")
                  .Set(t => t.UpdatorID, 0));
        }

    }
}
