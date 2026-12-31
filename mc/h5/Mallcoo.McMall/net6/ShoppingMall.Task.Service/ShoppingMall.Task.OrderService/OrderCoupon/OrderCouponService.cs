using Dop.Api.AfterSaleDetail.Data;
using Mallcoo.Lib.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Consume.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.CouponCenter.Enum;
using Mc.HF.ContractModels;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.PayCenter.Protocol.LaKaLa.Std;
using MongoDB.Driver;
using Newtonsoft.Json;
using Raven.Message.RabbitMQ.Abstract;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General.Invoice;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.Core;
using ShoppingMall.Task.OrderService.Group;
using ShoppingMall.Task.OrderService.Model.Coupon;
using ShoppingMall.Task.OrderService.OrderCoupon;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Task;
using ShoppingMall.Task.Repository.Tiktok;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class OrderCouponService
    {
        #region GetInstance
        private static Lazy<OrderCouponService> _instance = new Lazy<OrderCouponService>(() => new OrderCouponService());
        public static OrderCouponService GetInstance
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
        private static int ExcuteCount = 2;

        /// <summary>
        /// 每次处理的任务条数
        /// </summary>
        static int _pageSize = 20;

        /// <summary>
        /// 是否已订阅
        /// </summary>
        private static bool IsSubscribe = false;

        /// <summary>
        /// 获取消息队列客户端
        /// </summary>
        private static readonly IRabbitClient rabbitClient = MQClient.GetClient();

        #region 仓储

        /// <summary>
        /// 发券任务 仓储
        /// </summary>
        private static SendCouponTaskRepository SendCouponTaskRep => RepositoryContainer.Resolve<SendCouponTaskRepository>();

        /// <summary>
        /// 规格券 仓储
        /// </summary>
        private static SpecCouponRepository SpecCouponRep => RepositoryContainer.Resolve<SpecCouponRepository>();

        /// <summary>
        /// 券订单明细 仓储
        /// </summary>
        private static CouponOrderDetailRepository CouponOrderDetailRep => RepositoryContainer.Resolve<CouponOrderDetailRepository>();

        /// <summary>
        /// 订单券过期自动退款 仓储
        /// </summary>
        private static CouponAutoRefundTaskRepository CouponAutoRefundTaskRep => RepositoryContainer.Resolve<CouponAutoRefundTaskRepository>();

        /// <summary>
        /// 分销订单明细
        /// </summary>
        private static DistributionOrderDetailRepository DisOrderDetailRep => RepositoryContainer.Resolve<DistributionOrderDetailRepository>();

        /// <summary>
        /// 券解冻任务
        /// </summary>
        private static CouponOrderThawTaskRepository couponOrderThawTaskRep => RepositoryContainer.Resolve<CouponOrderThawTaskRepository>();

        private static OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();

        private static XiGuaCouponTaskRepository xiGuaCouponTaskRep => RepositoryContainer.Resolve<XiGuaCouponTaskRepository>();
        private static XiGuaCouponBuyTaskRepository xiGuaCouponBuyTaskRep => RepositoryContainer.Resolve<XiGuaCouponBuyTaskRepository>();

        /// <summary>
        /// 抖音订单相关信息
        /// </summary>
        private static TiktokAppletOrderRepository tiktokAppletOrderRep => RepositoryContainer.Resolve<TiktokAppletOrderRepository>();

        private static InvoiceTaskRepository invoiceTaskRep => RepositoryContainer.Resolve<InvoiceTaskRepository>();


        private ShoppingMallRepository_Redis repository_Redis => RepositoryContainer.Resolve<ShoppingMallRepository_Redis>();


        #endregion

        #region 发券任务相关

        /// <summary>
        /// 发券任务
        /// </summary>
        public void StartSendCoupon()
        {
            var taskList = SendCouponTaskRep.GetTaskList(_pageSize, ExcuteCount);
            if (taskList == null || taskList.Count == 0)
            {
                return;
            }

            //获取订单、订单明细信息
            var orderIdList = taskList.Select(x => x.OrderID).ToList();
            var initData = GetInitData(orderIdList);
            var orderDic = initData.Item1.ToDictionary(x => x.ID);
            var orderDetailDic = initData.Item2.GroupBy(x => x.OrderID).ToDictionary(x => x.Key);

            //更具订单明细上的规格信息获取到相关券绑定数据
            var productIdList = initData.Item2.Select(x => x.ProductID).Distinct().ToList();
            var propertyValueIdList = initData.Item2.Select(x => x.PropertyValueIds).Distinct().ToList();
            var specCouponList = SpecCouponRep.GetList(x => productIdList.Contains(x.ProductID) && propertyValueIdList.Contains(x.PropertyValueIds) && x.Status == Status.Normal);
            foreach (var ct in taskList)
            {
                var order = orderDic[ct.OrderID];
                var isSuccess = true;
                var failMessage = "";
                var CouponOrderDetails = new List<CouponOrderDetail>();//根据订单ID获取所有【发放失败】的券订单明细，如果存在数据，则无需再初始化数据，否则需要初始化数据
                CouponOrderDetails = CouponOrderDetailRep.GetList(x => x.OrderID == ct.OrderID);

                if (CouponOrderDetails.Any() == false)
                {
                    #region CouponOrderDetail数据初始化和拼接

                    #region 基础数据获取和校验

                    if (orderDetailDic.ContainsKey(ct.OrderID) == false)
                    {
                        ct.FailMessage = "未找到有效的电子券订单明细";
                        ct.IsSuccess = false;
                        SendCouponTaskRep.FinishTask(ct);
                        continue;
                    }

                    var orderDetails = orderDetailDic[ct.OrderID];//订单明细

                    #endregion

                    #region  按下单数量生成BusinessID分组生成投放数据

                    foreach (var orderDetail in orderDetails)
                    {
                        //抖音码不需要发券的
                        if (orderDetail.ProductPlatform == ProductPlatformEnum.TiktokCode) { continue; }
                        var specCoupons = specCouponList.Where(x => x.ProductID == orderDetail.ProductID && x.PropertyValueIds == orderDetail.PropertyValueIds).ToList();
                        if (specCoupons == null || specCoupons.Count <= 0)
                        {
                            failMessage = "未找到有效的券绑定数据:" + "订单明细ID：" + orderDetail.ID + "，商品ID：" + orderDetail.ProductID;
                            isSuccess = false;
                            break;
                        }

                        for (int i = 0; i < orderDetail.Quantity; i++)
                        {
                            var busID = order.OrderNo + orderDetail.ID + i.ToString();// 事务ID OrderNo_OrderDetailID_(+1)

                            foreach (var specCoupon in specCoupons)
                            {
                                #region 生成ConponOrderDetail数据

                                var coDetail = new CouponOrderDetail()
                                {
                                    MallID = order.MallID,
                                    ShopID = order.ShopID,
                                    OrderID = order.ID,
                                    OrderDetailID = orderDetail.ID,
                                    ExpireAutoRefund = specCoupon.ExpireAutoRefund,//过期自动退
                                    AnyRefund = specCoupon.AnyRefund,//任意退
                                    PutInID = specCoupon.PutInID,
                                    CVRID = specCoupon.CVRID,
                                    BusinessID = busID,
                                    TraceID = Guid.NewGuid().ToString(),
                                    VCode = "",//发券成功后补充
                                    UserID = order.UID,
                                    UserName = order.UserName,
                                    Mobile = order.Mobile,
                                    CardNo = order.CardNo,
                                    CODetailStatus = CODetailStatus.None,//发券后回写
                                    SendFailMsg = "",//发券失败后需要回写原因
                                    PutInChannelID = specCoupon.PutInChannelID,
                                };
                                CouponOrderDetailRep.Insert(coDetail);
                                CouponOrderDetails.Add(coDetail);

                                #endregion
                            }
                        }
                    }

                    #endregion

                    #endregion
                }

                if (isSuccess == false)
                {
                    ct.FailMessage = failMessage;
                    ct.IsSuccess = isSuccess;
                    SendCouponTaskRep.FinishTask(ct);
                    continue;
                }

                #region 开始发券,分批次发券

                var needSendCODetails = CouponOrderDetails.Where(x => x.CODetailStatus == CODetailStatus.SendFail || x.CODetailStatus == CODetailStatus.None).ToList();
                List<XiGuaCouponTask> xgTaskList = new List<XiGuaCouponTask>();
                List<XiGuaCouponBuyTask> xgBuyTaskList = new List<XiGuaCouponBuyTask>();
                if (needSendCODetails.Count > 0)
                {
                    int batchCount = (needSendCODetails.Count - 1) / 50 + 1;//每次最多发50张券

                    for (int i = 0; i < batchCount; i++)
                    {
                        var batchSendData = needSendCODetails.Skip(i * 50).Take(50).ToList();

                        var userList = new List<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                        foreach (var item in batchSendData)
                        {
                            userList.Add(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo
                            {
                                BussinessID = item.BusinessID,
                                TraceID = item.TraceID,
                                PICMID = item.PutInID,
                                UserID = item.UserID,
                                UserName = item.UserName,
                                CardNo = item.CardNo,
                                Mobile = item.Mobile
                            });
                        }
                        var changeChannel = CouponChangeChannelV2.ShoppingMall;
                        if (needSendCODetails.Exists(x => x.PutInChannelID == DataDict.Coupon_Channel_Tiktok))
                        {
                            changeChannel = CouponChangeChannelV2.ShoppingMall_Tiktok;
                        }
                        var couponResponse = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCouponSync(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam
                        {
                            IsAllSuccess = false,
                            ChangeChannel = changeChannel,
                            ChangePlatform = Mc.Coupon.API.Client.CouponUtil.DataSource2CouponPlatform((int)order.DataSource),
                            MallID = order.MallID,
                            ReceiveState = Mc.CouponCenter.Enum.ReceiveState.Receive,
                            UserList = userList
                        });
                        if (couponResponse.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            #region 发券成功处理

                            foreach (var item in couponResponse.Data)
                            {
                                var cOrderDetail = batchSendData.FirstOrDefault(x => x.TraceID == item.TraceID && x.BusinessID == item.BussinessID);
                                if (cOrderDetail == null)
                                {
                                    continue;//未匹配到数据
                                }

                                if (item.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success || item.Code == Mc.Coupon.API.ClientCode.APIClientCode.CouponReceive)
                                {
                                    cOrderDetail.SendFailMsg = "";
                                    cOrderDetail.VCode = item.VCode;
                                    cOrderDetail.CODetailStatus = CODetailStatus.Sent;
                                    //若是西瓜券则需要给第三方发券通知
                                    var orderDetails = orderDetailDic[ct.OrderID];//订单明细
                                    var orderDetail = orderDetails.FirstOrDefault(x => x.ID == cOrderDetail.OrderDetailID && x.ProductPrepaidType == ProductPrepaidType.Coupon && x.ProductPlatform == ProductPlatformEnum.XGCoupon);
                                    if (orderDetail != null)
                                    {
                                        xgTaskList.Add(new XiGuaCouponTask(orderDetail.MallID, orderDetail.OrderID, orderDetail.ID, orderDetail.ProductSpecCode, orderDetail.PropertyValueIds, 1, item.VCode, McCouponUtil.GetThirdVCode(item.VCode)));
                                        var task = new XiGuaCouponBuyTask(orderDetail.MallID, orderDetail.OrderID, orderDetail.ID, 1);
                                        task.McVCode = item.VCode;
                                        task.XiGuaVCode = McCouponUtil.GetThirdVCode(item.VCode);
                                        task.PropertyValueIds = orderDetail.PropertyValueIds;
                                        xgBuyTaskList.Add(task);
                                    }
                                }
                                else
                                {
                                    failMessage = item.CodeMsg;
                                    cOrderDetail.SendFailMsg = item.CodeMsg;//错误原因
                                    cOrderDetail.CODetailStatus = CODetailStatus.SendFail;
                                }
                            }

                            #endregion
                        }
                        else
                        {
                            #region 发券失败处理

                            foreach (var item in batchSendData)
                            {
                                failMessage = couponResponse.Message;
                                item.CODetailStatus = CODetailStatus.SendFail;
                                item.SendFailMsg = couponResponse.Message;
                            }

                            #endregion

                        }
                    }
                }
                else
                {
                    ct.FailMessage = "因不存在需要投放的数据而自动将任务置为成功";
                    ct.IsSuccess = true;
                    SendCouponTaskRep.FinishTask(ct);
                    continue;
                }

                #endregion

                #region 数据入库和更新

                #region 插入或更新CouponOrderDetails

                foreach (var coDetail in CouponOrderDetails)
                {
                    if (coDetail.ID <= 0)
                    {
                        CouponOrderDetailRep.Insert(coDetail);
                    }
                    else
                    {
                        CouponOrderDetailRep.UpdateOne(x => x.ID == coDetail.ID, u => u
                             .Set(x => x.VCode, coDetail.VCode)
                             .Set(x => x.CODetailStatus, coDetail.CODetailStatus)
                             .Set(x => x.SendFailMsg, coDetail.SendFailMsg)
                             );
                    }
                }
                #endregion

                #region SendCouponTask任务状态更新

                var exsitFailData = CouponOrderDetails.Any(x => x.CODetailStatus == CODetailStatus.SendFail || x.CODetailStatus == CODetailStatus.None);
                if (exsitFailData)
                {
                    isSuccess = false;
                }
                ct.FailMessage = failMessage;
                ct.IsSuccess = isSuccess;
                SendCouponTaskRep.FinishTask(ct);

                #endregion
                //保存西瓜券发券通知任务
                if (xgTaskList.Count > 0)
                {
                    xiGuaCouponTaskRep.InsertBatch(xgTaskList);
                }
                //西瓜券团券任务
                if (xgBuyTaskList.Count > 0)
                {
                    xiGuaCouponBuyTaskRep.InsertBatch(xgBuyTaskList);
                }
                #region 完成订单Order

                if (isSuccess)
                {
                    OrderService orderService = new OrderService();
                    SaveTiktokOrderItem(order);
                    orderService.CompleteOrder(order, !CouponOrderDetails.All(x => !x.AnyRefund && !x.ExpireAutoRefund));

                    //不支持随意退或过期退则可以直接开票
                    if (CouponOrderDetails.All(x => !x.AnyRefund && !x.ExpireAutoRefund))
                    {
                        ///添加开票任务
                        InvoiceService.GetInstance.AddInvoiceTaskRightNow(order, executeTime: DateTime.Now.AddMinutes(1));
                    }
                }

                #endregion

                #endregion
            }
        }

        /// <summary>
        /// 券明细绑定第三订单明细
        /// </summary>
        /// <param name="order"></param>
        private void SaveTiktokOrderItem(Order order)
        {
            if (order.DataSource != DataSource.TiktokApplet)
            {
                return;
            }
            var tiktokAppletOrders = tiktokAppletOrderRep.GetList(x => x.OrderID == order.ID, readPreference: ReadPreference.PrimaryPreferred);
            if (tiktokAppletOrders.Count == 0)
            {
                return;
            }
            var couponOrderDetails = CouponOrderDetailRep.GetList(x => x.OrderID == order.ID, readPreference: ReadPreference.PrimaryPreferred);
            foreach (var tiktokAppletOrder in tiktokAppletOrders)
            {
                if (tiktokAppletOrder.ItemOrderIdList == null || tiktokAppletOrder.ItemOrderIdList.Count == 0) { continue; }
                var couponOrderDetialList = couponOrderDetails.Where(x => x.OrderDetailID == tiktokAppletOrder.OrderDetailID).ToList();
                for (int i = 0; i < tiktokAppletOrder.ItemOrderIdList.Count; i++)
                {
                    var itemOrderId = tiktokAppletOrder.ItemOrderIdList[i];
                    if (couponOrderDetialList.Count - 1 < i)
                    {
                        continue;
                    }
                    var coDetail = couponOrderDetialList[i];
                    CouponOrderDetailRep.UpdateOne(x => x.ID == coDetail.ID, u => u
                    .Set(x => x.ThirdItemOrderID, itemOrderId));
                }
            }
        }

        /// <summary>
        /// 获取初始化订单、订单明细数据
        /// </summary>
        /// <param name="orderIDList"></param>
        /// <returns></returns>
        public Tuple<List<Order>, List<OrderDetail>> GetInitData(List<long> orderIDList)
        {
            List<Order> orders = new List<Order>();
            List<OrderDetail> orderDetails = new List<OrderDetail>();
            using (var work = new ShoppingMall.Repository.EFContext())
            {
                orders = work.Orders.Where(x => orderIDList.Contains(x.ID)).ToList();
                orderDetails = work.OrderDetails.Where(r => orderIDList.Contains(r.OrderID) && r.OrderMode == OrderMode.Order && r.ProductPrepaidType == ProductPrepaidType.Coupon).ToList();
            }
            return new Tuple<List<Order>, List<OrderDetail>>(orders, orderDetails);
        }

        #endregion

        #region 券过期订阅

        /// <summary>
        /// 券过期订阅
        /// </summary>
        public void CouponExpireSubscribe()
        {
            if (IsSubscribe)
            {
                //只需要订阅一次就行
                return;
            }

            IsSubscribe = rabbitClient.Subscribe(WebConfig.Coupon_NotifyExpire_MQ_Queue, WebConfig.Coupon_Notify_MQ_Exchange
             , WebConfig.Coupon_NotifyExpire_MQ_RouteKey, (x) => { return Received(x); });
        }

        /// <summary>
        /// 接受券过期消息
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        public bool Received(string postData)
        {
            if (string.IsNullOrEmpty(postData))
            {
                //postData IsNullOrEmpty
                return true;
            }

            Loger.GetInstance.LogInfo("CouponExpireSubscribe(Topic)-接收到过期消息推送：" + postData);
            #region 将消息转换为对应实体
            ExpireNotifyInfo data = null;
            try
            {
                data = Newtonsoft.Json.JsonConvert.DeserializeObject<ExpireNotifyInfo>(postData);
            }
            catch (Exception ex)
            {
                //转换失败
                return true;
            }
            if (data == null)
            {
                //UploadDataTask Info：Data is null"
                return true;
            }
            //if (data.ChannelEnumValue != CouponChangeChannelV2.ShoppingMall)
            //{
            //    //非电商订单关联券的无用消息
            //    return true;
            //}
            #endregion

            return CouponExpireHandle(data);
        }

        /// <summary>
        /// 券过期 topic 订阅消息处理（接入消息总线）
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool CouponExpireHandle(ExpireNotifyInfo data)
        {
            string postData = JsonConvert.SerializeObject(data);

            var couponOrderDetail = CouponOrderDetailRep.Get(x => x.VCode == data.VCode, readPreference: ReadPreference.PrimaryPreferred);
            if (couponOrderDetail == null)
            {
                return true;
            }
            //UpdateCouponOrderDetail(couponOrderDetail);
            //生成过期自动退任务
            if (couponOrderDetail.ExpireAutoRefund)
            {
                Loger.GetInstance.LogInfo("CouponExpireSubscribe(Topic)-过期自动退款：" + postData);
                CouponAutoRefundTask refundTask = CouponAutoRefundTaskRep.Get(x => x.OrderDetailID == couponOrderDetail.OrderDetailID, readPreference: ReadPreference.PrimaryPreferred);

                if (refundTask != null)
                {
                    if (refundTask.IsProcessing || refundTask.IsSuccess)
                    {
                        //UpdateCouponOrderDetail(couponOrderDetail);
                        refundTask = new CouponAutoRefundTask()
                        {
                            MallID = couponOrderDetail.MallID,
                            ShopID = couponOrderDetail.ShopID,
                            UID = couponOrderDetail.UserID,
                            OrderID = couponOrderDetail.OrderID,
                            OrderDetailID = couponOrderDetail.OrderDetailID,
                            UpdateTime = DateTime.Now.AddMinutes(3),//延迟执行，防止与正在执行的冲突
                        };

                        CouponAutoRefundTaskRep.Insert(refundTask);
                        return true;
                    }
                    else
                    {
                        //重置任务
                        CouponAutoRefundTaskRep.UpdateOne(x => x.ID == refundTask.ID, u => u.Set(x => x.ExcuteCount, 0));
                    }
                }
                else
                {
                    refundTask = new CouponAutoRefundTask()
                    {
                        MallID = couponOrderDetail.MallID,
                        ShopID = couponOrderDetail.ShopID,
                        UID = couponOrderDetail.UserID,
                        OrderID = couponOrderDetail.OrderID,
                        OrderDetailID = couponOrderDetail.OrderDetailID
                    };

                    CouponAutoRefundTaskRep.Insert(refundTask);
                }

            }
            else
            {
                Loger.GetInstance.LogInfo("CouponExpireSubscribe(Topic)-仅过期：" + postData);
                //处理券已经设置成已过期状态
                UpdateCouponOrderDetail(couponOrderDetail);
                var orderExpand = orderExpandRep.Get(x => x.OrderID == couponOrderDetail.OrderID) ?? new OrderExpand();
                if (orderExpand.ThawType == ThawTypeEnum.CouponVerify)
                {
                    CouponOrderThawTaskService.GetInstance.InsertTask(couponOrderDetail.MallID, couponOrderDetail.OrderID, orderExpand);
                }
                invoiceTaskRep.UpdateOne(x => x.OrderID == couponOrderDetail.OrderID, x => x.Set(x => x.ExecuteTime, DateTime.Now.AddMinutes(1)).Set(x => x.ExecuteCount, 0));
            }

            using (UnitOfWork work = new UnitOfWork())
            {
                OrderDetail orderDetail = work.OrderDetailRep.Get(x => x.ID == couponOrderDetail.OrderDetailID) ?? new OrderDetail();
                if (orderDetail.ProductPlatform == ProductPlatformEnum.XGCoupon)
                {
                    xiGuaCouponTaskRep.Insert(new XiGuaCouponTask(couponOrderDetail.MallID, couponOrderDetail.OrderID, couponOrderDetail.OrderDetailID, orderDetail.ProductSpecCode, orderDetail.PropertyValueIds, 2, data.VCode, McCouponUtil.GetThirdVCode(data.VCode)));
                }
            }
            return true;
        }




        #endregion

        #region 券过期自动退款任务

        /// <summary>
        /// 券过期自动退款任务
        /// </summary>
        public void StartAutoRefund()
        {
            var taskList = CouponAutoRefundTaskRep.GetTaskList(10, ExcuteCount);
            if (taskList == null || taskList.Count == 0)
            {
                return;
            }

            //订单数据
            var orderIds = taskList.Select(x => x.OrderID).ToList();
            var orderDetailIds = taskList.Select(x => x.OrderDetailID).Distinct().ToList();
            List<Order> orders = new List<Order>();
            using (var work = new ShoppingMall.Repository.EFContext())
            {
                orders = work.Orders.Where(x => orderIds.Contains(x.ID)).ToList();
            }

            //分销明细数据，用户判断维权有效期
            var disOrderDetailList = DisOrderDetailRep.GetList(x => orderDetailIds.Contains(x.OrderDetailID));

            foreach (var task in taskList)
            {
                #region 基础数据获取和校验

                //所有的券订单明细数据
                var couponOrderDetails = CouponOrderDetailRep.GetList(x => x.OrderDetailID == task.OrderDetailID);

                //已冻结状态券不支持过期自动退，需要等待退款完成
                var anyUnFinishedCoupons = couponOrderDetails.Any(x => x.CODetailStatus == CODetailStatus.Freezed);
                //等待下次执行
                if (anyUnFinishedCoupons)
                {
                    CouponAutoRefundTaskRep.FinishTask(task, "存在冻结状态的券订单数据", false, DateTime.Now.AddMinutes(3), 0);
                    continue;
                }

                //只有发放成功和已过期状态下的券才支持过期自动退
                var canRefundCoupons = couponOrderDetails.Where(x => x.CODetailStatus == CODetailStatus.Sent || x.CODetailStatus == CODetailStatus.Expire).ToList();
                if (canRefundCoupons.Count <= 0)
                {
                    CouponAutoRefundTaskRep.FinishTask(task, "无发放成功的可退数据", false);
                    continue;
                }


                var order = orders.FirstOrDefault(x => x.ID == task.OrderID);
                if (order == null)
                {
                    CouponAutoRefundTaskRep.FinishTask(task, "未找到对应订单信息", false);
                    continue;
                }
                if (order.DataSource == DataSource.TiktokApplet)
                {
                    CouponAutoRefundTaskRep.FinishTask(task, "抖音订单，不主动退，依赖抖音侧过期退", true);
                    continue;
                }

                #region 维权有效期判断

                var disOrderDetail = disOrderDetailList.FirstOrDefault(x => x.OrderDetailID == task.OrderDetailID);
                if (order.ReceiptTime.HasValue)
                {
                    if (disOrderDetail != null)
                    {
                        // 经过分销推广购买成功的猫酷券商品，维权有效期为15天
                        if (order.ReceiptTime.Value.AddDays(15) < DateTime.Now)
                        {
                            CouponAutoRefundTaskRep.FinishTask(task, "该商品参与分销，且超出维权有效期15天", false);
                            continue;
                        }
                    }
                    else if (order.ReceiptTime.Value.AddYears(1) < DateTime.Now)
                    {
                        //不是经过分销推广购买的猫酷券商品，维权有效期为1年
                        CouponAutoRefundTaskRep.FinishTask(task, "该商品未参与分销，但超出维权有效期一年", false);
                        continue;
                    }

                }

                #endregion

                #endregion

                var canRefundBusIds = new List<string>();

                #region 查询已全部过期的券

                var busIds = canRefundCoupons.Select(x => x.BusinessID).Distinct().ToList();
                var getCouponsRequest = new GetCouponListByBusinessIDsParam()
                {
                    MallID = task.MallID,
                    //UID = task.UID,  //不填写，因如果有商场合并后 用户的userid 更新了，导致接口调用失败
                    BusinessIDList = busIds,
                };

                var couponResponse = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDs(getCouponsRequest);
                if (couponResponse.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    foreach (var item in couponResponse.Data.GetCouponListByBusinessIDsDic)
                    {
                        var isAllExpired = item.Value.All(x => x.UseState == UseCouponState.Expire);//是否是全部过期
                        if (isAllExpired)
                        {
                            //只有该BusinessID下所有券全部过期了，才能过期自动退
                            canRefundBusIds.Add(item.Key);
                        }
                    }
                }
                else
                {
                    CouponAutoRefundTaskRep.FinishTask(task, couponResponse.Message, false);
                    continue;
                }

                #endregion

                if (canRefundBusIds.Count <= 0)
                {
                    CouponAutoRefundTaskRep.FinishTask(task, "无全部过期的可退数据", false);
                    continue;
                }
                int backQuantity = canRefundBusIds.Count();

                var freezeRes = FreezeCouponByBusinesIds(order.MallID, order.UID, order.UserName, (int)order.DataSource, canRefundBusIds, backQuantity);

                if (freezeRes.Code == 1)
                {
                  var  freezedBusIds = freezeRes.Data;
                    if (freezedBusIds.Count < backQuantity)
                    {
                        //冻结数量不对，需要解冻已经冻结的券
                        var thawRes = ThawCouponByBusinesIds(order.MallID, order.UID, order.UserName, (int)order.DataSource, freezedBusIds);

                        CouponAutoRefundTaskRep.FinishTask(task, "部分券冻结失败，请刷新页面或联系系统管理员", false);
                        return;
                    }
                }
                else
                {
                    CouponAutoRefundTaskRep.FinishTask(task, $"冻结失败{freezeRes.Message}", false);
                    return;
                }


                //冻结券的状态: 发放成功 -> 已冻结
                CouponOrderDetailRep.UpdateMany(x => canRefundBusIds.Contains(x.BusinessID), u => u.Set(x => x.CODetailStatus, CODetailStatus.Freezed));

                #region 自动退款，如果失败，则需要还原券的状态发放成功



                //20240719自动退款支持多次售后
                ////如过自动退款之前已经申手动申请售后时，需要把之前的申请售后的类型改成申请退款，否则无法退款成功(产品同意做法)，
                //using (UnitOfWork work = new UnitOfWork())
                //{
                //    var returnOrders = work.ReturnOrderRep.GetList(x => x.OrderID == task.OrderID && x.OrderDetailID == task.OrderDetailID && x.ReturnOrderStatus != ReturnOrderStatus.Canceled).ToList();
                //    if (returnOrders.Count > 0)
                //    {
                //        var returnOrder = returnOrders.FirstOrDefault();
                //        if (returnOrder.ReturnOrderType == ReturnOrderType.ReturnProduct)
                //        {
                //            work.ReturnOrderRep.UpdateReturnType(returnOrder.ID, ReturnOrderType.ReturnAmount);
                //            work.Save();
                //        }
                //    }
                //}
                var request = new AutoRefundRequest()
                {
                    MallID = task.MallID,
                    ShopID = task.ShopID,
                    UID = task.UID,
                    UName = "券过期,系统自动退款",
                    OrderID = task.OrderID,
                    OrderDetailID = task.OrderDetailID,
                    BackQuantity = backQuantity,
                    ReturnNote = "",
                    ReturnReason = "券有效期已过，系统自动退款",
                    IsForce = true,
                    Timestamp = DateTime.UtcNow.ToString(),
                };
                request.Sign = SignAndValidateHelper.SignRequest(request, "shoppingmall");

                try
                {
                    var result = ShoppingMall.Service.Client.APIClient.GetInstance.AutoRefundSigned(request);
                    if (result.Code != (int)CodeEnum.Success)
                    {
                        //还原券的状态: 已冻结 -> 发放成功
                        CouponOrderDetailRep.UpdateMany(x => canRefundBusIds.Contains(x.BusinessID), u => u.Set(x => x.CODetailStatus, CODetailStatus.Sent));

                        CouponAutoRefundTaskRep.FinishTask(task, result.Message, false);
                        continue;
                    }

                }
                catch (Exception ex)
                {
                    Loger.GetInstance.LogError("shopping.service 接口报错");
                    CouponAutoRefundTaskRep.FinishTask(task, ex.Message, false);
                    continue;
                }

                #endregion

                CouponAutoRefundTaskRep.FinishTask(task, "", true);

            }
        }

        #endregion

        /// <summary>
        /// 解冻券
        /// 弱校验模式，不需要知道是否都解冻成功
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="dateSource"></param>
        /// <param name="busIds"></param>
        /// <returns></returns>
        public JobResponse<List<string>> ThawCouponByBusinesIds(long mallID, long uid, string uName, int dateSource, List<string> busIds)
        {
            var result = new JobResponse<List<string>>() { Data = new List<string>() };

            foreach (var busId in busIds)
            {
                var request = new Mc.Coupon.API.ContractModel.DTO.V2.OperatingCoupon.FreezeAndThawV2Param()
                {
                    IsAllSuccess = false,//不要求全部成功
                    MallID = mallID,
                    //UserID = uid,//不填写，因如果有商场合并后 用户的userid 更新了，导致接口调用失败
                    BussinessID = busId,
                    IsFreeze = false,//解冻
                    ChangePeopleID = uid,
                    ChangePeople = string.IsNullOrEmpty(uName) ? "电商解冻" : uName,
                    ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.ShoppingMall,
                    ChangePlatform = Mc.Coupon.API.Client.CouponUtil.DataSource2CouponPlatform(dateSource)
                };
                var checkCancelRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThawV2(request);
                if (checkCancelRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && checkCancelRes.Data.IsSuccess)
                {
                    result.Data.Add(busId);

                    //解冻成功后，需要同步解冻CouponOrderDetail的状态
                    CouponOrderDetailRep.UpdateMany(x => x.BusinessID == busId, u => u.Set(x => x.CODetailStatus, CODetailStatus.Sent));

                }
                else
                {
                    //解冻失败，暂时不处理
                }

            }

            return result;
        }


        /// <summary>
        /// 冻结券
        /// 强校验模式，要求全部冻结成功，否则认为失败
        /// data: 仅返回全部冻结成功的BussinessID
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="dateSource"></param>
        /// <param name="busIds">所有可退的BussinessID集合</param>
        /// <param name="maxFreezeCount">最大冻结数量，用于支持部分退款时的冻结</param>
        /// <returns></returns>
        public JobResponse<List<string>> FreezeCouponByBusinesIds(long mallID, long uid, string uName, int dateSource, List<string> busIds, int maxFreezeCount = 0)
        {
            var result = new JobResponse<List<string>>() { Data = new List<string>() };

            foreach (var busId in busIds)
            {
                if (maxFreezeCount > 0 && result.Data.Count == maxFreezeCount)
                {
                    break;//已达最大冻结数量后，不再继续冻结
                }

                var request = new Mc.Coupon.API.ContractModel.DTO.V2.OperatingCoupon.FreezeAndThawV2Param()
                {
                    IsAllSuccess = true,//要求全部冻结成功，否则认为失败
                    MallID = mallID,
                    //UserID = uid,//不填写，因如果有商场合并后 用户的userid 更新了，导致接口调用失败
                    BussinessID = busId,
                    IsFreeze = true,//冻结
                    ChangePeopleID = uid,
                    ChangePeople = string.IsNullOrEmpty(uName) ? "电商申请售后" : uName,
                    ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.ShoppingMall,
                    ChangePlatform = Mc.Coupon.API.Client.CouponUtil.DataSource2CouponPlatform(dateSource)
                };
                var checkCancelRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThawV2(request);
                if (checkCancelRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && checkCancelRes.Data.IsSuccess)
                {
                    result.Data.Add(busId);

                    //冻结成功后，需要同步冻结CouponOrderDetail的状态
                    CouponOrderDetailRep.UpdateMany(x => x.BusinessID == busId, u => u.Set(x => x.CODetailStatus, CODetailStatus.Freezed));

                }
                else
                {
                    //冻结失败，暂时不处理
                    result.Code = -1;
                    result.Message = checkCancelRes.Message;
                    return result;
                }
            }

            return result;
        }

        private void UpdateCouponOrderDetail(Entity.CouponOrderDetail coupon)
        {
            CouponOrderDetailRep.UpdateOne(x => x.ID == coupon.ID && x.CODetailStatus != CODetailStatus.Freezed && x.CODetailStatus != CODetailStatus.Returned, x => x.Set(t => t.CODetailStatus, Enum.CODetailStatus.Expire));
        }


        #region 券过期 Topic 模式

        /// <summary>
        /// 判断券过期是否订阅
        /// </summary>
        public bool IsCouponExpireSubcribe = false;

        /// <summary>
        /// 判断券过期是否订阅
        /// </summary>

        public bool IsCouponExpireSubcribeForTiktok = false;

        /// <summary>
        /// 券过期订阅 topic模式
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> CouponExpireSubscribeForTopic()
        {
            string result = string.Empty;
            if (!IsCouponExpireSubcribe)
            {
                IsCouponExpireSubcribe = MQTopicHelper.Instance.mqClientTopic.Subscribe(WebConfig.Coupon_Expire_Queue_Shopping, WebConfig.Coupon_Expire_Exchange, WebConfig.Coupon_Expire_RouteKey_Shopping, (x) =>
                {
                    return Received(x);
                });

                if (!IsCouponExpireSubcribe)
                {
                    result += "电商券过期Topic订阅失败";
                }
            }

            if (!IsCouponExpireSubcribeForTiktok)
            {
                IsCouponExpireSubcribeForTiktok = MQTopicHelper.Instance.mqClientTopic.Subscribe(WebConfig.Coupon_Expire_Queue_Shopping_Tiktok, WebConfig.Coupon_Expire_Exchange, WebConfig.Coupon_Expire_RouteKey_Shopping_Tiktok, (x) =>
                {
                    return Received(x);
                });
                if (!IsCouponExpireSubcribeForTiktok)
                {
                    result += "抖音电商券过期Topic订阅失败";
                }
            }
            return JobResponse<string>.Ok(result ?? "订阅成功");

        }
        #endregion
    }
}
