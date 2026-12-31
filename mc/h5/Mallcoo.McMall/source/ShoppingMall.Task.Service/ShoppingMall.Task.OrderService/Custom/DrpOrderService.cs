using Mc.HF.ContractModels;
using MongoDB.Driver;
using ShoppingMall.Entity.Custom.YOD;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Custom.YOD;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Custom
{
    /// <summary>
    /// 分销订单相关 
    /// </summary>
    public class DrpOrderService
    {
        private static Lazy<DrpOrderService> _instance = new Lazy<DrpOrderService>(() => new DrpOrderService());
        public static DrpOrderService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #region 仓储

        OrderReturnNotifyTaskRepository orderReturnNotifyTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderReturnNotifyTaskRepository>();

        OrderRebateTaskRepository orderRebateTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderRebateTaskRepository>();

        /// <summary>
        /// 经销商优惠返点任务
        /// </summary>
        private static OrderPromotionRebateTaskRepository orderPromotionRebateTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderPromotionRebateTaskRepository>();

        private static OrderPromotionDetailRepository orderPromotionDetailRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        private static OrderTradeExpandRepository orderTradeExpandRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderTradeExpandRepository>();

        private static DrpAgentOrderTaskRepository drpAgentOrderTaskRep => RepositoryContainer.Resolve<DrpAgentOrderTaskRepository>();

        private static PlatDunnageReturnBonusTaskRepository platDunnageReturnBonusTaskRep => RepositoryContainer.Resolve<PlatDunnageReturnBonusTaskRepository>();
        private static DrpOrderChannelTaskRepository drpOrderChannelTaskRep => RepositoryContainer.Resolve<DrpOrderChannelTaskRepository>();
        #endregion

        /// <summary>
        /// 退款通知任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> OrderReturnNotifyJob()
        {
            var res = new JobResponse();
            var tasks = orderReturnNotifyTaskRep.GetList(5);
            if (tasks.Count == 0)
            {
                res.Message = "无任务";
                return res;
            }

            foreach (var item in tasks)
            {
                try
                {
                    var result = await OrderRefundNotifyService.GetInstance.Execute(new ThirdParty.Service.Impl.ShoppingDistribute.Request.OrderRefundNotifyRequest
                    {
                        CustomerID = item.UID,
                        ProjectID = item.MallID,
                        RefOrderID = item.OrderID
                    }, item.MallID, item.OrderID.ToString());
                    if (result.BizCode != 1)
                    {
                        orderReturnNotifyTaskRep.UpdateTask(item.ID, ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, "执行成功");
                    }
                    else
                    {
                        orderReturnNotifyTaskRep.UpdateTask(item.ID, ExecuteStatusEnum.ExecuteFail, DateTime.Now, "执行失败:" + result.Msg);
                    }
                }
                catch (Exception ex)
                {

                    orderReturnNotifyTaskRep.UpdateTask(item.ID, ExecuteStatusEnum.ExecuteFail, DateTime.Now, "执行失败:" + ex.Message);
                }


            }

            return res;
        }


        /// <summary>
        /// 积分返点任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> OrderRebateJob()
        {
            var res = new JobResponse();
            var tasks = orderRebateTaskRep.GetList(5);
            if (tasks.Count == 0)
            {
                res.Message = "无任务";
                return res;
            }

            foreach (var item in tasks)
            {
                try
                {
                    var result = await OrderRebateService.GetInstance.Execute(new OrderRebateRequest
                    {
                        CustomerID = item.UID,
                        ProjectID = item.MallID,
                        RefOrderID = item.OrderID
                    }, item.MallID, item.OrderID.ToString());
                    if (result.BizCode == 1)
                    {
                        orderRebateTaskRep.UpdateTask(item.ID, ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, "执行成功");
                    }
                    else
                    {
                        orderRebateTaskRep.UpdateTask(item.ID, ExecuteStatusEnum.ExecuteFail, DateTime.Now, "执行失败:" + result.Msg);
                    }
                }
                catch (Exception ex)
                {

                    orderRebateTaskRep.UpdateTask(item.ID, ExecuteStatusEnum.ExecuteFail, DateTime.Now, "执行失败:" + ex.Message);
                }


            }

            return res;
        }



        /// <summary>
        /// 经销商优惠返点积分任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> OrderPromotionRebateJob()
        {
            var res = new JobResponse();
            var task = orderPromotionRebateTaskRep.GetOne();
            if (task == null)
            {
                res.Message = "无任务";
                return res;
            }
            using (var context = new EFContext())
            {
                var order = context.DrpOrder.FirstOrDefault(x => x.TradeID == task.OrderTradeID);
                //分销单还未生成
                if (order == null)
                {
                    orderPromotionRebateTaskRep.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.ExecuteTime, DateTime.Now.AddMinutes(1))
                       .Set(t => t.Msg, "分销单还未生成"));
                    res.Message = "分销单还未生成";
                    return res;
                }
                var orderItems = context.DrpOrderItem.Where(x => x.RefOrderID == task.OrderID && x.StockItemID > 0).ToList();
                if (orderItems.Count == 0)
                {
                    //无经销商库存 无需操作
                    orderPromotionRebateTaskRep.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.ExecuteTime, DateTime.Now).Inc(t => t.ExecuteCount, 1)
                    .Set(t => t.ExecuteStatus, ExecuteStatusEnum.ExecuteSuccess).Set(t => t.Msg, "无经销商库存,无需操作"));
                    res.Message = "无经销商库存,无需操作";
                    return res;
                }
                var orderDetailIds = orderItems.Select(x => x.RefOrderItemID).Distinct().ToList();
                var orderPromotions = orderPromotionDetailRep.GetList(x => x.OrderID == task.OrderID && orderDetailIds.Contains(x.OrderDetailId));
                if (orderPromotions.Count == 0)
                {
                    //无优惠 无需操作
                    orderPromotionRebateTaskRep.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.ExecuteTime, DateTime.Now).Inc(t => t.ExecuteCount, 1)
                    .Set(t => t.ExecuteStatus, ExecuteStatusEnum.ExecuteSuccess).Set(t => t.Msg, "无优惠,无需操作"));
                    res.Message = "无优惠,无需操作";
                    return res;
                }
                Tuple<decimal, decimal> rate = GetBonusRate(task.MallID, task.OrderTradeID);
                if (rate.Item1 == 0)
                {
                    orderPromotionRebateTaskRep.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.ExecuteTime, DateTime.Now).Inc(t => t.ExecuteCount, 1)
                  .Set(t => t.ExecuteStatus, ExecuteStatusEnum.ExecuteFail).Set(t => t.Msg, "未找到积分兑换比例"));
                    res.Message = "未找到积分兑换比例";
                    return res;
                }
                var orerDetails = context.OrderDetails.Where(x => orderDetailIds.Contains(x.ID)).Select(x => new
                {
                    ID = x.ID,
                    Quantity = x.Quantity - x.BackQuantity
                }).ToList();
                decimal totalBonus = 0;
                foreach (var orderDetailId in orderDetailIds)
                {
                    var orderDetail = orerDetails.FirstOrDefault(x => x.ID == orderDetailId);
                    var _orderItems = orderItems.Where(x => x.RefOrderItemID == orderDetailId).ToList();
                    if (_orderItems.Count == 0) { continue; }
                    var orderItemIds = _orderItems.Select(x => x.ID).ToList();
                    if (context.DrpOrderRebate.Count(x => orderItemIds.Contains(x.OrderItemID)) > 0) { continue; }
                    var count = _orderItems.Sum(x => x.Quantity - x.ReturnQuantity);
                    if (count == 0) { continue; }
                    var _orderPromotions = orderPromotions.FirstOrDefault(x => x.OrderDetailId == orderDetailId)?.PromotionItems?.Where(x => x.Type == Enum.PromotionType.DiscountCoupon || x.Type == Enum.PromotionType.Vouchers)?.ToList() ?? new List<Entity.PromotionItem>();
                    if (_orderPromotions.Count == 0) { continue; }
                    decimal promotion = _orderPromotions.Sum(x => x.SubPromotionPrice);
                    decimal _promotion = Math.Floor(promotion * 100 * count / orderDetail.Quantity) / 100;
                    if (_promotion == 0) { continue; }
                    decimal bonus = Math.Floor(_promotion * rate.Item2 / rate.Item1);
                    if (bonus == 0) { continue; }
                    totalBonus += bonus;
                    SaveDrpOrderRebate(context, _orderItems, _promotion, bonus);
                }
                var ressult = await GrantBonus(context, orderItems.FirstOrDefault().StockItemID, totalBonus, task);
                if (!ressult.Item1)
                {
                    res.Message = ressult.Item2;
                    res.Code = -1;
                    orderPromotionRebateTaskRep.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.ExecuteTime, DateTime.Now).Inc(t => t.ExecuteCount, 1)
                    .Set(t => t.ExecuteStatus, ExecuteStatusEnum.ExecuteFail).Set(t => t.Msg, ressult.Item2));
                    return res;
                }
                context.SaveChanges();
            }

            orderPromotionRebateTaskRep.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.ExecuteTime, DateTime.Now).Inc(t => t.ExecuteCount, 1)
                .Set(t => t.ExecuteStatus, ExecuteStatusEnum.ExecuteSuccess).Set(t => t.Msg, ""));
            return res;
        }

        private void SaveDrpOrderRebate(EFContext context, List<DrpOrderItem> orderItems, decimal promotion, decimal bonus)
        {
            var count = orderItems.Sum(x => x.Quantity - x.ReturnQuantity);
            var index = 1;
            var num = orderItems.Count;
            var remainPromotion = promotion;
            var remainBonus = bonus;
            foreach (var item in orderItems)
            {
                var _count = item.Quantity - item.ReturnQuantity;
                if (_count == 0) { continue; }
                if (index == num)
                {
                    context.DrpOrderRebate.Add(new DrpOrderRebate(item.MallID, item.OrderID, item.ID, remainPromotion, remainBonus));
                }
                else
                {
                    var _promotion = Math.Floor(promotion * _count * 100 / count) / 100;
                    var _bonus = Math.Floor(bonus * _count / count);
                    remainPromotion -= _promotion;
                    remainBonus -= _bonus;
                    context.DrpOrderRebate.Add(new DrpOrderRebate(item.MallID, item.OrderID, item.ID, _promotion, _bonus));
                }
            }

        }

        private async Task<Tuple<bool, string, long>> GrantBonus(EFContext context, long stockItemID, decimal bonus, OrderPromotionRebateTask task)
        {
            var drpStockItem = context.DrpStockItem.FirstOrDefault(x => x.ID == stockItemID);
            long uid = drpStockItem?.AgentID ?? 0;
            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new Mc.ClientUser.Service.ContractModel.BonusPostRequest
            {
                Bonus = (double)bonus,
                MallID = task.MallID,
                UserID = uid,
                BonusAction = Mc.ClientUser.Enum.BonusAction.Manual,
                Reason = "经销商券优惠返点",
                BonusTime = DateTime.Now,
                RefID = task.RefOrderNo
            });
            //3 重复提交
            if (res.Code != 1 && res.Code != 3)
            {
                return new Tuple<bool, string, long>(false, res.Message, uid);
            }
            return new Tuple<bool, string, long>(true, "", uid);
        }

        private Tuple<decimal, decimal> GetBonusRate(long mallID, long orderTradeID)
        {
            var expand = orderTradeExpandRep.Get(x => x.MallID == mallID && x.OrderTradeID == orderTradeID);
            return new Tuple<decimal, decimal>(expand.ProductMoney, expand.ProductBonus);
        }


        /// <summary>
        /// 经销商订单补货通知
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> DrpAgentOrderJob()
        {
            var result = new JobResponse();
            var tasks = drpAgentOrderTaskRep.GetList(x => x.ExecuteStatus == ExecuteStatusEnum.WaitExecute && x.ExecuteTime <= DateTime.Now && x.ExecuteCount < 6, sortExp: x => x.ExecuteTime, sortType: MongoDB.Repository.SortType.Ascending, limit: 3);
            if (tasks.Count == 0)
            {
                result.Message = "无任务";
                return result;
            }

            foreach (var item in tasks)
            {
                using (var context = new EFContext())
                {
                    var query = (from a in context.DrpCustomerBind.AsNoTracking()
                                 join b in context.DrpUser.AsNoTracking()
                                 on a.UserID equals b.UID
                                 where a.CustomerID == item.UID && b.Type == DrpUserType.Agency
                                 select a.ID).Count();
                    if (query == 0)
                    {
                        UpdateTask(item, ExecuteStatusEnum.ExecuteSuccess, "当前用户没有绑定经销商", DateTime.Now);
                        continue;
                    }
                    var count = context.DrpShopOrder.Count(x => x.RefOrderID == item.OrderID);
                    if (count == 0)
                    {
                        UpdateTask(item, ExecuteStatusEnum.WaitExecute, "分销订单还未生成成功", DateTime.Now.AddSeconds(30));
                        continue;
                    }
                    var res = await OrderReStockingService.GetInstance.Execute(new OrderReStockingRequest
                    {
                        ProjectID = item.MallID,
                        RefOrderId = item.OrderID
                    }, item.MallID, item.OrderID.ToString());
                    if (res.BizCode == 444)
                    {
                        UpdateTask(item, ExecuteStatusEnum.WaitExecute, res.Msg, DateTime.Now.AddMinutes(1));
                    }
                    else
                    {
                        UpdateTask(item, res.BizCode == 1 ? ExecuteStatusEnum.ExecuteSuccess : ExecuteStatusEnum.ExecuteFail, res.Msg, DateTime.Now);
                    }

                }
            }
            return result;
        }

        private void UpdateTask(DrpAgentOrderTask item, ExecuteStatusEnum executeStatus, string msg, DateTime executeTime)
        {
            drpAgentOrderTaskRep.UpdateOne(x => x.ID == item.ID, t => t.Set(x => x.ExecuteStatus, executeStatus)
                                .Set(x => x.ExecuteTime, executeTime).Set(x => x.Msg, msg).Inc(x => x.ExecuteCount, 1));
        }


        /// <summary>
        /// 平台垫货返酒币
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> DrpPlatDunnageReturnBonusJob()
        {
            var result = new JobResponse();
            var task = platDunnageReturnBonusTaskRep.Get(x => x.ExecuteStatus == ExecuteStatusEnum.WaitExecute && x.ExecuteTime <= DateTime.Now && x.ExecuteCount < 3, sortExp: x => x.ExecuteTime, sortType: MongoDB.Repository.SortType.Ascending);
            if (task == null)
            {
                result.Message = "无任务";
                return result;
            }
            if (task.Type != 1)
            {
                UpdateTask(task, ExecuteStatusEnum.ExecuteFail, "任务类型不对", DateTime.Now);
                return result;
            }
            if (task.Bonus == 0)
            {
                UpdateTask(task, ExecuteStatusEnum.ExecuteSuccess, "无需返酒币", DateTime.Now);
                return result;
            }

            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new Mc.ClientUser.Service.ContractModel.BonusPostRequest
            {
                Bonus = (double)task.Bonus,
                MallID = task.MallID,
                UserID = task.UID,
                BonusAction = Mc.ClientUser.Enum.BonusAction.Manual,
                Reason = "券优惠垫货返点",
                BonusTime = DateTime.Now,
                RefID = task.RefOrderNo
            });
            //重复提交
            if (res.Code != 1 && res.Code != 3)
            {
                UpdateTask(task, ExecuteStatusEnum.WaitExecute, $"执行失败：{res.Message}", DateTime.Now.AddSeconds(30));
                return result;
            }
            UpdateTask(task, ExecuteStatusEnum.ExecuteSuccess, "执行成功", DateTime.Now);
            return result;
        }

        private void UpdateTask(PlatDunnageReturnBonusTask item, ExecuteStatusEnum executeStatus, string msg, DateTime executeTime)
        {
            platDunnageReturnBonusTaskRep.UpdateOne(x => x.ID == item.ID, t => t.Set(x => x.ExecuteStatus, executeStatus)
                                .Set(x => x.ExecuteTime, executeTime).Set(x => x.Msg, msg).Inc(x => x.ExecuteCount, 1));
        }


        #region 获取订单渠道

        /// <summary>
        /// 获取订单渠道
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<JobResponse<string>> GetOrderChannelJob()
        {
            var tasks = drpOrderChannelTaskRep.GetList(10, 7);
            if (tasks.Count == 0)
            {
                return JobResponse<string>.Ok("暂无数据");
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                foreach (var task in tasks)
                {
                    long count = work.DrpOrderChannelRep.Count(x => x.OrderID == task.DrpOrderID);
                    if (count > 0)
                    {
                        UpdateTask(task, ExecuteStatusEnum.ExecuteSuccess, "已生成", DateTime.Now);
                        continue;
                    }
                    try
                    {
                        var res = await GetChannelService.GetInstance.Execute(new GetChannelRequest
                        {
                            CustomerID = task.UID,
                            ProjectID = task.MallID
                        }, task.MallID, task.UID.ToString());
                        if (res.BizCode != 1 || res.Data == null)
                        {
                            UpdateTask(task, ExecuteStatusEnum.ExecuteFail, "获取渠道接口报错", DateTime.Now);
                            continue;
                        }
                        try
                        {
                            var entity = new DrpOrderChannel();
                            entity.OrderID = task.DrpOrderID;
                            entity.ChannelCode = res.Data.ChannelCode;
                            entity.ChannelDesc = OrderCreateEventService.GetInstance.GetChannel(res.Data.ChannelCode);
                            entity.CreateTime = DateTime.Now;
                            entity.UpdateTime = DateTime.Now;
                            work.DrpOrderChannelRep.Insert(entity);
                            work.Save();
                            UpdateTask(task, ExecuteStatusEnum.ExecuteSuccess, "生成数据成功", DateTime.Now);
                        }
                        catch (Exception ex)
                        {
                            UpdateTask(task, ExecuteStatusEnum.ExecuteFail, "生成数据报错：" + ex.Message, DateTime.Now);
                        }
                    }
                    catch (Exception ex)
                    {
                        UpdateTask(task, ExecuteStatusEnum.ExecuteFail, "任务报错：" + ex.Message, DateTime.Now);
                    }
                }
            }

            return JobResponse<string>.Ok($"执行成功，共{tasks.Count}条数据");
        }


        private void UpdateTask(DrpOrderChannelTask item, ExecuteStatusEnum executeStatus, string msg, DateTime executeTime)
        {
            drpOrderChannelTaskRep.UpdateOne(x => x.ID == item.ID, t => t.Set(x => x.ExecuteStatus, executeStatus)
                                .Set(x => x.ExecuteTime, executeTime).Set(x => x.Msg, msg).Inc(x => x.ExecuteCount, 1));
        }
        #endregion

    }
}
