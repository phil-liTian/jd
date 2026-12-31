using Mallcoo.Lib.Enum;
using Mc.HF.ContractModels;
using Mc.HF.Staging.Client.Factories;
using Mc.HF.Staging;
using Mc.PayCenter.Protocol.EventHandle;
using MongoDB.Repository;
using ShoppingMall.Code;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Entity;
using ShoppingMall.Entity.JDHK;
using ShoppingMall.Enum;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.JDHK;
using ShoppingMall.Task.Repository.Model;
using ShoppingMall.ThirdParty.Service.Impl.HKECM.Request;
using ShoppingMall.ThirdParty.Service.Impl.HKECM.Response;
using ShoppingMall.ThirdParty.Service.Impl.HKECM.Service;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.ThirdParty.Service.Impl.JDPOP.Service;
using ShoppingMall.ThirdParty.Service.Impl.JDPOP.Request;
using ShoppingMall.ThirdParty.Service.Impl.JDPOP.Response;
using System.Transactions;
using ShoppingMall.Repository.Migrations;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using System.Xml.Linq;
using ShoppingMall.ThirdParty.Service.Model.GIS;
using ShoppingMall.Inventory.Model;
using Mall.Entity;
using Com.Ctrip.Framework.Apollo.Core.Utils;
using System.Reflection;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using ShoppingMall.ThirdParty.Service.Impl.UploadImg;
using ShoppingMall.ThirdParty.Service.Model.UploadImg;
using ShoppingMall.General;
using System.Diagnostics;
using ShoppingMall.Entity.ProductV2;
using EntityFramework.Extensions;
using ShoppingMall.ContractModel.ReturnOrder.Response;

namespace ShoppingMall.Task.OrderService.JDHK
{
    /// <summary>
    /// 京东海库发货单service
    /// </summary>
    public class JDHKDeliveryOrderService
    {
        #region GetInstance
        private static Lazy<JDHKDeliveryOrderService> lazy = new Lazy<JDHKDeliveryOrderService>(() => { return new JDHKDeliveryOrderService(); });
        private JDHKDeliveryOrderService() { }
        public static JDHKDeliveryOrderService GetInstance => lazy.Value;
        #endregion

        #region Init
        /// <summary>
        /// 京东海库创建发货单任务表仓储
        /// </summary>
        private JDHKCreateDeliveryTaskRepository jdhkCreateDeliveryTaskRep => RepositoryContainer.Resolve<JDHKCreateDeliveryTaskRepository>();

        /// <summary>
        /// 海库清关任务表 仓储
        /// </summary>
        private JDHKCustomDeclareTaskRepository jdhkCustomDeclareTaskRep => RepositoryContainer.Resolve<JDHKCustomDeclareTaskRepository>();

        /// <summary>
        /// 京东国际资金出境任务表 仓储
        /// </summary>
        private JDHKFundOverseaTaskRepository jdhkFundOverseaTaskRep => RepositoryContainer.Resolve<JDHKFundOverseaTaskRepository>();

        /// <summary>
        /// 交易分账表 仓储
        /// </summary>
        private TradeRebateRepository tradeRebateRep => RepositoryContainer.Resolve<TradeRebateRepository>();

        /// <summary>
        /// 京东pop商品导入
        /// </summary>
        private JDPOPHKImportRecordRepository jDPOPHKImportRecordRep => RepositoryContainer.Resolve<JDPOPHKImportRecordRepository>();

        private ThirdPartyProductRateRepository ThirdPartyProductRateRep => RepositoryContainer.Resolve<ThirdPartyProductRateRepository>();

        private PhotoRepository PhotoRepo => RepositoryContainer.Resolve<PhotoRepository>();

        private ProductCategoryMapRepository ProductCategoryMapRep => RepositoryContainer.Resolve<ProductCategoryMapRepository>();
        private JDPOPNotifyTaskRepository jDPOPNotifyTaskRep => RepositoryContainer.Resolve<JDPOPNotifyTaskRepository>();
        #endregion

        /// <summary>
        /// 海库出货单类型
        /// </summary>
        private const string ORDER_TYPE = "JYCK";

        /// <summary>
        /// 海库时间格式
        /// </summary>
        private const string ORDER_TIME_FORMAT = "yyyy-MM-dd HH:mm:ss";

        /// <summary>
        /// 海库证件类型
        /// </summary>
        private const int ORDER_BUYER_ID_TYPE = 1;

        /// <summary>
        /// 创建发货单失败需自动退款code
        /// </summary>
        private readonly List<string> failAutoRefundCodeList = new List<string>() { "100", "130", "140", "150" };

        /// <summary>
        /// 创建发货单任务最大执行次数
        /// </summary>
        private const int TASK_MAX_COUNT_CREATE_Order = 3;


        /// <summary>
        /// 待支付清关任务每批次获取数量
        /// </summary>
        private const int TASK_CUSTOM_DECLARE_LIMIT = 10;

        /// <summary>
        /// 待支付清关任务最大执行次数
        /// </summary>
        private const int TASK_CUSTOM_DECLARE_MAX_COUNT = 3;

        /// <summary>
        /// 接收支付单清关任务 是否订阅
        /// </summary>
        private bool TASK_IS_SUBSCRIBE_DECLARE_NOTIFY = false;


        /// <summary>
        /// 待支付资金出境任务每批次获取数量
        /// </summary>
        private const int TASK_FUNDOVERSEA_LIMIT = 10;

        /// <summary>
        /// 待支付资金出境任务最大执行次数
        /// </summary>
        private const int TASK_FUNDOVERSEA_MAX_COUNT = 3;


        #region 创建发货单任务
        /// <summary>
        /// 创建发货单任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> CreateDeliveryOrder()
        {
            #region 获取待处理任务
            JDHKCreateDeliveryTask task = jdhkCreateDeliveryTaskRep.GetOneWait(TASK_MAX_COUNT_CREATE_Order);
            if (task == null)
            {
                return JobResponse.Ok(null, "未获取到待处理任务");
            }
            #endregion

            #region 获取对应订单及商品相关数据
            OrderTrade orderTrade = null;
            Order order = null;
            OrderDetail orderDetail = null;
            TradeRebate tradeRebate = null;
            ProductKeyFieldRepModel product = null;
            ProductChannel channel = null;
            List<OrderDetail> orderDetailList = new List<OrderDetail>();
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.GetByID(task.OrderID);
                if (order != null)
                {
                    orderTrade = work.OrderTradeRep.GetByID(order.OrderTradeID);
                }
                orderDetailList = work.OrderDetailRep.GetOrderByOrderId(task.OrderID);
                orderDetailList = orderDetailList.Where(x => x.Quantity - x.BackQuantity > 0).ToList();
                if (orderDetailList != null && orderDetailList.Count > 0)
                {
                    orderDetail = orderDetailList.First();
                }

                if (orderDetail != null)
                {
                    product = work.ProductRep.GetProductByID(orderDetail.ProductID);
                }

                if (product != null)
                {
                    channel = work.ProductChannelRep.GetByID(product.ChannelID);
                }
            }
            tradeRebate = tradeRebateRep.GetListByOrderTradeID(order.OrderTradeID).FirstOrDefault();
            #endregion

            if (orderDetail == null || product == null)
            {
                jdhkCreateDeliveryTaskRep.Fail(task.ID, "orderDetail 或 product 为空");
                return JobResponse.Ok("orderDetail 或 product 为空");
            }

            //当将商品全部退掉时，则无需再去创建发货单
            if (orderDetail.Quantity - orderDetail.BackQuantity <= 0)
            {
                jdhkCreateDeliveryTaskRep.Finish(task.ID, "商品被全部退掉，无需创建发货单");
                return JobResponse.Ok("商品被全部退掉，无需创建发货单");
            }

            //调用海库创建发货单接口
            return await CallHKCreate(task, tradeRebate, orderTrade, order, orderDetailList, product, channel);
        }

        /// <summary>
        /// 调用海库创建发货单能力
        /// </summary>
        /// <param name="task"></param>
        /// <param name="orderTrade"></param>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <param name="product"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        private async Task<JobResponse<string>> CallHKCreate(JDHKCreateDeliveryTask task, TradeRebate tradeRebate, OrderTrade orderTrade, Order order, List<OrderDetail> orderDetailList
            , ProductKeyFieldRepModel product, ProductChannel channel)
        {

            //获取接口请求入参
            HKECMOrderCreateRequest request = GetRequest(tradeRebate, orderTrade, order, orderDetailList, product, channel);
            HKECMOrderCreateResponse response = await HKECMOrderCreateService.GetInstance.Execute(request, order.MallID, order.ID + "");
            //成功
            if (response.IsSuccess)
            {
                //添加清关任务
                jdhkCustomDeclareTaskRep.Add(order.MallID, order.ID, Enum.ProductSource3TP.JDInternational);
                //变更订单的第三方状态为清关申请中
                using (UnitOfWork work = new UnitOfWork())
                {
                    work.OrderRep.UpdateOrderForThirdStatus(order.ID, 1, "创建发货单", Enum.ThirdPartyOrderStatus.HKECM_CustomDeliveryInt, null);
                }
                jdhkCreateDeliveryTaskRep.Finish(task.ID, "成功");
                return JobResponse.Ok("成功");
            }

            //明确失败，需要去做自动退款
            if (failAutoRefundCodeList.Contains(response.ErrorCode))
            {
                foreach (var orderDetail in orderDetailList)
                {
                    //自动退款（退款失败后，直接用此任务做重试）
                    ContractModel.ResponseModel<AutoRefundModel> autoRefundResponse = AutoRefund(order, orderDetail);
                    if (autoRefundResponse.Code != (int)CodeEnum.Success)
                    {
                        jdhkCreateDeliveryTaskRep.Fail(task.ID, $"失败：【{response.ErrorCode}】{response.ErrorMsg}，自动退款失败，原因：【{autoRefundResponse.Code}】{autoRefundResponse.Message}");
                        return JobResponse.Bad($"失败：【{response.ErrorCode}】{response.ErrorMsg}，自动退款失败，原因：【{autoRefundResponse.Code}】{autoRefundResponse.Message}");
                    }
                }
                using (UnitOfWork work = new UnitOfWork())
                {
                    work.OrderRep.UpdateOrderForThirdStatus(order.ID, 1, "创建发货单失败", Enum.ThirdPartyOrderStatus.CreateFailed, null);
                }
                jdhkCreateDeliveryTaskRep.Finish(task.ID, $"失败，终结任务并自动退款：【{response.ErrorCode}】{response.ErrorMsg}");
                return JobResponse.Ok($"失败，终结任务并自动退款：【{response.ErrorCode}】{response.ErrorMsg}");
            }

            //任务置为失败
            jdhkCreateDeliveryTaskRep.Fail(task.ID, $"失败：【{response.ErrorCode}】{response.ErrorMsg}");
            return JobResponse.Bad($"失败，终结任务并自动退款：【{response.ErrorCode}】{response.ErrorMsg}");
        }

        /// <summary>
        /// 获取接口请求入参
        /// </summary>
        /// <param name="tradeRebate"></param>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <param name="product"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        private HKECMOrderCreateRequest GetRequest(TradeRebate tradeRebate, OrderTrade orderTrade, Order order, List<OrderDetail> orderDetailList, ProductKeyFieldRepModel product, ProductChannel channel)
        {
            HKECMOrderCreateRequest request = new HKECMOrderCreateRequest()
            {
                OrderLines = new List<ThirdParty.Service.Impl.HKECM.Request.OrderLine>()
            };

            decimal discountAmount = 0;
            decimal productAmount = 0;
            int index = 1;
            foreach (var orderDetail in orderDetailList)
            {
                if (orderDetail.Quantity - orderDetail.BackQuantity <= 0) { continue; }
                decimal unitPrice = Math.Ceiling(Convert.ToDecimal(orderDetail.SubTotalPrice2) * 100 / (orderDetail.Quantity - orderDetail.BackQuantity)) / 100;
                var _productAmount = (unitPrice * (orderDetail.Quantity - orderDetail.BackQuantity));
                productAmount += _productAmount;
                discountAmount += (_productAmount - Convert.ToDecimal(orderDetail.SubTotalPrice2));
                #region 添加订单信息
                request.OrderLines.Add(new ThirdParty.Service.Impl.HKECM.Request.OrderLine()
                {
                    OrderLineNo = index.ToString(),
                    //SourceOrderCode  这个节点你都不要传吧，如果你传了就会被当成是申报单号处理  
                    //SourceOrderCode = tradeRebate.PayOrderId,
                    ItemCode = orderDetail.ProductSpecCode,//从ProductCode改成ProductSpecCode，甲方想一个商品多个sku,
                    PlanQty = (orderDetail.Quantity - orderDetail.BackQuantity),
                    ActualPrice = (double)unitPrice
                });
                index++;
            }

            #endregion

            #region 添加物流信息
            request.DeliveryOrder = new ThirdParty.Service.Impl.HKECM.Request.DeliveryOrder()
            {
                ShopNick = WebConfig.HK_ShopNick, //融创，在海库中固定配置值
                DeliveryOrderCode = order.OrderNo,
                PreDeliveryOrderCode = tradeRebate.PayOrderId,
                OrderType = ORDER_TYPE,
                WarehouseCode = product.WarehouseCode,
                SourcePlatformCode = channel.PlatformCustomsRecordNo,
                SourcePlatformName = channel.PlatformCustomsRecordName,
                CreateTime = DateTime.Now.ToString(ORDER_TIME_FORMAT),
                PayTime = order.PayTime.Value.ToString(ORDER_TIME_FORMAT),
                PayNo = tradeRebate.TransactionId,
                TotalAmount = (double)productAmount,
                ItemAmount = (double)productAmount,
                DiscountAmount = (double)discountAmount,
                Freight = 0,
                BuyerName = order.IdentityName,
                BuyerIdNumber = order.IdentityNo,
                BuyerIdType = ORDER_BUYER_ID_TYPE + "",
                BuyerTel = "",
                OrderTaxAmount = 0,
                PayCompanyCode = GetPayCompanyCode(order.PayType)
            };
            //收货人
            request.DeliveryOrder.ReceiverInfo = new ReceiverInfo()
            {
                Name = order.Receiver,
                Mobile = order.Mobile.Trim(' '),
                Province = order.Province,
                City = order.City,
                Area = order.District,
                Town = order.Town,
                DetailAddress = order.ReceiveAddress
            };
            #endregion

            return request;
        }

        /// <summary>
        /// 自动退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        private ContractModel.ResponseModel<AutoRefundModel> AutoRefund(Order order, OrderDetail orderDetail)
        {
            var request = new AutoRefundRequest()
            {
                MallID = order.MallID,
                ShopID = order.ShopID,
                UID = order.UID,
                UName = order.UserName,
                OrderID = order.ID,
                OrderDetailID = orderDetail.ID,
                BackQuantity = orderDetail.Quantity,
                ReturnNote = "自动退款",
                ReturnReason = "创建发货单失败，系统自动退款",
                IsForce = true,
                Timestamp = DateTime.UtcNow.ToString(),
            };
            request.Sign = SignAndValidateHelper.SignRequest(request, "shoppingmall");

            return ShoppingMall.Service.Client.APIClient.GetInstance.AutoRefundSigned(request);
        }

        /// <summary>
        /// 获取支付公司编码
        /// </summary>
        /// <param name="payType"></param>
        /// <returns></returns>
        private string GetPayCompanyCode(PayType payType)
        {
            return "ZF14120401";

            //支付中心确认的支付类别根本不准，此处直接简单粗暴的返回微信的支付代码
            ////跟支付中心确认过，目前只有微信才支持跨境支付
            //if (payType == PayType.WxPayNew)
            //{
            //    return "ZF14120401";
            //}

            //return "";
        }
        #endregion

        #region 支付单清关任务
        /// <summary>
        /// 支付单清关任务
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> CustomDeclare()
        {
            #region 获取一批待处理任务
            List<JDHKCustomDeclareTask> taskList = jdhkCustomDeclareTaskRep.GetBatchWait(TASK_CUSTOM_DECLARE_LIMIT, TASK_CUSTOM_DECLARE_MAX_COUNT);
            if (taskList.Count == 0)
            {
                return JobResponse.Ok("未获取到任何需处理任务");
            }
            #endregion

            IEnumerable<long> orderIds = taskList.Select(x => x.OrderID);

            #region 获取对应订单及商品相关数据
            List<Order> orderList = null;
            List<OrderTrade> orderTradeList = null;
            IEnumerable<long> orderTradeIDs = new List<long>();
            using (UnitOfWork work = new UnitOfWork())
            {
                orderList = work.OrderRep.GetListByIds(orderIds);
                if (orderList.Count > 0)
                {
                    orderTradeIDs = orderList.Select(x => x.OrderTradeID);
                    orderTradeList = work.OrderTradeRep.GetListByIDs(orderTradeIDs);
                }
            }
            #endregion

            List<bool> callResultList = new List<bool>(taskList.Count);
            foreach (JDHKCustomDeclareTask task in taskList)
            {
                Order order = orderList.FirstOrDefault(x => x.ID == task.OrderID);
                OrderTrade orderTrade = orderTradeList.FirstOrDefault(x => x.ID == order.OrderTradeID);

                //调用支付中心
                callResultList.Add(CallCustomDeclare(task, orderTrade, order));
            }

            return JobResponse.Ok($"执行结束，本次共获取到 {taskList.Count} 条任务，成功 {callResultList.Count(x => x)} 条，失败 {callResultList.Count(x => !x)} 条");
        }

        /// <summary>
        /// 调用支付中心
        /// </summary>
        /// <param name="task"></param>
        /// <param name="orderTrade"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        private bool CallCustomDeclare(JDHKCustomDeclareTask task, OrderTrade orderTrade, Order order)
        {
            var tradeRebate = tradeRebateRep.GetListByOrderTradeID(orderTrade.ID).FirstOrDefault();
            var request = new Mc.PayCenter.Protocol.CustomDeclare.CustomDeclareOrderRequest()
            {
                Customs = WebConfig.HK_Customs, //金陵海关不在微信的里面，要统一传GUANGZHOU_ZS
                MchCustomsNo = WebConfig.HK_MchCustomsNo, //电商平台代码
                PayTarget = 8, //电商
                CustomDeclareOrderNo = order.OrderNo, //业务生成，做幂等用
                Duty = 0,
                OrderFee = (int)(order.TotalPrice3 * 100),
                TransportFee = 0,
                ProductFee = (int)(order.TotalPrice2 * 100),
                CertType = "IDCARD",
                CertId = order.IdentityNo,
                Name = order.IdentityName,
                MallId = order.MallID,
                OrderNo = tradeRebate.TradeRebateNo,
                PayOrderId = orderTrade.PayOrderID
            };
            var response = Mc.PayCenter.Client.PayService.Instance.CustomDeclareOrder(request);
            if (response.Code == (int)CodeEnum.Success)
            {
                //任务执行成功
                jdhkCustomDeclareTaskRep.Finish(task.ID, true, "清关成功");
                return true;
            }

            jdhkCustomDeclareTaskRep.Finish(task.ID, false, $"失败，【{response.Code}】{response.Message}");
            return false;
        }
        #endregion

        #region 支付单清关结果接收任务
        /// <summary>
        /// 支付单清关结果接收任务
        /// </summary>
        public JobResponse<string> DeclareNotify()
        {
            if (TASK_IS_SUBSCRIBE_DECLARE_NOTIFY)
            {
                return JobResponse.Ok(null, "已订阅过，无需再次订阅");
            }
            TASK_IS_SUBSCRIBE_DECLARE_NOTIFY = MQHelper.Subscribe<CustomDeclareOrderResultNotify>(WebConfig.HK_Custom_Declare_Queue, WebConfig.HK_Custom_Declare_RouteKey, (x) =>
            {
                return Received(x);
            }, WebConfig.HK_Custom_Declare_Exchange);

            return JobResponse.Ok(null, $"订阅结果：{TASK_IS_SUBSCRIBE_DECLARE_NOTIFY}");
        }

        private bool Received(CustomDeclareOrderResultNotify body)
        {
            if (body == null)
            {
                return true;
            }

            //如果报关失败，则将第三方订单状态置为失败，并让用户去申请退款
            if (body.CustomDeclareOrderState == Mc.PayCenter.Enum.CustomDeclare.CustomDeclareOrderState.DeclareFail)
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    Order order = work.OrderRep.GetByOrderNo(body.CustomDeclareOrderNo);
                    work.OrderRep.UpdateOrderForThirdStatus(order.ID, 1, "支付单清关结果回调", ThirdPartyOrderStatus.HKECM_CustomDeliveryFail, null);
                }
            }


            return true;
        }
        #endregion

        #region 资金出境任务
        /// <summary>
        /// 资金出境任务
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> FundOversea()
        {
            #region 获取一批待处理任务
            List<JDHKFundOverseaTask> taskList = jdhkFundOverseaTaskRep.GetBatchWait(TASK_FUNDOVERSEA_LIMIT, TASK_FUNDOVERSEA_MAX_COUNT);
            if (taskList.Count == 0)
            {
                return JobResponse.Ok("未获取到任何需处理任务");
            }
            #endregion

            #region 获取对应订单及商品相关数据
            IEnumerable<long> orderIDs = taskList.Select(x => x.OrderID);
            List<Order> orderList = null;
            List<OrderTrade> orderTradeList = null;
            List<OrderDetail> orderDetailList = null;
            List<TradeRebate> tradeRebateList = null;
            IEnumerable<long> orderTradeIDs = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                orderList = work.OrderRep.GetListByIds(orderIDs);
                if (orderList.Count > 0)
                {
                    orderTradeIDs = orderList.Select(x => x.OrderTradeID);
                    orderTradeList = work.OrderTradeRep.GetListByIDs(orderTradeIDs);
                    orderDetailList = work.OrderDetailRep.GetOrderByOrderIds(orderIDs);
                }
            }
            tradeRebateList = tradeRebateRep.GetListByOrderTradeIDs(orderTradeIDs);
            #endregion

            List<bool> callResultList = new List<bool>(taskList.Count);
            foreach (JDHKFundOverseaTask task in taskList)
            {
                if (!string.IsNullOrWhiteSpace(task.FundOverseaOrderId))
                {
                    //任务执行成功
                    jdhkFundOverseaTaskRep.Finish(task.ID, task.FundOverseaOrderId, true, "资金出境成功（重复执行）");
                    continue;
                }
                Order order = orderList.FirstOrDefault(x => x.ID == task.OrderID);
                OrderTrade orderTrade = orderTradeList.FirstOrDefault(x => x.ID == order.OrderTradeID);
                //没有购物车，所以一个订单最多只会有一个订单明细

                TradeRebate tradeRebate = tradeRebateList.FirstOrDefault(x => x.OrderTradeID == order.OrderTradeID);

                //调用支付中心资金出境能力
                callResultList.Add(CallFundOversea(task, order, orderTrade, orderDetailList.Where(x => x.OrderID == order.ID).ToList(), tradeRebate));
            }

            return JobResponse.Ok($"执行结束，本次共获取到 {taskList.Count} 条任务，成功 {callResultList.Count(x => x)} 条，失败 {callResultList.Count(x => !x)} 条");
        }

        /// <summary>
        /// 调用资金出境接口
        /// </summary>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <param name="orderTrade"></param>
        /// <param name="orderDetail"></param>
        /// <param name="tradeRebate"></param>
        /// <returns></returns>
        private bool CallFundOversea(JDHKFundOverseaTask task, Order order, OrderTrade orderTrade
            , List<OrderDetail> orderDetails, TradeRebate tradeRebate)
        {
            var goodsInfoList = new List<Mc.PayCenter.Protocol.FundOversea.OrderFundOverseaGoodsInfo>();
            foreach (var orderDetail in orderDetails)
            {
                if (orderDetail.Quantity - orderDetail.BackQuantity <= 0)
                {
                    continue;
                }
                goodsInfoList = new List<Mc.PayCenter.Protocol.FundOversea.OrderFundOverseaGoodsInfo> {
                new Mc.PayCenter.Protocol.FundOversea.OrderFundOverseaGoodsInfo()
                {
                    GoodsName = orderDetail.ProductName,
                    GoodsQuanity = orderDetail.Quantity,
                    GoodsCategory = "精选商品",
                    GoodsUnitPrice = (int)Math.Floor((orderDetail.SubTotalPrice * 100/(orderDetail.Quantity - orderDetail.BackQuantity)))
                }
                };
            }
            var request = new Mc.PayCenter.Protocol.FundOversea.FundOverseaPayOrderCreateRequest()
            {
                FundOverseaOrderNo = order.OrderNo,
                MallId = order.MallID,
                PayTarget = 8,//电商
                OrderNo = tradeRebate.TradeRebateNo,
                Amount = Convert.ToInt64(order.TotalPrice2 * 100),
                //PayOrderId = orderTrade.PayOrderID,
                ExpressInfo = new Mc.PayCenter.Protocol.FundOversea.OrderFundOverseaExpressInfo()
                {
                    CourierNumber = task.ExpressNo,
                    ExpressCompanyName = task.ExpressCompany
                },
                GoodsInfoList = goodsInfoList
            };
            var response = Mc.PayCenter.Client.PayService.Instance.CreatePayFundOverseaOrder(request);
            if (response.Code == (int)CodeEnum.Success)
            {
                //任务执行成功
                jdhkFundOverseaTaskRep.Finish(task.ID, response.Data.FundOverseaOrderId, true, "资金出境成功");
                return true;
            }

            jdhkFundOverseaTaskRep.Finish(task.ID, "", false, $"失败，【{response.Code}】{response.Message}");
            return false;
        }
        #endregion

        #region 手动取消发货单
        /// <summary>
        /// 手动取消发货单
        /// </summary>
        /// <returns></returns>
        private async Task<bool> CancelOrder()
        {
            HKECMOrderCancelRequest request = new HKECMOrderCancelRequest()
            {
                CancelReason = "订单商品单价传输不对，手动调用接口取消",
                OrderCode = "POtde202305271812390000678330",
                OrderType = ORDER_TYPE,
                WarehouseCode = "3303W6K005"
            };
            var response = await HKECMOrderCancelService.GetInstance.Execute(request, 10307, "1017725");
            return response.IsSuccess;
        }


        #endregion

        /// <summary>
        /// 商品导入任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> JDPOPImportJob()
        {
            var list = jDPOPHKImportRecordRep.GetList(3);
            if (list.Count == 0)
            {
                return JobResponse<string>.Ok("暂无可执行");
            }
            jDPOPHKImportRecordRep.UpdateStatus(list.Select(t => t.ID).ToList(), ImportStatusEnum.Importing);
            foreach (var item in list)
            {
                await JDPOPImport(item);
            }
            return JobResponse<string>.Ok("执行成功");
        }

        /// <summary>
        /// 京东POP商品导入
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<JobResponse<string>> JDPOPImport(JDPOPHKImportRecord record)
        {
            var productRes = await GetProductInfoService.GetInstance.Execute(new GetProductInfoRequest { skuId = record.SkuID }, 0, record.SkuID);

            if (productRes.BizCode != 1)
            {
                return JobResponse<string>.Bad("获取商品信息接口失败");
            }

            var priceRes = await GetProductPriceService.GetInstance.Execute(new GetProductPriceRequest { skuId = record.SkuID }, 0, record.SkuID);
            if (priceRes.BizCode != 1)
            {
                return JobResponse<string>.Bad("获取商品价格接口失败");
            }
            return ImportProduct(productRes.Data, priceRes.Data, record);
        }

        /// <summary>
        /// 商品导入
        /// </summary>
        /// <param name="data1"></param>
        /// <param name="data2"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private JobResponse<string> ImportProduct(GetProductInfoDto productDto, GetProductPriceDto priceDto, JDPOPHKImportRecord record)
        {
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            double raiseRate = ThirdPartyProductRateRep.GetByChannelID(record.ChannelID);
            Product product = null;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                try
                {
                    using (ShoppingMall.Repository.EFContext work = new ShoppingMall.Repository.EFContext())
                    {
                        //一个SKU 一个商品，不做商品合并
                        var tup = AddProduct(work, productDto.SkuBaseInfo, priceDto, raiseRate, record);
                        product = tup.Item1;
                        bool isExist = tup.Item2;
                        List<ProductProperty> productPropertys = AddProperty(work, product.ID, productDto.SkuBaseInfo, record);
                        var skuImg = AddPhoto(product, productDto.ImageInfos, isExist);
                        List<ProductPropertyValue> productPropertyValues = AddPropertyValue(work, skuImg, product.ID, productPropertys, productDto.SkuBaseInfo, record);
                        ProductSpec productSpec = AddSpecs(work, product, productDto.SkuId, productPropertys, productPropertyValues, record);
                        AddSpecExpenses(work, product, productSpec, priceDto, raiseRate, record);
                        AddProductDesc(work, product, productDto.SkuBigFieldInfo, record);
                        AddCategory(product, record.CategortIDs);
                        scope.Complete();
                    }

                    jDPOPHKImportRecordRep.UpdateStatus(record.ID, ImportStatusEnum.Imported, "导入成功");
                }
                catch (Exception ex)
                {
                    jDPOPHKImportRecordRep.UpdateStatus(record.ID, ImportStatusEnum.ImportFail, "导入失败:" + ex.Message);
                    return JobResponse<string>.Bad("导入失败:" + ex.Message);
                }
            }

            try
            {
                //同步各个商场
                SkuSyncBusiness.GetInstance.ConductPublicProduct(product);
            }
            catch (Exception ex)
            {
                jDPOPHKImportRecordRep.UpdateStatus(record.ID, ImportStatusEnum.ImportFail, "同步各个商场失败:" + ex.Message);
            }
            return JobResponse<string>.Ok("执行完成");
        }

        /// <summary>
        /// 添加分类
        /// </summary>
        /// <param name="product"></param>
        /// <param name="categortIDs"></param>
        private void AddCategory(Product product, List<long> categortIDs)
        {
            var info = ProductCategoryMapRep.Get(x => x.MallID == product.MallID && x.ProductID == product.ID);
            if (info != null) return;

            ProductCategoryMapRep.Insert(new ProductCategoryMap()
            {
                ProductID = product.ID,
                MallID = product.MallID,
                ProductSource = product.ProductSource,
                IsDisplayOnList = true,
                CustomerCategoryIDList = categortIDs
            });
        }

        /// <summary>
        /// 添加图片
        /// </summary>
        /// <param name="product"></param>
        /// <param name="imageInfos"></param>
        /// <param name="isOld"></param>
        /// <exception cref="NotImplementedException"></exception>
        private string AddPhoto(Product product, List<ThirdParty.Service.Impl.JDPOP.Response.ImageInfo> imageInfos, bool isExist)
        {
            string skuImg = "";
            var photpRepoList = PhotoRepo.GetList(x => x.RID == product.ID && x.Type == PhotoType.ProductPhoto);
            int photoCount = photpRepoList.Count;
            var images = imageInfos.Where(x => x.Type == 0).Select(x => x.Path).ToList();//默认图片，一般都会带上活动价格信息，所以不能取
            var maxRank = photoCount > 0 ? photpRepoList.Max(x => x.Rank) : 1;
            if (images.Count > 0)
            {
                var photos = new List<Photo>();
                int index = photoCount;
                foreach (var image in images)
                {
                    var uploadImgResponse = UploadImgService.GetInstance.InvokeUploadImgAPI<UploadImgResponse>(new UploadImgResquest()
                    {
                        pid = image,
                        folder = "mc",
                        type = 2,
                    });

                    if (uploadImgResponse.err == null)
                    {
                        skuImg = "mc/" + uploadImgResponse.filePath;
                        photos.Add(new Photo
                        {
                            IsDefault = index == 0,
                            Rank = maxRank + 1,
                            Type = Enum.PhotoType.ProductPhoto,
                            Url = skuImg,
                            RID = product.ID
                        });
                        maxRank++;
                        photoCount++;
                        index++;
                        if (isExist) { break; }
                        if (photoCount >= 5) { break; }
                    }
                }
                if (photos.Count > 0)
                {
                    skuImg = photos.FirstOrDefault().Url;//取第一张
                    PhotoRepo.InsertBatch(photos);
                }
            }
            return skuImg;
        }

        /// <summary>
        /// 添加商品描述
        /// </summary>
        /// <param name="work"></param>
        /// <param name="product"></param>
        /// <param name="skuBigFieldInfo"></param>
        private void AddProductDesc(ShoppingMall.Repository.EFContext work, Product product, ThirdParty.Service.Impl.JDPOP.Response.SkuBigFieldInfo skuBigFieldInfo, JDPOPHKImportRecord record)
        {
            var info = work.ProductDescDB.FirstOrDefault(x => x.ProductID == product.ID);
            if (info != null)
            {
                return;
            }
            work.ProductDescDB.Add(new ProductDesc()
            {
                Creator = record.Creator,
                CreatorID = record.CreatorID,
                Updator = record.Creator,
                UpdatorID = record.CreatorID,
                Desc = skuBigFieldInfo.PcWdis,
                ShareTitle = "",
                ProductID = product.ID,
            });
            work.SaveChanges();

        }

        /// <summary>
        /// 商品sku价格
        /// </summary>
        /// <param name="work"></param>
        /// <param name="product"></param>
        /// <param name="productSpecs"></param>
        /// <param name="priceDto"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void AddSpecExpenses(ShoppingMall.Repository.EFContext work, Product product, ProductSpec productSpec, GetProductPriceDto priceDto, double raiseRate, JDPOPHKImportRecord record)
        {
            var productSpecExpense = work.ProductSpecExpensesDB.FirstOrDefault(x => x.MallID == 0 && x.ProductID == product.ID && x.ProductSpecID == productSpec.ID && x.Status == Status.Normal);
            if (productSpecExpense != null)
            {
                return;
            }
            //供货价需要按调价比例上浮，默认20%
            var raisedSkuPrice = Convert.ToDecimal(priceDto.SkuPrice) * (1 + (decimal)raiseRate / 100);
            var sepcExpenses = new ProductSpecExpenses()
            {
                Creator = record.Creator,
                CreatorID = record.CreatorID,
                Updator = record.Creator,
                UpdatorID = record.CreatorID,
                ProductID = product.ID,
                MallID = 0,
                ExpensesType = Enum.ExpensesType.Cash,
                MarketPrice = 0,
                SumPrice = raisedSkuPrice,
                Price = raisedSkuPrice,
                Points = 0,
                ProductSpecID = productSpec.ID,
                CostPrice = priceDto.SkuPrice
            };

            work.ProductSpecExpensesDB.Add(sepcExpenses);
            work.SaveChanges();

        }

        /// <summary>
        /// 添加商品sku 规格
        /// </summary>
        /// <param name="work"></param>
        /// <param name="product"></param>
        /// <param name="productProperty"></param>
        /// <param name="productPropertyValue"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private ProductSpec AddSpecs(ShoppingMall.Repository.EFContext work, Product product, string skuId, List<ProductProperty> productProperties, List<ProductPropertyValue> productPropertyValues, JDPOPHKImportRecord record)
        {
            var productSpec = work.ProductSpecDB.FirstOrDefault(x => x.MallID == 0 && x.ProductID == product.ID && x.Code == skuId && x.Status == Status.Normal);
            if (productSpec != null)
            {
                return productSpec;
            }
            var _productSpec = work.ProductSpecDB.FirstOrDefault(x => x.MallID == 0 && x.ProductID == product.ID && x.Code != skuId && x.Status == Status.Normal);
            productSpec = new ProductSpec()
            {
                Creator = record.Creator,
                CreatorID = record.CreatorID,
                Updator = record.Creator,
                UpdatorID = record.CreatorID,
                ProductID = product.ID,
                MallID = 0,
                ShopID = product.ShopID,
                ProductSource3TP = product.ProductSource3TP,
                Code = skuId,
                SaleCount = 0,
                BasePropertyIds = "",
                BasePropertyValueIds = "",
                IsDefault = _productSpec == null,
                IsSale = true,
                PropertyIds = string.Join(",", productProperties.Select(x => x.ID).ToList()),
                PropertyNames = string.Join(",", productProperties.Select(x => x.Name).ToList()),
                PropertyValueNames = string.Join(",", productPropertyValues.Select(x => x.Name).ToList()),
                PropertyValueIds = string.Join(",", productPropertyValues.Select(x => x.ID).ToList()),
                StoreCount = 9999,
            };
            product.StoreCount += productSpec.StoreCount;
            work.ProductSpecDB.Add(productSpec);
            work.SaveChanges();
            return productSpec;
        }

        /// <summary>
        /// 添加规格值
        /// </summary>
        /// <param name="work"></param>
        /// <param name="iD"></param>
        /// <param name="productProperties"></param>
        /// <param name="record"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private List<ProductPropertyValue> AddPropertyValue(ShoppingMall.Repository.EFContext work, string skuImg, long productId, List<ProductProperty> properties, skuBaseInfo skuBaseInfo, JDPOPHKImportRecord record)
        {
            var propertyValues = work.ProductPropertyValueDB.Where(x => x.ProductID == productId && x.Status == Status.Normal).ToList();
            if (!string.IsNullOrWhiteSpace(skuBaseInfo.Color) && !propertyValues.Exists(x => x.Name == skuBaseInfo.Color))
            {
                var property = properties.FirstOrDefault();
                var propertyValue = new ProductPropertyValue()
                {
                    Creator = record.Creator,
                    CreatorID = record.CreatorID,
                    Updator = record.Creator,
                    UpdatorID = record.CreatorID,
                    Name = GetSubString(skuBaseInfo.Color, 40, "默认"),
                    ProductPropertyID = property.ID,
                    ProductPropertyName = property.Name,
                    ImgUrl = skuImg,
                    ProductID = productId,
                    IsSale = true
                };
                work.ProductPropertyValueDB.Add(propertyValue);
                work.SaveChanges();
                propertyValues.Add(propertyValue);
            }
            if (!string.IsNullOrWhiteSpace(skuBaseInfo.Size) && !propertyValues.Exists(x => x.Name != skuBaseInfo.Size))
            {
                var property = properties[1];
                var propertyValue = new ProductPropertyValue()
                {
                    Creator = record.Creator,
                    CreatorID = record.CreatorID,
                    Updator = record.Creator,
                    UpdatorID = record.CreatorID,
                    Name = GetSubString(skuBaseInfo.Size, 40, "默认"),
                    ProductPropertyID = property.ID,
                    ProductPropertyName = property.Name,
                    ImgUrl = skuImg,
                    ProductID = productId,
                    IsSale = true
                };
                work.ProductPropertyValueDB.Add(propertyValue);
                work.SaveChanges();
                propertyValues.Add(propertyValue);
            }

            return propertyValues.Where(x => x.Name == skuBaseInfo.Color || x.Name == skuBaseInfo.Size).ToList();
        }

        /// <summary>
        /// 获取字符串指定长度
        /// </summary>
        /// <param name="str"></param>
        /// <param name="len"></param>
        /// <param name="defStr"></param>
        /// <returns></returns>
        private string GetSubString(string str, int len, string defStr)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return defStr;
            }
            if (str.Length > len)
            {
                return str.Substring(0, len);
            }
            return str;
        }

        /// <summary>
        /// 添加商品sku 规格
        /// </summary>
        /// <param name="work"></param>
        /// <param name="productId"></param>
        /// <param name="record"></param>
        /// <returns></returns>
        private List<ProductProperty> AddProperty(ShoppingMall.Repository.EFContext work, long productId, skuBaseInfo skuBaseInfo, JDPOPHKImportRecord record)
        {
            var properties = work.ProductPropertyDB.Where(x => x.ProductID == productId && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
            if (properties.Count > 0)
            {
                return properties;
            }

            if (!string.IsNullOrWhiteSpace(skuBaseInfo.Color))
            {
                var propery = new ProductProperty()
                {
                    Creator = record.Creator,
                    CreatorID = record.CreatorID,
                    Updator = record.Creator,
                    UpdatorID = record.CreatorID,
                    Name = "规格一",
                    ProductID = productId,
                    ProductTypePropertyID = 0,
                };
                work.ProductPropertyDB.Add(propery);
                work.SaveChanges();
                properties.Add(propery);
            }
            if (!string.IsNullOrWhiteSpace(skuBaseInfo.Size))
            {
                var propery = new ProductProperty()
                {
                    Creator = record.Creator,
                    CreatorID = record.CreatorID,
                    Updator = record.Creator,
                    UpdatorID = record.CreatorID,
                    Name = "规格2",
                    ProductID = productId,
                    ProductTypePropertyID = 0,
                };
                work.ProductPropertyDB.Add(propery);
                work.SaveChanges();
                properties.Add(propery);
            }
            if (string.IsNullOrWhiteSpace(skuBaseInfo.Color) && string.IsNullOrWhiteSpace(skuBaseInfo.Size))
            {
                var propery = new ProductProperty()
                {
                    Creator = record.Creator,
                    CreatorID = record.CreatorID,
                    Updator = record.Creator,
                    UpdatorID = record.CreatorID,
                    Name = "规格",
                    ProductID = productId,
                    ProductTypePropertyID = 0,
                };
                work.ProductPropertyDB.Add(propery);
                work.SaveChanges();
                properties.Add(propery);
            }


            return properties;
        }

        /// <summary>
        /// 商品生成
        /// </summary>
        /// <param name="work"></param>
        /// <param name="skuBaseInfo"></param>
        /// <param name="priceDto"></param>
        /// <param name="record"></param>
        /// <returns></returns>
        private Tuple<Product, bool> AddProduct(ShoppingMall.Repository.EFContext work, skuBaseInfo skuBaseInfo, GetProductPriceDto priceDto, double raiseRate, JDPOPHKImportRecord record)
        {
            string productCode = skuBaseInfo.ProductId.ToString();
            var product = work.ProductDB.FirstOrDefault(x => x.Code == productCode && x.ProductSource3TP == ProductSource3TP.JDInternational && x.MallID == 0 && x.Status == Status.Normal);
            if (product != null)
            {
                return new Tuple<Product, bool>(product, true);
            }
            product = new Product();
            product.Code = productCode;
            product.Creator = record.Creator;
            product.CreatorID = record.CreatorID;
            product.Updator = record.Creator;
            product.UpdatorID = record.CreatorID;
            product.ProductSource = ProductSource.PublicProduct;
            product.ProductSource3TP = ProductSource3TP.JDInternational;
            product.MallID = 0;
            product.ShopID = WebConfig.VirtulShopID;
            product.ChannelID = record.ChannelID;
            product.DeliverTemplateID = record.DeliverTemplateID;
            product.DeliverType = DeliverType.Logistics;
            product.Name = skuBaseInfo.SkuName;
            if (product.Name.Length > 100)
            {
                var nameList = product.Name.Split(' ').ToList();
                if (nameList.Count > 1)
                {
                    nameList.RemoveRange(nameList.Count - 2, 1);
                    product.Name = string.Join(" ", nameList);
                }
                product.Name = GetSubString(product.Name, 100, "无");
            }
            //供货价需要按调价比例上浮，默认20%
            var raisedSkuPrice = Convert.ToDecimal(priceDto.SkuPrice) * (1 + (decimal)raiseRate / 100);

            product.MarketPrice = 0;
            product.Price = raisedSkuPrice;
            product.Bonus = 0;//默认全金额支付
            product.Unit = string.IsNullOrWhiteSpace(skuBaseInfo.Unit) ? "件" : skuBaseInfo.Unit;
            product.StoreCount = 0;
            product.HasQtyLimit = false;
            product.QtyLimitType = 0;
            product.QtyLimit = 0;
            product.ExpensesType = ExpensesType.CashAndPoints;
            product.OnSaleStatus = OnSaleStatus.Offline;//运营手动上线
            product.OnSaleTime = DateTime.Now;
            product.ProductPrepaidType = ProductPrepaidType.Common;
            product.WarehouseCode = record.WarehouseCode;
            product.HasCustomClear = true;
            work.ProductDB.Add(product);
            work.SaveChanges();
            return new Tuple<Product, bool>(product, false);
        }

        /// <summary>
        /// JD POP店商品变更通知
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<JobResponse<string>> JDPOPNotifyTask()
        {
            var tasks = jDPOPNotifyTaskRep.GetBatchWait(5, 3);
            if (tasks.Count == 0)
            {
                return JobResponse<string>.Ok("暂无可执行任务");
            }
            string traceId = Loger.GetInstance.GetTraceId();
            foreach (var task in tasks)
            {
                switch (task.Type)
                {
                    case 1:
                        await UpdateProductInfo(task, traceId);
                        break;
                    case 2:
                        await UpdatePrice(task, traceId);
                        break;
                    default:
                        jDPOPNotifyTaskRep.UpdTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, "该变更类型不支持");
                        break;
                }
            }
            return JobResponse<string>.Ok("执行完成");
        }

        /// <summary>
        /// 更新商品信息
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task UpdateProductInfo(JDPOPNotifyTask task, string traceId)
        {
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    var productSpec = work.ProductSpec.Get(x => x.Code == task.SkuID && x.Status == Status.Normal && x.ProductSource3TP == ProductSource3TP.JDInternational);
                    if (productSpec == null)
                    {
                        jDPOPNotifyTaskRep.UpdTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, "不支持修改未同步过的sku");
                        Loger.GetInstance.LogInfo($"JDPOP基础信息变更任务[JDPOPNotifyTask]--不支持修改未同步过的sku", traceId);
                        return;
                    }
                    var res = await GetProductInfoService.GetInstance.Execute(new GetProductInfoRequest { skuId = task.SkuID }, 0, task.SkuID);
                    if (res.BizCode != 1)
                    {
                        jDPOPNotifyTaskRep.UpdTask(task.ID, Enum.Custom.ExecuteStatusEnum.WaitExecute, $"获取商品详情失败:{res.Msg}");
                        return;
                    }
                    var product = work.ProductRep.GetByIDAnd3rd(productSpec.ProductID, ProductSource3TP.JDInternational);
                    var skuBaseInfo = res.Data.SkuBaseInfo;
                    product.Name = skuBaseInfo.SkuName;
                    if (product.Name.Length > 100)
                    {
                        var nameList = product.Name.Split(' ').ToList();
                        if (nameList.Count > 1)
                        {
                            nameList.RemoveRange(nameList.Count - 2, 1);
                            product.Name = string.Join(" ", nameList);
                        }
                        product.Name = GetSubString(product.Name, 100, "无");
                    }
                    var skuId = productSpec.PropertyValueIds;
                    var productPropertyValueIdStrs = skuId.Split(',');
                    var productPropertyValueIds = productPropertyValueIdStrs.Select(x => Convert.ToInt64(x)).ToList();
                    var productPropertyValues = work.ProductPropertyValueRep.GetList(x => x.ProductID == product.ID && productPropertyValueIds.Contains(x.ID) && x.Status == Status.Normal).OrderBy(x => x.ID).ToList();
                    if (!string.IsNullOrWhiteSpace(skuBaseInfo.Color))
                    {
                        var productPropertyValue = productPropertyValues[0];
                        productPropertyValue.Name = GetSubString(skuBaseInfo.Color, 40, "默认");
                        work.ProductPropertyValueRep.Update(productPropertyValue);
                    }
                    if (!string.IsNullOrWhiteSpace(skuBaseInfo.Size))
                    {
                        var productPropertyValue = productPropertyValues[productPropertyValues.Count - 1];
                        productPropertyValue.Name = GetSubString(skuBaseInfo.Size, 40, "默认");
                        work.ProductPropertyValueRep.Update(productPropertyValue);
                    }
                    productSpec.PropertyValueNames = string.Join(",", productPropertyValues.Select(x => x.Name).ToList());
                    work.ProductSpec.Update(productSpec);
                    work.Save();
                    jDPOPNotifyTaskRep.UpdTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, $"处理结束");
                }
            }
            catch (Exception ex)
            {

                jDPOPNotifyTaskRep.UpdTask(task.ID, Enum.Custom.ExecuteStatusEnum.WaitExecute, $"处理失败：{ex.Message}");
            }

        }

        /// <summary>
        /// 更新商品价格
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private async System.Threading.Tasks.Task UpdatePrice(JDPOPNotifyTask task, string traceId)
        {
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    var productSpec = work.ProductSpec.Get(x => x.Code == task.SkuID && x.Status == Status.Normal && x.ProductSource3TP == ProductSource3TP.JDInternational);
                    if (productSpec == null)
                    {
                        jDPOPNotifyTaskRep.UpdTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, "不支持修改未同步过的sku");
                        Loger.GetInstance.LogInfo($"JDPOP基础信息变更任务[JDPOPNotifyTask]--不支持修改未同步过的sku", traceId);
                        return;
                    }
                    var productSpecExpenses = work.ProductSpecExpenses.Get(x => x.ProductSpecID == productSpec.ID && x.MallID == 0);
                    if (productSpecExpenses == null)
                    {
                        jDPOPNotifyTaskRep.UpdTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, "获取猫酷数据异常，请重试");
                        Loger.GetInstance.LogError($"JDPOP基础信息变更任务[JDPOPNotifyTask]--获取猫酷数据异常", traceId);
                        return;
                    }
                    var product = work.ProductRep.Get(x => x.ID == productSpecExpenses.ProductID && x.ProductSource3TP == Enum.ProductSource3TP.JDInternational);
                    var res = await GetProductPriceService.GetInstance.Execute(new GetProductPriceRequest { skuId = task.SkuID }, 0, task.SkuID);
                    if (res.BizCode != 1)
                    {
                        jDPOPNotifyTaskRep.UpdTask(task.ID, Enum.Custom.ExecuteStatusEnum.WaitExecute, $"获取商品价格失败:{res.Msg}");
                        return;
                    }
                    decimal skuPrice = res.Data.SkuPrice;
                    double raiseRate = ThirdPartyProductRateRep.GetByChannelID(product.ChannelID);//获取调价比例
                    var raisedSkuPrice = Convert.ToDecimal(skuPrice) * (1 + (decimal)raiseRate / 100);
                    productSpecExpenses.UpdateTime = DateTime.Now;
                    productSpecExpenses.CostPrice = skuPrice;
                    productSpecExpenses.SumPrice = raisedSkuPrice;
                    productSpecExpenses.Price = raisedSkuPrice;
                    productSpecExpenses.Points = 0;
                    work.ProductSpecExpenses.Update(productSpecExpenses);
                    work.Save();
                    if (productSpec.IsDefault)
                    {
                        work.ProductRep.UpdatePrice(work, productSpec.ProductID, skuPrice);
                    }

                    ///同步到各个商场
                    Dictionary<long, bool> specExpensesUpdateDic = new Dictionary<long, bool>();
                    specExpensesUpdateDic.Add(productSpecExpenses.ID, true);

                    SkuSyncBusiness.GetInstance.ConductPublicProduct(product, null, specExpensesUpdateDic);
                    jDPOPNotifyTaskRep.UpdTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, $"处理结束");
                }
            }
            catch (Exception ex)
            {
                jDPOPNotifyTaskRep.UpdTask(task.ID, Enum.Custom.ExecuteStatusEnum.WaitExecute, $"处理失败：{ex.Message}");
            }
        }
    }
}
