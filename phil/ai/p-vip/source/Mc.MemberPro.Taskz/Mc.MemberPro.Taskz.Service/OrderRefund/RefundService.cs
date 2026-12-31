using Mc.HF.ContractModels;
using Mc.MemberPro.Code;
using Mc.MemberPro.ContractModel;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using Mc.MemberPro.Taskz.Repository;
using Mc.MemberPro.Taskz.Repository.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Service
{
    /// <summary>
    /// 退款service
    /// </summary>
    public class RefundService
    {
        #region Init

        /// <summary>
        /// 订单-异步仓储
        /// </summary>
        private readonly OrderRepositoryAsync orderRep;

        /// <summary>
        /// 退单表仓储
        /// </summary>
        private readonly OrderRefundRepository orderRefundRep;

        /// <summary>
        /// 退款任务表仓储
        /// </summary>
        private readonly RefundTaskRepository refundTaskRep;

        /// <summary>
        /// 付费会员 - 异步仓储
        /// </summary>
        private readonly MemberPlusRepositoryAsync memberPlusRep;

        /// <summary>
        /// 付费会员通知任务表 - 异步仓储
        /// </summary>
        private readonly MemberPlusNotifyTaskRepositoryAsync memberPlusNotifyTaskRep;

        /// <summary>
        /// 付费会员延迟通知任务表 - 异步仓储
        /// </summary>
        private readonly MemberPlusNotifyDelayTaskRepositoryAsync mpnDelayTaskRep;

        /// <summary>
        /// 付费会员延迟生效任务表 仓储
        /// </summary>
        private MemberDelayTakeEffectTaskRepositoryAsync mdtEffectTaskRep;

        /// <summary>
        /// 付费会员生命周期 - 异步仓储
        /// </summary>
        private readonly MemberPlusLifeCycleRepositoryAsync memberPlusLifeCycleRep;

        /// <summary>
        /// 驳回退款审核任务表 仓储
        /// </summary>
        private readonly RejectAwaitRefundTaskRepository rejectAwaitRefundTaskRep;

        private readonly CouponUseInfoRepositoryAsync couponUseInfoRep;

        private readonly LogService logService;

        private readonly CouponReturnService couponReturnService;

        public RefundService(OrderRepositoryAsync orderRepositoryAsync, OrderRefundRepository orderRefundRepository, RefundTaskRepository refundTaskRepository
            , MemberPlusRepositoryAsync memberPlusRepositoryAsync, MemberPlusNotifyTaskRepositoryAsync memberPlusNotifyTaskRepositoryAsync
            , MemberPlusNotifyDelayTaskRepositoryAsync memberPlusNotifyDelayTaskRepositoryAsync, MemberDelayTakeEffectTaskRepositoryAsync memberDelayTakeEffectTaskRepositoryAsync
            , MemberPlusLifeCycleRepositoryAsync memberPlusLifeCycleRepositoryAsync, RejectAwaitRefundTaskRepository rejectAwaitRefundTaskRepository
            , CouponUseInfoRepositoryAsync couponUseInfoRepositoryAsync, LogService logService, CouponReturnService couponReturnService)
        {
            this.orderRep = orderRepositoryAsync;
            this.orderRefundRep = orderRefundRepository;
            this.refundTaskRep = refundTaskRepository;
            this.memberPlusRep = memberPlusRepositoryAsync;
            this.memberPlusNotifyTaskRep = memberPlusNotifyTaskRepositoryAsync;
            this.mpnDelayTaskRep = memberPlusNotifyDelayTaskRepositoryAsync;
            this.mdtEffectTaskRep = memberDelayTakeEffectTaskRepositoryAsync;
            this.memberPlusLifeCycleRep = memberPlusLifeCycleRepositoryAsync;
            this.rejectAwaitRefundTaskRep = rejectAwaitRefundTaskRepository;
            this.couponUseInfoRep = couponUseInfoRepositoryAsync;
            this.logService = logService;
            this.couponReturnService = couponReturnService;
        }
        #endregion

        /// <summary>
        /// 自动退款任务 最大执行次数
        /// </summary>
        private const int ORDER_REFUND_TASK_MAX_COUNT = 3;

        /// <summary>
        /// 自动驳回待审核退款单任务 最大执行次数
        /// </summary>
        private const int REJECT_AUDIT_MAX_COUNT = 3;

        /// <summary>
        /// 自动驳回待审核退款单任务 最大执行次数
        /// </summary>
        private const int REJECT_AUDIT_LIMIT = 1000;

        #region 自动退款任务
        /// <summary>
        /// 自动退款任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> OrderRefund()
        {
            #region 获取一条待处理任务
            RefundTask task = await refundTaskRep.FindOneWait(ORDER_REFUND_TASK_MAX_COUNT);
            if (task == null)
            {
                return JobResponse.Ok(null, "未获取到任何需处理任务");
            }
            #endregion

            //获取对应退款单
            OrderRefund refund = await orderRefundRep.GetByID(task.RefundNo);
            if (refund == null)
            {
                await logService.AddRefund(task.MallID, task.OrderID, task.RefundNo, OrderOperateType.Refund_Operate, "", $"该任务（ID：{task.ID}）未找到对应退款单", 0, "自动退款任务");
                return await TaskFail(task, $"该任务（ID：{task.ID}）未找到对应退款单");
            }
            if (refund.RefundState == RefundState.Success)
            {
                await refundTaskRep.Success(task.ID, "该退款单已经退款成功，无需再次处理，直接完成任务");
                return JobResponse.Ok(null, $"该任务（ID：{task.ID}）的退款单已经退款成功，无需再次处理，直接完成任务");
            }

            //作废订单
            Order order = await orderRep.GetByID(refund.OrderID);
            if (order == null)
            {
                await logService.AddRefund(task.MallID, task.OrderID, refund.ID, OrderOperateType.Refund_Operate, "", $"订单作废失败，未找到对应订单（OrderID：{task.OrderID}）", refund.CreatorID, refund.Creator);
                return await TaskFail(task, $"订单作废失败，未找到对应订单（OrderID：{task.OrderID}）");
            }
            else if (order.OrderStatus != OrderStatus.Invalid)
            {
                await orderRep.Invalid(refund.OrderID, refund.CreatorID, refund.Creator);
                await logService.AddRefund(order.MallID, order.ID, refund.ID, OrderOperateType.Refund_Operate, "", "退款作废订单", refund.CreatorID, refund.Creator);
            }

            //将付费会员置为已失效
            MemberPlus memberPlus = await memberPlusRep.GetByUser(refund.MallID, refund.UserID);
            if (memberPlus == null)
            {
                await logService.AddRefund(task.MallID, task.OrderID, refund.ID, OrderOperateType.Refund_Operate, "", $"付费会员作废失败，未找到对应付费会员信息（UserID：{task.UserID}）", refund.CreatorID, refund.Creator);
                return await TaskFail(task, $"付费会员作废失败，未找到对应付费会员信息（UserID：{task.UserID}）");
            }
            else if (memberPlus.MemberPlusStatus != MemberPlusStatus.Lost_Effect)
            {
                //处理付费会员
                await HandleMemberPro(refund, order, memberPlus);
            }

            //如果使用了优惠券，则需要先进行券回滚操作，回滚成功后，才能退款
            var couponUserInfo = await GetCouponUseInfo(order.MallID, order.UserID, order.OrderNo);
            if (couponUserInfo != null && couponUserInfo.ID > 0)
            {
                var vcodeStr = string.Join(",", couponUserInfo.CouponList.Select(x => x.VCode).ToList());
                var rollbackCouponRes = await couponReturnService.ReturnCoupon(order.OrderNo, order.MallID, order.UserID);
                if (rollbackCouponRes.Code != 1)
                {
                    string msg = $"券撤销核销失败({vcodeStr})，失败原因：{rollbackCouponRes.Message}";
                    await logService.AddRefund(task.MallID, task.OrderID, refund.ID, OrderOperateType.Coupon_Operate, "", msg, refund.CreatorID, refund.Creator);
                    return await TaskFail(task, msg);
                }
                else
                {
                    //记录券撤销核销日志
                    string msg = $"券撤销核销成功({vcodeStr})";
                    await logService.AddRefund(task.MallID, task.OrderID, refund.ID, OrderOperateType.Coupon_Operate, "", msg, refund.CreatorID, refund.Creator);

                }
            }

            //需要退款时调用支付中心，否则直接置为退款成功
            if (refund.RefundPrice > 0)
            {
                //调用支付中心创建退款单
                return await CallRefund(task, refund);
            }
            else
            {
                //将退单标记为退款完成
                await refundTaskRep.Success(task.ID, "该退款单无需退钱");
                await orderRefundRep.RefundSuccess(refund.ID);
                await orderRep.Refund(refund.OrderID, RefundState.Success);
                await logService.AddRefund(refund.MallID, refund.OrderID, refund.ID, OrderOperateType.Refund_Operate, "", "无金额需要退款，直接完成退单", refund.CreatorID, refund.Creator);
                return JobResponse.Ok(null, "无金额需要退款，直接完成退单");
            }
        }

        /// <summary>
        /// 处理付费会员
        /// </summary>
        /// <param name="refund">退单实体</param>
        /// <param name="order">下单实体</param>
        /// <param name="memberPlus">付费会员实体</param>
        /// <returns></returns>
        private async Task HandleMemberPro(OrderRefund refund, Order order, MemberPlus memberPlus)
        {
            //新的付费会员过期时间（减去了退款订单上的有效期区间）
            DateTime newExpireTime = order.EnableTime;

            //处理对应订单的延迟生效任务（如果有的话）
            await mdtEffectTaskRep.OrderSuccess(order.ID, "订单作废，直接完成该任务（任务不执行）");

            //处理对应订单的延迟通知任务（如果有的话）
            await mpnDelayTaskRep.FinishByOrder(order.ID, "订单作废，直接完成该任务（任务不执行）");

            //付费会员新的到期时间小于当前时间，则走失效逻辑
            if (newExpireTime <= DateTime.Now)
            {
                newExpireTime = DateTime.Now;
                await memberPlusRep.Invalid(memberPlus.ID, newExpireTime, refund.CreatorID, refund.Creator);
                //添加生命周期
                await MemberPlusLifeCycleAdd(memberPlus, refund.CreatorID, refund.Creator);
                //添加付费会员状态变更通知任务（已失效）
                await MemberPlusNotifyAdd(memberPlus);
                await logService.AddRefund(order.MallID, order.ID, refund.ID, OrderOperateType.Refund_Operate, "", $"退款作废付费会员（MemberPlus.ID：{memberPlus.ID}）", refund.CreatorID, refund.Creator);
            }
            else
            {
                //走变更付费会员有效期到期时间逻辑
                await memberPlusRep.UpdateExpireTime(memberPlus.ID, newExpireTime, refund.CreatorID, refund.Creator);
                //不加 生命周期
                //不加 付费会员状态变更任务（因为还未失效）

                await logService.AddRefund(order.MallID, order.ID, refund.ID, OrderOperateType.Refund_Operate, "", $"退款变更付费会员（MemberPlus.ID：{memberPlus.ID}）到期时间，将到期时间从 {memberPlus.ExpireTime} 变更为 {newExpireTime} ", refund.CreatorID, refund.Creator);
            }
        }

        /// <summary>
        /// 查询券使用记录
        /// </summary>
        /// <returns></returns>
        public async Task<CouponUseInfo> GetCouponUseInfo(long mallID, long uid, string orderNo)
        {
            var entity = await couponUseInfoRep.GetAsync(x => x.MallID == mallID && x.UID == uid && x.OrderNo == orderNo);
            return entity;

        }

        /// <summary>
        /// 任务执行失败
        /// </summary>
        /// <param name="task">任务实体</param>
        /// <param name="msg">失败原因描述</param>
        /// <returns></returns>
        private async Task<JobResponse<string>> TaskFail(RefundTask task, string msg)
        {
            //任务置为失败
            await refundTaskRep.Fail(task.ID, msg);

            //如果任务已达到最大重试次数还是失败了，则将退款置为失败
            if (task.Count >= ORDER_REFUND_TASK_MAX_COUNT)
            {
                await orderRefundRep.Fail(task.RefundNo, msg);
                await orderRep.Fail(task.OrderID);
            }

            return JobResponse.Bad(null, msg);
        }

        /// <summary>
        /// 调用支付中心创建退款单
        /// </summary>
        /// <param name="task">任务实体</param>
        /// <param name="refund">退单实体</param>
        /// <returns></returns>
        private async Task<JobResponse<string>> CallRefund(RefundTask task, OrderRefund refund)
        {
            var request = new PayCenter.Protocol.Std.RefundRequest()
            {
                AppId = 10,
                Amount = (decimal)refund.RefundPrice,
                OrderNo = refund.OrderNo,
                RefundNo = refund.ID,
                RefundDes = refund.RefundReason,
                OperatorUserId = refund.CreatorID,
                OperatorName = refund.Creator
            };
            var response = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(request);
            if (response.Code != Code.CodeEnum.Success.GetValue())
            {
                string msg = $"调用支付中心创建退款单失败，失败原因：{response.Message}";
                await logService.AddRefund(task.MallID, task.OrderID, refund.ID, OrderOperateType.Refund_Operate, "", msg, refund.CreatorID, refund.Creator);
                return await TaskFail(task, msg);
            }

            await refundTaskRep.Success(task.ID, "创建退款单成功");
            //在退单上记录支付中心的退单ID
            await orderRefundRep.RefordPayCenterInfo(refund.ID, response.Data.RefundId);
            await logService.AddRefund(task.MallID, task.OrderID, refund.ID, OrderOperateType.Refund_Operate, "", $"调用支付中心退款接口", refund.CreatorID, refund.Creator);
            return JobResponse.Ok(null, "任务执行成功");
        }
        #endregion


        #region 批量新增付费会员生命周期数据
        /// <summary>
        /// 批量新增付费会员生命周期数据
        /// </summary>
        /// <param name="member">付费会员实体</param>
        /// <returns></returns>
        private async Task MemberPlusLifeCycleAdd(MemberPlus member, long updateID, string updateName)
        {
            MemberPlusLifeCycle entity = new MemberPlusLifeCycle()
            {
                MallID = member.MallID,
                MemberPlusID = member.ID,
                MemberPlusOperateType = Enum.MemberPlusOperateType.LostEffect,
                OperateID = updateID,
                OperateName = updateName,
                OperateTime = DateTime.Now
            };

            await memberPlusLifeCycleRep.Add(entity);
        }
        #endregion

        #region 新增付费会员状态变更通知任务
        /// <summary>
        /// 新增付费会员状态变更通知任务
        /// </summary>
        /// <param name="member">付费会员实体</param>
        /// <returns></returns>
        private async Task MemberPlusNotifyAdd(MemberPlus member)
        {
            MemberPlusNotifyTask task = new MemberPlusNotifyTask()
            {
                MallID = member.MallID,
                MemberPlusID = member.ID,
                OperateType = Enum.MemberPlusOperateType.LostEffect,
                Desc = Enum.MemberPlusOperateType.LostEffect.GetDesc()
            };

            await memberPlusNotifyTaskRep.Add(task);
        }
        #endregion


        #region 自动驳回待审核退款单任务
        /// <summary>
        /// 自动驳回待审核退款单任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> RejectAudit()
        {
            #region 获取一批待处理任务
            List<RejectAwaitRefundTask> taskList = await rejectAwaitRefundTaskRep.GetListWait(REJECT_AUDIT_MAX_COUNT, REJECT_AUDIT_LIMIT);
            if (taskList.Count == 0)
            {
                return JobResponse.Ok(null, "暂无待处理任务");
            }
            #endregion

            //获取其对应退单集合
            List<OrderRefund> refundList = await orderRefundRep.GetWaitAuditByUsers(taskList.Select(x => x.MallID), taskList.Select(x => x.UserID));
            if (refundList.Count == 0)
            {
                await rejectAwaitRefundTaskRep.FinishBatch(taskList.Select(x => x.ID), TaskExecuteStatus.Success, "没有对应退单需要处理");
            }

            foreach (RejectAwaitRefundTask task in taskList)
            {
                //获取对应的待审核退单，并将其置为审核驳回
                OrderRefund refund = refundList.FirstOrDefault(x => x.MallID == task.MallID && x.UserID == task.UserID);
                if (refund == null)
                {
                    await rejectAwaitRefundTaskRep.Finish(task.ID, TaskExecuteStatus.Success, "没有对应退款单需要驳回审核，直接完成任务");
                    continue;
                }

                //驳回退单
                OrderRefund rejectRefund = await orderRefundRep.RejectAudit(refund.ID);
                if (rejectRefund != null)
                {
                    await logService.AddRefund(refund.MallID, refund.OrderID, refund.ID, OrderOperateType.Refund_Audit, null, "审核自动驳回【付费会员到期自动驳回】", 0, "定时任务");
                }
                //变更对应订单上的冗余状态
                await orderRep.RejectAudit(refund.OrderID);

                await rejectAwaitRefundTaskRep.Finish(task.ID, TaskExecuteStatus.Success, "任务处理完成");
            }

            return JobResponse.Ok(null, $"执行完成，本次共获取到 {taskList.Count} 条任务");
        }
        #endregion
    }
}
