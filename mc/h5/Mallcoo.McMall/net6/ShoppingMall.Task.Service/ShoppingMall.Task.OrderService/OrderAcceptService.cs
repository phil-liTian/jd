using MallCoo.Framework.MongoDB;
using Mc.HF.ContractModels;
using Mc.Mall.Enum;
using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.ContractModel.Message;
using ShoppingMall.ContractModel.ShoppingService.Message;
using ShoppingMall.Entity;
using ShoppingMall.Entity.RMIS;
using ShoppingMall.Entity.Task;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.Model;
using ShoppingMall.Task.OrderService.Service;
using ShoppingMall.Task.Repository;

namespace ShoppingMall.Task.OrderService
{
    /// <summary>
    /// 订单受理任务
    /// </summary>
    public class OrderAcceptService
    {
        #region GetInstance
        private static Lazy<OrderAcceptService> _instance = new Lazy<OrderAcceptService>(() => new OrderAcceptService());
        public static OrderAcceptService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 订单受理任务
        /// </summary>        
        OrderAcceptTaskRepository orderAcceptTaskRep => RepositoryContainer.Resolve<OrderAcceptTaskRepository>();

        /// <summary>
        /// 拼团订单
        /// </summary>
        GroupOrderRepository groupOrderRep => RepositoryContainer.Resolve<GroupOrderRepository>();
        /// <summary>
        /// 平团参与表
        /// </summary>
        GroupJoinRepository groupJoinRep => RepositoryContainer.Resolve<GroupJoinRepository>();

        ProductPickUpConfigRepository productPickUpConfigRep => RepositoryContainer.Resolve<ProductPickUpConfigRepository>();

        OrderDetailPickUpRepository orderDetailPickUpRep => RepositoryContainer.Resolve<OrderDetailPickUpRepository>();

        /// <summary>
        /// 商户微信模板消息推送任务
        /// </summary>
        ClientPickUpRemindMsgTaskRepository msgTaskRep => RepositoryContainer.Resolve<ClientPickUpRemindMsgTaskRepository>();

        DeliveryCouponRepository deliveryCouponRep => RepositoryContainer.Resolve<DeliveryCouponRepository>();

        /// <summary>
        /// 发送消息任务
        /// </summary>
        ClientMessageTaskRepository clientMessageTaskRep => RepositoryContainer.Resolve<ClientMessageTaskRepository>();

        RMISInOutStoreTaskRepository rmisInOutStoreTaskRep => RepositoryContainer.Resolve<RMISInOutStoreTaskRepository>();

        /// <summary>
        /// 订单用户选择 预约相关数据记录
        /// </summary>
        private OrderPrePickUpRecordRepository orderPrePickUpRecordRep => RepositoryContainer.Resolve<OrderPrePickUpRecordRepository>();

        #endregion

        /// <summary>
        /// 每次执行数量
        /// </summary>
        private int ExecuteCount = 10;

        /// <summary>
        /// 周期性任务
        /// </summary>
        /// <returns></returns>
        public JobResponse Job()
        {
            var result = new JobResponse();
            DateTime startTime = DateTime.Now.AddDays(-1);
            var tasks = orderAcceptTaskRep.GetList(x => x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute && x.ExecuteTime <= DateTime.Now && x.ExecuteTime > startTime, sortExp: x => x.ExecuteTime, sortType: SortType.Ascending, limit: ExecuteCount);
            if (tasks.Count == 0)
            {
                result.Message = "暂无可执行任务";
                return result;
            }

            using (UnitOfWork work = new UnitOfWork())
            {
                foreach (var task in tasks)
                {
                    try
                    {
                        var res = OrderAccept(work, task.OrderID);
                        if (res.Code != 1)
                        {
                            result.Code = -1;
                            result.Message += res.Message + ";";
                            UpdateTask(task.ID, ExecuteStatusEnum.ExecuteFail, res.Message);
                        }
                        else
                        {
                            UpdateTask(task.ID, ExecuteStatusEnum.ExecuteSuccess, res.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        result.Code = -1;
                        result.Message += ex.Message + ";";
                        UpdateTask(task.ID, ExecuteStatusEnum.ExecuteFail, ex.Message);
                    }
                }
            }

            return result;
        }

        private void UpdateTask(long taskID, ExecuteStatusEnum executeStatus, string message)
        {
            orderAcceptTaskRep.UpdateOne(x => x.ID == taskID, x => x.Set(t => t.ExecuteTime, DateTime.Now)
            .Set(t => t.ExecuteStatus, Enum.Custom.ExecuteStatusEnum.ExecuteFail)
            .Set(t => t.Msg, message));
        }

        /// <summary>
        /// 订单受理
        /// </summary>
        /// <param name="work"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public JobResponse OrderAccept(UnitOfWork work, long orderID)
        {

            var result = new JobResponse();
            var historyBusiness = new OrderHistoryService();
            historyBusiness.AddOld(orderID);
            var order = work.OrderRep.Get(orderID);
            if (order == null)
            {
                result.Message = "订单不存在";
                result.Code = -1;
                return result;
            }
            if (order.OrderStatus == OrderStatus.Accepted)
            {
                result.Message = "订单已受理";
                result.Code = 1;
                return result;
            }
            if (order.OrderStatus != OrderStatus.Payed)
            {
                result.Message = "订单状态异常,现状态:" + order.OrderStatus.GetDescription();
                result.Code = 1;
                return result;
            }
            if (order.IsRefunding)
            {
                result.Message = "订单存在未完成中的退款单";
                result.Code = -1;
                return result;
            }
            if (order.IsAllRefund)
            {
                result.Message = "该笔订单已经全部退款完成";
                result.Code = 1;
                return result;
            }
            #region 拼团
            var res = CheckGroupOrder(order);
            if (res.Code != 1)
            {
                return res;
            }
            #endregion

            order.OrderStatus = OrderStatus.Accepted;

            order.UpdateTime = DateTime.Now;
            order.UpdatorID = 0;
            order.Updator = "task任务";
            work.OrderRep.OrderAccept(order, OrderStatus.Accepted);


            //如果是自提 保存自提订单的自提信息
            if (order.DeliverType == DeliverType.StorePickup)
            {
                var orderDetails = work.OrderDetailRep.GetList(o => o.OrderID == order.ID && o.Quantity - o.BackQuantity != 0 && o.OrderMode == OrderMode.Order);
                SaveOrderDetailPickUp(order, orderDetails.ToList(), 0, "task任务");
            }
            work.Save();
            historyBusiness.AddNew();
            historyBusiness.AddOneOrderHistory(order.ID, 0, "task任务", "猫酷订单受理", OrderOperateType.Order_Accept);

            #region 自提订单 开启备货后 需要给C端用户推送消息
            if (order.DeliverType == DeliverType.StorePickup && order.IsOpenStockUp)
            {
                AddClientMessageTask(order);
            }
            #endregion

            #region 昂捷自提订单 受理后 确认出库
            AddRMISInOutStoreTask(order);
            #endregion

            #region 非自提订单受理推送消息
            if (order.DeliverType != DeliverType.StorePickup)
            {
                AddTaskForOrderAccept(order);
            }
            #endregion
            return result;
        }


        /// <summary>
        /// 拼团订单只有在拼团成功的时候才可以核销或受理备货申请退款
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public JobResponse CheckGroupOrder(Order order)
        {
            var result = new JobResponse();
            if (order.OrderType != OrderType.Group)
            {
                return result;
            }
            var groupJoinItem = groupJoinRep.Get(o => o.OrderNo == order.OrderNo);
            if (groupJoinItem == null)
            {
                result.Code = -1;
                result.Message = "该订单是拼团订单，该单信息有误";
                return result;
            }
            if (groupJoinItem.JoinStatus != JoinStatus.Success)
            {
                result.Code = -1;
                result.Message = "该订单是拼团订单，该单入团失败";
                return result;
            }
            var gOrder = groupOrderRep.Get(o => o.GroupOrderNo == groupJoinItem.GroupOrderNo);
            if (gOrder == null)
            {
                result.Code = -1;
                result.Message = "该订单是拼团订单，该单信息有误";
                return result;
            }
            string str = string.Empty;
            switch (gOrder.GroupOrderStatus)
            {
                case GroupOrderStatus.None:
                    str = "该订单是拼团订单，该单信息有误";
                    break;
                case GroupOrderStatus.Success:
                    str = string.Empty;
                    break;
                case GroupOrderStatus.Request:
                    str = "该订单是拼团订单，该单未开团";
                    break;
                case GroupOrderStatus.OnGrouping:
                    str = "该订单是拼团订单，该单正在拼团中";
                    break;
                case GroupOrderStatus.Failed:
                    str = "该订单是拼团订单，该单拼团失败";
                    break;
                case GroupOrderStatus.SystemClose:
                    str = "该订单是拼团订单，该单系统已关闭";
                    break;
                default:
                    str = string.Empty;
                    break;
            }
            if (!string.IsNullOrEmpty(str))
            {
                result.Code = -1;
                result.Message = str;
                return result;
            }

            return result;
        }


        private void SaveOrderDetailPickUp(Order order, IEnumerable<OrderDetail> orderDetails, long uid, string userName)
        {
            //去除退款明细
            var productIds = orderDetails.Select(o => o.ProductID).ToList();
            var pickUpConfigs = GetProductPickUpConfigList(productIds);
            //如果没有自提配置也需要保存自提明细 只是永远不会过期
            //if (pickUpConfigs == null || pickUpConfigs.Count == 0)
            //{
            //    return;
            //}
            var orderIDs = orderDetails.Select(o => o.OrderID).Distinct().ToList();
            var orderDetailIDs = orderDetails.Select(o => o.ID).Distinct().ToList();
            List<OrderDetailPickUp> orderDetailPickUps = orderDetailPickUpRep.GetList(o => orderDetailIDs.Contains(o.OrderDetailID) && orderIDs.Contains(o.OrderID));
            var list = new List<OrderDetailPickUp>();
            var coupon = deliveryCouponRep.Get(o => o.OrderID == orderDetails.FirstOrDefault().OrderID) ?? new DeliveryCoupon();

            DateTime? TimeExp = null;
            var prePickUpRecords = orderPrePickUpRecordRep.GetRecords(order.MallID, order.OrderTradeID);
            var ids = pickUpConfigs.Select(x => x.StorePickUpConfigID).Distinct().ToList();
            if (prePickUpRecords.Count > 0)
            {
                ids.AddRange(prePickUpRecords.Select(x => x.PickUpAddrID).ToList());
            }
            var shopPickUps = StorePickUpConfigService.GetInstance.GetListByIds(ids);

            foreach (var item in orderDetails)
            {
                #region 如果已经存在自提明细 不在保存（主要是备货按钮开启关闭切换 导致）
                OrderDetailPickUp orderDetailPickUp = orderDetailPickUps.FirstOrDefault(o => o.OrderID == item.OrderID && o.OrderDetailID == item.ID);
                //虽然有明细但是不一定 设置了自提过期时间等信息
                if (orderDetailPickUp != null && orderDetailPickUp.Time > 0)
                {
                    continue;
                }
                #endregion

                //备货之前已经全部退款后 不生成 自提明细
                if (item.Quantity == item.BackQuantity)
                {
                    continue;
                }
                TimeExp = null;
                var config = pickUpConfigs.FirstOrDefault(o => o.ProductID == item.ProductID) ?? new ProductPickUpConfig();
                if (config.Time != 0 && config.StorePickUpConfigID != 0 && config.TimeType != PickUpTimeType.FixedInterval)
                {
                    TimeExp = config.TimeType == PickUpTimeType.Day ? DateTime.Now.AddDays(config.Time) : DateTime.Now.AddHours(config.Time);
                }
                var pickUpStartDate = config.TimeType != PickUpTimeType.FixedInterval ? DateTime.Now : config.BeginTime.Value;
                var pickUpExpire = config.TimeType != PickUpTimeType.FixedInterval ? TimeExp : config.EndTime.Value;
                TimeSpan? preStartTime = null;
                TimeSpan? preEndTime = null;
                DateTime? prePickUpDate = null;
                long storePickUpConfigID = config.StorePickUpConfigID;
                if (config.TimeType == PickUpTimeType.PreBookHour || config.TimeType == PickUpTimeType.PreBookDay)
                {
                    var prePickUpModel = prePickUpRecords.FirstOrDefault(x => x.ProductID == item.ProductID);
                    if (prePickUpModel == null) { continue; }
                    //preStartTime = TimeSpan.Parse(prePickUpModel.PickUpStartTime);
                    //preEndTime = TimeSpan.Parse(prePickUpModel.PickUpEndTime);
                    //prePickUpDate = DateTime.Now.AddDays(prePickUpModel.PickUpDay);
                    pickUpStartDate = DateTime.Now;
                    //pickUpExpire = prePickUpDate.Value.Date + preEndTime.Value;
                    //pickUpExpire = config.TimeType == PickUpTimeType.PreBookHour ? pickUpExpire.Value.AddHours(config.Time) : pickUpExpire.Value.AddDays(config.Time);
                    storePickUpConfigID = prePickUpModel.PickUpAddrID;
                }
                if (orderDetailPickUp != null)
                {
                    orderDetailPickUpRep.UpdateOne(x => x.ID == orderDetailPickUp.ID, x => x
                     .Set(t => t.Time, config.Time)
                     .Set(t => t.TimeType, config.TimeType)
                     .Set(t => t.StorePickUpConfigID, storePickUpConfigID)
                     .Set(t => t.OverDueType, config.OverDueType)
                     .Set(t => t.PickUpExpire, pickUpExpire)
                     .Set(t => t.PickUpStartDate, pickUpStartDate)
                     .Set(t => t.PrePickUpDate, prePickUpDate)
                     .Set(t => t.PrePickUpStart, preStartTime)
                     .Set(t => t.PrePickUpEnd, preEndTime)
                     .Set(t => t.UpdateTime, DateTime.Now)
                     .Set(t => t.Updator, userName)
                     .Set(t => t.UpdatorID, uid));
                }
                else
                {
                    var shopPickUp = shopPickUps.FirstOrDefault(x => x.ID == config.StorePickUpConfigID) ?? new StorePickUpConfigBModel();
                    list.Add(new OrderDetailPickUp
                    {
                        ProductID = item.ProductID,
                        CreateTime = DateTime.Now,
                        Creator = userName,
                        CreatorID = uid,
                        MallID = item.MallID,
                        OrderDetailID = item.ID,
                        OrderID = item.OrderID,
                        OverDueType = config.OverDueType,
                        PickUpStartDate = pickUpStartDate,
                        PickUpStatus = PickUpStatusEnum.UnUse,
                        PropertyValueIds = item.PropertyValueIds,
                        Quantity = item.Quantity - item.BackQuantity,
                        ShopID = item.ShopID,
                        StorePickUpConfigID = storePickUpConfigID,
                        Time = config.Time,
                        TimeType = config.TimeType,
                        UpdateTime = DateTime.Now,
                        Updator = userName,
                        UpdatorID = uid,
                        DeliveryCouponID = coupon.ID,
                        PickUpExpire = pickUpExpire,
                        PrePickUpDate = prePickUpDate,
                        PrePickUpStart = preStartTime,
                        PrePickUpEnd = preEndTime,
                        ProvinceID = shopPickUp.PID,
                        ProvinceName = shopPickUp.PText,
                        CityID = shopPickUp.CID,
                        CityName = shopPickUp.CText,
                        DistrictID = shopPickUp.AID,
                        DistrictName = shopPickUp.AText,
                        Address = shopPickUp.Address
                    });
                }
            }
            if (list.Count > 0)
            {
                orderDetailPickUpRep.InsertBatch(list);
                //若是自提一定有过期时间
                //添加自提提醒任务
                AddMsgTask(order);

            }
        }


        public List<ProductPickUpConfig> GetProductPickUpConfigList(List<long> productIds)
        {
            return productPickUpConfigRep.GetList(o => productIds.Contains(o.ProductID) && o.Status == Status.Normal);
        }

        /// <summary>
        /// 添加任务数据
        /// </summary>
        /// <param name="order"></param>
        public void AddMsgTask(Order order)
        {
            if (order == null)
            {
                return;
            }
            ClientPickUpRemindMsgTask task = new ClientPickUpRemindMsgTask();
            task.MallID = order.MallID;
            task.OrderID = order.ID;
            task.OrderNO = order.OrderNo;
            task.UserID = order.UID;
            msgTaskRep.Insert(task);
        }

        /// <summary>
        /// 单个添加
        /// </summary>
        /// <param name="order"></param>
        public void AddClientMessageTask(Order order)
        {
            if (order == null)
            {
                return;
            }
            var task = GeModel(order);
            clientMessageTaskRep.Insert(task);
        }

        /// <summary>
        /// 拼接task数据
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private ClientMessageTask GeModel(Order order)
        {
            var task = new ClientMessageTask();
            var json = new PickUpOrderMessageMv { OrderNo = order.OrderNo };
            task.MallID = order.MallID;
            task.ClientMessageType = Enum.ClientMessageType.PickUpOrder;
            task.JsonStr = JsonConvert.SerializeObject(json);
            return task;
        }

        /// <summary>
        /// 昂捷添加出库入库任务
        /// </summary>
        /// <param name="order"></param>
        public void AddRMISInOutStoreTask(Order order)
        {
            if (order.DeliverType == DeliverType.StorePickup && order.ProductSource3TP == ProductSource3TP.RMIS)
            {
                //昂捷入库任务
                rmisInOutStoreTaskRep.Insert(new RMISInOutStoreTask()
                {
                    MallID = order.MallID,
                    OrderID = order.ID,
                    OrderNo = order.OrderNo,
                    ExecuteTime = DateTime.Now.AddMinutes(2),//2分钟后执行 
                    Creator = "task任务",
                    CreatorID = 0,
                    Updator = "task任务",
                    UpdatorID = 0,
                });
            }
        }

        public void AddTaskForOrderAccept(Order order)
        {
            if (order == null)
            {
                return;
            }
            var task = new ClientMessageTask();
            var json = new OrderAcceptMessageMv { OrderID = order.ID, Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") };
            task.MallID = order.MallID;
            task.ClientMessageType = Enum.ClientMessageType.OrderAccept;
            task.JsonStr = JsonConvert.SerializeObject(json);
            clientMessageTaskRep.Insert(task);
        }
    }
}
