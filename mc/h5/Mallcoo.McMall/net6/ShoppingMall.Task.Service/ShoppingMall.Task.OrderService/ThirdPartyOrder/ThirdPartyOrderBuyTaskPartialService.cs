using MongoDB.Driver;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Entity;
using ShoppingMall.Entity.RMIS;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Impl.RMIS;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Request.RMIS_Order;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Request.RMIS_Return;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

namespace ShoppingMall.Task.OrderService
{
    public partial class ThirdPartyOrderBuyTaskService
    {

        RMISInOutStoreTaskRepository rmisInOutStoreTaskRep => RepositoryContainer.Resolve<RMISInOutStoreTaskRepository>();

        OrderDetailExpandRepository orderDetailExpandRep => RepositoryContainer.Resolve<OrderDetailExpandRepository>();

        MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        /// <summary>
        /// 处理昂捷订单
        /// </summary>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        public void DisposeRMISOrder(ThirdPartyOrderBuyTask task, Order order, List<OrderDetail> orderDetailList, List<OrderPromotionDetail> orderPromotionDetails)
        {
            var historySerivce = new OrderHistoryService();
            //获取订单明细拓展信息
            var orderDetailExpandList = orderDetailExpandRep.GetList(x => x.OrderID == order.ID);
            var mallConfig = mallConfigRep.GetByMallID(order.MallID);
            try
            {
                List<RMIS_OrderBill> rmis_OrderBills = new List<RMIS_OrderBill>();
                List<RMIS_OrderDetail> rmis_orderDetails = new List<RMIS_OrderDetail>();
                List<RMIS_OrderPay> rmis_OrderPays = new List<RMIS_OrderPay>();

                //订单号截取
                string oId = RMIS_APIUtil.GetInstance.ConvertOrderNoToRMIS(order.OrderNo);
                string storeId = RMIS_APIUtil.GetInstance.GetStoreID(order.MallID, MallConfigRep.GetByMallID);
                #region RMIS_OrderBill汇总

                RMIS_OrderBill rmis_OrderBill = new RMIS_OrderBill()
                {
                    oId = oId,
                    acId = storeId,
                    cMemberId = order.CardNo,
                    cOrderDateTime = order.CreateTime,
                    cPayType = ThirdParty.Service.Model.RMIS.CPayType.CBD.ToString(),
                    cType = ThirdParty.Service.Model.RMIS.CType.online.ToString(),
                    cAuditDatetime = order.PayTime.HasValue ? order.PayTime.Value : order.CreateTime,
                    cProcessStatus = "1",
                    payState = "1",
                    orderTotal = order.TotalPrice3,//需要包含运费
                    orderHasPayPrice = order.TotalPrice3,//需要包含运费
                    isDeliveryPoint = order.DeliverType == DeliverType.StorePickup ? 1 : 0,
                    cOrderType = ThirdParty.Service.Model.RMIS.COrderType.common.ToString(),
                    totalDeliveryPrice = order.PostFee.ToString(),
                    cFreightAlter = order.OrlPostFee - order.PostFee,
                };

                //如果是自提，则必须传入自提地址
                //自提点和自提有效期范围默认取第一个商品的数据
                //获取自提有效期范围
                var orderDetailPickup = OrderDetailPickUpRep.Get(x => x.OrderID == order.ID);
                if (rmis_OrderBill.isDeliveryPoint == 1)
                {
                    string cDeliverAddress = "";
                    if (orderDetailPickup != null)
                    {
                        cDeliverAddress = orderDetailPickup.ProvinceName + orderDetailPickup.CityName + orderDetailPickup.DistrictName + orderDetailPickup.Address;
                    }
                    else
                    {
                        var productPickUpConfig = ProductPickUpConfigRep.GetList(orderDetailList.Select(o => o.ProductID).ToList());
                        if (productPickUpConfig != null && productPickUpConfig.Count > 0)
                        {
                            #region 获取自提地址

                            long storePickUpConfigID = productPickUpConfig.FirstOrDefault().StorePickUpConfigID;

                            var storePickUpConfig = StorePickUpConfigRepo.Get(o => o.ID == storePickUpConfigID);

                            if (storePickUpConfig != null)
                            {
                                var regionList = RegionRepo.GetList(o => o.ID == (int)storePickUpConfig.ProvinceID || o.ID == (int)storePickUpConfig.CityID || o.ID == (int)storePickUpConfig.DistrictID);
                                var region = regionList.ToDictionary(o => o.ID);
                                if (region.ContainsKey((int)storePickUpConfig.ProvinceID))
                                {
                                    cDeliverAddress += region[(int)storePickUpConfig.ProvinceID].Name;
                                }
                                if (region.ContainsKey((int)storePickUpConfig.CityID))
                                {
                                    cDeliverAddress += region[(int)storePickUpConfig.CityID].Name;
                                }
                                if (region.ContainsKey((int)storePickUpConfig.DistrictID))
                                {
                                    cDeliverAddress += region[(int)storePickUpConfig.DistrictID].Name;
                                }
                                cDeliverAddress += storePickUpConfig.Address;
                            }

                            #endregion
                        }
                    }
                    rmis_OrderBill.cDeliverAddress = string.IsNullOrEmpty(cDeliverAddress) ? "未获取到自提地址" : cDeliverAddress;



                    rmis_OrderBill.cName = order.UserName;
                    rmis_OrderBill.cTelephone = order.Mobile;


                    rmis_OrderBill.cArriveTime = orderDetailPickup == null ? DateTime.Now.AddYears(1).ToString("yyyy-MM-dd HH:MM:ss") : orderDetailPickup.PickUpStartDate.ToString("yyyy-MM-dd HH:MM:ss") + " - " + (orderDetailPickup.PickUpExpire.HasValue ? orderDetailPickup.PickUpExpire.Value.ToString("yyyy-MM-dd HH:MM:ss") : orderDetailPickup.PickUpStartDate.AddYears(1).ToString("yyyy-MM-dd HH:MM:ss"));
                }




                #endregion

                #region RMIS_OrderDetail 汇总

                var orderExpand = orderExpandRep.Get(x => x.OrderID == order.ID);
                foreach (var orderDetail in orderDetailList)
                {
                    //非组合商品
                    RMIS_OrderService.GetInstance.GetRmisOrderDetails(rmis_orderDetails, oId, orderDetail, orderDetailExpandList, orderDetail.Quantity, Convert.ToDecimal(orderDetail.SubTotalPrice2), orderPromotionDetails, mallConfig, orderExpand,new List<OrderPromotionDetail>());
                    //组合商品
                    RMIS_OrderService.GetInstance.GetRmisOrderDetailsForComb(rmis_orderDetails, oId, orderDetail, orderDetailExpandList, orderDetail.Quantity, Convert.ToDecimal(orderDetail.SubTotalPrice2), orderPromotionDetails, mallConfig, orderExpand,new List<OrderPromotionDetail>());
                }

                #endregion

                rmis_OrderPays = RMIS_OrderService.GetInstance.GetOrderPays(order, orderPromotionDetails, orderExpand, mallConfig, oId,new List<OrderPromotionDetail>());
                rmis_OrderBill.cGdsAlter = rmis_orderDetails.Sum(x => x.cAlterAmount);//总的优惠金额
                rmis_OrderBill.orderTotal = rmis_OrderBill.orderHasPayPrice = rmis_OrderPays.Sum(x => x.cPayAmount);//重新计算总的支付金额
                rmis_OrderBills.Add(rmis_OrderBill);

                #region RMIS_OrderPays 汇总
                #endregion

                //添加分摊信息
                List<RMIS_OrderPayshare> rmis_OrderPayshares = RMIS_OrderService.GetInstance.GetOrderPayshares(oId, rmis_orderDetails, orderDetailList, orderPromotionDetails, orderDetailExpandList,
                    new List<OrderDetail>(), new List<OrderPromotionDetail>(), 0, true);


                // 添加订单损失信息
                List<RMIS_OrderLost> rmis_OrderLost = RMIS_OrderService.GetInstance.GetOrderLost(oId, storeId, rmis_orderDetails, orderDetailList, orderPromotionDetails, orderDetailExpandList,
                    new List<OrderDetail>(), new List<OrderPromotionDetail>(), 0, false);

                #region 增加销售单

                RMIS_CreateSalesOrderRequest request = new RMIS_CreateSalesOrderRequest()
                {
                    OrderBill = rmis_OrderBills,
                    OrderDetail = rmis_orderDetails,
                    OrderPay = rmis_OrderPays,
                    OrderPayshare = rmis_OrderPayshares,
                    OrderLost = rmis_OrderLost
                };

                var response = RMIS_OrderService.GetInstance.InvokeRMISAPI<object>(order.MallID, request, RMISApiUrl.ADD_ORDER);

                if (!response.IsSuccess)
                {
                    CompleteTaskForRMIS(order, ThirdPartyOrderStatus.CreateFailed, task, OrderBuyTaskStatus.Failed);
                    historySerivce.AddOneOrderHistory(order.ID, 0, "后台任务系统", "昂捷下单失败，" + response.Message, OrderOperateType.None);//记录订单历史

                }
                else
                {
                    CompleteTaskForRMIS(order, ThirdPartyOrderStatus.Payed, task, OrderBuyTaskStatus.Completed);//全部创建成功后，设置任务完成
                    historySerivce.AddOneOrderHistory(order.ID, 0, "后台任务系统", "昂捷下单成功，", OrderOperateType.Order_Create_3tp);//记录订单历史
                    //未开启自提备货 订单自动出库
                    if (!order.IsOpenStockUp)
                    {
                        RMISOrderBusiness.GetInstance.AddRMISInOutStoreTask(order);
                    }
                }

                #endregion

            }
            catch (Exception ex)
            {
                CompleteTaskForRMIS(order, ThirdPartyOrderStatus.CreateFailed, task, OrderBuyTaskStatus.Failed);
                historySerivce.AddOneOrderHistory(order.ID, 0, "后台任务系统", "昂捷下单失败，" + ex.Message, OrderOperateType.None);//记录订单历史
            }
            finally
            {
                if (task.ExcuteCount >= 2)
                {
                    //重试次数已到最大，直接帮用户退款
                    AutoRefund(orderDetailList);
                }
            }
        }



        /// <summary>
        /// 自动退款
        /// </summary>
        /// <param name="orderDetails"></param>        
        private static void AutoRefund(List<OrderDetail> orderDetails)
        {
            foreach (var item in orderDetails)
            {
                var request = (new AutoRefundRequest()
                {
                    MallID = item.MallID,
                    ShopID = item.ShopID,
                    UID = item.UID,
                    UName = "系统自动退款",
                    OrderID = item.OrderID,
                    OrderDetailID = item.ID,
                    BackQuantity = (int)item.Quantity,
                    ReturnNote = "",
                    ReturnReason = "第三方平台商品下单失败，已为您自动退款处理",
                    IsForce = true,
                    Timestamp = DateTime.UtcNow.ToString(),
                });
                request.Sign = SignAndValidateHelper.SignRequest(request, "shoppingmall");
                try
                {
                    //退款失败不做处理，交由商场通知用户退款
                    var result = ShoppingMall.Service.Client.APIClient.GetInstance.AutoRefundSigned(request);

                }
                catch (Exception e)
                {
                }

            }

        }

    }
}
