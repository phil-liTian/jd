using MongoDB.Driver;

//using MongoDB.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General;
//using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using System.Net;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Model.GIS;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Web.Util;
using ShoppingMall.Inventory.Helper;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using Mc.CouponCenter.Enum;
using ShoppingMall.Entity.Task;
using ShoppingMall.ContractModel.Message;
using Newtonsoft.Json;
using ShoppingMall.Task.OrderService.Service;
using ShoppingMall.Task.OrderService.Model;
using Mc.HF.ContractModels;
using ShoppingMall.Enum.PutInProduct;
using ShoppingMall.ContractModel.PutInProduct;
using ShoppingMall.ContractModel;

namespace ShoppingMall.Task.OrderService.Group
{
    public class GroupOrderService
    {
        #region GetInstance
        private static Lazy<GroupOrderService> _instance = new Lazy<GroupOrderService>(() => new GroupOrderService());
        public static GroupOrderService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        /// <summary>
        /// 每条任务最多处理次数
        /// </summary>
        private static int ExcuteCount = 3;

        /// <summary>
        /// 每次处理的任务条数
        /// </summary>
        static int _pageSize = 10;

        #region 仓储

        /// <summary>
        /// 拼团活动仓储
        /// </summary>
        static GroupActivityRepository gActivityRep => RepositoryContainer.Resolve<GroupActivityRepository>();

        /// <summary>
        /// 拼团订单仓储
        /// </summary>
        static GroupOrderRepository gOrderRep => ShoppingMall.Repository.RepositoryContainer.Resolve<GroupOrderRepository>();

        /// <summary>
        /// 拼团参与者仓储
        /// </summary>
        static GroupJoinRepository gJoinRep => ShoppingMall.Repository.RepositoryContainer.Resolve<GroupJoinRepository>();

        /// <summary>
        /// 拼团完成任务仓储
        /// </summary>
        static GroupOrderCompleteTaskRepository gTaskRep => ShoppingMall.Repository.RepositoryContainer.Resolve<GroupOrderCompleteTaskRepository>();

        /// <summary>
        /// 自提订单明细
        /// </summary>
        static OrderDetailPickUpRepository orderDetailPickUpRep => RepositoryContainer.Resolve<OrderDetailPickUpRepository>();

        /// <summary>
        /// 提货券
        /// </summary>
        static DeliveryCouponRepository deliveryCouponRep => RepositoryContainer.Resolve<DeliveryCouponRepository>();
        /// <summary>
        /// 商品自提点配置
        /// </summary>
        static ProductPickUpConfigRepository productPickUpConfigRep => RepositoryContainer.Resolve<ProductPickUpConfigRepository>();

        /// <summary>
        /// 客户端消息任务
        /// </summary>
        static ClientMessageTaskRepository clientMessageTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<ClientMessageTaskRepository>();

        /// <summary>
        /// 提货提醒任务
        /// </summary>
        static ClientPickUpRemindMsgTaskRepository clientPickUpRemindMsgTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<ClientPickUpRemindMsgTaskRepository>();

        /// <summary>
        /// 订单发券任务
        /// </summary>
        static SendCouponTaskRepository sendCouponTaskRepo => RepositoryContainer.Resolve<SendCouponTaskRepository>();

        /// <summary>
        /// 订单用户选择 预约相关数据记录
        /// </summary>
        private OrderPrePickUpRecordRepository orderPrePickUpRecordRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderPrePickUpRecordRepository>();

        /// <summary>
        /// 第三方订单生成任务
        /// </summary>
        private ThirdPartyOrderBuyTaskRepository thirdPartyOrderBuyTaskRep => RepositoryContainer.Resolve<ThirdPartyOrderBuyTaskRepository>();

        /// <summary>
        /// 拼团商品
        /// </summary>
        private GroupItemsRepository groupItemsRep => RepositoryContainer.Resolve<GroupItemsRepository>();
        #endregion

        /// <summary>
        /// 扫描获取已经完结的拼团订单，并生成对应状态的拼团订单完成任务表
        /// </summary>
        public void AutoScanGroupOrder()
        {
            DateTime now = DateTime.Now;

            //获取当前待完成的拼团订单
            var gOrders = GetCompleteGOrder(now, _pageSize);
            if (gOrders == null || gOrders.Count <= 0)
            {
                return;
            }

            //获取到当前的拼团活动
            var gaIDs = gOrders.Select(x => x.GAID).Distinct().ToList();

            var gActivities = gActivityRep.GetList(x => gaIDs.Contains(x.ID));

            //获取当前的参与信息
            var gOrderNos = gOrders.Select(x => x.GroupOrderNo).Distinct().ToList();
            var gJoinList = gJoinRep.GetList(x => gOrderNos.Contains(x.GroupOrderNo), readPreference: ReadPreference.PrimaryPreferred);
            var gJoinDic = gJoinList.GroupBy(x => x.GroupOrderNo).ToDictionary(x => x.Key);
            List<GroupOrderCompleteTask> taskList = new List<GroupOrderCompleteTask>();
            #region 基础数据
            List<string> orderNoList = gJoinList.Where(o => o.JoinStatus == JoinStatus.Success).Select(o => o.OrderNo).ToList();
            var orderDetailList = new List<OrderDetail>();//用于自提明细生成
            var orderDetailListCoupon = new List<OrderDetail>();//用于拼团后发券，需要优化，因为时间紧急，暂不做优化
            var orderList = new List<Order>();
            using (EFContext context = new EFContext())
            {
                var query = from a in context.Orders
                            join b in context.OrderDetails on a.ID equals b.OrderID
                            where a.DeliverType == DeliverType.StorePickup && orderNoList.Contains(a.OrderNo)
                            select b;
                orderDetailList = query.ToList();
                orderList = context.Orders.Where(o => orderNoList.Contains(o.OrderNo)).ToList();
                orderDetailListCoupon = context.OrderDetails.Where(x => x.ProductPrepaidType == ProductPrepaidType.Coupon && orderNoList.Contains(x.OrderNo)).ToList();

            }
            var productIds = orderDetailList.Select(o => o.ProductID).ToList();
            var productPickUpConfigs = productPickUpConfigRep.GetList(o => productIds.Contains(o.ProductID) && o.Status == Mallcoo.Lib.Enum.Status.Normal);
            var coupons = deliveryCouponRep.GetList(o => orderNoList.Contains(o.OrderNo));
            var orderDetailIDs = orderDetailList.Select(o => o.ID).ToList();
            var orderIDs = orderDetailList.Select(o => o.OrderID).Distinct().ToList();
            List<OrderDetailPickUp> orderDetailPickUps = orderDetailPickUpRep.GetList(o => orderDetailIDs.Contains(o.OrderDetailID) && orderIDs.Contains(o.OrderID));
            #endregion

            List<Order> successOrderList = new List<Order>();

            foreach (var gOrder in gOrders)
            {
                var _currentGA = gActivities.FirstOrDefault(x => x.ID == gOrder.GAID);
                if (_currentGA == null)//一般不会出现 活动任务一定存在
                    continue;

                var _Joins = gJoinDic[gOrder.GroupOrderNo].FirstOrDefault(x => x.JoinStatus == JoinStatus.UnPay);
                if (_Joins != null)
                {
                    continue;//存在未支付状态的拼团参与信息，需要等待它支付处理结束
                }

                //计算拼团订单的订单状态以及成团类型
                GetGroupGroupOrder(_currentGA, gOrder);

                //拼团成功 暂时不需要任务处理，只处理拼团失败的数据
                if (gOrder.GroupOrderStatus != GroupOrderStatus.Success)
                {
                    GroupOrderCompleteTask task = new GroupOrderCompleteTask()
                    {
                        GroupOrderNo = gOrder.GroupOrderNo,
                        GroupOrderStatus = gOrder.GroupOrderStatus
                    };
                    taskList.Add(task);

                }
                else
                {
                    //拼团参与集合
                    var gJoins = gJoinDic[gOrder.GroupOrderNo];
                    //若参加任务不等订单记录参与数量，则需要等待gJoin创建完成(下单时，先减库存，再创建Join,会有创建Join不及时的问题)
                    if (gJoins.Count(x => x.JoinStatus == JoinStatus.Success) != gOrder.Size - gOrder.RemainCount)
                    {
                        continue;
                    }
                    //添加机器人
                    JoinRobot(gOrder);
                    //参与成功的原始订单号
                    var orderNos = gJoins.Where(o => o.JoinStatus == JoinStatus.Success).Select(o => o.OrderNo).ToList();
                    //参与成功对应的原始订单明细
                    var orderDetails = orderDetailList.Where(x => orderNos.Contains(x.OrderNo)).ToList();
                    //自提订单添加自提明细
                    OrderPickUpDetail(orderDetails, productPickUpConfigs, coupons, orderDetailPickUps);

                    #region 电子券拼团成功后，需要生成发券任务

                    Dictionary<long, List<long>> sendCouponTaskDataDic = new Dictionary<long, List<long>>();
                    var orderDetailsCoupon = orderDetailListCoupon.Where(x => orderNos.Contains(x.OrderNo)).ToList();
                    foreach (var orderDetail in orderDetailsCoupon)
                    {
                        if (orderDetail.ProductPrepaidType == ProductPrepaidType.Coupon)
                        {
                            if (sendCouponTaskDataDic.ContainsKey(orderDetail.OrderID) == false)
                            {
                                sendCouponTaskDataDic.Add(orderDetail.OrderID, new List<long>() { orderDetail.ProductID });
                            }
                            else
                            {
                                sendCouponTaskDataDic[orderDetail.OrderID].Add(orderDetail.ProductID);
                            }
                        }
                    }
                    List<SendCouponTask> sendCouponTaskList = new List<SendCouponTask>();
                    foreach (var sendCouponTaskData in sendCouponTaskDataDic)
                    {
                        sendCouponTaskList.Add(new SendCouponTask()
                        {
                            OrderID = sendCouponTaskData.Key,
                            PIDList = sendCouponTaskData.Value
                        });
                    }
                    if (sendCouponTaskList.Count > 0)
                    {
                        sendCouponTaskRepo.InsertBatch(sendCouponTaskList);
                    }

                    #endregion

                    // 通联商品 添加相关任务
                    var orders = orderList.Where(x => orderNos.Contains(x.OrderNo) && x.ProductSource3TP == ProductSource3TP.AllinPay).ToList();
                    successOrderList.AddRange(orders);
                }
                //推送消息给用户
                CreateClientMessageTask(gOrder);

                //更新拼团订单状态为：拼团成功 或 拼团失败 、更新成团类型，以及 
                gOrderRep.FindOneAndUpdate(x => x.ID == gOrder.ID, u => u
                        .Set(x => x.GroupOrderStatus, gOrder.GroupOrderStatus)
                        .Set(x => x.CompleteType, gOrder.CompleteType)
                        .Set(x => x.UpdateTime, DateTime.Now)
                        .Set(x => x.IfMessageSent, true));

            }

            //通联商品添加任务
            SaveThirdOrderBuyTask(successOrderList);

            if (taskList.Count > 0)
            {
                gTaskRep.InsertBatch(taskList);
            }

        }

        /// <summary>
        /// 添加第三方订单生成任务
        /// </summary>
        /// <param name="successOrderList"></param>
        private void SaveThirdOrderBuyTask(List<Order> successOrderList)
        {
            if (successOrderList.Count == 0)
            {
                return;
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                foreach (var order in successOrderList)
                {
                    thirdPartyOrderBuyTaskRep.AddTask(order.ID, order.OrderNo, order.OrderType, order.ProductSource3TP, order.MallID, order.ShopID);
                    work.OrderRep.UpdateOrder(order.ID, OrderStatus.Accepted, order.ThirdPartyOrderStatus, "拼团成功任务");
                }
                work.Save();
            }
        }

        /// <summary>
        /// 根据GroupOrderCompleteTask的GroupOrderStatus的状态，自动完成或自动退款参与该拼团的订单
        /// </summary>
        public void AutoCompleteGroupOrder()
        {
            var taskList = gTaskRep.GetList(filterExp: x => x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ExcuteCount < ExcuteCount, limit: _pageSize);
            if (taskList == null || taskList.Count == 0)
            {
                return;
            }

            #region 获取基础数据
            var failTasks = taskList.Where(o => o.FailOrders != null && o.FailOrders.Count > 0).ToList();
            var failGOrderNos = failTasks.Select(o => o.GroupOrderNo).ToList();

            var groupOrderNos = taskList.Where(o => o.FailOrders == null || o.FailOrders.Count == 0).Select(o => o.GroupOrderNo).ToList();
            //过滤存在机器人的情况
            var gJoinsList = gJoinRep.GetList(x => (groupOrderNos.Contains(x.GroupOrderNo) || failGOrderNos.Contains(x.GroupOrderNo)) && x.JoinStatus == JoinStatus.Success && x.JoinType != JoinType.Robot);
            var orderNos = gJoinsList.Where(o => !failGOrderNos.Contains(o.GroupOrderNo)).Select(o => o.OrderNo).ToList();
            orderNos.AddRange(failTasks.SelectMany(o => o.FailOrders).Select(o => o.OrderNo).ToList());
            var orderDetails = new List<OrderDetail>();
            using (var context = new EFContext())
            {
                orderDetails = context.OrderDetails.Where(x => x.OrderMode == OrderMode.Order && orderNos.Contains(x.OrderNo)).ToList();
            }
            #endregion
            foreach (var task in taskList)
            {
                //暂时只处理失败的情况
                if (task.GroupOrderStatus != GroupOrderStatus.Failed)
                {
                    continue;
                }

                var gJoins = gJoinsList.Where(x => x.GroupOrderNo == task.GroupOrderNo).ToList();
                if (gJoins == null || gJoins.Count <= 0)
                {
                    TaskFail(task.ID, "未找到参与订单信息");
                    continue;
                }
                var _orderNos = gJoins.Where(o => o.JoinStatus == JoinStatus.Success).Select(o => o.OrderNo).ToList();
                var _orderDetails = orderDetails.Where(o => _orderNos.Contains(o.OrderNo)).ToList();

                //自动退款
                var isExecuted = AutoRefund(_orderDetails, task);
                if (isExecuted)
                {
                    TaskSuccess(task.ID, "任务执行成功");
                }
                else
                {
                    TaskFail(task, "任务失败，等待再次执行");
                }


            }
        }

        /// <summary>
        /// 获取已经完成的拼团订单
        /// 1.  当前为拼单中GroupOrderStatus为OnGrouping
        /// 2.  当前拼团订单已经过期 或 拼团人数已足够 RemainCount==0
        /// </summary>
        /// <param name="page"></param>
        /// <returns></returns>
        private List<GroupOrder> GetCompleteGOrder(DateTime now, int page)
        {
            var gOrders = gOrderRep.GetList(x => x.GroupOrderStatus == GroupOrderStatus.OnGrouping && (x.EndTime <= now.ToUniversalTime() || x.RemainCount == 0)
            && x.Status == Mallcoo.Lib.Enum.Status.Normal);

            return gOrders;
        }

        /// <summary>
        /// 获取拼团的订单状态和成团方式
        /// </summary>
        /// <param name="groupActivity"></param>
        /// <param name="groupOrder"></param>
        private void GetGroupGroupOrder(GroupActivity groupActivity, GroupOrder groupOrder)
        {

            if (groupOrder.RemainCount == 0)
            {
                groupOrder.GroupOrderStatus = GroupOrderStatus.Success;
                groupOrder.CompleteType = CompleteType.FullComplete;
                // 如果是自提的订单需要添加自提明细
                return;
            }

            if (groupActivity.IsAutoFull && (groupActivity.AutoGroupType == AutoGroupType.AllGroup || (groupOrder.Size - groupOrder.RemainCount) >= groupActivity.AutoNumber))
            {
                groupOrder.GroupOrderStatus = GroupOrderStatus.Success;
                groupOrder.CompleteType = CompleteType.ExpiredComplete;
                // 如果是自提的订单需要添加自提明细
                return;
            }
            groupOrder.GroupOrderStatus = GroupOrderStatus.Failed;
            groupOrder.CompleteType = CompleteType.ExpiredRefun;
        }

        /// <summary>
        /// 批量自动退款任务
        /// </summary>
        /// <param name="orderDetails"></param>
        /// <param name="task"></param>
        private bool AutoRefund(List<OrderDetail> orderDetails, GroupOrderCompleteTask task)
        {
            var request = new AutoRefundRequest();
            var failOrders = new List<GroupTaskFailOrder>();
            foreach (var item in orderDetails)
            {
                request = (new AutoRefundRequest()
                {
                    MallID = item.MallID,
                    ShopID = item.ShopID,
                    UID = item.UID,
                    UName = "拼团逾期,系统自动退款",
                    OrderID = item.OrderID,
                    OrderDetailID = item.ID,
                    BackQuantity = (int)item.Quantity,
                    ReturnNote = "",
                    ReturnReason = "拼团逾期，系统自动退款",
                    IsForce = true,
                    Timestamp = DateTime.UtcNow.ToString(),
                });
                request.Sign = SignAndValidateHelper.SignRequest(request, "shoppingmall");
                try
                {
                    var result = ShoppingMall.Service.Client.APIClient.GetInstance.AutoRefundSigned(request);
                    if (result.Code != 1)
                    {
                        var orderDetail = orderDetails.FirstOrDefault(o => o.OrderID == item.OrderID && o.ID == item.ID);
                        failOrders.Add(new GroupTaskFailOrder
                        {
                            OrderNo = orderDetail.OrderNo
                        });
                    }
                }
                catch (Exception e)
                {
                    var orderDetail = orderDetails.FirstOrDefault(o => o.OrderID == item.OrderID && o.ID == item.ID);
                    failOrders.Add(new GroupTaskFailOrder
                    {
                        OrderNo = orderDetail.OrderNo
                    });
                }

            }

            if (failOrders.Count == 0)
                return true;
            else
            {
                task.FailOrders = failOrders;
                return false;
            }

        }

        /// <summary>
        /// 成功处理
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        private void TaskSuccess(string id, string msg)
        {
            gTaskRep.UpdateOne(x => x.ID == id, GroupOrderCompleteTaskRepository.Update.Set(x => x.Message, msg).
                Set(x => x.IsProcess, true).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Status, Mallcoo.Lib.Enum.Status.Deleted).Inc(x => x.ExcuteCount, 1));

        }

        /// <summary>
        /// 失败处理
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        private void TaskFail(string id, string msg)
        {
            gTaskRep.UpdateOne(x => x.ID == id, GroupOrderCompleteTaskRepository.Update.Set(x => x.Message, msg).
                Set(x => x.UpdateTime, DateTime.Now).Inc(x => x.ExcuteCount, 1));
        }
        /// <summary>
        /// 失败处理 保存FailOrders
        /// </summary>
        /// <param name="task"></param>
        /// <param name="msg"></param>
        private void TaskFail(GroupOrderCompleteTask task, string msg)
        {
            gTaskRep.UpdateOne(x => x.ID == task.ID, GroupOrderCompleteTaskRepository.Update.Set(x => x.Message, msg).
                Set(x => x.UpdateTime, DateTime.Now).Set(x => x.FailOrders, task.FailOrders).Inc(x => x.ExcuteCount, 1));
        }

        /// <summary>
        /// 拼团订单成功时需要添加自提明细
        /// </summary>
        /// <param name="groupOrder"></param>
        private void OrderPickUpDetail(List<OrderDetail> orderDetails, List<ProductPickUpConfig> productPickUpConfigs, List<DeliveryCoupon> coupons, List<OrderDetailPickUp> orderDetailPickUps)
        {
            if (orderDetails == null || orderDetails.Count == 0)
            {
                return;
            }
            var productIds = orderDetails.Select(o => o.ProductID);
            var pickUpConfigs = productPickUpConfigs.Where(o => productIds.Contains(o.ProductID) && o.Status == Mallcoo.Lib.Enum.Status.Normal);
            var orderIDs = orderDetails.Select(o => o.OrderID).Distinct().ToList();
            var orderDetailIDs = orderDetails.Select(o => o.ID).Distinct().ToList();

            var coupon = coupons.FirstOrDefault(o => o.OrderID == orderDetails.FirstOrDefault().OrderID) ?? new DeliveryCoupon();
            var list = new List<OrderDetailPickUp>();
            var prePickUpRecords = orderPrePickUpRecordRep.GetRecords(orderDetails.FirstOrDefault().MallID, orderDetails.FirstOrDefault().OrderTradeID);

            var ids = productPickUpConfigs.Select(x => x.StorePickUpConfigID).Distinct().ToList();
            var shopPickUps = StorePickUpConfigService.GetInstance.GetListByIds(ids);

            foreach (var item in orderDetails)
            {
                DateTime? TimeExp = null;
                #region 如果已经存在自提明细 不保存（主要是备货按钮开启关闭切换 导致）
                OrderDetailPickUp orderDetailPickUp = orderDetailPickUps.FirstOrDefault(o => o.OrderID == item.OrderID && o.OrderDetailID == item.ID);
                if (orderDetailPickUp != null)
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
                    preStartTime = TimeSpan.Parse(prePickUpModel.PickUpStartTime);
                    preEndTime = TimeSpan.Parse(prePickUpModel.PickUpEndTime);
                    prePickUpDate = DateTime.Now.AddDays(prePickUpModel.PickUpDay);
                    pickUpStartDate = DateTime.Now;
                    pickUpExpire = prePickUpDate.Value.Date + preEndTime.Value;
                    pickUpExpire = config.TimeType == PickUpTimeType.PreBookHour ? pickUpExpire.Value.AddHours(config.Time) : pickUpExpire.Value.AddDays(config.Time);
                    storePickUpConfigID = prePickUpModel.PickUpAddrID;
                }
                var shopPickUp = shopPickUps.FirstOrDefault(x => x.ID == config.StorePickUpConfigID) ?? new StorePickUpConfigBModel();

                list.Add(new OrderDetailPickUp
                {
                    ProductID = item.ProductID,
                    CreateTime = DateTime.Now,
                    Creator = item.Updator,
                    CreatorID = item.UpdatorID,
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
                    Updator = item.Updator,
                    UpdatorID = item.UpdatorID,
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
            if (list.Count > 0)
            {
                orderDetailPickUpRep.InsertBatch(list);

                //查找是否有自提过期时间 
                var orderIds = list.Where(o => o.Time > 0).Select(o => o.OrderID).Distinct().ToList();
                var orderDetailList = orderDetails.Where(o => orderIds.Contains(o.OrderID)).ToList();
                //添加消息提醒任务
                AddPickUpRemindTask(orderDetailList);
            }

        }

        /// <summary>
        /// 添加机器人
        /// </summary>
        /// <param name="gOrder"></param>
        private void JoinRobot(GroupOrder gOrder)
        {
            //拼团人数足够不需要加机器人
            if (gOrder.RemainCount == 0)
            {
                return;
            }

            long robot = gOrder.RemainCount;
            var joinList = new List<GroupJoin>();
            while (robot > 0)
            {
                joinList.Add(new GroupJoin
                {
                    Avator = WebConfig.GroupRobotHeadImg,
                    GAID = gOrder.GAID,
                    GroupOrderNo = gOrder.GroupOrderNo,
                    JoinStatus = JoinStatus.Success,
                    JoinType = JoinType.Robot,
                    OrderNo = "",
                    OrderTradeID = 0,
                    UID = 0,
                    UName = "机器人"
                });
                --robot;
            }
            gJoinRep.InsertBatch(joinList);
        }

        /// <summary>
        /// 创建消息推送任务
        /// </summary>
        /// <param name="gOrder"></param>
        private void CreateClientMessageTask(GroupOrder gOrder)
        {
            if (gOrder == null || gOrder.IfMessageSent)
            {
                return;
            }
            var task = new ClientMessageTask();
            var json = new GroupMessageMv { GOrderID = gOrder.ID };
            task.MallID = gOrder.MallID;
            task.ClientMessageType = gOrder.GroupOrderStatus == GroupOrderStatus.Success ? Enum.ClientMessageType.GroupSuccess : Enum.ClientMessageType.GroupFail;
            task.JsonStr = JsonConvert.SerializeObject(json);
            clientMessageTaskRep.Insert(task);
        }

        /// <summary>
        /// 添加提货提醒 消息通知
        /// </summary>
        /// <param name="orderDetails"></param>
        private void AddPickUpRemindTask(List<OrderDetail> orderDetails)
        {
            if (orderDetails.Count == 0)
            {
                return;
            }
            List<ClientPickUpRemindMsgTask> taskList = new List<ClientPickUpRemindMsgTask>();
            foreach (var item in orderDetails)
            {
                //表示已经添加过了
                if (taskList.Where(o => o.OrderID == item.OrderID).Count() == 0)
                {
                    taskList.Add(new ClientPickUpRemindMsgTask
                    {
                        MallID = item.MallID,
                        OrderID = item.OrderID,
                        OrderNO = item.OrderNo,
                        UserID = item.UID
                    });
                }
            }

            if (taskList.Count > 0)
            {
                clientPickUpRemindMsgTaskRep.InsertBatch(taskList);
            }
        }

        /// <summary>
        /// 拼团任务过期 退还库存
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public JobResponse<string> ExpireHandle(int limit)
        {
            List<GroupActivity> list = gActivityRep.GetExpireAct(limit);
            if (list.Count == 0)
            {
                return JobResponse<string>.Ok("暂无可执行任务");
            }
            var gaIds = list.Select(x => x.ID).ToList();
            var groupItems = groupItemsRep.GetList(x => gaIds.Contains(x.GAID));
            string str = "";

            foreach (var group in list)
            {
                try
                {
                    ReturnGroupStock(group, groupItems.Where(x => x.GAID == group.ID).ToList());
                    gActivityRep.UpdateOne(x => x.ID == group.ID, x => x.Set(t => t.IsRelease, true)
                     .Set(t => t.IsOnLine, false)
                     .Set(t => t.UpdateTime, DateTime.Now)
                     .Set(t => t.Updator, "库存自动释放"));
                }
                catch (Exception ex)
                {
                    str += $"{group.ID}:{ex.Message}";
                }
            }
            if (!string.IsNullOrWhiteSpace(str))
            {
                return JobResponse<string>.Ok("执行失败：" + str);
            }
            return JobResponse<string>.Ok("执行成功");
        }

        /// <summary>
        /// 删除退还拼团库存
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="groupActivity"></param>
        /// <param name="groupItem"></param>
        private void ReturnGroupStock(GroupActivity groupActivity, List<GroupItems> groupItem)
        {
            var items = groupItem?.Where(t => t.PutInId != 0).Select(o => o.PutInId).ToList();
            if (items.Count > 0)
            {
                var response = ShoppingMall.Service.Client.APIClient.GetInstance.GetPutInProduct(new GetPutInProductRequest
                {
                    MallId = groupActivity.MallID,
                    PutType = (int)PutTypeEnum.Group,
                    PutInIds = items
                });
                if (response.Code != 1)
                {
                    throw new Exception(response.Message);
                }
                var updItems = new List<UpdateItem>();

                foreach (var item in response.Data.PutInProducts)
                {
                    if (item.StoreOverCount == 0)
                    {
                        continue;
                    }
                    updItems.Add(new UpdateItem
                    {
                        ProductID = item.ProductID,
                        ShopID = item.ShopID,
                        Stock = -item.StoreOverCount,
                        SkuID = item.SkuID,
                        ChildId = item.ChildId
                    });
                }
                var res = SeckillService.GetInstance.PutInProducts(new PutInProductRequest
                {
                    MallID = groupActivity.MallID,
                    PutType = (int)PutTypeEnum.Group,
                    ThirdID = groupActivity.ID + "",
                    ThirdName = groupActivity.Name,
                    OperateTime = groupActivity.UpdateTime,
                    Operater = groupActivity.Updator,
                    OperaterID = groupActivity.CreatorID,
                    AddCollection = null,
                    UpdCollection = updItems,
                    DelCollection = null
                });
                // 库存投放失败
                // 库存投放失败
                if (res.Code != 1)
                {
                    using (var work = new UnitOfWork())
                    {
                        SeckillService.GetInstance.PutInProductError(work, res.Data?.ErrorList);
                    }
                }
            }
        }

    }
}
