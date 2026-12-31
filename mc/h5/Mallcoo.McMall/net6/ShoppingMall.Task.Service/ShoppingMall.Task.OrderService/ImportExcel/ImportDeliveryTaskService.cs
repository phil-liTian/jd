using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.ContractModel.IMS;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Enum;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Task;
using ShoppingMall.ThirdParty.Service.Impl.RMIS;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Request.RMIS_Return;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Response;
using ShoppingMall.Web.Util;
using Mc.Mall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Code;
using ShoppingMall.Inventory;
using CodeEnum = ShoppingMall.Inventory.CodeEnum;

namespace ShoppingMall.Task.OrderService
{
    public class ImportDeliveryTaskService
    {
        #region 仓储
        private static ImportDeliveryTaskRepository importDeliveryTaskRep => RepositoryContainer.Resolve<ImportDeliveryTaskRepository>();

        /// <summary>
        /// 物流
        /// </summary>
        private static ExpressRepository expressRep => RepositoryContainer.Resolve<ExpressRepository>();

        /// <summary>
        /// 物流公司
        /// </summary>
        private static ExpressCompanyRepository expressCompanyRep => RepositoryContainer.Resolve<ExpressCompanyRepository>();

        private static OrderHistoryRepository orderHistoryRep => RepositoryContainer.Resolve<OrderHistoryRepository>();

        /// <summary>
        /// 发送消息任务
        /// </summary>
        private static ClientMessageTaskRepository clientMessageTaskRep => RepositoryContainer.Resolve<ClientMessageTaskRepository>();

        private static ImsPickUpMessageTaskRepository imsPickUpMessageTaskRep => RepositoryContainer.Resolve<ImsPickUpMessageTaskRepository>();

        private static ExpressSubscribeTaskRepository expressSubscribeTaskRep => RepositoryContainer.Resolve<ExpressSubscribeTaskRepository>();
        #endregion
        /// <summary>
        /// 每次处理任务条数
        /// </summary>
        private static int limit = 100;
        public static void Job()
        {
            var tasks = GetTasks();
            if (tasks == null || tasks.Count == 0)
            {
                return;
            }

            using (var work = new UnitOfWork())
            {
                foreach (var task in tasks)
                {
                    var order = work.OrderRep.Get(x => x.OrderNo == task.OrderNo && x.Status == Status.Normal);
                    if (order == null)
                    {
                        TaskFail(task.ID, "订单不存在");
                        continue;
                    }
                    if (task.GroupID > 0 && order.GroupID != task.GroupID)
                    {
                        TaskFail(task.ID, "当前无操作权限");
                        continue;
                    }
                    if (task.MallID > 0 && order.MallID != task.MallID)
                    {
                        TaskFail(task.ID, "订单商场信息不匹配");
                        continue;
                    }
                    if (task.MallID > 0 && task.ShopID > 0 && order.ShopID != task.ShopID)
                    {
                        TaskFail(task.ID, "订单商户信息不匹配");
                        continue;
                    }
                    if (task.MallID > 0 && task.MallID != order.MallID)
                    {
                        TaskFail(task.ID, "订单商场信息不匹配");
                        continue;
                    }
                    //经确认，公共库商品不能发货跟数据没关系，只是防止发货工具误发货
                    //if (task.MallID > 0 && order.ShopID == WebConfig.VirtulShopID)
                    //{
                    //    TaskFail(task.ID, "此订单为公共库订单，暂不可处理");
                    //    continue;
                    //}
                    //不需要判断是否是公共商品库商品 风险已告知运营
                    //if (order.ShopID != WebConfig.VirtulShopID)
                    //{
                    //    TaskFail(task.ID, "不是公共商品库订单不能发货");
                    //    continue;
                    //}

                    if (order.DeliverType != DeliverType.Logistics)
                    {
                        TaskFail(task.ID, "不是物流订单不支持发货");
                        continue;
                    }

                    if (order.OrderStatus != OrderStatus.Accepted && order.OrderStatus != OrderStatus.Payed && order.OrderStatus != OrderStatus.Send)
                    {
                        TaskFail(task.ID, "订单状态异常，当前状态：" + order.OrderStatus.GetDescription());
                        continue;
                    }
                    if (order.IsRefunding)
                    {
                        TaskFail(task.ID, "订单存在未完成中的退款单");
                        continue;
                    }
                    if (order.IsAllRefund)
                    {
                        TaskFail(task.ID, "该笔订单已经全部退款完成");
                        continue;
                    }

                    var expressCompany = expressCompanyRep.Get(x => x.CompanyName == task.ExpressCompany);
                    if (expressCompany == null)
                    {
                        TaskFail(task.ID, "快递公司信息有误");
                        continue;
                    }

                    if (expressCompany.CompanyCode != "SendByShop")
                    {
                        var res = RegexHelper.CheckExpressNbr(task.ExpressNum);
                        if (!res.Item1)
                        {
                            TaskFail(task.ID, "快递单号有误");
                            continue;
                        }
                        task.ExpressNum = res.Item2;
                    }

                    var expressList = expressRep.GetList(x => x.OrderID == order.ID && x.ExpressNumber == task.ExpressNum && x.SourceType == Enum.Express.SourceType.Shopping);
                    if (expressList != null && expressList.Count > 0)
                    {
                        TaskFail(task.ID, "该运单号已添加请勿重复");
                        continue;
                    }



                    #region 昂捷出库确认
                    if (order.ProductSource3TP == ProductSource3TP.RMIS)
                    {
                        var orderOutRes = RMIS_SalesOrderOut(order);
                        if (orderOutRes.Code != CodeEnum.Success)
                        {
                            TaskFail(task.ID, "昂捷订单出库失败： " + orderOutRes.Message);
                            continue;
                        }
                    }
                    #endregion
                    var needPushToIms = order.OrderStatus == OrderStatus.Accepted;//是否需要推送到IMS
                    var newExpress = AddExpress(order, expressCompany, task.ExpressNum, task.CreatorId, task.Creator);
                    newExpress.Updator = task.Creator;
                    newExpress.UpdatorID = task.CreatorId;
                    expressSubscribeTaskRep.Insert(new ExpressSubscribeTask(order.MallID, newExpress.ID, order.ReceiverPhone));
                    //try
                    //{
                    //    General.Helper.SubscribeKuaidi100(newExpress);
                    //}
                    //catch (Exception ex)
                    //{
                    //    TaskFail(task.ID, "订阅失败:" + ex.Message);
                    //    DeleteSpecfiedExpress(order.ID, newExpress.ID);
                    //    continue;
                    //}

                    expressRep.SuccessOne(newExpress);

                    order.OrderStatus = OrderStatus.Send;
                    order.LogisticsStatus = LogisticsStatus.Sent;
                    order.ShipTime = DateTime.Now;
                    order.UpdateTime = DateTime.Now;
                    order.Updator = task.Creator;
                    order.UpdatorID = task.CreatorId;
                    //默认将最后一条记录记录到订单中,当且仅当订单未记录过物流信息
                    if (newExpress != null && order.ExpressNumber != newExpress.ExpressNumber)
                    {
                        order.ExpressComCode = newExpress.CompanyCode;
                        order.ExpressComName = newExpress.CompanyName;
                        order.ExpressNumber = newExpress.ExpressNumber;
                    }
                    work.OrderRep.OrderSend(order);
                    work.Save();
                    //非自提订单发货推送消息
                    AddTaskForOrderDelivery(order);

                    //添加订单历史消息
                    AddOneOrderHistory(order.ID, task.CreatorId, task.Creator, "批量发货操作", OrderOperateType.Order_Send);

                    if (needPushToIms)
                    {
                        OrderSendToIMS(order);
                    }
                    //修改tsak 状态
                    TaskSuccess(task.ID);
                }
            }

        }

        private static void OrderSendToIMS(Order order)
        {
            OrderSendSuccessMv model = new OrderSendSuccessMv
            {
                MallID = order.MallID,
                ShopID = order.ShopID,
                UserID = order.UID,
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                SendTime = order.ShipTime.HasValue ? order.ShipTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            ImsPickUpMessageTask task = new ImsPickUpMessageTask
            {
                IMSMessageType = IMSMessageType.OrderSendSuccess,
                CreateTime = DateTime.Now,
                JsonStr = JsonConvert.SerializeObject(model),
                MallID = order.MallID,
                UpdateTime = DateTime.Now,
                Status = Status.Normal
            };

            imsPickUpMessageTaskRep.Insert(task);
        }

        private static Result RMIS_SalesOrderOut(Order order)
        {
            Result result = new Result() { };
            //如果已经发货 昂捷订单不再出库确认，防止昂捷侧手动发货
            if (order.LogisticsStatus == LogisticsStatus.Sent)
            {
                return result;
            }
            // 检验 昂捷那边是否已经发货
            var res = RMIS_OrderService.GetInstance.RMIS_GetSalesOrderStatus<List<RMIS_GetOrderStatusModel>>(order.MallID, new List<string>
            {
                RMIS_APIUtil.GetInstance.ConvertOrderNoToRMIS(order.OrderNo)
            });
            if (!res.IsSuccess)
            {
                result.Code = CodeEnum.Error;
                result.Message = res.Message;
            }
            //判断昂捷侧是否已经发货
            var statusList = new List<string>() { "2", "3", "5", "7" };
            if (statusList.Contains(res.ObjectData.FirstOrDefault().cStatus))
            {
                return result;
            }

            RMIS_INOUT_STORERequest request = new RMIS_INOUT_STORERequest()
            {
                sid = RMIS_APIUtil.GetInstance.ConvertOrderNoToRMIS(order.OrderNo)
            };

            var response = RMIS_OrderService.GetInstance.InvokeRMISAPI<object>(order.MallID, request, RMISApiUrl.PRODUCT_STORE_ENTRY_OR_OUT);

            if (!response.IsSuccess)
            {
                result.Code = CodeEnum.Error;
                result.Message = response.Message;
            }

            return result;
        }

        private static Express AddExpress(Order order, ExpressCompany company, string expressNo, long userID, string uName)
        {
            var express = new Express()
            {
                AddressFrom = order.SendAddress,
                AddressTo = order.Address(),
                CheckStatus = ExpressCheckStatus.NoResults,
                CompanyCode = company.CompanyCode,
                CompanyName = company.CompanyName,
                CreateTime = DateTime.Now,
                CreatorID = userID,
                CreatorName = uName,
                CurrentStatus = ExpressCurrentStatus.OnWay,
                Desc = "",
                ErrorNumber = 0,
                ExpressNumber = expressNo,
                MallID = order.MallID,
                Message = "",
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                ReturnOrderID = 0,
                RefundNo = "",
                ShopID = order.ShopID,
                SourceType = Enum.Express.SourceType.Shopping,
                UpdateTime = DateTime.Now,
            };
            expressRep.Insert(express);
            return express;
        }


        /// <summary>
        /// 新增一条订单历史，不包含oldOrder,newOlder信息
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="logContent"></param>
        /// <param name="orderOperateType"></param>
        private static void AddOneOrderHistory(long orderID, long uid, string uName, string logContent, OrderOperateType orderOperateType)
        {
            OrderHistory orderHistory = new OrderHistory();
            orderHistory.Creator = uName;
            orderHistory.CreatorID = uid;
            orderHistory.OrderID = orderID;
            orderHistory.OrderLogContent = logContent;
            orderHistory.OrderOperateType = orderOperateType;

            orderHistoryRep.Insert(orderHistory);
        }

        private static void AddTaskForOrderDelivery(Order order)
        {
            if (order == null)
            {
                return;
            }
            var task = new ClientMessageTask();
            var json = new { OrderID = order.ID, Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") };
            task.MallID = order.MallID;
            task.ClientMessageType = Enum.ClientMessageType.OrderDelivery;
            task.JsonStr = JsonConvert.SerializeObject(json);
            clientMessageTaskRep.Insert(task);
        }

        private static void TaskFail(string taskId, string msg)
        {
            importDeliveryTaskRep.UpdateOne(x => x.ID == taskId, x => x.Set(t => t.Message, msg)
            .Set(t => t.DeliveryStatus, DeliveryStatus.Fail)
            .Set(t => t.UpdateTime, DateTime.Now)
            .Set(t => t.Message, msg));
        }
        private static void TaskSuccess(string taskId)
        {
            importDeliveryTaskRep.UpdateOne(x => x.ID == taskId, x => x.Set(t => t.DeliveryStatus, DeliveryStatus.Success)
            .Set(t => t.UpdateTime, DateTime.Now));
        }

        private static List<ImportDeliveryTask> GetTasks()
        {
            return importDeliveryTaskRep.GetList(x => x.Status == Status.Normal && x.DeliveryStatus == DeliveryStatus.InProgress, limit: limit);
        }

        /// <summary>
        /// 订阅失败删除数据
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="expressIDs"></param>
        private static void DeleteSpecfiedExpress(long orderID, long expressId)
        {
            var expressList = expressRep.GetList(x => x.OrderID == orderID && expressId == x.ID && x.SourceType == Enum.Express.SourceType.Shopping).ToList();

            expressRep.DeleteMany(x => x.OrderID == orderID && expressId == x.ID && x.SourceType == Enum.Express.SourceType.Shopping);
        }
    }
}
