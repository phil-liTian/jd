using Mc.MallCardHelper;
using Mc.MVip.Contract.Model;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.X509;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Model.RMIS;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Request;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Request.RMIS_Order;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Request.RMIS_Return;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Response;
using ShoppingMall.Web.Util;
using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static MongoDB.Driver.WriteConcern;

namespace ShoppingMall.ThirdParty.Service.Impl.RMIS
{
    /// <summary>
    /// 订单相关service
    /// </summary>
    public class RMIS_OrderService
    {
        #region GetInstance
        private static Lazy<RMIS_OrderService> _lazy = new Lazy<RMIS_OrderService>(() => { return new RMIS_OrderService(); });
        public static RMIS_OrderService GetInstance => _lazy.Value;
        private RMIS_OrderService() { }
        #endregion
        #region MyRegion

        #endregion

        /// <summary>
        /// 调用RMIS接口
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="mallID"></param>
        /// <param name="request"></param>
        /// <param name="rmisAPIMethod"></param>
        /// <returns></returns>
        public RMISResponse<T> InvokeRMISAPI<T>(long mallID, BaseRequest request, string rmisAPIMethod) where T : class, new()
        {
            ApiResult<string> apiResult = MallCardOutSideHelper.AnyMallCard(new Mc.MVip.Contract.Param.AnyParam()
            {
                MallID = mallID,
                Method = rmisAPIMethod,
                Args = new List<string>() { Newtonsoft.Json.JsonConvert.SerializeObject(request) }
            });

            RMISResponse<T> response = RMISResponse<T>.SetBase(apiResult.Code.ToString(), apiResult.Message);
            if (response.Code != "1")
            {
                return response;
            }

            response = Newtonsoft.Json.JsonConvert.DeserializeObject<RMISResponse<T>>(apiResult.Data);
            if (response.HasException)
            {
                response.Code = response.Exception?.Code;
                response.Message = response.Exception?.Message;
                return response;
            }

            return response;
        }

        /// <summary>
        /// 取消销售订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="oid"></param>
        /// <returns></returns>
        public RMISResponse<T> ReturnSalesOrder<T>(Order order)
        {
            ApiResult<string> apiResult = MallCardOutSideHelper.AnyMallCard(new Mc.MVip.Contract.Param.AnyParam()
            {
                MallID = order.MallID,
                Method = RMISApiUrl.CANCEL_ORDER,
                Args = new List<string>() { RMIS_APIUtil.GetInstance.ConvertOrderNoToRMIS(order.OrderNo) }
            });

            RMISResponse<T> response = RMISResponse<T>.SetBase(apiResult.Code.ToString(), apiResult.Message);
            if (response.Code != "1")
            {
                return response;
            }

            response = Newtonsoft.Json.JsonConvert.DeserializeObject<RMISResponse<T>>(apiResult.Data);
            if (response.HasException)
            {
                response.Code = response.Exception?.Code;
                response.Message = response.Exception?.Message;
                return response;
            }

            return response;

        }

        /// <summary>
        /// 修改销售单
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="orderDetailOrl">当前退款中的退款单</param>
        /// <param name="getMallConfigFunc"></param>
        /// <returns></returns>
        public RMISResponse<T> UpdateSalesOrder<T>(Order _order, MallConfig mallConfig, OrderExpand orderExpand, List<OrderDetail> _orderDetailList, OrderDetail orderDetailOrl, Func<long, MallConfig> getMallConfigFunc, List<OrderPromotionDetail> orderPromotionDetails
            , List<OrderDetailExpand> orderDetailExpandList, List<OrderDetail> _returnOrderDetails, List<OrderPromotionDetail> returnOrderPromotionDetails) where T : class, new()
        {
            List<RMIS_OrderBill> rmis_OrderBills = new List<RMIS_OrderBill>();
            List<RMIS_OrderDetail> rmis_orderDetails = new List<RMIS_OrderDetail>();
            List<RMIS_OrderPay> rmis_OrderPays = new List<RMIS_OrderPay>();
            Order order = ModelConverter.ConvertObject<Order, Order>(_order);
            List<OrderDetail> orderDetailList = ModelConverter.ConvertObject<List<OrderDetail>, List<OrderDetail>>(_orderDetailList);
            List<OrderDetail> returnOrderDetails = ModelConverter.ConvertObject<List<OrderDetail>, List<OrderDetail>>(_returnOrderDetails);
            //订单号截取
            string oId = RMIS_APIUtil.GetInstance.ConvertOrderNoToRMIS(order.OrderNo);
            string storeId = RMIS_APIUtil.GetInstance.GetStoreID(order.MallID, getMallConfigFunc);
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
                isDeliveryPoint = order.DeliverType == DeliverType.StorePickup ? 1 : 0,
                cOrderType = ThirdParty.Service.Model.RMIS.COrderType.common.ToString(),
                totalDeliveryPrice = order.PostFee.ToString(),//运费 兼容历史数据
                cFreightAlter = (order.OrlPostFee - order.PostFee) < 0 ? 0 : (order.OrlPostFee - order.PostFee),//兼容历史数据
            };
            #endregion

            #region RMIS_OrderDetail 汇总
            List<OrderPromotionDetail> returnOrderPromotionDetailList = new List<OrderPromotionDetail>();
            List<OrderPromotionDetail> orderPromotionDetailList = new List<OrderPromotionDetail>();
            foreach (var orderDetail in orderDetailList)
            {
                var cNumber = orderDetail.Quantity - orderDetail.BackQuantity;//商品数量
                decimal subTotalPrice = Convert.ToDecimal(orderDetail.SubTotalPrice2);
                var isOtherRefunding = orderDetail.ID != orderDetailOrl.ID && orderDetail.IsRefunding;
                List<OrderPromotionDetail> _returnOrderPromotionDetails = new List<OrderPromotionDetail>();
                if (isOtherRefunding)
                {
                    var returnOrderDetail = returnOrderDetails.FirstOrDefault(x => x.OrderID == orderDetail.OrderID && x.SourceOrderDetailID == orderDetail.ID);
                    if (returnOrderDetail == null) {
                        continue;
                    }
                    //正在退款中的订单明细不能本次修改处理
                    cNumber += (returnOrderDetail?.BackQuantity ?? 0);
                    subTotalPrice += Convert.ToDecimal(returnOrderDetail?.BackPrice ?? 0);
                    orderDetail.SubTotalPoints2 = Convert.ToDouble(Convert.ToDecimal(orderDetail.SubTotalPoints2) + Convert.ToDecimal(returnOrderDetail?.BackPoints??0));
                     _returnOrderPromotionDetails = returnOrderPromotionDetails.Where(x => x.Type == OrderPromotionDetailType.OrderBack && x.OrderDetailId == returnOrderDetail.ID).ToList();
                    order.TotalPrice2 += Convert.ToDecimal(returnOrderDetail?.BackPrice ?? 0);
                    order.TotalPoints2 += Convert.ToDecimal(returnOrderDetail?.BackPoints ?? 0);
                    order.TotalPrice3 += Convert.ToDecimal(returnOrderDetail?.BackPrice ?? 0);
                    order.TotalPoints3 += Convert.ToDecimal(returnOrderDetail?.BackPoints ?? 0);
                }
                if (cNumber == 0)
                {
                    continue;//全部退完，不需要再传入
                }
                orderPromotionDetailList.AddRange(orderPromotionDetails.Where(x => x.OrderDetailId == orderDetail.ID).ToList());
                returnOrderPromotionDetailList.AddRange(_returnOrderPromotionDetails);
                //非组合商品
                GetRmisOrderDetails(rmis_orderDetails, oId, orderDetail, orderDetailExpandList, cNumber, subTotalPrice, orderPromotionDetails, mallConfig, orderExpand, _returnOrderPromotionDetails);
                //组合商品
                GetRmisOrderDetailsForComb(rmis_orderDetails, oId, orderDetail, orderDetailExpandList, cNumber, subTotalPrice, orderPromotionDetails, mallConfig, orderExpand, _returnOrderPromotionDetails);
            }

            #endregion

            // RMIS_OrderPays 汇总
            rmis_OrderPays = GetOrderPays(order, orderPromotionDetailList, orderExpand, mallConfig, oId, returnOrderPromotionDetailList);

            rmis_OrderBill.orderTotal = rmis_OrderBill.orderHasPayPrice = rmis_OrderPays.Sum(x => x.cPayAmount);

            rmis_OrderBill.cGdsAlter = rmis_orderDetails.Sum(x => x.cAlterAmount);//总的优惠金额

            rmis_OrderBills.Add(rmis_OrderBill);




            #region 添加分摊信息
            List<RMIS_OrderPayshare> rmis_OrderPayshares = GetOrderPayshares(oId, rmis_orderDetails, orderDetailList, orderPromotionDetailList, orderDetailExpandList
                , returnOrderDetails, returnOrderPromotionDetails, orderDetailOrl.ID, false);
            #endregion

            #region 添加订单损失信息
            List<RMIS_OrderLost> rmis_OrderLost = GetOrderLost(oId, storeId, rmis_orderDetails, orderDetailList, orderPromotionDetailList, orderDetailExpandList,
                returnOrderDetails, returnOrderPromotionDetails, orderDetailOrl.ID, false);
            #endregion


            #region 修改销售单

            RMIS_CreateSalesOrderRequest request = new RMIS_CreateSalesOrderRequest()
            {
                OrderBill = rmis_OrderBills,
                OrderDetail = rmis_orderDetails,
                OrderPay = rmis_OrderPays,
                OrderPayshare = rmis_OrderPayshares,
                OrderLost = rmis_OrderLost
            };

            #endregion

            return this.InvokeRMISAPI<T>(order.MallID, request, RMISApiUrl.Update_ORDER);
        }

        /// <summary>
        /// 获取OrderPays
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderPromotionDetails"></param>
        /// <param name="rmis_OrderPays"></param>
        /// <param name="oId"></param>
        public List<RMIS_OrderPay> GetOrderPays(Order order, List<OrderPromotionDetail> orderPromotionDetails, OrderExpand orderExpand, MallConfig mallConfig, string oId, List<OrderPromotionDetail> returnOrderPromotionDetailList)
        {
            List<RMIS_OrderPay> rmis_OrderPays = new List<RMIS_OrderPay>();
            if (order.TotalPrice3 > 0)
            {
                RMIS_OrderPay rmis_OrderPay = new RMIS_OrderPay
                {
                    oId = oId,
                    cAmount = order.TotalPrice3,
                    cStatus = "1",
                    cType = RMIS_APIUtil.GetInstance.GetOrderPayCType(order.PayType),
                    cPayAmount = order.TotalPrice3,
                    cPayDate = order.PayTime.Value

                };
                rmis_OrderPays.Add(rmis_OrderPay);
            }
            var couponPromotions = orderPromotionDetails?.SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.Vouchers).ToList() ?? new List<PromotionItem>();
            var  returnPromotions= returnOrderPromotionDetailList?.SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.Vouchers).ToList() ?? new List<PromotionItem>();
            if (couponPromotions.Count > 0 || returnPromotions.Count>0)
            {
                var couponAmount = couponPromotions.Sum(x => x.SubPromotionPrice);
                couponAmount += returnPromotions.Sum(x => x.BackPromotionPrice);
                RMIS_OrderPay rmis_CouponPay = new RMIS_OrderPay
                {
                    oId = oId,
                    cAmount = couponAmount,
                    cStatus = "1",
                    cType = "3线上订单补录-猫酷代金券",
                    cPayAmount = couponAmount,
                    cPayDate = order.PayTime.Value

                };
                rmis_OrderPays.Add(rmis_CouponPay);
            }
            if (order.TotalPoints2 > 0)
            {
                orderExpand = orderExpand ?? new OrderExpand();
                if (orderExpand.ProductBonus <= 0 || orderExpand.ProductMoney <= 0)
                {
                    orderExpand.ProductMoney = mallConfig.ProductMoney;
                    orderExpand.ProductBonus = mallConfig.ProductBonus;
                }
                var pointAmount = Math.Floor(order.TotalPoints2 * 100 * orderExpand.ProductMoney / orderExpand.ProductBonus) / 100;
                RMIS_OrderPay rmis_PointPay = new RMIS_OrderPay
                {
                    oId = oId,
                    cAmount = pointAmount,
                    cStatus = "1",
                    cType = "3线上订单补录-积分支付",
                    cPayAmount = pointAmount,
                    cPayDate = order.PayTime.Value
                };
                rmis_OrderPays.Add(rmis_PointPay);
            }
            return rmis_OrderPays;
        }


        /// <summary>
        /// 组合商品获取
        /// </summary>
        /// <param name="oId"></param>
        /// <param name="orderDetail"></param>
        /// <param name="orderDetailExpandList"></param>
        /// <returns></returns>
        public void GetRmisOrderDetailsForComb(List<RMIS_OrderDetail> rmis_orderDetails, string oId, OrderDetail orderDetail, List<OrderDetailExpand> orderDetailExpandList, int cNumber, decimal subTotalPrice, List<OrderPromotionDetail> orderPromotionDetails, MallConfig mallConfig, OrderExpand orderExpand, List<OrderPromotionDetail> _returnOrderPromotionDetails)
        {
            var orderDetailExpand = orderDetailExpandList.FirstOrDefault(x => x.OrderDetailID == orderDetail.ID);
            if (orderDetailExpand == null || orderDetailExpand.ThirdSkuList == null || orderDetailExpand.ThirdSkuList.Count == 0)
            {
                return;
            }
            //金额小的先计算，减少误差
            List<RMIS_ThirdSku> thirdSkuList = GetRMIS_ThirdSku(orderDetailExpand.ThirdSkuList);

            var totalSkuAmount = thirdSkuList.Sum(x => x.SkuPrice * x.Quantity);
            decimal tempTotalAmount = 0;
            int index = 1;
            int count = thirdSkuList.Count;
            var moneyoffTotalAmount = orderPromotionDetails?.Where(x => x.Type == OrderPromotionDetailType.Order && x.OrderDetailId == orderDetail.ID)?.SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.FullMoney || x.Type == PromotionType.FullQuantity)?.Sum(x => x.SubPromotionPrice) ?? 0;
            moneyoffTotalAmount+= _returnOrderPromotionDetails?.SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.FullMoney || x.Type == PromotionType.FullQuantity)?.Sum(x => x.BackPromotionPrice) ?? 0;
            // 代金券与积分支付 属于支付方式需要计算到商品的单价上
            decimal otherAmount = orderPromotionDetails?.Where(x => x.Type == OrderPromotionDetailType.Order && x.OrderDetailId == orderDetail.ID)?.SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.Vouchers)?.Sum(x => x.SubPromotionPrice) ?? 0;
            otherAmount+= _returnOrderPromotionDetails?.SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.Vouchers)?.Sum(x => x.BackPromotionPrice) ?? 0;
            if (orderDetail.SubTotalPoints2 > 0)
            {
                orderExpand = orderExpand ?? new OrderExpand();
                if (orderExpand.ProductBonus <= 0 || orderExpand.ProductMoney <= 0)
                {
                    orderExpand.ProductMoney = mallConfig.ProductMoney;
                    orderExpand.ProductBonus = mallConfig.ProductBonus;
                }
                otherAmount += Math.Floor(Convert.ToDecimal(orderDetail.SubTotalPoints2) * 100 * orderExpand.ProductMoney / orderExpand.ProductBonus) / 100;
            }
            subTotalPrice = subTotalPrice + otherAmount + moneyoffTotalAmount;
            decimal tempMoneyOffTotalAmount = 0;
            foreach (var item in thirdSkuList)
            {
                decimal _subTotalPrice = 0;
                decimal moneyoffAmount = 0;
                if (index == count)
                {
                    _subTotalPrice = subTotalPrice - tempTotalAmount;
                    moneyoffAmount = moneyoffTotalAmount - tempMoneyOffTotalAmount;
                    tempMoneyOffTotalAmount += moneyoffTotalAmount;
                }
                else
                {
                    _subTotalPrice = Math.Floor(item.SkuPrice * item.Quantity * subTotalPrice * 100 / totalSkuAmount) / 100;
                    moneyoffAmount = Math.Floor(item.SkuPrice * item.Quantity * moneyoffTotalAmount * 100 / totalSkuAmount) / 100;
                    tempMoneyOffTotalAmount += moneyoffAmount;
                }
                index++;
                tempTotalAmount += _subTotalPrice;
                int _cNumber = cNumber * item.Quantity;//多份的情况
                var cPriceDisc = Math.Floor(_subTotalPrice * 100 / _cNumber) / 100; //保留两位小数
                var offSet = _subTotalPrice - cPriceDisc * _cNumber;//如算出来的cPriceDisc=10/3=3.33,那么offSet就是0.01
                if (offSet > 0)
                {
                    decimal unitAmount = Math.Ceiling(moneyoffAmount * 100 / cNumber) / 100;//向上取整保留两位
                    rmis_orderDetails.Add(new RMIS_OrderDetail()
                    {
                        oId = oId,
                        skuId = item.SkuCode,
                        cGcode = item.SkuCode,
                        cName = item.SkuName,
                        cType = "RMB",
                        cPrice = item.SkuPrice,
                        cPriceDisc = cPriceDisc,
                        cNumber = _cNumber - 1,
                        cAlterAmount = unitAmount * (_cNumber - 1)
                    });

                    rmis_orderDetails.Add(new RMIS_OrderDetail()
                    {
                        oId = oId,
                        skuId = item.SkuCode,
                        cGcode = item.SkuCode,
                        cName = item.SkuName,
                        cType = "RMB",
                        cPrice = item.SkuPrice,
                        cPriceDisc = cPriceDisc + offSet,
                        cNumber = 1,
                        cAlterAmount = moneyoffAmount - unitAmount * (_cNumber - 1)
                    });
                }
                else
                {
                    rmis_orderDetails.Add(new RMIS_OrderDetail()
                    {
                        oId = oId,
                        skuId = item.SkuCode,
                        cGcode = item.SkuCode,
                        cName = item.SkuName,
                        cType = "RMB",
                        cPrice = item.SkuPrice,
                        cPriceDisc = cPriceDisc,
                        cNumber = _cNumber,
                        cAlterAmount = moneyoffAmount
                    });
                }
            }
        }

        /// <summary>
        /// 第三方sku调整
        /// </summary>
        /// <param name="thirdSkuList"></param>
        /// <returns></returns>
        private List<RMIS_ThirdSku> GetRMIS_ThirdSku(List<ThirdSku> thirdSkuList)
        {
            return (from a in thirdSkuList
                    group a by a.SkuCode into gp
                    select new RMIS_ThirdSku
                    {
                        SkuCode = gp.Key,
                        SkuName = gp.FirstOrDefault().SkuName,
                        SkuPrice = gp.FirstOrDefault().SkuPrice,
                        Quantity = gp.Count(),
                    }).OrderBy(x => x.SkuPrice).ToList();
        }


        /// <summary>
        /// 非组合商品获取订单明细
        /// </summary>
        /// <param name="rmis_orderDetails"></param>
        /// <param name="oId"></param>
        /// <param name="orderDetail"></param>
        public void GetRmisOrderDetails(List<RMIS_OrderDetail> rmis_orderDetails, string oId, OrderDetail orderDetail, List<OrderDetailExpand> orderDetailExpandList, int cNumber, decimal subTotalPrice, List<OrderPromotionDetail> orderPromotionDetails, MallConfig mallConfig, OrderExpand orderExpand, List<OrderPromotionDetail> _returnOrderPromotionDetails)
        {
            var orderDetailExpand = orderDetailExpandList.FirstOrDefault(x => x.OrderDetailID == orderDetail.ID);
            if (orderDetailExpand?.ThirdSkuList?.Count > 0)
            {
                return;
            }
            var moneyoffAmount = orderPromotionDetails?.Where(x => x.Type == OrderPromotionDetailType.Order && x.OrderDetailId == orderDetail.ID)?.SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.FullMoney || x.Type == PromotionType.FullQuantity)?.Sum(x => x.SubPromotionPrice) ?? 0;
            moneyoffAmount+= _returnOrderPromotionDetails.SelectMany(x=>x.PromotionItems).Where(x => x.Type == PromotionType.FullMoney || x.Type == PromotionType.FullQuantity)?.Sum(x => x.BackPromotionPrice) ?? 0;
            // 代金券与积分支付 属于支付方式需要计算到商品的单价上
            decimal otherAmount = orderPromotionDetails?.Where(x => x.Type == OrderPromotionDetailType.Order && x.OrderDetailId == orderDetail.ID)?.SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.Vouchers)?.Sum(x => x.SubPromotionPrice) ?? 0;
            otherAmount+= _returnOrderPromotionDetails?.SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.Vouchers)?.Sum(x => x.BackPromotionPrice) ?? 0;
            if (orderDetail.SubTotalPoints2 > 0)
            {
                orderExpand = orderExpand ?? new OrderExpand();
                if (orderExpand.ProductBonus <= 0 || orderExpand.ProductMoney <= 0)
                {
                    orderExpand.ProductMoney = mallConfig.ProductMoney;
                    orderExpand.ProductBonus = mallConfig.ProductBonus;
                }
                otherAmount += Math.Floor(Convert.ToDecimal(orderDetail.SubTotalPoints2) * 100 * orderExpand.ProductMoney / orderExpand.ProductBonus) / 100;
            }
            var cPriceDisc = Math.Floor(Convert.ToDecimal(subTotalPrice + otherAmount + moneyoffAmount) * 100 / cNumber) / 100; //保留两位小数
            var offSet = Convert.ToDecimal(subTotalPrice) - cPriceDisc * cNumber;//如算出来的cPriceDisc=10/3=3.33,那么offSet就是0.01

            if (offSet > 0)
            {
                decimal unitAmount = Math.Ceiling(moneyoffAmount * 100 / cNumber) / 100;//向上取整保留两位
                rmis_orderDetails.Add(new RMIS_OrderDetail()
                {
                    oId = oId,
                    skuId = orderDetail.ProductSpecCode,
                    cGcode = orderDetail.ProductSpecCode,
                    cName = orderDetail.ProductName,
                    cType = "RMB",
                    cPrice = orderDetail.Price,
                    cPriceDisc = Convert.ToDecimal(cPriceDisc),
                    cNumber = cNumber - 1,
                    cAlterAmount = unitAmount * (cNumber - 1),
                });

                rmis_orderDetails.Add(new RMIS_OrderDetail()
                {
                    oId = oId,
                    skuId = orderDetail.ProductSpecCode,
                    cGcode = orderDetail.ProductSpecCode,
                    cName = orderDetail.ProductName,
                    cType = "RMB",
                    cPrice = orderDetail.Price,
                    cPriceDisc = Convert.ToDecimal(cPriceDisc + offSet),
                    cNumber = 1,
                    cAlterAmount = moneyoffAmount - unitAmount * (cNumber - 1),
                });
            }
            else
            {
                rmis_orderDetails.Add(new RMIS_OrderDetail()
                {
                    oId = oId,
                    skuId = orderDetail.ProductSpecCode,
                    cGcode = orderDetail.ProductSpecCode,
                    cName = orderDetail.ProductName,
                    cType = "RMB",
                    cPrice = orderDetail.Price,
                    cPriceDisc = Convert.ToDecimal(cPriceDisc),
                    cNumber = cNumber,
                    cAlterAmount = moneyoffAmount,
                });
            }
        }



        /// <summary>
        /// 增加销售退单
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="returnOrder"></param>
        /// <param name="order"></param>
        /// <param name="returnOrderDetails">退单明细</param>
        /// <param name="getMallConfigFunc"></param>
        /// <returns></returns>
        public RMISResponse<T> RMIS_AddReturnSalesOrder<T>(ReturnOrder returnOrder, Order order, MallConfig mallConfig, OrderExpand orderExpand, List<OrderDetail> returnOrderDetails, Func<long, MallConfig> getMallConfigFunc, List<OrderPromotionDetail> orderPromotionDetails, List<OrderDetailExpand> orderDetailExpandList) where T : class, new()
        {

            List<RMIS_OrderBillR> rmis_OrderBills = new List<RMIS_OrderBillR>();
            List<RMIS_OrderDetailR> rmis_orderDetails = new List<RMIS_OrderDetailR>();
            List<RMIS_OrderPayR> rmis_OrderPays = new List<RMIS_OrderPayR>();
            string rid = RMIS_APIUtil.GetInstance.ConvertRefundNoToRMIS(returnOrder.RefundNo);
            string oid = RMIS_APIUtil.GetInstance.ConvertOrderNoToRMIS(order.OrderNo);
            string storeId = RMIS_APIUtil.GetInstance.GetStoreID(order.MallID, getMallConfigFunc);
            #region RMIS_OrderBillR汇总
            decimal returnPostFee = returnOrder.ReturnAmount - returnOrderDetails.Sum(x => (decimal)x.BackPrice);
            RMIS_OrderBillR rmis_OrderBillR = new RMIS_OrderBillR()
            {
                rId = rid,
                acId = storeId,
                cApplyTime = returnOrder.ApplyReturnTime,
                cRetPrice = returnOrder.ReturnAmount - returnPostFee,
                cRealRetPrice = returnOrder.ReturnAmount,
                oId = oid,
                cOrderType = COrderType.common.ToString(),
                cType = CType.online.ToString(),
                cPickFreightBear = "1",
                warehousingLogistics = ((int)WarehousingLogistics.CustomerSentBack).ToString(),
                cPickUserName = order.UserName,
                cReturnMode = ((int)CReturnMode.Express).ToString(),
                cRetStatus = "1",// 标记为已退款
                warehousingState = ((int)WarehousingState.Confirm).ToString(),
                cMemberId = order.CardNo,
                cPickFreight = returnPostFee,
                cFreightAlter = 0,//售前退款 最后一笔退款才退运费，但是昂捷这边最后退款是直接取消订单了，售后不退运费
            };


            #endregion

            #region RMIS_OrderDetail 汇总

            foreach (var orderDetail in returnOrderDetails)
            {
                decimal otherAmount = orderPromotionDetails?.Where(x => x.Type == OrderPromotionDetailType.OrderBack && x.ReturnOrderID == returnOrder.ID && x.OrderDetailId == orderDetail.ID).SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.Vouchers)?.Sum(x => x.BackPromotionPrice) ?? 0;
                if (orderDetail.BackPoints > 0)
                {
                    orderExpand = orderExpand ?? new OrderExpand();
                    if (orderExpand.ProductBonus <= 0 || orderExpand.ProductMoney <= 0)
                    {
                        orderExpand.ProductMoney = mallConfig.ProductMoney;
                        orderExpand.ProductBonus = mallConfig.ProductBonus;
                    }
                    otherAmount += Math.Floor(Convert.ToDecimal(orderDetail.BackPoints) * 100 * orderExpand.ProductMoney / orderExpand.ProductBonus) / 100;
                }
                var orderDetailExpand = orderDetailExpandList.FirstOrDefault(x => x.OrderDetailID == orderDetail.SourceOrderDetailID);
                if (orderDetailExpand?.ThirdSkuList?.Count > 0)
                {
                    GetRMISOrderDetailRForComb(rid, oid, rmis_orderDetails, orderDetail, orderDetailExpand, orderPromotionDetails, otherAmount, returnOrder);
                    continue;
                }
                GetRMISOrderDetailR(orderPromotionDetails, rmis_orderDetails, rid, oid, orderDetail, otherAmount, returnOrder);
            }

            #endregion
            rmis_OrderBillR.cGdsAlter = rmis_orderDetails.Sum(x => x.cAlterAmount);//总的优惠金额

            // rmis_OrderPays 汇总
            rmis_OrderPays = GetReturnOrderPays(returnOrder, order, orderExpand, mallConfig, orderPromotionDetails, rid, oid);
            rmis_OrderBillR.cRealRetPrice = rmis_OrderBillR.cRetPrice = rmis_OrderPays.Sum(x => x.cPayAmount);
            rmis_OrderBillR.cRealRetPrice += returnPostFee;
            rmis_OrderBills.Add(rmis_OrderBillR);
            #region 添加分摊信息
            List<RMIS_OrderPayshareR> rmis_OrderPayshares = GetOrderPaysharesR(rid, rmis_orderDetails, returnOrderDetails, orderPromotionDetails, returnOrder, orderDetailExpandList);
            #endregion

            #region 添加订单损失信息
            List<RMIS_OrderLostR> rmis_OrderLost = GetOrderLostR(rid, storeId, rmis_orderDetails, returnOrderDetails, orderPromotionDetails, returnOrder, orderDetailExpandList);
            #endregion

            RMIS_AddReturnSalesOrderRequest request = new RMIS_AddReturnSalesOrderRequest()
            {
                OrderBill = rmis_OrderBills,
                OrderDetail = rmis_orderDetails,
                OrderPay = rmis_OrderPays,
                OrderPayshare = rmis_OrderPayshares,
                OrderLost = rmis_OrderLost
            };

            return this.InvokeRMISAPI<T>(order.MallID, request, RMISApiUrl.ADD_RETURN_ORDER);
        }

        private static void GetRMISOrderDetailR(List<OrderPromotionDetail> orderPromotionDetails, List<RMIS_OrderDetailR> rmis_orderDetails, string rid, string oid, OrderDetail orderDetail, decimal otherAmount, ReturnOrder returnOrder)
        {
            var moneyoffAmount = orderPromotionDetails?.Where(x => x.Type == OrderPromotionDetailType.OrderBack && x.ReturnOrderID == returnOrder.ID)?.SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.FullMoney || x.Type == PromotionType.FullQuantity)?.Sum(x => x.BackPromotionPrice) ?? 0;
            decimal backPrice = Convert.ToDecimal(orderDetail.BackPrice) + otherAmount + moneyoffAmount;
            var cNumber = orderDetail.BackQuantity;
            var cPriceDisc = Math.Floor(backPrice * 100 / orderDetail.BackQuantity) / 100; //保留两位小数
            var offSet = Convert.ToDecimal(backPrice) - cPriceDisc * orderDetail.BackQuantity;//如算出来的cPriceDisc=10/3=3.33,那么offSet就是0.01

            if (offSet > 0)
            {
                decimal unitAmount = Math.Ceiling(moneyoffAmount * 100 / cNumber) / 100;//向上取整保留两位
                rmis_orderDetails.Add(new RMIS_OrderDetailR()
                {
                    rId = rid,
                    oId = oid,
                    skuId = orderDetail.ProductSpecCode,
                    cGcode = orderDetail.ProductSpecCode,
                    cName = orderDetail.ProductName,
                    cType = "RMB",
                    cPrice = orderDetail.Price,
                    cNumber = cNumber - 1,
                    cAftermarketPrice = cPriceDisc,
                    cAftermarketTotal = cPriceDisc * (cNumber - 1),
                    cAlterAmount = unitAmount * (cNumber - 1)
                });

                rmis_orderDetails.Add(new RMIS_OrderDetailR()
                {
                    rId = rid,
                    oId = oid,
                    skuId = orderDetail.ProductSpecCode,
                    cGcode = orderDetail.ProductSpecCode,
                    cName = orderDetail.ProductName,
                    cType = "RMB",
                    cPrice = orderDetail.Price,
                    cNumber = 1,
                    cAftermarketPrice = cPriceDisc + offSet,
                    cAftermarketTotal = cPriceDisc + offSet,
                    cAlterAmount = moneyoffAmount - unitAmount * (cNumber - 1)
                });
            }
            else
            {
                rmis_orderDetails.Add(new RMIS_OrderDetailR()
                {
                    rId = rid,
                    oId = oid,
                    skuId = orderDetail.ProductSpecCode,
                    cGcode = orderDetail.ProductSpecCode,
                    cName = orderDetail.ProductName,
                    cType = "RMB",
                    cPrice = Convert.ToDecimal(orderDetail.Price),
                    cAftermarketPrice = cPriceDisc,
                    cNumber = orderDetail.BackQuantity,
                    cAftermarketTotal = backPrice,
                    cAlterAmount = moneyoffAmount
                });
            }


        }

        //获取退单Pays
        private static List<RMIS_OrderPayR> GetReturnOrderPays(ReturnOrder returnOrder, Order order, OrderExpand orderExpand, MallConfig mallConfig, List<OrderPromotionDetail> orderPromotionDetails, string rid, string oid)
        {
            List<RMIS_OrderPayR> rmis_OrderPays = new List<RMIS_OrderPayR>();
            RMIS_OrderPayR rmis_OrderPay = new RMIS_OrderPayR
            {
                rId = rid,
                oId = oid,
                cAmount = returnOrder.ReturnAmount,
                cStatus = "1",
                cType = RMIS_APIUtil.GetInstance.GetOrderPayCType(order.PayType),
                cPayAmount = returnOrder.ReturnAmount,
                cPayDate = returnOrder.ApplyReturnTime,
            };

            rmis_OrderPays.Add(rmis_OrderPay);
            var couponPromotions = orderPromotionDetails?.Where(x => x.Type == OrderPromotionDetailType.OrderBack && x.ReturnOrderID == returnOrder.ID)?.SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.Vouchers).ToList() ?? new List<PromotionItem>();
            if (couponPromotions.Count > 0)
            {
                var couponAmount = couponPromotions.Sum(x => x.BackPromotionPrice);
                RMIS_OrderPayR rmis_CouponPay = new RMIS_OrderPayR
                {
                    rId = rid,
                    oId = oid,
                    cAmount = couponAmount,
                    cStatus = "1",
                    cType = "3线上订单补录-猫酷代金券",
                    cPayAmount = couponAmount,
                    cPayDate = returnOrder.ApplyReturnTime

                };
                rmis_OrderPays.Add(rmis_CouponPay);
            }
            if (returnOrder.ReturnBonus > 0)
            {
                orderExpand = orderExpand ?? new OrderExpand();
                if (orderExpand.ProductBonus <= 0 || orderExpand.ProductMoney <= 0)
                {
                    orderExpand.ProductMoney = mallConfig.ProductMoney;
                    orderExpand.ProductBonus = mallConfig.ProductBonus;
                }
                var pointAmount = Math.Floor(returnOrder.ReturnBonus * 100 * orderExpand.ProductMoney / orderExpand.ProductBonus) / 100;
                RMIS_OrderPayR rmis_PointPay = new RMIS_OrderPayR
                {
                    rId = rid,
                    oId = oid,
                    cAmount = pointAmount,
                    cStatus = "1",
                    cType = "3线上订单补录-积分支付",
                    cPayAmount = pointAmount,
                    cPayDate = returnOrder.ApplyReturnTime
                };
                rmis_OrderPays.Add(rmis_PointPay);
            }
            return rmis_OrderPays;
        }

        /// <summary>
        /// 组合商品退单明细
        /// </summary>
        /// <param name="rid"></param>
        /// <param name="oid"></param>
        /// <param name="rmis_orderDetails"></param>
        /// <param name="orderDetail"></param>
        /// <param name="orderDetailExpand"></param>
        private void GetRMISOrderDetailRForComb(string rid, string oid, List<RMIS_OrderDetailR> rmis_orderDetails, OrderDetail orderDetail, OrderDetailExpand orderDetailExpand, List<OrderPromotionDetail>? orderPromotionDetails, decimal otherAmount, ReturnOrder returnOrder)
        {
            List<RMIS_ThirdSku> thirdSkuList = GetRMIS_ThirdSku(orderDetailExpand.ThirdSkuList);
            var totalSkuAmount = thirdSkuList.Sum(x => x.SkuPrice * x.Quantity);
            decimal tempTotalAmount = 0;
            int index = 1;
            int count = thirdSkuList.Count;
            int cNumber = orderDetail.BackQuantity;
            var moneyoffAmount = orderPromotionDetails?.Where(x => x.Type == OrderPromotionDetailType.OrderBack && x.ReturnOrderID == returnOrder.ID)?.SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.FullMoney || x.Type == PromotionType.FullQuantity)?.Sum(x => x.BackPromotionPrice) ?? 0;
            decimal subTotalPrice = Convert.ToDecimal(orderDetail.BackPrice) + otherAmount + moneyoffAmount;
            decimal tempMoneyoffAmount = 0;
            foreach (var item in thirdSkuList)
            {
                decimal _subTotalPrice = 0;
                decimal _moneyoffAmount = 0;
                if (index == count)
                {
                    _subTotalPrice = Convert.ToDecimal(subTotalPrice) - tempTotalAmount;
                    _moneyoffAmount = moneyoffAmount - tempMoneyoffAmount;
                }
                else
                {
                    _subTotalPrice = Math.Floor(item.SkuPrice * item.Quantity * subTotalPrice * 100 / totalSkuAmount) / 100;
                    _moneyoffAmount = Math.Floor(item.SkuPrice * item.Quantity * moneyoffAmount * 100 / totalSkuAmount) / 100;
                }
                index++;
                tempTotalAmount += _subTotalPrice;
                tempMoneyoffAmount += _moneyoffAmount;
                int _cNumber = cNumber * item.Quantity;
                var cPriceDisc = Math.Floor(_subTotalPrice * 100 / _cNumber) / 100; //保留两位小数
                var offSet = _subTotalPrice - cPriceDisc * orderDetail.BackQuantity;
                if (offSet > 0)
                {
                    decimal unitAmount = Math.Ceiling(_moneyoffAmount * 100 / _cNumber) / 100;//向上取整保留两位
                    rmis_orderDetails.Add(new RMIS_OrderDetailR()
                    {
                        rId = rid,
                        oId = oid,
                        skuId = item.SkuCode,
                        cGcode = item.SkuCode,
                        cName = item.SkuName,
                        cType = "RMB",
                        cPrice = orderDetail.Price,
                        cNumber = _cNumber - 1,
                        cAftermarketPrice = cPriceDisc,
                        cAftermarketTotal = cPriceDisc * (_cNumber - 1),
                        cAlterAmount = unitAmount * (_cNumber - 1)
                    });

                    rmis_orderDetails.Add(new RMIS_OrderDetailR()
                    {
                        rId = rid,
                        oId = oid,
                        skuId = item.SkuCode,
                        cGcode = item.SkuCode,
                        cName = item.SkuName,
                        cType = "RMB",
                        cPrice = orderDetail.Price,
                        cNumber = 1,
                        cAftermarketPrice = cPriceDisc + offSet,
                        cAftermarketTotal = cPriceDisc + offSet,
                        cAlterAmount = moneyoffAmount - unitAmount * (_cNumber - 1)
                    });
                }
                else
                {
                    rmis_orderDetails.Add(new RMIS_OrderDetailR()
                    {
                        rId = rid,
                        oId = oid,
                        skuId = item.SkuCode,
                        cGcode = item.SkuCode,
                        cName = item.SkuName,
                        cType = "RMB",
                        cPrice = item.SkuPrice,
                        cAftermarketPrice = cPriceDisc,
                        cNumber = _cNumber,
                        cAftermarketTotal = _subTotalPrice,
                        cAlterAmount = _moneyoffAmount
                    });
                }

            }
        }




        /// <summary>
        /// 退货入库确认
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="refundNo"></param>
        /// <returns></returns>
        public RMISResponse<T> RMIS_SalesOrderEntry<T>(long mallId, string refundNo) where T : class, new()
        {
            //增加销售退单
            RMIS_INOUT_STORERequest request = new RMIS_INOUT_STORERequest()
            {
                sid = RMIS_APIUtil.GetInstance.ConvertRefundNoToRMIS(refundNo)
            };

            return this.InvokeRMISAPI<T>(mallId, request, RMISApiUrl.PRODUCT_STORE_ENTRY_OR_OUT);
        }


        #region 昂捷 分摊信息 损失信息
        List<PromotionType> lostType = new List<PromotionType> { PromotionType.FullMoney, PromotionType.FullQuantity, PromotionType.Group, PromotionType.Seckill };

        /// <summary>
        /// 获取订单损失信息
        /// </summary>
        /// <param name="oId"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="orderPromotionDetails"></param>
        /// <returns></returns>
        public List<RMIS_OrderLost> GetOrderLost(string oId, string storeId, List<RMIS_OrderDetail> rmis_orderDetails, List<OrderDetail> orderDetailList, List<OrderPromotionDetail> orderPromotionDetails
            , List<OrderDetailExpand> orderDetailExpandList, List<OrderDetail> returnOrderDetails, List<OrderPromotionDetail> returnOrderPromotionDetails, long orderDetailOrlId, bool isAdd)
        {
            var result = new List<RMIS_OrderLost>();
            var promotionDetails = orderPromotionDetails?.Where(x => x.Type == OrderPromotionDetailType.Order).SelectMany(x => x.PromotionItems)
                .Where(x => x.Type != PromotionType.DiscountCoupon && x.Type != PromotionType.Vouchers).ToList() ?? new List<PromotionItem>();
            if (promotionDetails.Count == 0)
            {
                return result;
            }
            var now = DateTime.Now;
            foreach (var item in orderPromotionDetails)
            {
                var amount = item.PromotionItems.Where(x => x.Type != PromotionType.DiscountCoupon && x.Type != PromotionType.Vouchers).Sum(x => x.PromotionPrice);
                if (amount == 0) continue;
                var orderDetail = orderDetailList.FirstOrDefault(x => x.ID == item.OrderDetailId);
                var qty = orderDetail.Quantity - orderDetail.BackQuantity;
                OrderDetail returnOrderDetail = null;
                OrderPromotionDetail orderPromotionDetail = null;
                if (orderDetail.ID != orderDetailOrlId && orderDetail.IsRefunding)
                {
                    returnOrderDetail = returnOrderDetails.FirstOrDefault(x => x.SourceOrderDetailID == orderDetail.ID) ?? new OrderDetail();
                    orderPromotionDetail = returnOrderPromotionDetails.FirstOrDefault(x => x.OrderDetailId == returnOrderDetail.ID);
                    qty += (returnOrderDetail?.BackQuantity ?? 0);
                }
                foreach (var it in item.PromotionItems)
                {
                    if (!lostType.Contains(it.Type)) continue;
                    decimal lostAmount = GetPromotion(it.Type, it.SubPromotionPrice, it.SubPromotionPoints, item.ProductMoney, item.ProductBonus);//积分部分需要处理
                    if (orderPromotionDetail != null)
                    {
                        var returnIt = orderPromotionDetail.PromotionItems.FirstOrDefault(x => x.Type == it.Type && x.VCode == it.VCode);
                        if (returnIt != null)
                        {
                            lostAmount += GetPromotion(returnIt.Type, returnIt.BackPromotionPrice, returnIt.BackPromotionPoints, item.ProductMoney, item.ProductBonus);
                        }
                    }
                    if (lostAmount <= 0)
                    {
                        continue;
                    }
                    var orderDetailExpand = orderDetailExpandList.FirstOrDefault(x => x.OrderDetailID == orderDetail.ID);

                    if (orderDetailExpand?.ThirdSkuList?.Count > 0)
                    {
                        GetRMISOrderLostForComb(result, oId, rmis_orderDetails, storeId, it.Type, qty, orderDetailExpand.ThirdSkuList, lostAmount, isAdd);
                        continue;
                    }
                    result.Add(new RMIS_OrderLost
                    {
                        cId = oId,
                        cAmountLost = lostAmount,//积分部分需要处理
                        cGcode = orderDetail.ProductSpecCode,
                        cLostTime = now,
                        cQty = qty,
                        cStoreId = storeId,
                        cType = GetLostType(it.Type)
                    });
                }
            }
            //result = (from a in result
            //          group a by new { a.cGcode, a.cType } into gp
            //          select new RMIS_OrderLost
            //          {
            //              cId = gp.FirstOrDefault().cId,
            //              cGcode = gp.Key.cGcode,
            //              cAmountLost = gp.Sum(x => x.cAmountLost),
            //              cLostTime = gp.FirstOrDefault().cLostTime,
            //              cQty =  gp.FirstOrDefault().cQty,
            //              cStoreId = gp.FirstOrDefault().cStoreId,
            //              cType = gp.Key.cType,
            //          }).ToList();
            for (int i = 0; i < result.Count; i++)
            {
                result[i].cSort = isAdd ? (i + 1) : (i + 1) * 10;
            }
            return result;
        }

        /// <summary>
        /// 获取损失接口
        /// </summary>
        /// <param name="result"></param>
        /// <param name="oId"></param>
        /// <param name="rmis_orderDetails"></param>
        /// <param name="storeId"></param>
        /// <param name="type"></param>
        /// <param name="quantity"></param>
        /// <param name="thirdSkuList"></param>
        /// <param name="promotion_amount"></param>
        /// <param name="isAdd"></param>
        private void GetRMISOrderLostForComb(List<RMIS_OrderLost> result, string oId, List<RMIS_OrderDetail> rmis_orderDetails, string storeId, PromotionType type, int quantity, List<ThirdSku> thirdSkuList, decimal promotion_amount, bool isAdd)
        {
            var rmisThirdSkuList = GetRMIS_ThirdSku(thirdSkuList);
            int index = 1;
            int count = rmisThirdSkuList.Count;
            decimal tempAmount = 0;
            decimal totalSkuAmount = rmisThirdSkuList.Sum(x => x.SkuPrice * x.Quantity);
            foreach (var item in rmisThirdSkuList)
            {
                decimal subTotalPrice = rmis_orderDetails.Where(x => x.cGcode == item.SkuCode).Sum(t => t.cNumber * t.cPriceDisc);

                decimal lostAmount = 0;
                if (index == count)
                {
                    lostAmount = promotion_amount - tempAmount;
                }
                else
                {
                    lostAmount = Math.Floor(item.SkuPrice * item.Quantity * promotion_amount * 100 / totalSkuAmount) / 100;
                }

                result.Add(new RMIS_OrderLost
                {
                    cId = oId,
                    cAmountLost = lostAmount,//积分部分需要处理
                    cGcode = item.SkuCode,
                    cLostTime = DateTime.Now,
                    cQty = quantity * item.Quantity,
                    cStoreId = storeId,
                    cType = GetLostType(type)
                });
                index++;
                tempAmount += lostAmount;
            }
        }

        /// <summary>
        /// 优惠类型 优惠金额计算
        /// </summary>
        /// <param name="type"></param>
        /// <param name="promotionPrice"></param>
        /// <param name="promotionPoints"></param>
        /// <param name="productMoney"></param>
        /// <param name="productBonus"></param>
        /// <returns></returns>
        private decimal GetPromotion(PromotionType type, decimal promotionPrice, decimal promotionPoints, decimal productMoney, decimal productBonus)
        {
            if (type != PromotionType.Group && type != PromotionType.Seckill) return promotionPrice;
            return promotionPrice + (promotionPoints / productBonus);
        }

        /// <summary>
        /// 优惠类型转换成昂捷的损失类型
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private string GetLostType(PromotionType type)
        {
            switch (type)
            {
                case PromotionType.Member:
                    return "";
                case PromotionType.Vouchers:
                    return "";
                case PromotionType.DiscountCoupon:
                    return "";
                case PromotionType.Seckill:
                    return "促销损失";
                case PromotionType.FullMoney:
                    return "本地满减";
                case PromotionType.FullQuantity:
                    return "本地满减";
                case PromotionType.Group:
                    return "促销损失";
                default:
                    return "";
            }
        }

        /// <summary>
        /// 获取订单分摊信息 只有折扣券
        /// </summary>
        /// <param name="oId"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="orderPromotionDetails"></param>
        /// <param name="isAdd">是否是添加销售单</param>
        /// <returns></returns>
        public List<RMIS_OrderPayshare> GetOrderPayshares(string oId, List<RMIS_OrderDetail> rmis_orderDetails, List<OrderDetail> orderDetailList, List<OrderPromotionDetail> orderPromotionDetails, List<OrderDetailExpand> orderDetailExpandList, List<OrderDetail> returnOrderDetails, List<OrderPromotionDetail> returnOrderPromotionDetails, long orderDetailOrlId, bool isAdd)
        {
            var result = new List<RMIS_OrderPayshare>();
            var promotionDetails = orderPromotionDetails?.SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.DiscountCoupon).ToList() ?? new List<PromotionItem>();
            if (promotionDetails.Count == 0)
            {
                return result;
            }
            var now = DateTime.Now;
            foreach (var item in orderPromotionDetails)
            {
                var orderDetail = orderDetailList.FirstOrDefault(x => x.ID == item.OrderDetailId);
                var amount = item.PromotionItems.Where(x => x.Type == PromotionType.DiscountCoupon).Sum(x => x.SubPromotionPrice);
                if (amount == 0) continue;
                decimal subTotalPrice = Convert.ToDecimal(orderDetail.SubTotalPrice2);
                if (orderDetail.ID != orderDetailOrlId && orderDetail.IsRefunding)
                {
                    var returnOrderDetail = returnOrderDetails.FirstOrDefault(x => x.SourceOrderDetailID == orderDetail.ID) ?? new OrderDetail();
                    var promotion = returnOrderPromotionDetails.FirstOrDefault(x => x.OrderDetailId == returnOrderDetail.ID);
                    amount += (promotion?.PromotionItems.Where(x => x.Type == PromotionType.DiscountCoupon).Sum(x => x.BackPromotionPrice) ?? 0);
                    subTotalPrice += (Convert.ToDecimal(returnOrderDetail?.BackPrice ?? 0));
                }
                if (amount == 0) continue;
                var orderDetailExpand = orderDetailExpandList.FirstOrDefault(x => x.OrderDetailID == orderDetail.ID);
                if (orderDetailExpand?.ThirdSkuList?.Count > 0)
                {
                    GetRMISOrderPayShareForComb(result, oId, rmis_orderDetails, orderDetailExpand.ThirdSkuList, subTotalPrice, amount);
                    continue;
                }

                result.Add(new RMIS_OrderPayshare
                {
                    cId = oId,
                    cAmount = subTotalPrice,
                    cGcode = orderDetail.ProductSpecCode,
                    cPayType = "微信",//线上支付
                    cNote = ""
                });
                result.Add(new RMIS_OrderPayshare
                {
                    cId = oId,
                    cAmount = amount,
                    cGcode = orderDetail.ProductSpecCode,
                    cPayType = "会员券",//卡券
                    cNote = ""
                });
            }

            result = (from a in result
                      group a by new { a.cGcode, a.cPayType } into gp
                      select new RMIS_OrderPayshare
                      {
                          cGcode = gp.Key.cGcode,
                          cPayType = gp.Key.cPayType,
                          cId = gp.FirstOrDefault().cId,
                          cNote = gp.FirstOrDefault().cNote,
                          cAmount = gp.Sum(x => x.cAmount),
                      }).ToList();
            for (int i = 0; i < result.Count; i++)
            {
                result[i].cSort = isAdd ? (i + 1) : (i + 1) * 10;
            }
            return result;
        }

        /// <summary>
        /// 组合商品获取分摊信息
        /// </summary>
        /// <param name="result"></param>
        /// <param name="oId"></param>
        /// <param name="rmis_orderDetails"></param>
        /// <param name="thirdSkuList"></param>
        /// <param name="promotion_amount"></param>
        /// <param name="isAdd"></param>
        private void GetRMISOrderPayShareForComb(List<RMIS_OrderPayshare> result, string oId, List<RMIS_OrderDetail> rmis_orderDetails, List<ThirdSku> thirdSkuList, decimal subTotalPrice, decimal promotion_amount)
        {
            var rmis_ThirdSkuList = GetRMIS_ThirdSku(thirdSkuList);
            int index = 1;
            int count = rmis_ThirdSkuList.Count;
            decimal tempAmount = 0;
            decimal totalSkuAmount = rmis_ThirdSkuList.Sum(x => x.SkuPrice * x.Quantity);

            decimal tempSubTotalPrice = 0;

            foreach (var item in rmis_ThirdSkuList)
            {
                decimal _subTotalPrice = 0;
                decimal amount = 0;
                if (index == count)
                {
                    amount = promotion_amount - tempAmount;
                    _subTotalPrice = subTotalPrice - tempSubTotalPrice;
                }
                else
                {
                    amount = Math.Floor(item.SkuPrice * item.Quantity * promotion_amount * 100 / totalSkuAmount) / 100;
                    _subTotalPrice = Math.Floor(item.SkuPrice * item.Quantity * subTotalPrice * 100 / totalSkuAmount) / 100;
                }
                result.Add(new RMIS_OrderPayshare
                {
                    cId = oId,
                    cAmount = _subTotalPrice,
                    cGcode = item.SkuCode,
                    cPayType = "微信",//线上支付
                    cNote = ""
                });

                result.Add(new RMIS_OrderPayshare
                {
                    cId = oId,
                    cAmount = amount,
                    cGcode = item.SkuCode,
                    cPayType = "会员券",//卡券
                    cNote = ""
                });
                index++;
                tempAmount += amount;
                tempSubTotalPrice += _subTotalPrice;
            }
        }

        /// <summary>
        /// 获取退单损失信息
        /// </summary>
        /// <param name="rid"></param>
        /// <param name="storeId"></param>
        /// <param name="returnOrderDetails"></param>
        /// <param name="orderPromotionDetails"></param>
        /// <returns></returns>
        private List<RMIS_OrderLostR> GetOrderLostR(string rid, string storeId, List<RMIS_OrderDetailR> rmis_orderDetails, List<OrderDetail> returnOrderDetails, List<OrderPromotionDetail> orderPromotionDetails, ReturnOrder returnOrder, List<OrderDetailExpand> orderDetailExpandList)
        {
            var result = new List<RMIS_OrderLostR>();
            var promotionDetails = orderPromotionDetails?.Where(x => x.Type == OrderPromotionDetailType.OrderBack && x.ReturnOrderID == returnOrder.ID).SelectMany(x => x.PromotionItems).Where(x => x.Type != PromotionType.DiscountCoupon && x.Type != PromotionType.Vouchers).ToList() ?? new List<PromotionItem>();
            if (promotionDetails.Count == 0)
            {
                return result;
            }
            var now = DateTime.Now;
            var returenPromtionDeails = orderPromotionDetails?.Where(x => x.Type == OrderPromotionDetailType.OrderBack && x.ReturnOrderID == returnOrder.ID).ToList();
            foreach (var item in returenPromtionDeails)
            {
                var amount = item.PromotionItems.Where(x => x.Type != PromotionType.Vouchers && x.Type != PromotionType.DiscountCoupon).Sum(x => x.BackPromotionPrice);
                if (amount == 0) continue;
                var orderDetail = returnOrderDetails.FirstOrDefault(x => x.ID == item.OrderDetailId);
                if (orderDetail == null) continue;
                var promotionDetail = orderPromotionDetails.FirstOrDefault(x => x.OrderDetailId == orderDetail.SourceOrderDetailID);

                var orderDetailExpand = orderDetailExpandList.FirstOrDefault(x => x.OrderDetailID == orderDetail.ID);
                foreach (var it in item.PromotionItems)
                {
                    if (!lostType.Contains(it.Type)) continue;

                    decimal lostAmount = GetPromotion(it.Type, it.BackPromotionPrice, it.BackPromotionPoints, promotionDetail.ProductMoney, promotionDetail.ProductBonus);//积分部分需要处理
                    if (lostAmount <= 0)
                    {
                        continue;
                    }
                    if (orderDetailExpand?.ThirdSkuList?.Count > 0)
                    {
                        GetRMISOrderLostRForComb(result, rid, rmis_orderDetails, storeId, it.Type, orderDetail.BackQuantity, orderDetailExpand.ThirdSkuList, lostAmount);
                        continue;
                    }
                    result.Add(new RMIS_OrderLostR
                    {
                        cId = rid,
                        cAmountLost = GetPromotion(it.Type, it.BackPromotionPrice, it.BackPromotionPoints, promotionDetail.ProductMoney, promotionDetail.ProductBonus),//积分部分需要处理
                        cGcode = orderDetail.ProductSpecCode,
                        cLostTime = now,
                        cQty = orderDetail.BackQuantity,
                        cStoreId = storeId,
                        cType = GetLostType(it.Type)
                    });
                }
                //result = (from a in result
                //          group a by new { a.cGcode, a.cType } into gp
                //          select new RMIS_OrderLostR
                //          {
                //              cId = gp.FirstOrDefault().cId,
                //              cGcode = gp.Key.cGcode,
                //              cAmountLost = gp.Sum(x => x.cAmountLost),
                //              cLostTime = gp.FirstOrDefault().cLostTime,
                //              cQty = gp.FirstOrDefault().cQty,
                //              cStoreId = gp.FirstOrDefault().cStoreId,
                //              cType = gp.Key.cType,
                //          }).ToList();
                for (int i = 0; i < result.Count; i++)
                {
                    result[i].cSort = (i + 1);
                }

            }
            return result;
        }

        /// <summary>
        /// 退单损失信息
        /// </summary>
        /// <param name="result"></param>
        /// <param name="rid"></param>
        /// <param name="rmis_orderDetails"></param>
        /// <param name="storeId"></param>
        /// <param name="type"></param>
        /// <param name="backQuantity"></param>
        /// <param name="thirdSkuList"></param>
        /// <param name="promotion_amount"></param>
        private void GetRMISOrderLostRForComb(List<RMIS_OrderLostR> result, string rid, List<RMIS_OrderDetailR> rmis_orderDetails, string storeId, PromotionType type, int backQuantity, List<ThirdSku> thirdSkuList, decimal promotion_amount)
        {
            List<RMIS_ThirdSku> rmisThirdSkuList = GetRMIS_ThirdSku(thirdSkuList);
            int index = 1;
            int count = rmisThirdSkuList.Count;
            decimal tempAmount = 0;
            decimal totalSkuAmount = rmisThirdSkuList.Sum(x => x.SkuPrice * x.Quantity);

            foreach (var item in rmisThirdSkuList)
            {
                decimal subTotalPrice = rmis_orderDetails.Where(x => x.cGcode == item.SkuCode).Sum(t => t.cAftermarketTotal);

                decimal lostAmount = 0;
                if (index == count)
                {
                    lostAmount = promotion_amount - tempAmount;
                }
                else
                {
                    lostAmount = Math.Floor(item.SkuPrice * item.Quantity * promotion_amount * 100 / totalSkuAmount) / 100;
                }

                result.Add(new RMIS_OrderLostR
                {
                    cId = rid,
                    cAmountLost = lostAmount,//积分部分需要处理
                    cGcode = item.SkuCode,
                    cLostTime = DateTime.Now,
                    cQty = backQuantity * item.Quantity,
                    cStoreId = storeId,
                    cType = GetLostType(type)
                });
                index++;
                tempAmount += lostAmount;
            }
        }

        /// <summary>
        /// 获取退单分摊信息
        /// </summary>
        /// <param name="rid"></param>
        /// <param name="returnOrderDetails"></param>
        /// <param name="orderPromotionDetails"></param>
        /// <returns></returns>
        private List<RMIS_OrderPayshareR> GetOrderPaysharesR(string rid, List<RMIS_OrderDetailR> rmis_orderDetails, List<OrderDetail> returnOrderDetails, List<OrderPromotionDetail> orderPromotionDetails, ReturnOrder returnOrder, List<OrderDetailExpand> orderDetailExpandList)
        {
            var result = new List<RMIS_OrderPayshareR>();
            var promotionDetails = orderPromotionDetails?.Where(x => x.Type == OrderPromotionDetailType.OrderBack && x.ReturnOrderID == returnOrder.ID).SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.DiscountCoupon).ToList() ?? new List<PromotionItem>();
            if (promotionDetails.Count == 0)
            {
                return result;
            }

            var now = DateTime.Now;
            var resturnPromotionDetails = orderPromotionDetails.Where(x => x.Type == OrderPromotionDetailType.OrderBack && x.ReturnOrderID == returnOrder.ID).ToList();
            foreach (var item in resturnPromotionDetails)
            {
                var amount = item.PromotionItems.Where(x => x.Type == PromotionType.DiscountCoupon).Sum(x => x.BackPromotionPrice);
                if (amount == 0) continue;
                var orderDetail = returnOrderDetails.FirstOrDefault(x => x.ID == item.OrderDetailId);
                if (orderDetail == null) continue;
                var orderDetailExpand = orderDetailExpandList.FirstOrDefault(x => x.OrderDetailID == orderDetail.ID);
                if (orderDetailExpand?.ThirdSkuList?.Count > 0)
                {
                    GetRMISOrderPayShareRForComb(result, rid, rmis_orderDetails, orderDetailExpand.ThirdSkuList, Convert.ToDecimal(orderDetail.BackPrice), amount);
                    continue;
                }
                result.Add(new RMIS_OrderPayshareR
                {
                    cId = rid,
                    cAmount = Convert.ToDecimal(orderDetail.BackPrice),
                    cGcode = orderDetail.ProductSpecCode,
                    cPayType = "微信",//线上支付
                    cNote = "",
                });
                result.Add(new RMIS_OrderPayshareR
                {
                    cId = rid,
                    cAmount = amount,
                    cGcode = orderDetail.ProductSpecCode,
                    cPayType = "会员券",//卡券
                    cNote = "",
                });
            }
            result = (from a in result
                      group a by new { a.cGcode, a.cPayType } into gp
                      select new RMIS_OrderPayshareR
                      {
                          cGcode = gp.Key.cGcode,
                          cPayType = gp.Key.cPayType,
                          cId = gp.FirstOrDefault().cId,
                          cNote = gp.FirstOrDefault().cNote,
                          cAmount = gp.Sum(x => x.cAmount),
                      }).ToList();
            for (int i = 0; i < result.Count; i++)
            {
                result[i].cSort = (i + 1);
            }
            return result;
        }

        /// <summary>
        /// 退单 分摊信息
        /// </summary>
        /// <param name="result"></param>
        /// <param name="rid"></param>
        /// <param name="rmis_orderDetails"></param>
        /// <param name="thirdSkuList"></param>
        /// <param name="promotion_amount"></param>
        private void GetRMISOrderPayShareRForComb(List<RMIS_OrderPayshareR> result, string rid, List<RMIS_OrderDetailR> rmis_orderDetails, List<ThirdSku> thirdSkuList, decimal backPrice, decimal promotion_amount)
        {
            List<RMIS_ThirdSku> rmisThirdSkuList = GetRMIS_ThirdSku(thirdSkuList);
            int index = 1;
            int count = rmisThirdSkuList.Count;
            decimal tempAmount = 0;
            decimal totalSkuAmount = rmisThirdSkuList.Sum(x => x.SkuPrice * x.Quantity);
            decimal tempSubTotalPrice = 0;

            foreach (var item in rmisThirdSkuList)
            {
                decimal subTotalPrice = 0;

                decimal amount = 0;
                if (index == count)
                {
                    amount = promotion_amount - tempAmount;
                    subTotalPrice = backPrice - tempSubTotalPrice;
                }
                else
                {
                    amount = Math.Floor(item.SkuPrice * item.Quantity * promotion_amount * 100 / totalSkuAmount) / 100;
                    subTotalPrice = Math.Floor(item.SkuPrice * item.Quantity * backPrice * 100 / totalSkuAmount) / 100;
                }
                result.Add(new RMIS_OrderPayshareR
                {
                    cId = rid,
                    cAmount = subTotalPrice,
                    cGcode = item.SkuCode,
                    cPayType = "微信",//线上支付
                    cNote = ""
                });
                result.Add(new RMIS_OrderPayshareR
                {
                    cId = rid,
                    cAmount = amount,
                    cGcode = item.SkuCode,
                    cPayType = "会员券",//卡券
                    cNote = ""
                });
                index++;
                tempAmount += amount;
                tempSubTotalPrice += subTotalPrice;
            }
        }
        #endregion


        /// <summary>
        /// 获取订单状态
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="mallId"></param>
        /// <param name="orderNos"></param>
        /// <returns></returns>
        public RMISResponse<T> RMIS_GetSalesOrderStatus<T>(long mallId, List<string> orderNos) where T : class, new()
        {

            var request = new List<RMIS_GetOrderStatusRequest>();
            foreach (var item in orderNos)
            {
                request.Add(new RMIS_GetOrderStatusRequest { id = item });
            }
            ApiResult<string> apiResult = MallCardOutSideHelper.AnyMallCard(new Mc.MVip.Contract.Param.AnyParam()
            {
                MallID = mallId,
                Method = RMISApiUrl.GET_SALES_ORDER_STATUS,
                Args = new List<string>() { Newtonsoft.Json.JsonConvert.SerializeObject(request) }
            });

            RMISResponse<T> response = RMISResponse<T>.SetBase(apiResult.Code.ToString(), apiResult.Message);
            if (response.Code != "1")
            {
                return response;
            }

            response = Newtonsoft.Json.JsonConvert.DeserializeObject<RMISResponse<T>>(apiResult.Data);
            if (response.HasException)
            {
                response.Code = response.Exception?.Code;
                response.Message = response.Exception?.Message;
                return response;
            }

            return response;
        }
    }
}
