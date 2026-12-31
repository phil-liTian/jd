using Mall.Entity;
using Mallcoo.Lib.Enum;
using Mc.Util;
using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Business.BatchCustom;
using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.BatchCustom;
using ShoppingMall.ClientApp.Repository.Mongo.BatchCustom;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.Service.Custom;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.BatchCustom;
using ShoppingMall.ClientApp.ServiceModel.BatchCustom.Request;
using ShoppingMall.ClientApp.ServiceModel.BatchCustom.Response;
using ShoppingMall.ClientApp.ServiceModel.Custom.Order;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.Entity;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service.BatchCustom
{
    /// <summary>
    /// 批量定制单
    /// </summary>
    public class BCustomOrderService
    {
        #region GetInstance

        private static Lazy<BCustomOrderService> _instance = new Lazy<BCustomOrderService>(() => new BCustomOrderService());
        public static BCustomOrderService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region   仓储
        /// <summary>
        /// 定制订单 仓储实例
        /// </summary>
        private CustomOrderRepository CustomOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();
        private BCOrderInvoiceRepository bCOrderInvoiceRep => RepositoryContainer.Resolve<BCOrderInvoiceRepository>();

        #endregion

        private OrderService orderService;

        public BCustomOrderService()
        {
            orderService = new OrderService();
        }

        /// <summary>
        /// 公共库开票绑定商场
        /// </summary>
        public static readonly string InvoiceMall = System.Configuration.ConfigurationManager.AppSettings["InvoiceMall"];


        #region 订单确认

        /// <summary>
        /// 订单确认
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<ResponseModel<BCOrderConfirmResponse>> OrderConfirm(BCOrderConfirmRequest request, long mid, long uid)
        {
            ResponseModel<BCOrderConfirmResponse> response = new ResponseModel<BCOrderConfirmResponse>();

            var result = await BatchCustomOrderBusiness.GetInstance.OrderConfirm(request, mid, uid);
            if (result.Code != CodeEnum.Success)
            {
                response.Code = result.Code;
                response.Message = result.Message;
                return response;
            }

            //批量门槛值判断
            var sumPriceTotal = result.Data.Sum(x => x.SumPrice * x.Quantity);
            var bcConfig = BatchCustomBussiness.GetInstance.GetConfig(mid);
            if (bcConfig != null && bcConfig.MinAmount > 0 && sumPriceTotal < bcConfig.MinAmount)
            {
                response.Code = CodeEnum.Error;
                response.Message = "低于批量门槛值：" + bcConfig.MinAmount;
                return response;
            }

            BCOrderConfirmResponse orderConfirmModel = new BCOrderConfirmResponse();
            orderConfirmModel.OrderConfirmProductList = result.Data;

            #region 商场基础配置(是否支持开票)
            var config = MallConfigBusiness.GetInstance.GetByMallID(mid) ?? new MallConfig();
            orderConfirmModel.Config = new ConfigResponse();
            orderConfirmModel.Config.SupportInvoice = config.IsSupportInvoice;
            #endregion

            orderConfirmModel.CustomDays = result.Data2;
            response.Code = result.Code;
            response.Message = result.Message;
            response.Data = orderConfirmModel;
            //response.Data.BonusRate = config.ProductBonus;
            //response.Data.PriceRate = config.ProductMoney;
            response.Data.OpenOfflineRemit = true;
            //await OpenOfflineRemit(request, orderConfirmModel.OrderConfirmProductList, mid, uid);

            return response;
        }


        /// <summary>
        /// 判断是否可以线下支付
        /// </summary>
        /// <param name="request"></param>
        /// <param name="orderConfirmProductList"></param>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private async Task<bool> OpenOfflineRemit(BCOrderConfirmRequest request, List<BCOrderConfirmProductSModel> orderConfirmProductList, long mid, long uid)
        {
            var config = PayConfigBusiness.GetInstance.GetPayConfig(mid);
            if (config == null)
            {
                return false;
            }
            var res = await BatchCustomOrderBusiness.GetInstance.GetDistributeRate(mid, uid, request, orderConfirmProductList);
            if (res.Code != CodeEnum.Success)
            {
                return false;
            }

            return res.Data == 0;
        }


        #endregion

        #region 订单提交

        /// <summary>
        ///订单提交接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<ResponseModel<OrderSubmitInfoSModel>> OrderSubmit(BCOrderSubmitRequest request, long mid, long uid, string completePay_Url, int pay_ExpireMintues, bool isRemit = false)
        {
            ResponseModel<OrderSubmitInfoSModel> result = new ResponseModel<OrderSubmitInfoSModel>();
            //判断是否为返回进入订单确认页面并重复提交订单
            if (request.ProductModelList.Count == 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "选购商品信息不存在";
                return result;
            }


            var mallconfig = MallConfigBusiness.GetInstance.GetByMallID(mid);
            if (mallconfig != null && mallconfig.IsStopService)
            {
                result.Code = CodeEnum.Error;
                result.Message = "商家暂时停止商品购买服务，请稍后再试";
                return result;
            }

            //商品配置的会员权限检查
            ResponseModel<Tuple<bool, int, string>> checkVipRightsResponse = OrderBusiness.GetInstance.CheckVipRightsAndLevel(uid, request.ProductModelList[0].ProductID, mid);
            if (checkVipRightsResponse.Code != CodeEnum.Success)
            {
                result.Code = checkVipRightsResponse.Code;
                result.Message = checkVipRightsResponse.Message;
                return result;
            }
            int cardLevel = checkVipRightsResponse.Data.Item2;//会员等级
            string cardTitle = checkVipRightsResponse.Data.Item3;//会员等级名称


            //验证定制活动信息
            Result<Tuple<List<CustomActivity>, List<CustomConfig>>> checkRes = BatchCustomOrderBusiness.GetInstance.CheckCustomActivity(mid, uid, request.ProductModelList.Select(x => x.ProductID).ToList(), request);
            if (checkRes.Code != CodeEnum.Success)
            {
                result.Code = checkRes.Code;
                result.Message = checkRes.Message;
                return result;
            }

            var user = UserBusiness.GetInstance.GetByUID(uid, mid);

            var res = await BatchCustomOrderBusiness.GetInstance.OrderSubmit(request, mid, uid, mallconfig, user, completePay_Url, pay_ExpireMintues, cardLevel, cardTitle, isRemit);
            result.Code = res.Code;
            result.Message = res.Message;
            result.Data = BusinessModelHelper.ConvertToOrderSubmitInfoSModel(res.Data);
            return result;
        }

        #endregion

        #region 取消订单
        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="orderTradeId">订单交易Id</param>
        /// <returns></returns>
        public ResponseModel CancelOrder(long uid, long mid, long orderTradeId)
        {
            var user = UserBusiness.GetInstance.GetByUID(uid, mid);
            ResponseModel response = new ResponseModel();

            //直接调用service的取消批量定制单接口
            var res = ShoppingMall.Service.Client.APIClient.GetInstance.BatchCustomOrderCancel(new ContractModel.OrderModel.CancelOrderRequest
            {
                MallID = mid,
                Operator = user.NickName,
                OperatorID = uid,
                OrderTradeID = orderTradeId,
                bCOrderStatus = 98
            });
            if (res.Code != 1)
            {
                response.Message = res.Message;
            }
            return response;

        }


        #endregion

        #region 批量定制单 - 定制详情

        /// <summary>
        /// 批量定制 - 定制详情
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetBCOrderSummaryResponse>> GetBCOrderSummary(GetBCOrderSummaryRequest request, long mid, long uid)
        {
            ResponseModel<GetBCOrderSummaryResponse> response = new ResponseModel<GetBCOrderSummaryResponse>();

            var bcOrder = BatchCustomOrderBusiness.GetInstance.GetById(request.BCOrderId);
            if (bcOrder == null)
            {
                response.Code = CodeEnum.Error;
                response.Message = "批量定制单不存在";
                return response;
            }

            var bcOrderDetails = BatchCustomOrderBusiness.GetInstance.GetListByOrderId(request.BCOrderId);
            if (bcOrderDetails == null || bcOrderDetails.Count == 0)
            {
                response.Code = CodeEnum.Error;
                response.Message = "批量定制单明细不存在";
                return response;
            }

            var customOrders = CustomOrderBusiness.GetInstance.GetListByBCOrderId(bcOrder.ID);

            GetBCOrderSummaryResponse data = new GetBCOrderSummaryResponse();
            data.BCOrderNo = bcOrder.BCOrderNo;
            data.Amount = bcOrder.TotalPrice2;
            data.Quantity = bcOrderDetails.Sum(x => x.Quantity);
            data.OrderCount = customOrders.Count;

            response.Data = data;
            return response;
        }

        /// <summary>
        /// 根据批量定制单  获取 定制单列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="pay_ExpireMintues"></param>
        /// <param name="orderAutoAcceptDay"></param>
        /// <returns></returns>
        public ResponseModel<List<COrderListModel>> GetCOrderList(GetCustomOrderListRequest request, long mallID, long userID
           , int pay_ExpireMintues = 15, int orderAutoAcceptDay = 15)
        {
            if (request.PageIndex < 1) { request.PageIndex = 1; }
            if (request.PageSize < 1) { request.PageSize = 10; }

            ResponseModel<List<COrderListModel>> response = new ResponseModel<List<COrderListModel>>();
            List<COrderListModel> data = new List<COrderListModel>();

            FilterDefinition<CustomOrder> customFilter = CustomOrderRep.GetCustomFilter(request.BCOrderID, request.SearchKey);

            var customOrderList = CustomOrderInfoService.GetInstance.GetList(request, mallID, userID, customFilter, pay_ExpireMintues, orderAutoAcceptDay);
            if (customOrderList == null || customOrderList.Data == null || customOrderList.Data.Count == 0)
            {
                response.Data = data;
                return response;
            }
            data = Mc.Util.ModelConverter.ConvertObject<List<CustomOrderListModel>, List<COrderListModel>>(customOrderList.Data);

            //冗余物流信息
            var orderIds = customOrderList.Data.Select(x => x.OrderID).Distinct().ToList();
            List<Express> expressList = ExpressBusiness.GetInstance.GetListByOrderID(orderIds, Enum.Express.SourceType.Shopping);
            if (expressList.Count > 0)
            {
                var expressInfoList = expressList.Select(x => Mc.Util.ModelConverter.ConvertObject<Express, BCExpressModel>(x)).ToList();
                var expressInfoDic = expressInfoList.GroupBy(x => x.OrderID).ToDictionary(x => x.Key);
                foreach (var item in data)
                {
                    if (!expressInfoDic.ContainsKey(item.OrderID))
                    {
                        continue;
                    }
                    var expressInfo = expressInfoDic[item.OrderID];
                    item.BCExpressModels = expressInfo.ToList();
                }
            }

            response.Data = data;
            return response;
        }
        #endregion

        #region 获取批量定制订单列表
        /// <summary>
        /// 获取用户订单列表
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="pay_ExpireMintues"></param>
        /// <returns></returns>
        public ResponseModel<List<BCOrderListModel>> GetList(GetBCOrderListRequest request, long mallID, long userID, int pay_ExpireMintues = 15)
        {
            #region 入参校验
            var checkResult = CheckGetListRequest(userID, mallID, request);
            if (checkResult.Code != Code.CodeEnum.Success)
            {
                return new ResponseModel<List<BCOrderListModel>>() { Code = checkResult.Code, Message = checkResult.Message };
            }
            if (request.PageIndex < 1) { request.PageIndex = 1; }
            if (request.PageSize < 1) { request.PageSize = 10; }
            #endregion

            #region 获取订单及相关数据
            //获取Order集合
            List<BatchCustomOrder> orderList = BatchCustomOrderBusiness.GetInstance.GetOrderList(userID, mallID, (int)request.OrderStatus, request.PageIndex, request.PageSize);
            if (orderList.Count == 0)
            {
                return new ResponseModel<List<BCOrderListModel>>();
            }

            //获取对应OrderDetail集合
            List<long> orderIds = orderList.Select(x => x.ID).ToList();
            List<BatchCustomOrderDetail> orderDetailList = BatchCustomOrderBusiness.GetInstance.GetListByOrderIds(orderIds);

            //获取订单对应商品默认图片
            List<Photo> photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(orderDetailList.Select(x => x.ProductID), PhotoType.ProductPhoto);
            #endregion

            ResponseModel<List<BCOrderListModel>> response = new ResponseModel<List<BCOrderListModel>>();

            //获取未支付的订单对应的所有订单交易信息集合
            var orderTradeIds = orderList.Where(x => x.BCOrderStatus == BCOrderStatus.UnPay).Select(x => x.OrderTradeID).Distinct().ToList();
            Dictionary<long, string> orderTradeNoDict = new Dictionary<long, string>();
            List<BatchCustomReturnOrder> returnOrderList = new List<BatchCustomReturnOrder>();
            using (UnitOfWork work = new UnitOfWork())
            {
                var _orderTradeIds = orderList.Select(x => x.OrderTradeID).Distinct().ToList();
                orderTradeNoDict = work.OrderTradeRep.GetList(x => _orderTradeIds.Contains(x.ID)).ToDictionary(x => x.ID, x => x.OrderTradeNo);
                returnOrderList = work.BatchCustomReturnOrderRep.GetList(x => orderIds.Contains(x.BCOrderID) && x.Status == Status.Normal && x.ReturnStatus != BCReturnStatus.Cancel).ToList();
            }
            //结果集拼接
            response.Data = HandleGetListData(orderList, orderTradeIds, orderTradeNoDict, orderDetailList, pay_ExpireMintues, photoList, returnOrderList);

            return response;
        }

        /// <summary>
        /// 批量定制单明细
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="pay_ExpireMintues"></param>
        /// <returns></returns>
        public ResponseModel<BCOrderInfoModel> GetDetail(GetBCOrderDetailRequest request, long mallID, long userID, int pay_ExpireMintues = 15)
        {
            #region 入参校验
            if (request == null || (request.BCOrderId <= 0 && string.IsNullOrWhiteSpace(request.OrderTradeNo)))
            {
                return new ResponseModel<BCOrderInfoModel>() { Code = Code.CodeEnum.ParameterError, Message = "参数异常" };
            }
            #endregion

            //获取相关订单信息
            Tuple<OrderTrade, BatchCustomOrder, List<BatchCustomOrderDetail>, BCOrderStatus, BatchCustomReturnOrder> orderJoinTup = GetOrderJoin(request);
            if (orderJoinTup == null)
            {
                return new ResponseModel<BCOrderInfoModel>() { Code = Code.CodeEnum.SomeIsNull, Message = "未找到对应订单数据" };
            }

            ResponseModel<BCOrderInfoModel> response = new ResponseModel<BCOrderInfoModel>();

            var mallConfig = MallConfigBusiness.GetInstance.GetByMallID(mallID);
            //结果集拼接
            response.Data = HandleDetailData(orderJoinTup.Item1, orderJoinTup.Item2, orderJoinTup.Item3, orderJoinTup.Item4, orderJoinTup.Item5, pay_ExpireMintues, mallConfig);

            return response;
        }

        /// <summary>
        /// 获取对应订单明细信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Tuple<OrderTrade, BatchCustomOrder, List<BatchCustomOrderDetail>, BCOrderStatus, BatchCustomReturnOrder> GetOrderJoin(GetBCOrderDetailRequest request)
        {
            OrderTrade orderTrade = null;
            BatchCustomOrder batchCustomOrder = null;
            List<BatchCustomOrderDetail> batchCustomOrderDetailList = null;
            BatchCustomReturnOrder batchCustomReturnOrder = null;
            BCOrderStatus orderStatus = 0;

            //根据定制订单查询
            if (request.BCOrderId > 0)
            {

                using (UnitOfWork work = new UnitOfWork())
                {
                    batchCustomOrder = work.BatchCustomOrderRep.Get(x => x.ID == request.BCOrderId);
                    orderTrade = work.OrderTradeRep.Get(x => x.ID == batchCustomOrder.OrderTradeID);
                    orderStatus = batchCustomOrder.BCOrderStatus;
                    batchCustomReturnOrder = work.BatchCustomReturnOrderRep.GetByOrderId(work, batchCustomOrder.ID);
                }

            }
            else if (!string.IsNullOrWhiteSpace(request.OrderTradeNo))
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    orderTrade = work.OrderTradeRep.Get(x => x.OrderTradeNo == request.OrderTradeNo);
                    long orderTradeId = orderTrade != null ? orderTrade.ID : 0;
                    batchCustomOrder = work.BatchCustomOrderRep.Get(x => x.OrderTradeID == orderTradeId);
                    orderStatus = batchCustomOrder.BCOrderStatus;
                    batchCustomReturnOrder = work.BatchCustomReturnOrderRep.GetByOrderId(work, batchCustomOrder.ID);
                }

            }
            //获取对应定制订单明细
            batchCustomOrderDetailList = BatchCustomOrderBusiness.GetInstance.GetListByOrderId(batchCustomOrder.ID);

            if (orderTrade == null || batchCustomOrder == null || batchCustomOrderDetailList.Count == 0) { return null; }

            return new Tuple<OrderTrade, BatchCustomOrder, List<BatchCustomOrderDetail>, BCOrderStatus, BatchCustomReturnOrder>(orderTrade, batchCustomOrder, batchCustomOrderDetailList, orderStatus, batchCustomReturnOrder);
        }

        /// <summary>
        /// 处理订单明细结果集
        /// </summary>
        /// <param name="orderTrade"></param>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="orderStatus"></param>
        /// <param name="pay_ExpireMintues"></param>
        /// <param name="mallConfig"></param>
        /// <returns></returns>
        private BCOrderInfoModel HandleDetailData(OrderTrade orderTrade, BatchCustomOrder order, List<BatchCustomOrderDetail> orderDetailList
, BCOrderStatus orderStatus, BatchCustomReturnOrder returnOrder, int pay_ExpireMintues, MallConfig mallConfig)
        {
            BCOrderInfoModel model = Mc.Util.ModelConverter.ConvertObject<BatchCustomOrder, BCOrderInfoModel>(order);
            model.PayOrderID = orderTrade.PayOrderID;
            model.OrderTradeNo = orderTrade.OrderTradeNo;
            model.BCOrderStatus = orderStatus;
            model.ServerTime = DateTime.Now;
            #region 支付及收货剩余时间计算
            if (model.BCOrderStatus == BCOrderStatus.UnPay)
            {
                model.PayRemainTime = order.CreateTime.AddMinutes(pay_ExpireMintues);
            }
            #endregion

            model.BCOrderStatusName = GetOrderStatusName(order);
            model.OrderTime = order.CreateTime;

            //订单可操作能力处理

            //可操作能力处理
            model.OrderCan = HandleOrderListCan(order, returnOrder);

            //订单总优惠金额处理
            var tuple = BatchCustomOrderBusiness.GetInstance.HandleOrderPromotionPrice(order.ID);
            model.PromotionPrice = tuple.Item1;
            model.SubPromotionPrice = tuple.Item2;

            //订单明细数据处理
            model.OrderDetailList = GetOrderDetailModels(order, orderDetailList);

            GetInvoice(model, orderTrade, order, orderDetailList);

            model.ReturnStatus = GetReturnStatus(returnOrder);
            model.BCOrderRefundID = returnOrder?.ID ?? 0;

            if (model.BCOrderRefundID > 0 && model.BCOrderStatus != BCOrderStatus.PartCompleted && model.BCOrderStatus != BCOrderStatus.Completed)
            {
                model.BCOrderStatusName = GetReturnStatusName(returnOrder.ReturnStatus);

            }

            model.ActType = ActTypeEnum.Normal;
            return model;
        }

        private string GetReturnStatusName(BCReturnStatus returnStatus)
        {
            var statusName = "";
            switch (returnStatus)
            {
                case BCReturnStatus.Apply:
                case BCReturnStatus.Approved:
                case BCReturnStatus.WaitReturn:
                    statusName = "退款中";
                    break;
                case BCReturnStatus.Reject:
                    statusName = "退款驳回";
                    break;

                case BCReturnStatus.Returned:
                    statusName = "退款完成";
                    break;
                case BCReturnStatus.ReturnFail:
                    break;
                case BCReturnStatus.Cancel:
                    break;
                default:
                    break;
            }
            return statusName;
        }

        /// <summary>
        /// 获取发票信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="orderTrade"></param>
        /// <param name="order"></param>
        private void GetInvoice(BCOrderInfoModel model, OrderTrade orderTrade, BatchCustomOrder order, List<BatchCustomOrderDetail> orderDetailList)
        {
            var invoices = OrderBusiness.GetInstance.GetInvoices(new List<long> { orderTrade.ID }, new List<long> { });

            model.Invoice = new InvoiceDto();
            var invoice = invoices.FirstOrDefault(x => x.OrderTradeID == order.OrderTradeID && x.OrderID == 0);
            if (invoice == null)
            {
                model.Invoice.HaveInvoice = false;
            }
            else
            {
                model.Invoice.HaveInvoice = true;
                model.Invoice.InvoiceContent = invoice.InvoiceContent.ToString();
                model.Invoice.TaxNO = invoice.TaxNO;
                model.Invoice.TitleType= invoice.TitleType;
                model.Invoice.InvoiceType=invoice.InvoiceType;
                model.Invoice.Title = invoice.Title;
                model.Invoice.Email = invoice.Email;
                model.Invoice.UserName = invoice.Receiver;
                model.Invoice.Mobile = invoice.ReceiverTel;
                model.Invoice.Address = invoice.Province + invoice.City + invoice.District + invoice.Town + invoice.Address;
                model.Invoice.BackAccount = invoice.BackAccount;
                model.Invoice.CompanyAddress = invoice.CompanyAddress;
                model.Invoice.CompanyBank = invoice.CompanyBank;
                model.Invoice.CompanyMobile = invoice.CompanyMobile;
            }
            if (order.TotalPrice2 != 0 && order.BCOrderStatus != BCOrderStatus.UnPay && order.BCOrderStatus != BCOrderStatus.CancelBySystem && order.BCOrderStatus != BCOrderStatus.CancelByUser)
            {
                var config = MallConfigBusiness.GetInstance.GetByMallID(orderTrade.MallID) ?? new MallConfig();
                var orederExpand = bCOrderInvoiceRep.Get(x => x.BCOrderTradeID == orderTrade.ID);
                model.SupportInvoice = config?.IsSupportInvoice ?? false;
                model.InvoiceStatus = orederExpand?.InvoiceStatus ?? 0;
                if (model.InvoiceStatus != 0 && !model.SupportInvoice) { model.SupportInvoice = true; }
                if (model.InvoiceStatus == InvoiceStatusEnum.Fail) { model.SupportInvoice = false; }
                model.InvoiceOrderNo = orederExpand?.InvoiceNo ?? "";
                model.InvoiceMallId = order.ShopID == RepositoryConfig.VirtulShopID ? long.Parse(InvoiceMall) : order.MallID;
                if (model.SupportInvoice)
                {
                    var productIds = orderDetailList.Select(x => x.ProductID).Distinct().ToList();
                    var productExpands = ProductBusiness.GetInstance.ExistOpenTax(productIds);
                    if (productExpands.Count == 0)
                    {
                        model.SupportInvoice = false;
                    }
                }
            }
        }

        /// <summary>
        /// 获取订单明细Model对象集合
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="orderAutoAcceptDay"></param>
        /// <returns></returns>
        private List<BCustomOrderDetailInfoModel> GetOrderDetailModels(BatchCustomOrder order, List<BatchCustomOrderDetail> orderDetailList)
        {
            //获取订单对应商品默认图片
            List<Photo> photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(orderDetailList.Select(x => x.ProductID), PhotoType.ProductPhoto);

            List<BCustomOrderDetailInfoModel> detailModelList = new List<BCustomOrderDetailInfoModel>(orderDetailList.Count());
            foreach (BatchCustomOrderDetail orderDetail in orderDetailList)
            {
                BCustomOrderDetailInfoModel detailModel = Mc.Util.ModelConverter.ConvertObject<BatchCustomOrderDetail, BCustomOrderDetailInfoModel>(orderDetail);
                detailModelList.Add(detailModel);
                //商品默认图片
                detailModel.Photo = ImageUtility.GetPhotoUrl(photoList.FirstOrDefault(x => x.RID == detailModel.ProductID)?.Url);

                var splits = detailModel.PropertyValueNames.Split(',');
                detailModel.Property1ValueName = splits[0];
                detailModel.Property2ValueName = splits.Length > 1 ? splits[1] : "";
            }

            return detailModelList;
        }


        /// <summary>
        /// 用户订单列表结果处理
        /// </summary>
        /// <param name="orderList">订单集合</param>
        /// <param name="orderDetailList">订单明细集合</param>
        /// <param name="customizeDetailList">定制单集合</param>
        /// <param name="photoList">商品图片集合</param>
        /// <param name="pay_ExpireMintues"></param>
        /// <param name="orderAutoAcceptDay"></param>
        /// <returns></returns>
        private List<BCOrderListModel> HandleGetListData(List<BatchCustomOrder> orderList, List<long> orderTradeIds, Dictionary<long, string> orderTradeNoDict, List<BatchCustomOrderDetail> orderDetailList
           , int pay_ExpireMintues, List<Photo> photoList, List<BatchCustomReturnOrder> returnOrderList)
        {
            List<BCOrderListModel> modelList = new List<BCOrderListModel>(orderList.Count);
            var upPayTasks = BatchCustomOrderBusiness.GetInstance.GetUnPayTask(orderList.Where(x => x.BCOrderStatus == BCOrderStatus.UnPay).Select(x => x.ID).ToList());

            //订单总优惠金额处理
            var orderIds = orderList.Select(x => x.ID).ToList();
            var dicPromotion = BatchCustomOrderBusiness.GetInstance.HandleOrderPromotionPrice(orderIds);


            foreach (BatchCustomOrder order in orderList)
            {
                BCOrderListModel model = Mc.Util.ModelConverter.ConvertObject<BatchCustomOrder, BCOrderListModel>(order);
                bool isExist = false;
                if (orderTradeIds.Contains(order.OrderTradeID) && modelList.Exists(x => x.OrderTradeID == order.OrderTradeID))
                {
                    isExist = true;
                }
                else
                {
                    model.BCOrderStatusName = GetOrderStatusName(order);
                    model.ServerTime = DateTime.Now;
                    model.OrderTradeNo = orderTradeNoDict[order.OrderTradeID];
                    #region 支付以及确认收货剩余时间计算
                    if (order.BCOrderStatus == BCOrderStatus.UnPay)
                    {
                        model.PayRemainTime = order.CreateTime.AddMinutes(pay_ExpireMintues);
                    }
                    #endregion
                    model.OrderTime = order.CreateTime;
                }

                //订单明细拼接
                List<BatchCustomOrderDetail> orderDetailListForOrder = orderDetailList.Where(x => x.BCOrderID == model.ID).ToList();
                GetOrderDetailModelList(model, orderDetailListForOrder, photoList);

                //优惠信息
                if (dicPromotion.ContainsKey(order.ID))
                {
                    var tuplePromotion = dicPromotion[order.ID];
                    model.PromotionPrice = tuplePromotion.Item1;
                    model.SubPromotionPrice = tuplePromotion.Item2;
                }
                var returnOrder = returnOrderList.OrderByDescending(x => x.ID).FirstOrDefault(x => x.BCOrderID == order.ID);
                //可操作能力处理
                model.OrderCan = HandleOrderListCan(order, returnOrder);
                if (order.PayType == Mallcoo.Lib.Enum.PayType.OfflineRemit && order.BCOrderStatus == BCOrderStatus.UnPay)
                {
                    model.PayRemainTime = upPayTasks.FirstOrDefault(x => x.OrderId == order.ID)?.CancelTime ?? model.PayRemainTime;
                }
                if (!isExist)
                {
                    modelList.Add(model);
                }
                else
                {
                    BCOrderListModel modelOld = modelList.FirstOrDefault(x => x.OrderTradeID == order.OrderTradeID);
                    modelOld.TotalPrice = modelOld.TotalPrice + order.TotalPrice;
                    modelOld.TotalPoints = modelOld.TotalPoints + order.TotalPoints;
                    modelOld.TotalPrice2 = modelOld.TotalPrice2 + order.TotalPrice2;
                    modelOld.TotalPoints2 = modelOld.TotalPoints2 + order.TotalPoints2;

                    modelOld.OrderDetailList.AddRange(model.OrderDetailList);
                }

                model.ReturnStatus = GetReturnStatus(returnOrder);
                model.BCOrderRefundID = returnOrder?.ID ?? 0;
                if (model.BCOrderRefundID > 0 && model.BCOrderStatus != BCOrderStatus.PartCompleted && model.BCOrderStatus != BCOrderStatus.Completed)
                {
                    model.BCOrderStatusName = GetReturnStatusName(returnOrder.ReturnStatus);
                }
            }

            return modelList;
        }

        /// <summary>
        /// 获取退单状态
        /// </summary>
        /// <param name="batchCustomReturnOrder"></param>
        /// <returns></returns>
        private int GetReturnStatus(BatchCustomReturnOrder batchCustomReturnOrder)
        {
            if (batchCustomReturnOrder == null) { return 0; }
            return BatchCustomOrderBusiness.GetInstance.GetReturnStatus(batchCustomReturnOrder.ReturnStatus);
        }

        /// <summary>
        /// 订单状态
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public string GetOrderStatusName(BatchCustomOrder order)
        {
            string statusDesc = order.BCOrderStatus.GetDescription();
            if (order.PayType == Mallcoo.Lib.Enum.PayType.OfflineRemit && order.BCOrderStatus == BCOrderStatus.UnPay && order.RemitStatus == RemitStatusEnum.UnAudit)
            {
                statusDesc = "支付待审核";
            }
            if (order.BCOrderStatus == BCOrderStatus.CancelBySystem && order.BCOrderStatus == BCOrderStatus.CancelByUser)
            {
                statusDesc = "已取消";
            }
            return statusDesc;
        }



        /// <summary>
        /// 订单可支持操作处理
        /// </summary>
        /// <param name="order"></param>
        private OrderCanModel HandleOrderListCan(BatchCustomOrder order, BatchCustomReturnOrder returnOrder)
        {
            OrderCanModel canModel = new OrderCanModel();
            #region 订单可取消
            if (order.BCOrderStatus == BCOrderStatus.UnPay)
            {
                canModel.CanCancel = true;
            }
            #endregion

            #region 订单可支付
            if (order.BCOrderStatus == BCOrderStatus.UnPay)
            {
                canModel.CanPay = true;
            }
            #endregion


            #region 订单可申请退款
            if (order.BCOrderStatus == BCOrderStatus.Payed && (returnOrder == null || returnOrder.ReturnStatus == BCReturnStatus.Reject))
            {
                canModel.CanRefund = true;
            }
            #endregion

            //线下打款不支持退款
            if (order.PayType == PayType.OfflineRemit)
            {
                canModel.CanRefund = false;
            }

            if (order.BCOrderStatus == BCOrderStatus.UnPay && order.PayType == Mallcoo.Lib.Enum.PayType.OfflineRemit)
            {
                canModel.CanRemitPay = CancRemitPay(order);
                canModel.CanPay = false;
                canModel.CanRefund = false;
            }

            return canModel;
        }


        private bool CancRemitPay(BatchCustomOrder order)
        {
            var upPayTask = BatchCustomOrderBusiness.GetInstance.GetUnPayTask(order.ID);

            if (upPayTask != null && order.RemitStatus == RemitStatusEnum.UpPay && upPayTask.CancelTime.Value > DateTime.Now)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 获取订单对应的订单明细Model集合
        /// </summary>
        /// <param name="model"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="customizeDetailList"></param>
        /// <param name="photoList"></param>
        private void GetOrderDetailModelList(BCOrderListModel model, List<BatchCustomOrderDetail> orderDetailList, List<Photo> photoList)
        {
            if (orderDetailList.Count == 0) { return; }

            model.OrderDetailList = model.OrderDetailList ?? new List<BCustomOrderDetailListModel>();
            foreach (var item in orderDetailList)
            {
                BCustomOrderDetailListModel orderDetailModel = Mc.Util.ModelConverter.ConvertObject<BatchCustomOrderDetail, BCustomOrderDetailListModel>(item);
                //商品默认图片
                orderDetailModel.Photo = photoList.FirstOrDefault(x => x.RID == item.ProductID)?.Url;
                var splits = orderDetailModel.PropertyValueNames.Split(',');
                orderDetailModel.Property1ValueName = splits[0];
                orderDetailModel.Property2ValueName = splits.Length > 1 ? splits[1] : "";
                orderDetailModel.Quantity = item.Quantity;
                orderDetailModel.Price = item.Price;


                model.OrderDetailList.Add(orderDetailModel);
            }
        }

        /// <summary>
        /// 获取订单列表 接口入参校验
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="mallID"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        private ResponseModel CheckGetListRequest(long userID, long mallID, GetBCOrderListRequest request)
        {
            if (userID == 0 || mallID == 0 || request == null)
            {
                return new ResponseModel() { Code = Code.CodeEnum.ParameterError, Message = "参数异常" };
            }

            if (request.OrderStatus < 0 || request.PageSize < 0 || request.PageSize > 100)
            {
                return new ResponseModel() { Code = Code.CodeEnum.ParameterError, Message = "参数异常" };
            }

            return new ResponseModel();
        }


        #endregion

        #region 判断是否存在批量定制单

        /// <summary>
        /// 判断登录用户是否存在批量定制单
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel<bool> HasBatchCustom(long mid, long uid)
        {
            var exsit = BatchCustomOrderBusiness.GetInstance.ExsitByUserId(mid, uid);

            return new ResponseModel<bool>(exsit);

        }
        #endregion

        #region 线下支付 -  用户确认已打款

        /// <summary>
        /// 确认线下打款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel ConfirmRemit(PayConfigRequest request, long mid, long uid)
        {
            var result = new ResponseModel();

            if (mid < 1000 || request.OrderTradeID <= 0 || uid <= 0)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            var batchCustomOrder = BatchCustomOrderBusiness.GetInstance.GetListByTradeId(request.OrderTradeID, uid)?.FirstOrDefault() ?? null; ;
            if (batchCustomOrder == null)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误未找到相关订单";
                return result;
            }
            if (batchCustomOrder.PayType != Mallcoo.Lib.Enum.PayType.OfflineRemit)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "当前订单不可操作";
                return result;
            }
            if (batchCustomOrder.RemitStatus != RemitStatusEnum.UpPay)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "当前订单已确认完成转账";
                return result;
            }
            var user = UserBusiness.GetInstance.GetByUID(uid, mid);
            BatchCustomOrderBusiness.GetInstance.ConfirmRemit(mid, request.OrderTradeID, uid, user.NickName);
            return result;
        }
        #endregion

        #region 退款相关

        /// <summary>
        /// 获取申请退款详情
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public ResponseModel<ApplyBCReturnOrderDto> GetApplyOrderReturnDetail(ApplyBCReturnOrderRequest request, long uid)
        {
            var result = new ResponseModel<ApplyBCReturnOrderDto>();
            var dto = new ApplyBCReturnOrderDto();
            using (EFContext context = new EFContext())
            {
                ResponseModel<BatchCustomOrder, List<BatchCustomOrderDetail>> res = BatchCustomOrderBusiness.GetInstance.CheckData(context, request.MallID, request.BCOrderID, uid);
                if (res.Code != CodeEnum.Success)
                {
                    result.Code = res.Code;
                    result.Message = res.Message;
                    return result;
                }
                var bcOrder = res.Data;
                var bcOrderDetails = res.Data2;
                dto.BCOrderID = bcOrder.ID;
                dto.BCOrderNo = bcOrder.BCOrderNo;
                dto.TotalPrice = bcOrder.TotalPrice;
                dto.TotalBonus = bcOrder.TotalPoints;
                var productIdList = bcOrderDetails.Select(x => x.ProductID).Distinct().ToList();
                //获取商品对应的所有图片
                var photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIdList, PhotoType.ProductPhoto);

                foreach (var detail in bcOrderDetails)
                {
                    var item = new BCOrderSkuDto();
                    item.ProductName = detail.ProductName;
                    item.ProductID = detail.ProductID;
                    item.PropertyValueIds = detail.PropertyValueIds;
                    item.PropertyValueNames = detail.PropertyValueNames;
                    item.Quantity = detail.Quantity - detail.BackQuantity;
                    item.Price = detail.SumPrice;
                    var pValueId = Convert.ToInt64(item.PropertyValueIds.Split(',')[0]);
                    var productPhoto = photoList.FirstOrDefault(x => x.RID == item.ProductID);
                    item.ProductPhoto = productPhoto?.Url ?? "";
                    dto.Items.Add(item);
                }
            }
            result.Data = dto;
            return result;
        }


        /// <summary>
        /// 申请退款
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel<BCReturnOrderDto> ApplyReturnOrder(ApplyReturnOrderRequest request, long uid)
        {
            var res = new ResponseModel<BCReturnOrderDto>();
            if (request.MallID <= 0 || request.BCOrderID <= 0 || string.IsNullOrWhiteSpace(request.ReturnReason))
            {
                res.Code = CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }
            return BatchCustomOrderBusiness.GetInstance.ApplyReturnOrder(request, uid);
        }

        /// <summary>
        /// 取消退款
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel CancelOrderRefund(CancelBCRefundRequest request, long uid)
        {
            var res = new ResponseModel();
            if (request.MallID <= 0 || request.BCOrderRefundID <= 0)
            {
                res.Code = CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }
            return BatchCustomOrderBusiness.GetInstance.CancelOrderRefund(request, uid);
        }


        /// <summary>
        /// 获取退单详情
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel<GetOrderRefundDetailDto> GetOrderRefundDetail(GetOrderRefundDetailRequest request, long uid)
        {
            var res = new ResponseModel<GetOrderRefundDetailDto>();
            if (request.MallID <= 0 || request.BCOrderID <= 0)
            {
                res.Code = CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }
            return BatchCustomOrderBusiness.GetInstance.GetOrderRefundDetail(request, uid);
        }

        /// <summary>
        /// 获取批量下单退款原因
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public ResponseModel<GetApplyReasonResponse> GetApplyReason(GetApplyReasonRequest request, long uid)
        {
            var response = new ResponseModel<GetApplyReasonResponse>();
            response.Data = new GetApplyReasonResponse();
            response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 2, ApplyReasonName = "商品有破损", NeedUploadPic = false });
            response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 3, ApplyReasonName = "款式颜色不对", NeedUploadPic = false });
            response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 4, ApplyReasonName = "买多了/买错了", NeedUploadPic = false });
            response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 5, ApplyReasonName = "空包裹/少货", NeedUploadPic = false });
            response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 6, ApplyReasonName = "后悔了，不想要了", NeedUploadPic = false });
            response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 7, ApplyReasonName = "认为是假货", NeedUploadPic = false });
            response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 8, ApplyReasonName = "其他(请在下方退款说明中写明)", NeedUploadPic = false });
            return response;
        }

        #endregion

    }
}
