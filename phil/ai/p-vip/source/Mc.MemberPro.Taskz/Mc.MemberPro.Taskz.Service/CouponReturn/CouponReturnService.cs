using MallCoo.Framework.MongoDB;
using Mc.HF.ContractModels;
using Mc.MemberPro.Code;
using Mc.MemberPro.ContractModel;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using Mc.MemberPro.Taskz.Repository;
using Mc.MemberPro.Taskz.Repository.Orders;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Service
{
    /// <summary>
    /// 券回滚服务service
    /// </summary>
    public class CouponReturnService
    {

        #region Init

        /// <summary>
        /// 券回滚-异步仓储
        /// </summary>
        private readonly CouponRollbackTaskRepositoryAsync couponRollbackTaskRep;

        /// <summary>
        /// 订单-异步仓储
        /// </summary>
        private readonly OrderRepositoryAsync orderRep;

        private readonly LogService logService;

        public CouponReturnService(CouponRollbackTaskRepositoryAsync couponRollbackTaskRepositoryAsync, OrderRepositoryAsync orderRepositoryAsync
            , LogService logService)
        {
            this.couponRollbackTaskRep = couponRollbackTaskRepositoryAsync;
            this.orderRep = orderRepositoryAsync;
            this.logService = logService;
        }

        #endregion

        /// <summary>
        /// 每条任务最多处理次数
        /// </summary>
        private static int ExcuteCount = 3;
        /// <summary>
        /// 每次处理的任务条数
        /// </summary>
        static int _pageSize = 30;

        /// <summary>
        /// 券回滚任务
        /// </summary>
        public async Task<JobResponse<string>> StartRollbackJob()
        {
            var list = await couponRollbackTaskRep.GetListAsync(filterExp: o => o.Timce < ExcuteCount && (o.Status == Status.Normal || o.Status == 0), limit: _pageSize, sortExp: t => t.Timce, sortType: SortType.Ascending);
            foreach (var task in list)
            {
                string logError = "券撤销核销成功";
                Order order = await orderRep.GetAsync(x => x.OrderNo.Equals(task.OrderNo) && x.MallID == task.MallID);
                if (order == null)
                {
                    logError = string.Format("券撤销核销失败，未找到对应订单（OrderNo：{0}）", task.OrderNo);
                    await logService.AddOrderLog(task.MallID, order.ID, OrderOperateType.Coupon_Operate, null, logError, order.CreatorID, order.Creator);
                    UpdateTaskRecord(task, logError);
                    continue;
                }

                var res = await ReturnCoupon(task.OrderNo, task.MallID, task.UserID);
                //退券失败 更新任务执行次数 等待下次执行
                if (res.Code != 1)
                {
                    logError = string.Format("券撤销核销失败，失败原因：{0}）", res.Message);
                    UpdateTaskRecord(task, res.Message);
                }
                else
                {
                    FinishTaskRecord(task);
                }

                //记录订单日志
                await logService.AddOrderLog(task.MallID, order.ID, OrderOperateType.Coupon_Operate, null, logError, order.CreatorID, order.Creator);

            }

            return JobResponse.Ok(null, "券回滚任务执行完成");
        }


        /// <summary>
        /// 退整笔交易单的优惠券
        /// </summary>
        /// <param name="task"></param>
        public async Task<Park.DiscountCore.ContractModel.RollBackDiscountResponse> ReturnCoupon(string busineesId, long mallId, long userId)
        {
            ResponseModel response = new ResponseModel();

            var result = await Mc.Park.DiscountCore.Client.ServiceClient.GetInstance.RollBackDiscounts(new Mc.Park.DiscountCore.ContractModel.RollBackDiscountRequest
            {
                BusinessID = busineesId,
                BusiType = 5,
                MallID = mallId,
                UID = userId
            });

            return result;
        }


        /// <summary>
        /// 完成
        /// </summary>
        /// <param name="task"></param>
        private async void FinishTaskRecord(CouponRollbackTask task)
        {
            await couponRollbackTaskRep.UpdateOneAsync(o => o.ID == task.ID, t => t.Set(o => o.Status, Enum.Status.Deleted).Inc(o => o.Timce, 1));
        }

        //更新
        private async void UpdateTaskRecord(CouponRollbackTask task, string msg)
        {
            await couponRollbackTaskRep.UpdateOneAsync(o => o.ID == task.ID, t => t.Inc(o => o.Timce, 1)
              .Set(r => r.Msg, msg)
            );
        }
    }
}
