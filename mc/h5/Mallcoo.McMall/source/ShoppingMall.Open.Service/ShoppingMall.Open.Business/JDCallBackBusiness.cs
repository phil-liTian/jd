using ShoppingMall.ContractModel;
using ShoppingMall.Open.Business.Model.JD;
using ShoppingMall.OpenService.Repository;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.ThirdParty.Service.Model.JD.JDProduct;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.Entity;
using ShoppingMall.Code;
using ShoppingMall.General;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Model.JD.JDOrder;

namespace ShoppingMall.Open.Business
{
    public class JDCallBackBusiness
    {
        private EFContext context;

        #region GetInstance

        private static Lazy<JDCallBackBusiness> _instance = new Lazy<JDCallBackBusiness>(() => new JDCallBackBusiness());
        public static JDCallBackBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion
        private JDCallBackBusiness()
        {
            this.context = new EFContext();
        }

        #region 仓储初始化

        private ThirdPartyProductRateRepository ThirdPartyProductRateRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ThirdPartyProductRateRepository>();
            }
        }

        /// <summary>
        ///精选商品仓储
        /// </summary>
        ProductChosenRepository ProductChosenRep
        {
            get
            {
                return RepositoryContainer.Resolve<ProductChosenRepository>();
            }
        }

        /// <summary>
        /// 第三方订单关联关系
        /// </summary>
        private OrderSkuMappingRepository OrderSkuMappingRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<OrderSkuMappingRepository>();
            }
        }
        #endregion

        #region 商品同步接口

        /// <summary>
        /// 1.更新JD sku接口
        /// </summary>
        /// <returns></returns>
        public JDCallBackResponse UpdateSku(UpdateSkuRequest request)
        {
            JDCallBackResponse response = new JDCallBackResponse();

            #region 基础参数检测
            if (string.IsNullOrEmpty(request.skuId))
            {
                response.success = false;
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = "SkuId必填";
                return response;
            }

            #endregion

            #region 实体数据获取和校验

            var productSpec = context.ProductSpecDB.Where(x => x.Code == request.skuId && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ProductSource3TP == Enum.ProductSource3TP.JD).FirstOrDefault();

            if (productSpec == null)
            {
                response.success = false;
                response.Code = CodeEnum.DataIsNull.GetValue();
                response.Message = "不支持修改未同步过的sku，请通过商品组导入";
                return response;
            }

            var product = context.ProductDB.Where(x => x.ID == productSpec.ProductID && x.ProductSource3TP == Enum.ProductSource3TP.JD).FirstOrDefault();
            if (product == null)
            {
                response.success = false;
                response.Code = CodeEnum.DataIsNull.GetValue();
                response.Message = "该sku未导入，请通过商品组导入";
                return response;
            }

            var productSpecExpences = context.ProductSpecExpensesDB.Where(x => x.ProductSpecID == productSpec.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();

            #endregion

            #region 获取JD SKU信息

            FindSkuInfoRequest findSkuInfoRequest = new FindSkuInfoRequest()
            {
                skuId = request.skuId,
                groupCode= productSpec.SkuGroupCode.ToString()
            };

            var findSkuInfoResponse = JDProductService.GetInstance.InvokeJDAPI<FindSkuInfoResponse>(findSkuInfoRequest, JDUrlConfig.FindSkuInfo);

            if (findSkuInfoResponse.success == false)
            {
                response.success = false;
                response.Code = CodeEnum.DataIsNull.GetValue();
                response.Message = "获取京东Sku失败，请重试";
                return response;
            }

            #endregion

            #region 1. 上下架变更sku,删除Sku
            if (request.type == 4 || (request.type==6 && request.state==2))
            {
                if (findSkuInfoResponse.value.saleStatus == 1)
                {
                    productSpec.IsSale = true;
                    productSpec.UpdateTime = DateTime.Now;
                }
                else
                {
                    productSpec.IsSale = false;
                    productSpec.UpdateTime = DateTime.Now;
                }
                context.Update<ProductSpec>(productSpec);
                context.SaveChanges();

                #region 上下架之后的case处理

                //获取下架sku之后，所有状态正常，且销售中的规格
                var remainProductSpec = context.ProductSpecDB.Where(x => x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ProductID == product.ID && x.IsSale).ToList();

                //如果sku全部不售卖，则将该商品下架
               
                if (remainProductSpec.Count == 0)
                {
                    product.OnSaleStatus = OnSaleStatus.Offline;
                    product.UpdateTime = DateTime.Now;
                    context.Update<Product>(product);
                    context.SaveChanges();

                    ProductChosenRep.UpdateIsDisplayByProductID(product.ID, false); //操作精选商品的“是否在首页显示”
                }
                //如果下架的是默认规格
                else if (remainProductSpec.Count > 0 && productSpec.IsDefault && productSpec.IsSale == false)
                {
                    remainProductSpec[0].IsDefault = true;//设置第一个有效的sku为默认值
                    context.Update<ProductSpec>(remainProductSpec[0]);
                    context.SaveChanges();

                }
                #endregion
                return response;
            }
            #endregion

            #region 2.更新sku的价格
            if (request.type == 2)
            {
                var productSpecExpenses = productSpecExpences.Where(x => x.MallID == 0).FirstOrDefault();
                if (productSpecExpenses == null)
                {
                    response.success = false;
                    response.Code = CodeEnum.ParamsError.GetValue();
                    response.Message = "获取猫酷数据异常，请重试";
                    return response;
                }

                if (productSpecExpenses.CostPrice.HasValue && productSpecExpenses.CostPrice.Value == Convert.ToDecimal(findSkuInfoResponse.value.distributionPrice))
                {
                    response.success = false;
                    response.Code = CodeEnum.ParamsError.GetValue();
                    response.Message = "价格未做变更，无需同步";
                    return response;
                }

                #region 获取调价比例

                double raiseRate = ThirdPartyProductRateRep.GetByChannelID(product.ChannelID);

                #endregion

                #region 更新公共库层的JD商品sku的价格信息

                ///供货价需要按调价比例上浮，默认20%
                var raisedSkuPrice = Convert.ToDecimal(findSkuInfoResponse.value.distributionPrice) * (1 + (decimal)raiseRate / 100);
                //市场价，对应到JD的建议零售价 [废弃，JD商品marketPrice都设置为空]
                //var marketPrice = Convert.ToDecimal(findSkuInfoResponse.value.suggestPrice);

                productSpecExpenses.UpdateTime = DateTime.Now;
                productSpecExpenses.CostPrice = Convert.ToDecimal(findSkuInfoResponse.value.distributionPrice);
                //productSpecExpenses.MarketPrice = marketPrice;
                productSpecExpenses.SumPrice = raisedSkuPrice;
                productSpecExpenses.Price = raisedSkuPrice;
                productSpecExpenses.Points = 0;

                context.Update<ProductSpecExpenses>(productSpecExpenses);
                context.SaveChanges();

                #endregion

                #region 同步到各个商场
                //记录指定规格是否修改
                Dictionary<long, bool> specExpensesUpdateDic = new Dictionary<long, bool>();
                specExpensesUpdateDic.Add(productSpecExpenses.ID, true);

                SkuSyncBusiness.GetInstance.ConductPublicProduct(product, null, specExpensesUpdateDic);
                #endregion

            }
            #endregion

            #region 3.更新库存

            if (request.type == 0)
            {
                response.success = false;
                response.Code = CodeEnum.ConfigIsError.GetValue();
                response.Message = "方法未实现，期待后面开发";
                return response;
            }
            #endregion

            return response;
        }

        #endregion

        #region 发货回调接口

        /// <summary>
        /// 京东订单状态变更回调接口
        /// </summary>
        /// <returns></returns>
        public JDCallBackResponse OrderFullTrace(OrderFullTraceRequest request)
        {
            JDCallBackResponse response = new JDCallBackResponse();

            #region 基础参数检测
            if (string.IsNullOrEmpty(request.orderNo))
            {
                response.success = false;
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = "OrderNo基础数据缺失";
                return response;
            }

            #endregion

            using (EFContext efContext = new EFContext())
            {
                #region 实体数据获取和校验

                var skuMapping = OrderSkuMappingRep.GetByThridPartyOrderNo(request.orderNo);

                if (skuMapping == null)
                {
                    response.success = false;
                    response.Code = CodeEnum.DataIsNull.GetValue();
                    response.Message = "数据异常，未找到对应的订单";
                    return response;
                }

                var order = efContext.Orders.Where(x => x.ID == skuMapping.OrderID).FirstOrDefault();

                if (order == null)
                {
                    response.success = false;
                    response.Code = CodeEnum.DataIsNull.GetValue();
                    response.Message = "数据异常，未找到对应的订单";
                    return response;
                }
                #endregion

                #region 根据订单No查询京东订单详情
                OrderQueryDetailRequest orderQueryDetailRequest = new OrderQueryDetailRequest(order.UID)
                {
                    orderNo = request.orderNo
                };

                var orderQueryDetailRes = JDOrderService.GetInstance.InvokeJDAPI<OrderQueryDetailResponse>(orderQueryDetailRequest, JDUrlConfig.OrderQueryDetail);

                if (orderQueryDetailRes.success == false)
                {
                    response.success = false;
                    response.Code = CodeEnum.DataIsNull.GetValue();
                    response.Message = "通过订单详情接口，未找到对应的京东订单";
                    return response;
                }

                #endregion

                #region 更新skuMap的订单状态. 当前仅处理已发货的订单

                if (orderQueryDetailRes.value.orderStatus ==JDOrderStatus.Sent)
                {
                    OrderSkuMappingRep.UpdateOne(x => x.ID == skuMapping.ID, u => u.Set(x => x.ThirdPartyOrderStatus, ThirdPartyOrderStatus.Send));

                    #region 已经发货时，更新订单的状态

                    var allSkuMappings = OrderSkuMappingRep.GetUnSendByMallCooOrderId(order.ID);

                    //当全部发货成功时，更新猫酷的订单状态为已发货
                    if (allSkuMappings == null || allSkuMappings.Count == 0)
                    {
                        order.OrderStatus = OrderStatus.Send;
                        order.LogisticsStatus = LogisticsStatus.Sent;
                        order.ThirdPartyOrderStatus = ThirdPartyOrderStatus.Send;
                        order.ShipTime = DateTime.Now;
                        order.UpdateTime = DateTime.Now;
                    }

                    order.ExpressComCode = "jdzy";
                    order.ExpressComName = "京东自营";
                    order.ExpressNumber = "京东自营";

                    #region 更新物流信息
                    
                    LogisticsQueryRequest logisticsQueryrequest = new LogisticsQueryRequest(order.UID)
                    {
                        orderNo = request.orderNo,
                    };

                    var logisticsQueryResponse = JDOrderService.GetInstance.InvokeJDAPI<LogisticsQueryResponse>(logisticsQueryrequest, JDUrlConfig.LogisticsQuery);

                    if (logisticsQueryResponse.success && logisticsQueryResponse.value.waybillCode.Count > 0)
                    {
                        var firstWayBillCode = logisticsQueryResponse.value.waybillCode[0];

                        if (!string.IsNullOrEmpty(firstWayBillCode.deliveryOrderId) && !string.IsNullOrEmpty(firstWayBillCode.carrier))
                        {
                            order.ExpressComName = firstWayBillCode.carrier;
                            order.ExpressNumber = firstWayBillCode.deliveryOrderId;
                        }
                    }

                    #endregion

                    efContext.Update<Order>(order);
                    efContext.SaveChanges();

                    #endregion
                }

                #endregion
            }

            return response;
        }

        #endregion

        #region 退款回调接口

        /// <summary>
        /// 退款回调接口
        /// </summary>
        /// <returns></returns>
        public JDCallBackResponse RefundFullTrace(RefundFullTraceRequest request)
        {
            JDCallBackResponse response = new JDCallBackResponse();

            #region 基础参数检测
            if (string.IsNullOrEmpty(request.orderNo))
            {
                response.success = false;
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = "OrderNo必填";
                return response;
            }

            if (request.refundType != 1 || request.type != 109)
            {
                response.success = false;
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = "当前状态不支持回调";
                return response;
            }

            #endregion

            using (EFContext efContext = new EFContext())
            {
                #region 实体数据获取和校验

                var skuMapping = OrderSkuMappingRep.GetByThridPartyOrderNo(request.orderNo);

                if (skuMapping == null)
                {
                    response.success = false;
                    response.Code = CodeEnum.DataIsNull.GetValue();
                    response.Message = "数据异常，未找到对应的订单映射";
                    return response;
                }

                var returnOrder = efContext.ReturnOrders.Where(x => x.OrderDetailID == skuMapping.OrderDetailID).OrderByDescending(x => x.CreateTime).FirstOrDefault();

                if (returnOrder == null)
                {
                    response.success = false;
                    response.Code = CodeEnum.DataIsNull.GetValue();
                    response.Message = "数据异常，未找到对应的猫酷退款单";
                    return response;
                }

                #endregion

                #region 获取售后单状态

                SaleDetailInfoRequest saleDetailInfoRequest = new SaleDetailInfoRequest(returnOrder.UID)
                {
                    serviceId = request.serviceId
                };

                var saleDetailInfoRes = JDOrderService.GetInstance.InvokeJDAPI<SaleDetailInfoResponse>(saleDetailInfoRequest, JDUrlConfig.SaleDetailInfo);
                
                if (saleDetailInfoRes.success == false)
                {
                    response.success = false;
                    response.Code = CodeEnum.DataIsNull.GetValue();
                    response.Message = "根据订单号未找到对应的京东售后单,错误："+ saleDetailInfoRes.resultMsg;
                    return response;
                }

                #endregion

                AfsServiceStep serviceStep =(AfsServiceStep)Convert.ToInt32(saleDetailInfoRes.value.serviceStep);

                #region 更新skuMap的订单状态
                if (serviceStep == AfsServiceStep.Completed)
                {
                    OrderSkuMappingRep.UpdateOne(x => x.ID == skuMapping.ID, u => u.Set(x => x.ThirdPartyOrderStatus, ThirdPartyOrderStatus.Refunded));
                }

                #endregion

                #region 更新退款单的第三方退款状态
                if (ServiceStatusDic.ContainsKey(serviceStep))
                {
                    returnOrder.ThirdPartyReturnOrderStatus = ServiceStatusDic[serviceStep];
                }

                #endregion
                
                efContext.Update<ReturnOrder>(returnOrder);
                efContext.SaveChanges();
            }

            return response;
        }

        #endregion

        #region 状态枚举映射

        private Dictionary<AfsServiceStep, ThirdPartyReturnOrderStatus> ServiceStatusDic = new Dictionary<AfsServiceStep, ThirdPartyReturnOrderStatus>() {
            { AfsServiceStep.Request,ThirdPartyReturnOrderStatus.Request},
            { AfsServiceStep.Reject,ThirdPartyReturnOrderStatus.Reject},
            { AfsServiceStep.KFApprove,ThirdPartyReturnOrderStatus.Approve},
            { AfsServiceStep.StoreApprove,ThirdPartyReturnOrderStatus.Approve},
            { AfsServiceStep.JDDispose,ThirdPartyReturnOrderStatus.WaitReturn},
            { AfsServiceStep.StoreDispose,ThirdPartyReturnOrderStatus.WaitReturn},
            { AfsServiceStep.Completed,ThirdPartyReturnOrderStatus.Returned },
            { AfsServiceStep.Canceled,ThirdPartyReturnOrderStatus.Canceled}
        };

        #endregion

        #region VopCallBack 方法

        /// <summary>
        /// 京东同意回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public JDCallBackResponse VopCallBack(VopCallBackRequest request)
        {
            JDCallBackResponse response = new JDCallBackResponse();

            #region 基础数据校验

            if(request.result==null)
            {
                response.success = false;
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = "消息内容定义错误";
                return response;
            }

            #endregion

            if (string.IsNullOrEmpty(request.result.orderNo) == false && string.IsNullOrEmpty(request.result.serviceId) && request.result.refundType == 0)
            {
                #region 商场订单状态通知

                OrderFullTraceRequest orderFullTraceRequest = new OrderFullTraceRequest()
                {
                    orderNo = request.result.orderNo,
                    id = request.id,
                    time = request.time,
                };

                return OrderFullTrace(orderFullTraceRequest);

                #endregion
            }

            else if (string.IsNullOrEmpty(request.result.serviceId) == false)
            {
                #region 退款状态变更通知
                RefundFullTraceRequest refundFullTraceRequest = new RefundFullTraceRequest()
                {
                    orderNo = request.result.orderNo,
                    refundType = request.result.refundType,
                    serviceId = request.result.serviceId,
                    id = request.id,
                    time = request.time,
                    type = request.type
                };

                return RefundFullTrace(refundFullTraceRequest);
                #endregion
            }

            else if (string.IsNullOrEmpty(request.result.skuId) == false)
            {
                #region 商品状态变更

                UpdateSkuRequest updateSkuRequest = new UpdateSkuRequest()
                {
                    skuId = request.result.skuId,
                    id = request.id,
                    time = request.time,
                    type = request.type,
                    state = request.result.state
                };

                return UpdateSku(updateSkuRequest);

                #endregion
            }

            else
            {
                response.success = false;
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = "参数异常，未检测到任何回调类型";
                return response;
            }
            
        }

        #endregion

    }

}
