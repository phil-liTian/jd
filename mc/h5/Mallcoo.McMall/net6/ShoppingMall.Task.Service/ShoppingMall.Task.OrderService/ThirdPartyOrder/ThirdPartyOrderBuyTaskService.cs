using Dop.Api.OrderOrderDetail.Data;
using Jd.Api.Domain;
using Mallcoo.Lib.Enum;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using ShoppingMall.Entity.DouDian;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.AlarmCenter;
using ShoppingMall.Task.OrderService.ThirdPartyOrder;
using ShoppingMall.Task.OrderService.XKCUN;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.DouDian;
using ShoppingMall.Task.Repository.JDWorldwide;
using ShoppingMall.Task.Repository.Other;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using ShoppingMall.ThirdParty.Service.Impl.Settlement;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Enum;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Request;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Response;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Service;
using ShoppingMall.ThirdParty.Service.Impl.UploadImg;
using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order;
using ShoppingMall.ThirdParty.Service.Model.JD.JDOrder;
using ShoppingMall.ThirdParty.Service.Model.JD.JDProduct;
using ShoppingMall.ThirdParty.Service.Model.UploadImg;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OrderDetail = ShoppingMall.Entity.OrderDetail;
using OrderPromotionDetail = ShoppingMall.Entity.OrderPromotionDetail;
using OrderStatus = ShoppingMall.Enum.OrderStatus;

namespace ShoppingMall.Task.OrderService
{
    public partial class ThirdPartyOrderBuyTaskService
    {
        #region GetInstance
        private static Lazy<ThirdPartyOrderBuyTaskService> _instance = new Lazy<ThirdPartyOrderBuyTaskService>(() => new ThirdPartyOrderBuyTaskService());
        public static ThirdPartyOrderBuyTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        private ThirdPartyOrderBuyTaskRepository ThirdPartyOrderBuyTaskRep
        {
            get
            {
                return RepositoryContainer.Resolve<ThirdPartyOrderBuyTaskRepository>();
            }
        }

        private RegionRepository RegionRep
        {
            get
            {
                return RepositoryContainer.Resolve<RegionRepository>();
            }
        }

        private OrderSkuMappingRepository OrderSkuMappingRep
        {
            get
            {
                return RepositoryContainer.Resolve<OrderSkuMappingRepository>();
            }
        }

        private OrderHistoryRepository OrderHistoryRep
        {
            get
            {
                return RepositoryContainer.Resolve<OrderHistoryRepository>();
            }
        }

        private MallConfigRepository MallConfigRep
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepository>();
            }
        }

        private ProductPickUpConfigRepository ProductPickUpConfigRep
        {
            get
            {
                return RepositoryContainer.Resolve<ProductPickUpConfigRepository>();
            }
        }

        private StorePickUpConfigRepository StorePickUpConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<StorePickUpConfigRepository>();
            }
        }

        private RegionRepository RegionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RegionRepository>();
            }
        }
        private OrderDetailPickUpRepository OrderDetailPickUpRep
        {
            get
            {
                return RepositoryContainer.Resolve<OrderDetailPickUpRepository>();
            }
        }


        private OrderPromotionDetailRepository orderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        /// <summary>
        /// 将猫酷清关信息推送至JD任务 仓储
        /// </summary>
        private JDWorldwideDeclareTaskRepository jdWorldwideDeclareTaskRep => RepositoryContainer.Resolve<JDWorldwideDeclareTaskRepository>();

        /// <summary>
        /// 平台佣金配置表 仓储
        /// </summary>
        private PlatformBrokerageConfigRepository platformBrokerageConfigRep => RepositoryContainer.Resolve<PlatformBrokerageConfigRepository>();

        /// <summary>
        /// 订单扩展表仓储
        /// </summary>
        private OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();

        /// <summary>
        /// 抖店订单仓储
        /// </summary>
        private DouDianOrderRepository douDianOrderRep => RepositoryContainer.Resolve<DouDianOrderRepository>();

        #endregion

        /// <summary>
        /// 处理第三方订单
        /// </summary>
        public async System.Threading.Tasks.Task DisposeThirdPartyOrder()
        {
            /// 每次仅获取一条数据来执行，当前任务不会多，为保证稳定性，暂时仅获取一条任务数据。后期如果业务扩展，订单骤增，需要优化该任务

            ThirdPartyOrderBuyTask task = ThirdPartyOrderBuyTaskRep.GetOneTaskToExcute();
            if (task == null)
            {
                return;
            }

            Order order = null;
            try
            {
                using (EFContext context = new EFContext())
                {

                    order = context.Orders.AsNoTracking().Where(x => x.ID == task.OrderID).FirstOrDefault();

                    #region 基础数据检查

                    if (order == null)
                    {
                        CompleteTask(order, ThirdPartyOrderStatus.CreateFailed, "未找到对应Order", task, OrderBuyTaskStatus.Failed);
                        return;
                    }

                    List<OrderDetail> orderDetailList = context.OrderDetails.AsNoTracking().Where(x => x.OrderID == order.ID && x.OrderMode == OrderMode.Order && x.IsAllRefund == false).ToList();

                    if (orderDetailList.Count <= 0)
                    {
                        CompleteTask(order, ThirdPartyOrderStatus.CreateFailed, "未找到对应OrderDetail", task, OrderBuyTaskStatus.Failed);
                        return;
                    }

                    #endregion

                    #region 遍历订单明细创建


                    if (order.ProductSource3TP == ProductSource3TP.JD)
                    {
                        //if (WebConfig.EnvironmentType != 2) { return; }//非正式环境，不执行京东订单创建任务

                        DisposeJDOrder(task, order, orderDetailList);
                    }
                    else if (order.ProductSource3TP == ProductSource3TP.JDCPT)
                    {
                        //if (WebConfig.EnvironmentType != 2) { return; }//非正式环境，不执行京东订单创建任务

                        await DisposeJDCPTOrder(task, order, orderDetailList, "京东开普勒", ThirdApiType.JDCPT);
                    }
                    else if (order.ProductSource3TP == ProductSource3TP.JDWorldwide)
                    {
                        await DisposeJDCPTOrder(task, order, orderDetailList, "京东全球购", ThirdApiType.JDWorldwide);
                    }
                    else if (order.ProductSource3TP == ProductSource3TP.JDVOP)
                    {
                        //if (WebConfig.EnvironmentType != 2) { return; }//非正式环境，不执行京东订单创建任务
                        await DisposeJDVOPOrder(task, order, orderDetailList);
                    }
                    else if (order.ProductSource3TP == ProductSource3TP.XKCUN)
                    {
                        await XKCUNService.GetInstance.DisposeXKCUNOrder(task, order, orderDetailList);
                    }
                    else if (order.ProductSource3TP == ProductSource3TP.RMIS)
                    {
                        //if (WebConfig.EnvironmentType != 2) { return; }//非正式环境，不执行京东订单创建任务
                        List<OrderPromotionDetail> orderPromotionDetails = orderPromotionDetailRep.GetList(x => x.OrderID == order.ID);
                        DisposeRMISOrder(task, order, orderDetailList, orderPromotionDetails);
                    }

                    #endregion
                }

            }
            catch (Exception ex)
            {
                CompleteTask(order, ThirdPartyOrderStatus.CreateFailed, ex.Message, task, OrderBuyTaskStatus.Failed);
            }

        }

        #region 江湖订单处理

        /// <summary>
        /// 处理JD江湖订单
        /// 当前为单一处理模式，不利于扩展，后续如果接入其它第三方商品时，可考虑优化
        /// 优化方式：根据ThirdPartyOrderBuyTask.ProductSource3TP来分配调度不同的处理方式
        /// </summary>
        public void DisposeJDOrder(ThirdPartyOrderBuyTask task, Order order, List<OrderDetail> orderDetailList)
        {
            bool DisposeResult = true;//用于记录创建+支付，全部都成功的标识，如果为false,则需要回滚所有创建和支付操作
            var historySerivce = new OrderHistoryService();

            List<OrderSkuMapping> successCreated3TPOrders = new List<OrderSkuMapping>();//创建成功的京东订单

            List<OrderSkuMapping> successPayed3TPOrders = new List<OrderSkuMapping>();//支付成功的京东订单，需要记录到本地映射表中
            List<OrderSkuMapping> failedPayed3TPOrders = new List<OrderSkuMapping>();//支付失败的京东订单，需要取消订单

            try
            {
                #region 基础数据检查

                if (task.ProductSource3TPP != ProductSource3TP.JD)
                {
                    return;
                }

                #region 余额校验  - 实际发布时需要删除，不作校验

                var balanceResponse = JDOrderService.GetInstance.InvokeJDAPI<BalanceResponse>(new BalanceRequest() { }, JDUrlConfig.GetBalance);

                var totalPrice = orderDetailList.Sum(x => x.SubTotalPrice2);

                if (balanceResponse.success == false || Convert.ToDouble(balanceResponse.value.accountAmount) < totalPrice)
                {
                    //账号余额查询失败，或者余额不足
                    CompleteTask(order, ThirdPartyOrderStatus.CreateFailed, "账号余额查询失败，或者余额不足", task, OrderBuyTaskStatus.Failed);
                    return;
                }

                #endregion

                #region 用户地址检查和映射
                GetJDAddressFromAddressRequest getJDAddressFromAddressRequest = new GetJDAddressFromAddressRequest(order.UID)
                {
                    address = order.Address()
                };

                var JDRegionMap = JDOrderService.GetInstance.InvokeJDAPI<GetJDAddressFromAddressResponse>(getJDAddressFromAddressRequest, JDUrlConfig.GetJDAddressFromAddress, true, 2);

                if (JDRegionMap.success == false
                    || JDRegionMap.value.provinceId <= 0
                    || JDRegionMap.value.cityId <= 0
                    || JDRegionMap.value.countyId <= 0)
                {
                    CompleteTask(order, ThirdPartyOrderStatus.CreateFailed, "用户地址校验异常", task, OrderBuyTaskStatus.Failed);
                    return;
                }


                #endregion

                #endregion

                #region 1.创建JD订单

                var completedJDSkuMapping = OrderSkuMappingRep.GetList(x => x.OrderID == order.ID).ToList();

                foreach (var orderDetail in orderDetailList)
                {
                    var skuMapping = completedJDSkuMapping.Where(x => x.OrderDetailID == orderDetail.ID).FirstOrDefault();
                    if (skuMapping != null)
                    {
                        continue;//已经生成mapping记录的订单明细过滤掉，表示已经下单并支付成功了
                    }

                    long JDSkuId = Convert.ToInt64(orderDetail.ProductSpecCode);

                    #region 调用JD接口，创建JD订单

                    OrderCreateRequest orderCreateRequest = new OrderCreateRequest(order.UID);

                    orderCreateRequest.cartReq = new CartReq()
                    {
                        skuList = new List<SkuReq>()
                        {
                           new SkuReq()
                            {
                               sku=JDSkuId,
                               num=orderDetail.Quantity,
                               name=orderDetail.ProductName,
                               discountPrice=0
                            }
                        }
                    };

                    orderCreateRequest.orderParam = new OrderParam()
                    {
                        channel = 2,
                        remark = "猫酷订单",
                        address = new Address()
                        {
                            name = string.IsNullOrEmpty(order.Receiver) == false ? order.Receiver : orderDetail.UserName,
                            provinceId = JDRegionMap.value.provinceId,
                            cityId = JDRegionMap.value.cityId,
                            countyId = JDRegionMap.value.countyId,
                            townId = JDRegionMap.value.townId,
                            addressDetail = order.Address(),
                            mobile = string.IsNullOrEmpty(order.ReceiverPhone) == false ? order.ReceiverPhone : order.Mobile,
                        }
                    };

                    orderCreateRequest.clientInfo.userAgent = order.DataSource.GetDescription();

                    #endregion

                    var orderCreateResponse = JDOrderService.GetInstance.InvokeJDAPI<OrderCreateResponse>(orderCreateRequest, JDUrlConfig.OrderCreate, true);

                    if (orderCreateResponse.success && (orderCreateResponse.value.noStockSkuList == null || orderCreateResponse.value.noStockSkuList.Count <= 0))
                    {
                        #region JD订单与猫酷订单关联

                        skuMapping = new OrderSkuMapping()
                        {
                            OrderID = order.ID,
                            OrderDetailID = orderDetail.ID,
                            ThirdPartyOrderNo = orderCreateResponse.value.orderNo,
                            ThirdPartySkuID = JDSkuId,
                            ThirdPartyOrderStatus = ThirdPartyOrderStatus.UnPayed,
                            ReceivableAmount = orderCreateResponse.value.receivableAmount,
                            ProductSource3TP = ProductSource3TP.JD
                        };

                        successCreated3TPOrders.Add(skuMapping);

                        #endregion

                        //创建京东订单成功，根据Sku来创建，可能存在多条记录
                        string logContent = string.Format("创建京东订单成功，SkuID={0},京东订单ID={1}", JDSkuId, orderCreateResponse.value.orderNo);
                        historySerivce.AddOneOrderHistory(order.ID, 0, "后台任务系统", logContent, OrderOperateType.Order_Create_3tp);
                    }
                    else
                    {
                        DisposeResult = false;
                        //创建京东订单失败，根据Sku来创建，可能存在多条记录
                        string logContent = string.Format("创建京东订单失败，SkuID={0}，原因: {1}", JDSkuId, orderCreateResponse.resultMsg);
                        historySerivce.AddOneOrderHistory(order.ID, 0, "后台任务系统", logContent, OrderOperateType.Order_Create_3tp);
                        break;
                    }
                }

                #endregion

                #region 2. 处理创建JD订单接口

                //创建JD订单失败（部分失败或者全部失败），直接返回，已经创建的JD订单不用管，让它24小时后自动取消
                if (DisposeResult == false)
                {
                    CompleteTask(order, ThirdPartyOrderStatus.CreateFailed, "创建JD订单失败（部分失败或者全部失败）", task, OrderBuyTaskStatus.Failed);

                    return;
                }

                #region 更新第三方订单状态为待支付
                using (EFContext context = new EFContext())
                {
                    order.ThirdPartyOrderStatus = ThirdPartyOrderStatus.UnPayed;
                    context.Update(order);
                    context.SaveChanges();
                }

                #endregion

                #endregion

                #region 3. 确认JD订单，支付
                foreach (var skuMapping in successCreated3TPOrders)
                {
                    #region 调用JD确认接口，发起支付

                    OrderSubmitRequest orderSubmitRequest = new OrderSubmitRequest(order.UID)
                    {
                        orderNo = skuMapping.ThirdPartyOrderNo,
                        channel = 2
                    };

                    var orderSubmitResponse = JDOrderService.GetInstance.InvokeJDAPI<OrderSubmitResponse>(orderSubmitRequest, JDUrlConfig.OrderSubmit, true, 3);

                    #endregion

                    #region 处理支付结果

                    if (orderSubmitResponse.success && string.IsNullOrEmpty(orderSubmitResponse.value.orderNo) == false)
                    {
                        string logContent = string.Format("京东支付成功,京东订单No={0}", skuMapping.ThirdPartyOrderNo);
                        historySerivce.AddOneOrderHistory(order.ID, 0, "后台任务系统", logContent, OrderOperateType.Order_Pay_3tp); //发起京东支付，根据京东订单ID支付，可能存在多条记录

                        skuMapping.ThirdPartyOrderStatus = ThirdPartyOrderStatus.Payed;
                        successPayed3TPOrders.Add(skuMapping);
                    }
                    else
                    {
                        string logContent = string.Format("京东支付失败,京东订单No={0},原因: {1}", skuMapping.ThirdPartyOrderNo, orderSubmitResponse.resultMsg);
                        historySerivce.AddOneOrderHistory(order.ID, 0, "后台任务系统", logContent, OrderOperateType.Order_Pay_3tp); //发起京东支付，根据京东订单ID支付，可能存在多条记录

                        failedPayed3TPOrders.Add(skuMapping);
                        DisposeResult = false;
                    }

                    #endregion
                }
                #endregion

                #region 4.支付失败的订单需要回滚，即调用京东取消订单接口

                foreach (var failedOrder in failedPayed3TPOrders)
                {
                    OrderCancelRequest orderCancelRequest = new OrderCancelRequest()
                    {
                        orderNo = failedOrder.ThirdPartyOrderNo,
                        channel = 2,
                        afterSaleType = 10,
                        cancelReason = "支付失败后自动取消订单"
                    };

                    var orderCancelResponse = JDOrderService.GetInstance.InvokeJDAPI<OrderCancelResponse>(orderCancelRequest, JDUrlConfig.OrderCancel);

                    ///取消结果不用关心，如果取消失败，则需要去江湖后台取消订单，或者不管它，让它24小时之后自动取消
                }

                #endregion

                AddSkuMappings(successPayed3TPOrders);  //已经支付成功的订单保存到关联关系表中

                if (DisposeResult == false)
                {
                    CompleteTask(order, ThirdPartyOrderStatus.PayFailed, "支付失败", task, OrderBuyTaskStatus.Failed);
                    return;
                }

                CompleteTask(order, ThirdPartyOrderStatus.Payed, "支付成功", task, OrderBuyTaskStatus.Completed);//全部支付成功后，设置任务完成
            }
            catch (Exception ex)
            {
                historySerivce.AddOneOrderHistory(order.ID, 0, "后台任务系统", "京东下单失败，" + ex.Message, OrderOperateType.None);//记录订单历史
            }
        }

        #endregion

        #region 开普勒/京东全球购 订单处理

        /// <summary>
        /// 处理JD开普勒订单
        /// </summary>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        public async System.Threading.Tasks.Task DisposeJDCPTOrder(ThirdPartyOrderBuyTask task, Order order, List<OrderDetail> orderDetailList
            , string logName, ThirdApiType thirdApiType)
        {
            var historySerivce = new OrderHistoryService();
            List<OrderSkuMapping> successCreated3TPOrders = new List<OrderSkuMapping>();//创建成功的京东订单

            #region 将订单从已支付变更为已受理（防止用户退款）
            int acceptCount = 0;
            using (UnitOfWork work = new UnitOfWork())
            {
                acceptCount = work.OrderRep.OrderAccept(order, OrderStatus.Accepted);
            }
            //未能将订单从已支付改为已受理（意味着该订单当前已经不处于已支付状态了，就应该是被退款了）
            if (acceptCount <= 0)
            {
                Order newOrder;
                using (UnitOfWork work = new UnitOfWork())
                {
                    newOrder = work.OrderRep.GetByID(order.ID);
                }
                if (newOrder.OrderStatus != OrderStatus.Accepted)
                {
                    string logContent = string.Format("创建{0}订单失败，原因: {1}", logName, "未能将订单从已支付改为已受理");
                    CompleteTask(order, ThirdPartyOrderStatus.CreateFailed, logContent, task, OrderBuyTaskStatus.Failed);
                    await AlarmService.GetInstance.ThirdOrderAlarm($"【{logName}】订单创建失败：{order.OrderNo}-{logContent}");
                    return;
                }
            }
            #endregion

            try
            {
                #region 商品信息汇总

                List<CPT_OrderSku> cpt_skuList = new List<CPT_OrderSku>();

                foreach (var orderDetail in orderDetailList)
                {
                    cpt_skuList.Add(new CPT_OrderSku()
                    {
                        skuPrice = orderDetail.CostPrice.HasValue ? Convert.ToDouble(orderDetail.CostPrice.Value) : 0,
                        skuId = orderDetail.ProductSpecCode,
                        skuName = "mallcoo",
                        quantity = orderDetail.Quantity - orderDetail.BackQuantity
                    });
                }

                #endregion

                #region 获取配送方式

                ApiShipmentTypeParam apiShipmentTypeParam = new ApiShipmentTypeParam()
                {
                    paymentType = 2,
                    pin = System.Configuration.ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                    address = new ThirdParty.Service.Model.JD.JDCPT.CPT_Product.Address() { fullAddress = order.Address() },
                    skuList = cpt_skuList
                };

                CPT_GetShipmentTypeRequest getShipmentTypeRequest = new CPT_GetShipmentTypeRequest()
                {
                    protocol = JDCPTService.GetInstance.GetProtocol(thirdApiType),
                    apiShipmentTypeParam = apiShipmentTypeParam
                };

                var getShipmentTypeResponse = GetShipmentTypeService.GetInstance.InvokeSync(getShipmentTypeRequest, order.MallID, "", JDCPTUtil.GetByProductSource3tp(order.ProductSource3TP));

                #endregion

                if (getShipmentTypeResponse.code != "0" || getShipmentTypeResponse.result.success == false || getShipmentTypeResponse.result.data.shipmentType == 9)
                {
                    string shipmentErrMsg = "";
                    if (getShipmentTypeResponse.result.data != null && getShipmentTypeResponse.result.data.shipmentType == 9)
                    {
                        shipmentErrMsg = "抱歉，该商品在当前地址下不支持销售";
                    }
                    else
                    {
                        shipmentErrMsg = "获取配送方式失败，无法创建订单";
                    }
                    string logContent = string.Format("创建{0}订单失败，原因: {1}", logName, shipmentErrMsg);
                    //获取配送方式失败，无法创建订单
                    CompleteTask(order, ThirdPartyOrderStatus.CreateFailed, logContent, task, OrderBuyTaskStatus.Failed);
                    historySerivce.AddOneOrderHistory(order.ID, 0, "后台任务系统", logContent, OrderOperateType.Order_Create_3tp);
                    await AlarmService.GetInstance.ThirdOrderAlarm($"【{logName}】订单创建失败：{order.OrderNo}-{logContent}");
                    return;
                }

                var shipmentType = getShipmentTypeResponse.result.data.shipmentType;

                #region 提交订单

                var submitOrderResponse = CPT_SubmitOrder(order, orderDetailList, shipmentType, thirdApiType);

                if (submitOrderResponse.code != "0" || submitOrderResponse.result.success == false)
                {
                    //创建订单失败
                    string logContent = string.Format("创建{0}订单失败，原因: {1}", logName, string.IsNullOrEmpty(submitOrderResponse.result.errMsg) ? submitOrderResponse.result.errCode.ToString() : submitOrderResponse.result.errMsg);
                    CompleteTask(order, ThirdPartyOrderStatus.CreateFailed, logContent, task, OrderBuyTaskStatus.Failed);
                    historySerivce.AddOneOrderHistory(order.ID, 0, "后台任务系统", logContent, OrderOperateType.Order_Create_3tp);
                    await AlarmService.GetInstance.ThirdOrderAlarm($"【{logName}】订单创建失败：{order.OrderNo}-{logContent}");
                    return;
                }

                #endregion

                #region 创建开普勒订单与sku关联关系

                ThirdPartyOrderStatus tpoSuccessStatus = order.ProductSource3TP == ProductSource3TP.JDCPT ? ThirdPartyOrderStatus.UnPayed : ThirdPartyOrderStatus.HKECM_PayNotCustomDelivery;
                long jdcpt_orderId = submitOrderResponse.result.data.orderId;
                foreach (var orderDetail in orderDetailList)
                {
                    successCreated3TPOrders.Add(new OrderSkuMapping()
                    {
                        OrderID = order.ID,
                        OrderDetailID = orderDetail.ID,
                        ThirdPartyOrderNo = jdcpt_orderId.ToString(),
                        ThirdPartySkuID = Convert.ToInt64(orderDetail.ProductSpecCode),
                        ThirdPartyOrderStatus = tpoSuccessStatus,//由JCQ通知创建成功与否
                        ReceivableAmount = orderDetailList.Sum(x => x.CostPrice.Value) + order.JDSendPostFee,
                        ProductSource3TP = ProductSource3TP.JDCPT,
                    });
                }

                AddSkuMappings(successCreated3TPOrders);  //已经创建成功的订单保存到关联关系表中

                #endregion

                CompleteTask(order, tpoSuccessStatus, "", task, OrderBuyTaskStatus.Completed);//全部创建成功后，设置任务完成


                #region 京东全球购 需要创建清关信息推送任务，去做清关
                if (order.ProductSource3TP == ProductSource3TP.JDWorldwide)
                {
                    jdWorldwideDeclareTaskRep.Add(order.MallID, order.ID);
                }
                #endregion
            }
            catch (Exception ex)
            {
                CompleteTask(order, ThirdPartyOrderStatus.CreateFailed, ex.Message, task, OrderBuyTaskStatus.Failed);
                historySerivce.AddOneOrderHistory(order.ID, 0, "后台任务系统", "京东下单失败，" + ex.Message, OrderOperateType.None);//记录订单历史
            }
        }

        /// <summary>
        /// 开普勒创建订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="shipmentType"></param>
        /// <returns></returns>
        public JDCPT_Response<JDCPTResponseBase<CPT_SubmitOrderResponse>> CPT_SubmitOrder(Order order, List<OrderDetail> orderDetailList, int shipmentType, ThirdApiType thirdApiType)
        {
            using (EFContext context = new EFContext())
            {

                #region 商品价格获取，开普勒订单价格必须使用其对应公共商品库层价格体系中的成本价

                var propertyValueIds = orderDetailList.Select(x => x.PropertyValueIds).Distinct().ToList();
                List<ProductSpec> productSpecs = context.ProductSpecDB.Where(x => propertyValueIds.Contains(x.PropertyValueIds)).ToList();

                var productSpecIds = productSpecs.Select(x => x.ID).ToList();
                List<ProductSpecExpenses> productSpecExpenses = context.ProductSpecExpensesDB.Where(x => x.MallID == 0 && productSpecIds.Contains(x.ProductSpecID)).ToList();

                #endregion

                #region 商品信息
                List<CPT_Product> productList = new List<CPT_Product>();
                foreach (var orderDetail in orderDetailList)
                {
                    var productSpec = productSpecs.FirstOrDefault(x => x.PropertyValueIds == orderDetail.PropertyValueIds);
                    var productSpecExpense = productSpecExpenses.FirstOrDefault(x => x.ProductSpecID == productSpec.ID);

                    CPT_OrderSku orderSku = new CPT_OrderSku()
                    {
                        skuPrice = productSpecExpense.CostPrice.HasValue ? Convert.ToDouble(productSpecExpense.CostPrice) : 0,
                        skuId = orderDetail.ProductSpecCode,
                        skuName = "mallcoo",
                        quantity = orderDetail.Quantity - orderDetail.BackQuantity
                    };
                    productList.Add(new CPT_Product() { mainSku = orderSku });
                }
                #endregion

                #region 发票信息
                CPT_Invoice invoice = new CPT_Invoice()
                {
                    invoiceType = 2,

                    vatInvoice = new CPT_VATInvoice()
                    {
                        companyName = "上海艾逛信息技术有限公司",
                        code = "91310115599771951N",
                        regAddr = "上海市静安区汶水路40号3幢3层308室",
                        regPhone = "021-31017072",
                        regBank = "中国银行股份有限公司上海市南京西路支行",
                        regBankAccount = "445562363044",
                        consigneeName = "任俊升",
                        consigneeMobile = "13524940675",
                        vatAddress = new CPT_VatAddress()
                        {
                            vatFullAddress = "上海市虹口区北外滩来福士东大名路1089号东塔8楼京东"
                        }
                    }
                    //electronicInvoice = new CPT_ElectronicInvoice()
                    //{
                    //    selectedInvoiceTitle = 5,
                    //    electCompanyName= "上海艾逛信息技术有限公司",
                    //    electCode= "91310115599771951N",
                    //    invoiceConsigneeEmail ="wangxin711@jd.com",
                    //    invoiceConsigneePhone = "021-31017072",
                    //}
                };

                #endregion

                ApiSubmitOrderParam param = new ApiSubmitOrderParam()
                {
                    channelOrderId = order.ID.ToString(),
                    pin = System.Configuration.ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                    productList = productList,
                    orderFee = Convert.ToDouble(productList.Sum(x => (decimal)x.mainSku.skuPrice * x.mainSku.quantity)),
                    freightFee = Convert.ToDouble(order.JDSendPostFee),
                    address = new ThirdParty.Service.Model.JD.JDCPT.CPT_Product.Address() { fullAddress = order.Address() },
                    receiver = new CPT_Receiver()
                    {
                        receiverName = order.Receiver,
                        receiverMobile = order.ReceiverPhone,
                        receiverEmail = "mallcoo@jd.com",
                        zipCode = string.IsNullOrEmpty(order.ZipCode) ? "100001" : order.ZipCode
                    },
                    paymentType = 2,
                    shipmentType = shipmentType,
                    channelOrderSource = "JD",
                    sendGoods = 1,
                    invoice = invoice,
                    userIp = "127.0.0.1",

                };

                //京东开普勒处理抖店订单信息
                JDCPTHandleDouDian(order, param);

                CPT_SubmitOrderRequest request = new CPT_SubmitOrderRequest()
                {
                    protocol = JDCPTService.GetInstance.GetProtocol(thirdApiType),
                    param = param
                };

                return SubmitOrderService.GetInstance.InvokeSync(request, order.MallID, order.ID.ToString(), JDCPTUtil.GetByProductSource3tp(order.ProductSource3TP));
            }

        }

        /// <summary>
        /// 京东开普勒处理抖店订单信息（传输的是加密信息）
        /// </summary>
        /// <param name="order"></param>
        /// <param name="jdcptParam"></param>
        private void JDCPTHandleDouDian(Order order, ApiSubmitOrderParam jdcptParam)
        {
            if (order.DataSource != DataSource.DouDian)
            {
                return;
            }

            //经与开普勒相关同事确认，说是开普勒不支持虚拟号码，让我们传抖音密文过去
            DouDianOrder doudianOrder = douDianOrderRep.GetByMcOrderID(order.ID);
            if (doudianOrder == null)
            {
                return;
            }
            ShopOrderDetail rawDouDianOrder = Newtonsoft.Json.JsonConvert.DeserializeObject<ShopOrderDetail>(doudianOrder.OrderJson);

            jdcptParam.channelOrderSource = "DY";

            jdcptParam.receiver.receiverMobile = rawDouDianOrder.EncryptPostTel;
            jdcptParam.receiver.receiverName = rawDouDianOrder.EncryptPostReceiver;


            jdcptParam.address.detailAddress = rawDouDianOrder.PostAddr.EncryptDetail;
            jdcptParam.address.provinceName = rawDouDianOrder.PostAddr.Province.Name;
            jdcptParam.address.cityName = rawDouDianOrder.PostAddr.City.Name;
            jdcptParam.address.countyName = rawDouDianOrder.PostAddr.Town.Name;
            jdcptParam.address.townName = rawDouDianOrder.PostAddr.Street.Name;

            jdcptParam.outPlatformOrderInfo = new CPT_OutPlatformOrderInfo()
            {
                outPlatformParentOrderId = rawDouDianOrder.OrderId,
                outPlatformOrderId = string.Join(",", rawDouDianOrder.SkuOrderList.Select(x => x.OrderId)),
                outPlatformCreateTime = TimeHelper.ConvertSecondToTime(rawDouDianOrder.CreateTime.Value).ToString("yyyy-MM-dd HH:mm:ss"),
                outPlatformPayTime = TimeHelper.ConvertSecondToTime(rawDouDianOrder.PayTime.Value).ToString("yyyy-MM-dd HH:mm:ss"),
                outPlatformShopId = rawDouDianOrder.ShopId.Value.ToString(),
                outPlatformShopNameCn = rawDouDianOrder.ShopName
            };

            jdcptParam.encryptedOrder = 1;
        }
        #endregion

        #region 京东VOP订单处理

        /// <summary>
        /// 处理京东VOP订单
        /// </summary>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        public async System.Threading.Tasks.Task DisposeJDVOPOrder(ThirdPartyOrderBuyTask task, Order order, List<OrderDetail> orderDetailList)
        {
            var historySerivce = new OrderHistoryService();
            List<OrderSkuMapping> successCreated3TPOrders = new List<OrderSkuMapping>();//创建成功的京东订单

            try
            {
                #region 预算控制
                PlatformBrokerageConfig pbConfig = platformBrokerageConfigRep.GetByMallAndChannel(order.MallID, order.ChannelID);
                //有渠道配置且打开了预算控制
                if (pbConfig != null && pbConfig.OpenBudgetControl)
                {
                    //获取要占用的清结算中心的资金
                    decimal sumAmount = GetSettlementAmount(order, orderDetailList);

                    ThirdParty.Service.Impl.ResponseModel<MallSettlementPreResponse> preResponse = await CallSettlementPre(order, sumAmount);
                    if (preResponse.Code != (int)Code.CodeEnum.Success)
                    {
                        //创建订单失败
                        string logContent = string.Format("创建京东VOP订单失败，原因: {0}", preResponse.Msg);
                        CompleteTask(order, ThirdPartyOrderStatus.CreateFailed, logContent, task, OrderBuyTaskStatus.Failed);
                        historySerivce.AddOneOrderHistory(order.ID, 0, "后台任务系统", logContent, OrderOperateType.Order_Create_3tp);
                        await AlarmService.GetInstance.ThirdOrderAlarm($"【京东VOP】订单创建失败：{order.OrderNo}-{logContent}");
                        return;
                    }

                    //标记为该订单做过预算控制
                    orderExpandRep.UpdateBudgetControl(order.ID, true, (double)sumAmount);
                }
                #endregion



                #region 提交订单

                var submitOrderResponse = VOP_SubmitOrder(order, orderDetailList);

                if (!submitOrderResponse.Success)
                {
                    //创建订单失败
                    string logContent = string.Format("创建京东VOP订单失败，原因: {0}", submitOrderResponse.ResultMessage);
                    CompleteTask(order, ThirdPartyOrderStatus.CreateFailed, logContent, task, OrderBuyTaskStatus.Failed);
                    historySerivce.AddOneOrderHistory(order.ID, 0, "后台任务系统", logContent, OrderOperateType.Order_Create_3tp);
                    await AlarmService.GetInstance.ThirdOrderAlarm($"【京东VOP】订单创建失败：{order.OrderNo}-{logContent}");
                    //确认预算占用结果
                    await CallSettlementEnsure(order, TransactionStatus.RollBack);
                    return;
                }

                #endregion

                #region 创建VOP订单与sku关联关系

                long jdvop_orderId = submitOrderResponse.Result.jdOrderId;
                foreach (var orderDetail in orderDetailList)
                {
                    successCreated3TPOrders.Add(new OrderSkuMapping()
                    {
                        OrderID = order.ID,
                        OrderDetailID = orderDetail.ID,
                        ThirdPartyOrderNo = jdvop_orderId.ToString(),
                        ParentTPOrderNo = jdvop_orderId.ToString(),
                        ThirdPartySkuID = Convert.ToInt64(orderDetail.ProductSpecCode),
                        ThirdPartyOrderStatus = ThirdPartyOrderStatus.Payed,//由JCQ通知创建成功与否
                        ReceivableAmount = orderDetailList.Sum(x => x.CostPrice.Value) + order.JDSendPostFee,
                        ProductSource3TP = ProductSource3TP.JDVOP,
                    });
                }

                AddSkuMappings(successCreated3TPOrders);  //已经创建成功的订单保存到关联关系表中

                #endregion

                //vop订单创建成功后，默认支付成功，如果支付失败，交由【支付失败消息通知】处理
                CompleteTask(order, ThirdPartyOrderStatus.Payed, "", task, OrderBuyTaskStatus.Completed);//全部创建成功后，设置任务完成

                //确认预算占用结果
                await CallSettlementEnsure(order, TransactionStatus.Ensure);
            }
            catch (Exception ex)
            {
                CompleteTask(order, ThirdPartyOrderStatus.CreateFailed, ex.Message, task, OrderBuyTaskStatus.Failed);
                historySerivce.AddOneOrderHistory(order.ID, 0, "后台任务系统", "京东下单失败，" + ex.Message, OrderOperateType.None);//记录订单历史
            }
        }

        /// <summary>
        /// 调用清结算中心资金预占用结果确认接口
        /// </summary>
        /// <param name="order"></param>
        /// <param name="tStatus"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task CallSettlementEnsure(Order order, TransactionStatus tStatus)
        {
            MallSettlementEnsureRequest ensureRequest = new MallSettlementEnsureRequest()
            {
                MallID = order.MallID,
                CashPlatformID = SettlementConfig.CashPlatformID,
                CashBusinessID = SettlementConfig.CashBusinessID_VOP,
                PreType = PreType.Use,
                RefID = order.OrderNo,
                TransactionStatus = tStatus
            };
            await MallSettlementEnsureService.GetInstance.Execute(ensureRequest, order.MallID, order.OrderNo);
        }

        /// <summary>
        /// 调用清结算中心资金预占用接口
        /// </summary>
        /// <param name="order"></param>
        /// <param name="sumAmount"></param>
        /// <returns></returns>
        private async Task<ThirdParty.Service.Impl.ResponseModel<MallSettlementPreResponse>> CallSettlementPre(Order order, decimal sumAmount)
        {
            MallSettlementPreRequest preRequest = new MallSettlementPreRequest()
            {
                MallID = order.MallID,
                CashPlatformID = SettlementConfig.CashPlatformID,
                CashBusinessID = SettlementConfig.CashBusinessID_VOP,
                Ispno = JDVOPConfig.AppKey,
                RefID = order.OrderNo,
                PreType = PreType.Use,
                Amount = sumAmount * 100,
                OptionTime = DateTime.Now,
                CreatorID = order.UID,
                Creator = order.UserName
            };
            ThirdParty.Service.Impl.ResponseModel<MallSettlementPreResponse> preResponse = await MallSettlementPreService.GetInstance.Execute(preRequest, order.MallID, order.OrderNo);
            return preResponse;
        }

        /// <summary>
        /// 获取要占用的清结算中心的资金
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        private decimal GetSettlementAmount(Order order, List<OrderDetail> orderDetailList)
        {
            //获取总的要消耗的预算
            decimal sumAmount = 0;
            foreach (var orderDetail in orderDetailList)
            {
                sumAmount += orderDetail.CostPrice.Value * (decimal)(orderDetail.Quantity - orderDetail.BackQuantity);
            }
            //加上运费
            sumAmount += order.PostFee;

            return sumAmount;
        }

        /// <summary>
        /// VOP创建订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="shipmentType"></param>
        /// <returns></returns>
        public JDVOPRpcResult<QueryOrderOpenModel> VOP_SubmitOrder(Order order, List<OrderDetail> orderDetailList)
        {
            JDVOPRpcResult<QueryOrderOpenModel> result = new JDVOPRpcResult<QueryOrderOpenModel>();
            using (EFContext context = new EFContext())
            {
                #region 商品价格获取，VOP订单价格必须使用其对应公共商品库层价格体系中的成本价

                var propertyValueIds = orderDetailList.Select(x => x.PropertyValueIds).Distinct().ToList();
                List<ProductSpec> productSpecs = context.ProductSpecDB.Where(x => propertyValueIds.Contains(x.PropertyValueIds)).ToList();

                var productSpecIds = productSpecs.Select(x => x.ID).ToList();
                List<ProductSpecExpenses> productSpecExpenses = context.ProductSpecExpensesDB.Where(x => x.MallID == 0 && productSpecIds.Contains(x.ProductSpecID)).ToList();

                #endregion

                #region 商品信息
                List<SkuInfoOrderOpenReq> skuInfoList = new List<SkuInfoOrderOpenReq>();
                foreach (var orderDetail in orderDetailList)
                {
                    var productSpec = productSpecs.FirstOrDefault(x => x.PropertyValueIds == orderDetail.PropertyValueIds);
                    var productSpecExpense = productSpecExpenses.FirstOrDefault(x => x.ProductSpecID == productSpec.ID);

                    SkuInfoOrderOpenReq orderSku = new SkuInfoOrderOpenReq()
                    {
                        skuUnitPrice = productSpecExpense.CostPrice,
                        skuId = orderDetail.ProductSpecCode,
                        skuNum = orderDetail.Quantity - orderDetail.BackQuantity
                    };
                    skuInfoList.Add(orderSku);
                }
                #endregion

                #region 发票信息
                InvoiceInfoOrderOpenReq invoiceInfo = new InvoiceInfoOrderOpenReq()
                {
                    invoiceCompanyName = "南京猫酷科技股份有限公司",
                    invoiceType = 2,
                    invoiceContentType = 1,
                    invoicePutType = 2,
                    invoiceSelectedTitle = 5,
                    invoiceName = "路赛君",
                    invoicePhone = "15801291891",
                    invoiceAddress = "北京市通州区科创十二街与经海路交叉口京东总部2号楼A座9层",
                    invoiceRegCompanyName = "南京猫酷科技股份有限公司",
                    invoiceRegCode = "320114084183819",
                    invoiceRegAddress = "南京市雨花台区凤集大道15号61幢104室",
                    invoiceRegPhone = "18220503176",
                    invoiceRegBank = "中国工商银行股份有限公司南京铁心桥支行",
                    invoiceRegBankAccount = "4301030009100041008",
                    invoiceProvinceId = 1,
                    invoiceCityId = 2810,
                    invoiceCountyId = 51081,
                    invoiceTownId = 0
                };

                #endregion

                #region 收货人信息

                //转换京东VOP需要的省市区ID
                JDVOPRpcResult<QueryAreaFourIdOpenRespModel> queryAreaIdResponse = JDVOPService.GetInstance.QueryAreaIdByDetailStr(order.MallID, order.Address());
                if (!queryAreaIdResponse.Success
                     || queryAreaIdResponse.Result.ProvinceId <= 0
                     || queryAreaIdResponse.Result.CityId <= 0
                     || queryAreaIdResponse.Result.CountyId <= 0)
                {
                    result.Success = false;
                    result.ResultMessage = "地址转换失败，请修改地址";
                    return result;
                }

                ConsigneeInfoOrderOpenReq consigneeInfo = new ConsigneeInfoOrderOpenReq()
                {
                    consigneeName = order.Receiver,
                    consigneeProvinceId = queryAreaIdResponse.Result.ProvinceId,
                    consigneeCityId = queryAreaIdResponse.Result.CityId,
                    consigneeCountyId = queryAreaIdResponse.Result.CountyId,
                    consigneeTownId = queryAreaIdResponse.Result.TownId,
                    consigneeAddress = order.Address(),
                    consigneeZip = string.IsNullOrEmpty(order.ZipCode) ? "100001" : order.ZipCode,
                    consigneeMobile = order.ReceiverPhone,
                    consigneeEmail = "test@jd.com",
                    consigneePhone = order.ReceiverPhone,
                };
                #endregion

                SubmitOrderOpenReq request = new SubmitOrderOpenReq()
                {
                    customerName = order.UserName,
                    remark = order.ClientRemark + " " + order.UserRemark,
                    submitStateType = 1,
                    thirdOrderId = order.ID.ToString(),
                    skuInfoList = skuInfoList,
                    paymentInfo = new PaymentInfoOrderOpenReq() { paymentType = 4 },
                    invoiceInfo = invoiceInfo,
                    consigneeInfo = consigneeInfo
                };

                return JDVOPService.GetInstance.VopOrderSubmitOrder(order.MallID, request);
            }
        }
        #endregion

        /// <summary>
        /// 任务完成
        /// </summary>
        /// <param name="order"></param>
        /// <param name="tpOrderStatus"></param>
        /// <param name="task"></param>
        /// <param name="orderBuyTaskStatus"></param>
        /// <param name="tpOrderStatusMsg"></param>
        public void CompleteTask(Order order, ThirdPartyOrderStatus tpOrderStatus, string tpOrderStatusMsg, ThirdPartyOrderBuyTask task, Enum.OrderBuyTaskStatus orderBuyTaskStatus)
        {
            ///最后一次执行时，设置订单状态
            if (order != null)
            {
                if (orderBuyTaskStatus == OrderBuyTaskStatus.Completed || (orderBuyTaskStatus == OrderBuyTaskStatus.Failed && task.ExcuteCount == 2))
                {
                    if (orderBuyTaskStatus == OrderBuyTaskStatus.Completed)
                    {
                        order.OrderStatus = OrderStatus.Accepted;//全部支付成功后，订单状态为已受理
                    }
                    //设置订单状态
                    order.ThirdPartyOrderStatus = tpOrderStatus;
                    order.ThirdPartyOrderStatusMsg = tpOrderStatusMsg;
                    using (UnitOfWork work = new UnitOfWork())
                    {
                        work.OrderRep.UpdateOrder(order.ID, order.OrderStatus, order.ThirdPartyOrderStatus, tpOrderStatusMsg);
                    }
                    //context.Update(order);
                    //context.SaveChanges();
                }
            }

            //设置任务状态
            ThirdPartyOrderBuyTaskRep.SetTaskStatus(task.ID, orderBuyTaskStatus);
        }

        public void CompleteTaskForRMIS(Order order, ThirdPartyOrderStatus tpOrderStatus, ThirdPartyOrderBuyTask task, Enum.OrderBuyTaskStatus orderBuyTaskStatus)
        {
            ///最后一次执行时，设置订单状态
            if (order != null)
            {
                //设置订单状态
                order.ThirdPartyOrderStatus = tpOrderStatus;
                //context.Update(order);
                //context.SaveChanges();
                UpdOrderThirdPartyOrderStatus(order.ID, tpOrderStatus);
            }

            //设置任务状态
            ThirdPartyOrderBuyTaskRep.SetTaskStatus(task.ID, orderBuyTaskStatus);
        }

        private void UpdOrderThirdPartyOrderStatus(long orderID, ThirdPartyOrderStatus thirdPartyOrderStatus)
        {
            using (EFContext context = new EFContext())
            {

                var sql = @"update `order` set ThirdPartyOrderStatus=@ThirdPartyOrderStatus,UpdateTime=@now where ID = @orderId;";
                MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@now",DateTime.Now),
                new MySqlParameter("@thirdPartyOrderStatus",(int)thirdPartyOrderStatus),
                new MySqlParameter("@orderId",orderID)

            };
                context.Database.ExecuteSqlCommand(sql, parms);
                context.SaveChanges();
            }
        }


        /// <summary>
        /// 更新或者新增JD订单与猫酷订单关联关系表
        /// </summary>
        /// <param name="ThirdPartyOrderMapList"></param>
        public void AddSkuMappings(List<OrderSkuMapping> successCreated3TPOrders)
        {
            if (successCreated3TPOrders.Count > 0)
            {
                OrderSkuMappingRep.InsertBatch(successCreated3TPOrders);
            }
        }
    }
}
