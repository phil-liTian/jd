using Jd.Api.Domain;
using Mc.HF.ContractModels;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Entity;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Tiktok;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Service;
using ShoppingMall.Web.Util;

namespace ShoppingMall.Task.OrderService.TiktokApplet
{
    /// <summary>
    /// 抖音订单查询接口
    /// </summary>
    public class TiktokAppletQueryService
    {
        #region GetInstance

        private static Lazy<TiktokAppletQueryService> _instance = new Lazy<TiktokAppletQueryService>(() => new TiktokAppletQueryService());

        public static TiktokAppletQueryService GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        #region 仓储

        /// <summary>
        /// 查询任务
        /// </summary>
        TiktokAppletQueryTaskRepository tiktokAppletQueryTaskRep => RepositoryContainer.Resolve<TiktokAppletQueryTaskRepository>();

        /// <summary>
        /// 商场抖音小程序配置
        /// </summary>
        private TiktokAppletConfigRepository tiktokAppletConfigRep => RepositoryContainer.Resolve<TiktokAppletConfigRepository>();


        /// <summary>
        /// 订单未支付15分钟 超时自动取消任务
        /// </summary>
        private UnPayOrderCancelTaskRepository unPayOrderCancelTaskRep => RepositoryContainer.Resolve<UnPayOrderCancelTaskRepository>();
        #endregion

        /// <summary>
        /// 抖音查询任务
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="type"> 1 订单 2 退单</param>
        /// <returns></returns>
        public JobResponse<string> QueryJob(int type, int limit)
        {
            var tasks = tiktokAppletQueryTaskRep.GetList(type, limit);
            if (tasks.Count == 0)
            {
                return JobResponse<string>.Ok("暂无可执行数据");
            }
            var appID = WebConfig.TSPAppID;
            var traceId = Loger.GetInstance.GetTraceId();
            var routeUrl = "/TiktokApplet/Query/Order";
            var suffix = "TiktokApplet_QueryOrder";
            if (type == 2)
            {
                routeUrl = "/TiktokApplet/Query/Refund";
                suffix = "TiktokApplet_QueryRefund";
            }
            var taskIds = tasks.Select(x => x.ID).ToList();
            tiktokAppletQueryTaskRep.UpdateMany(x => taskIds.Contains(x.ID), x => x
            .Set(t => t.ExecuteStatus, Enum.Custom.ExecuteStatusEnum.Executing)
            .Inc(t => t.ExecuteCount, 1)
            .Set(t => t.ExecuteTime, DateTime.Now));
            try
            {
                var request = tasks.Select(x => new StagingRequestString
                {
                    AppID = appID,
                    MallID = x.MallID,
                    Data = x.ID,
                    RouteUrl = routeUrl,
                    Suffix = suffix,
                    TraceID = traceId,
                }).ToList();
                var result = StagingServiceFactory.Instance.SendBatch(request);
                if (!result.IsSuccess)
                {
                    tiktokAppletQueryTaskRep.UpdateMany(x => taskIds.Contains(x.ID), x => x
                    .Set(t => t.ExecuteStatus, Enum.Custom.ExecuteStatusEnum.WaitExecute)
                    .Inc(t => t.ExecuteCount, -1)
                    .Set(t => t.ExecuteTime, DateTime.Now));
                    return JobResponse<string>.Bad($"执行错误");
                }
            }
            catch (Exception ex)
            {
                tiktokAppletQueryTaskRep.UpdateMany(x => taskIds.Contains(x.ID), x => x
                   .Set(t => t.ExecuteStatus, Enum.Custom.ExecuteStatusEnum.WaitExecute)
                   .Inc(t => t.ExecuteCount, -1)
                   .Set(t => t.ExecuteTime, DateTime.Now));
                return JobResponse<string>.Bad($"执行错误:{ex.Message}");
            }


            return JobResponse<string>.Ok("执行成功");
        }

        /// <summary>
        /// 订单信息查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> QueryOrder(JobRequestString request)
        {
            var task = tiktokAppletQueryTaskRep.Get(x => x.ID == request.Data && x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.Executing, readPreference: ReadPreference.PrimaryPreferred);
            if (task == null)
            {
                return JobResponse<string>.Bad("未查到可执行任务");
            }
            var config = tiktokAppletConfigRep.Get(x => x.MallID == task.MallID && x.Status == Status.Normal);

            var res = await QueryOrderService.GetInstance.Execute(new QueryOrderRequest { out_order_no = task.OrderID }, config.MallID, config.ClientToken, task.OrderID);
            if (!res.Data.IsSuccess())
            {
                tiktokAppletQueryTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now.AddSeconds(3), "查询订单详情失败：" + res.Message, 0);
                return JobResponse<string>.Bad("查询订单详情失败：" + res.Message);
            }
            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.OrderTradeNo == task.OrderID);
            }
            if (order.OrderStatus == Enum.OrderStatus.Accomplished || order.OrderStatus == Enum.OrderStatus.SystemClose || order.OrderStatus == Enum.OrderStatus.AuditClose)
            {
                tiktokAppletQueryTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, "订单已完结状态无需处理", 0);
                return JobResponse<string>.Ok("订单已完结状态无需处理");
            }
            if (res.Data.order_status == "SUCCESS")
            {
                var req = new ContractModel.ShoppingService.Order.PayCallBackRequest
                {
                    Amount = order.TotalPrice,
                    OrderNo = order.OrderTradeNo,
                    PayChannel = (int)PayType.TiktokPay,
                    PaymentTime = Convert.ToDateTime(res.Data.pay_time),
                    TransactionId = res.Data.channel_pay_id ?? "",
                };
                req.Sign = SignAndValidateHelper.SignRequest(req, "mallcoo_paycallback");
                var notifyRes = ShoppingMall.Service.Client.APIClient.GetInstance.PayNotifyBySign(req);
                if (notifyRes.Code != 1)
                {
                    tiktokAppletQueryTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now.AddMinutes(1), $"当前状态为：{res.Data.order_status},通知失败-{notifyRes.Message}", 0);
                    return JobResponse<string>.Bad($"当前状态为：{res.Data.order_status},通知失败-{notifyRes.Message}");
                }
                tiktokAppletQueryTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, $"当前状态为：{res.Data.order_status},通知成功", 0);
                return JobResponse<string>.Ok("执行成功");
            }

            if (res.Data.order_status == "FAIL" || res.Data.order_status == "TIMEOUT")
            {
                var cancelTask = new UnPayOrderCancelTask
                {
                    MallID = task.MallID,
                    OrderId = order.ID,
                    OrderTime = order.CreateTime,
                    ShopID = order.ShopID,
                    CancelTime = DateTime.Now
                };
                unPayOrderCancelTaskRep.Insert(cancelTask);
                tiktokAppletQueryTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, $"当前状态为：{res.Data.order_status},已添加取消任务", 0);
                return JobResponse<string>.Ok("执行成功");
            }
            tiktokAppletQueryTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.WaitExecute, DateTime.Now.AddMinutes(1), $"当前状态为：{res.Data.order_status},无需处理", 0);
            return JobResponse<string>.Ok("执行成功");
        }

        /// <summary>
        /// 订单信息查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> QueryRefund(JobRequestString request)
        {
            var task = tiktokAppletQueryTaskRep.Get(x => x.ID == request.Data && x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.Executing);
            if (task == null)
            {
                return JobResponse<string>.Bad("未查到可执行任务");
            }
            var config = tiktokAppletConfigRep.Get(x => x.MallID == task.MallID && x.Status == Status.Normal);

            var res = await QueryRefundService.GetInstance.Execute(new QueryRefundRequest { out_refund_no = task.OrderID }, config.MallID, config.ClientToken, task.OrderID);
            if (res.Data == null || !res.Data.IsSuccess())
            {
                tiktokAppletQueryTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.WaitExecute, DateTime.Now.AddMinutes(3), "查询订单详情失败：" + res.Message, 0);
                return JobResponse<string>.Bad("查询订单详情失败：" + res.Message);
            }
            if (res.Data.refund_status != "SUCCESS" && res.Data.refund_status != "FAIL")
            {
                tiktokAppletQueryTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.WaitExecute, DateTime.Now.AddMinutes(10), $"当前状态为：{res.Data.refund_status},无需处理", 0);
                return JobResponse<string>.Ok("执行成功");
            }
            ReturnOrder returnOrder = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                returnOrder = work.ReturnOrderRep.Get(x => x.RefundNo == task.OrderID);
            }
            if (returnOrder.Status != Status.Normal || returnOrder.ReturnOrderStatus == Enum.ReturnOrderStatus.ReturnFail || returnOrder.ReturnOrderStatus == Enum.ReturnOrderStatus.Reject || returnOrder.ReturnOrderStatus == Enum.ReturnOrderStatus.Returned)
            {
                tiktokAppletQueryTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, $"当前退款已处理", 0);
                return JobResponse<string>.Ok("当前退款已处理");
            }
            if (res.Data.refund_status == "SUCCESS" && (returnOrder.ReturnOrderStatus == Enum.ReturnOrderStatus.Approved || returnOrder.ReturnOrderStatus == Enum.ReturnOrderStatus.Request))
            {

                var adRes = ShoppingMall.Service.Client.APIClient.GetInstance.AutoApproveAndDelivered(new ContractModel.ReturnOrder.Request.AutoApproveAndDeliveredRequest
                {
                    OrderReturnID = returnOrder.ID
                });
                if (adRes.Code != 1)
                {
                    tiktokAppletQueryTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now.AddMinutes(2), $"当前状态为：{res.Data.refund_status},自动审批失败-{adRes.Message}", 0);
                    return JobResponse<string>.Bad($"当前状态为：{res.Data.refund_status},自动审批失败-{adRes.Message}");
                }
            }
            var req = new RefundNotifyRequest()
            {
                Timestamp = DateTime.UtcNow.ToString(),
                RefundNo = returnOrder.RefundNo,
                TransactionId = res.Data.order_id,
                RefundId = res.Data.order_id,
                RefundTime = res.Data.refund_at <= 0 ? DateTime.Now : TimeStampHelper.GetLocalDateTimeByTime(res.Data.refund_at),
                NotifySource = Enum.NotifySource.None,
                ErrMsg = res.Data.message ?? "",
                Success = res.Data.refund_status == "SUCCESS",
                IsCheckLock = true,
            };
            req.Sign = SignAndValidateHelper.SignRequest(req, "shoppingmall");
            var notifyRes = ShoppingMall.Service.Client.APIClient.GetInstance.RefundNotifySigned(req);
            if (notifyRes.Code != 1)
            {
                tiktokAppletQueryTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now.AddMinutes(2), $"当前状态为：{res.Data.refund_status},通知失败-{notifyRes.Message}", 0);
                return JobResponse<string>.Bad($"当前状态为：{res.Data.refund_status},通知失败-{notifyRes.Message}");
            }
            tiktokAppletQueryTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now.AddMinutes(5), $"当前状态为：{res.Data.refund_status},通知成功", 0);
            return JobResponse<string>.Ok("执行成功");
        }
    }
}
