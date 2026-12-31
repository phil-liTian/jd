
using MongoDB.Driver;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Order;
using ShoppingMall.Code;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.ClientApp.Service.Custom
{
    /// <summary>
    /// 订单订单查询service
    /// </summary>
    public class CustomOrderInfoService
    {
        #region GetInstance

        private static Lazy<CustomOrderInfoService> _instance = new Lazy<CustomOrderInfoService>(() => new CustomOrderInfoService());
        public static CustomOrderInfoService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private CustomOrderInfoService() { }

        #endregion

        #region Init
        /// <summary>
        /// 定制订单 仓储实例
        /// </summary>
        private CustomOrderRepository CustomOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 定制订单明细 仓储实例
        /// </summary>
        private CustomOrderDetailRepository CustomOrderDetailRep => RepositoryContainer.Resolve<CustomOrderDetailRepository>();

        /// <summary>
        /// 定制单明细 仓储实例
        /// </summary>
        private OrderCustomizeDetailRepository OrderCustomizeDetailRep => RepositoryContainer.Resolve<OrderCustomizeDetailRepository>();

        /// <summary>
        /// 订单优惠明细仓储
        /// </summary>
        private OrderPromotionDetailRepository OrderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        private CustomPhotoRepository customPhotoRep => RepositoryContainer.Resolve<CustomPhotoRepository>();

        /// <summary>
        /// 公共库开票绑定商场
        /// </summary>
        public static readonly string InvoiceMall = System.Configuration.ConfigurationManager.AppSettings["InvoiceMall"];

        #endregion

        #region 获取用户订单列表
        /// <summary>
        /// 获取用户订单列表
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="pay_ExpireMintues"></param>
        /// <param name="orderAutoAcceptDay"></param>
        /// <returns></returns>
        public ResponseModel<List<CustomOrderListModel>> GetList(GetCustomOrderListRequest request, long mallID, long userID
            , FilterDefinition<CustomOrder> customFilter = null, int pay_ExpireMintues = 15, int orderAutoAcceptDay = 15)
        {
            #region 入参校验
            var checkResult = CheckGetListRequest(userID, mallID, request);
            if (checkResult.Code != Code.CodeEnum.Success)
            {
                return new ResponseModel<List<CustomOrderListModel>>() { Code = checkResult.Code, Message = checkResult.Message };
            }
            #endregion

            #region 获取订单及相关数据
            //获取Order集合
            List<CustomOrder> orderList = GetOrderList(userID, mallID, request, customFilter);
            if (orderList.Count == 0)
            {
                return new ResponseModel<List<CustomOrderListModel>>();
            }

            //获取对应OrderDetail集合
            List<long> orderIds = orderList.Select(x => x.ID).ToList();
            List<CustomOrderDetail> orderDetailList = GetOrderDetailList(orderIds, request.OrderStatus);

            //获取对应定制单明细集合
            List<OrderCustomizeDetail> customizeDetailList = OrderCustomizeDetailRep.GetListByOrderIds(orderIds);

            //获取订单对应商品默认图片
            List<ShoppingMall.Entity.Photo> photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(orderDetailList.Select(x => x.ProductID), PhotoType.ProductPhoto);
            #endregion

            ResponseModel<List<CustomOrderListModel>> response = new ResponseModel<List<CustomOrderListModel>>();

            Dictionary<string, Tuple<string, string>> prePhotos = CustomPrePhotoBusiness.GetInstance.GetPhotos(mallID, customizeDetailList);
            var _orderIds = orderList.Select(x => x.OrderID).ToList();
            var orlOrders = OrderBusiness.GetInstance.GetOrderListByIds(_orderIds);

            var mallConfig = MallConfigBusiness.GetInstance.GetByMallID(mallID);
            //获取未支付的订单对应的所有订单交易信息集合
            var orderTradeIds = orderList.Where(x => x.COrderStatus == COrderStatus.UnPay).Select(x => x.OrderTradeID).Distinct().ToList();
            Dictionary<long, string> orderTradeNoDict = new Dictionary<long, string>();

            using (UnitOfWork work = new UnitOfWork())
            {
                var _orderTradeIds = orderList.Select(x => x.OrderTradeID).Distinct().ToList();
                orderTradeNoDict = work.OrderTradeRep.GetList(x => _orderTradeIds.Contains(x.ID)).ToDictionary(x => x.ID, x => x.OrderTradeNo);
            }
            //结果集拼接
            response.Data = HandleGetListData(orderList, orderTradeIds, orderTradeNoDict, orderDetailList, customizeDetailList, photoList, pay_ExpireMintues, orderAutoAcceptDay, prePhotos, orlOrders, mallConfig);

            return response;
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
        private List<CustomOrderListModel> HandleGetListData(List<CustomOrder> orderList, List<long> orderTradeIds, Dictionary<long, string> orderTradeNoDict, List<CustomOrderDetail> orderDetailList
            , List<OrderCustomizeDetail> customizeDetailList, List<ShoppingMall.Entity.Photo> photoList, int pay_ExpireMintues, int orderAutoAcceptDay, Dictionary<string, Tuple<string, string>> prePhotos, List<Order> orlOrders, MallConfig mallConfig)
        {
            List<CustomOrderListModel> modelList = new List<CustomOrderListModel>(orderList.Count);
            var upPayTasks = OrderBusiness.GetInstance.GetUnPayTask(orderList.Where(x => x.COrderStatus == COrderStatus.UnPay).Select(x => x.OrderID).ToList());

            foreach (CustomOrder order in orderList)
            {

                CustomOrderListModel model = Mc.Util.ModelConverter.ConvertObject<CustomOrder, CustomOrderListModel>(order);
                bool isExist = false;
                if (orderTradeIds.Contains(order.OrderTradeID) && modelList.Exists(x => x.OrderTradeID == order.OrderTradeID))
                {

                    isExist = true;
                }
                else
                {
                    model.OrderStatusName = GetOrderStatusName(order);
                    model.ServerTime = DateTime.Now;
                    model.OrderTradeNo = orderTradeNoDict[order.OrderTradeID];
                    #region 支付以及确认收货剩余时间计算
                    if (order.COrderStatus == COrderStatus.UnPay)
                    {
                        model.PayRemainTime = order.CreateTime.AddMinutes(pay_ExpireMintues);
                    }
                    if (order.COrderStatus == COrderStatus.Send && order.ShipTime.HasValue)
                    {
                        model.ReceiptRemainTime = order.ShipTime.Value.AddDays(orderAutoAcceptDay);
                    }
                    #endregion
                    model.OrderTime = order.CreateTime;
                }
                //订单对应的所有定制单
                List<OrderCustomizeDetail> customizeOrderListForOrder = customizeDetailList.Where(x => x.COrderID == model.ID).ToList();
                //订单明细拼接
                List<CustomOrderDetail> orderDetailListForOrder = orderDetailList.Where(x => x.COrderID == model.ID).ToList();

                GetOrderDetailModelList(model, orderDetailListForOrder, customizeOrderListForOrder, photoList, prePhotos);

                //可操作能力处理
                var orlOrder = orlOrders.FirstOrDefault(x => x.ID == order.OrderID);
                model.OrderCan = HandleOrderListCan(order, orlOrder, orderAutoAcceptDay, mallConfig);
                model.ProductID = orderDetailListForOrder.FirstOrDefault().ProductID;
                model.ReceiveAddress = order.Province + order.City + order.District + (order.Town ?? "") + order.ReceiveAddress;
                if (order.PayType == Mc.Mall.Enum.PayType.OfflineRemit && order.COrderStatus == COrderStatus.UnPay)
                {
                    model.PayRemainTime = upPayTasks.FirstOrDefault(x => x.OrderId == order.OrderID)?.CancelTime ?? model.PayRemainTime;
                }
                if (!isExist)
                {
                    modelList.Add(model);
                }
                else
                {
                    CustomOrderListModel modelOld = modelList.FirstOrDefault(x => x.OrderTradeID == order.OrderTradeID);
                    modelOld.TotalPrice = (double)(Convert.ToDecimal(modelOld.TotalPrice) + Convert.ToDecimal(order.TotalPrice));
                    modelOld.TotalPoints = (double)(Convert.ToDecimal(modelOld.TotalPoints) + Convert.ToDecimal(order.TotalPoints));
                    modelOld.SubTotalPrice = (double)(Convert.ToDecimal(modelOld.SubTotalPrice) + Convert.ToDecimal(order.SubTotalPrice));
                    modelOld.SubTotalPoints = (double)(Convert.ToDecimal(modelOld.SubTotalPoints) + Convert.ToDecimal(order.SubTotalPoints));
                    modelOld.OrderDetailList.AddRange(model.OrderDetailList);
                }
                model.ShowCustom = order.ActType == ActTypeEnum.Normal || order.ActType == ActTypeEnum.Creation;
            }

            return modelList;
        }

        /// <summary>
        /// 订单状态
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public string GetOrderStatusName(CustomOrder order)
        {
            string statusDesc = order.COrderStatus.GetDesc();
            if (order.PayType == Mc.Mall.Enum.PayType.OfflineRemit && order.COrderStatus == COrderStatus.UnPay && order.RemitStatus == RemitStatusEnum.UnAudit)
            {
                statusDesc = "支付待审核";
            }
            else if (order.COrderStatus != COrderStatus.SystemClose && order.COrderStatus != COrderStatus.UserClose && order.COrderStatus != COrderStatus.UnPay && order.COrderStatus != COrderStatus.Refunding && order.COrderStatus != COrderStatus.Refunded && order.COrderStatus != COrderStatus.SaleAftering && order.COrderStatus != COrderStatus.SaleAftered && order.OrderPostStatus == OrderPostStatusEnum.ToBeShipped && (order.ActType == ActTypeEnum.TastWineBox || order.ActType == ActTypeEnum.TastWineBoxDeposit || order.ActType == ActTypeEnum.TasteWine))
            {
                statusDesc = "待受理";
            }
            return statusDesc;
        }



        /// <summary>
        /// 订单可支持操作处理
        /// </summary>
        /// <param name="order"></param>
        private OrderCanModel HandleOrderListCan(CustomOrder order, Order orlOrder, int orderAutoAcceptDay, MallConfig mallConfig)
        {
            OrderCanModel canModel = new OrderCanModel();
            #region 订单可取消
            if (order.COrderStatus == COrderStatus.UnPay)
            {
                canModel.CanCancel = true;
            }
            #endregion

            #region 订单可支付
            if (order.COrderStatus == COrderStatus.UnPay)
            {
                canModel.CanPay = true;
            }
            #endregion

            #region 订单可再来一单（批量定制不支持再来一单）
            if (order.COrderStatus != COrderStatus.UnPay && order.BCOrderID == 0)
            {
                canModel.CanAgainOrder = true;
            }
            #endregion

            #region 订单可申请退款（批量定制不支持退款）
            if (order.COrderStatus == COrderStatus.UnCustom && order.BCOrderID == 0)
            {
                canModel.CanRefund = true;
            }
            #endregion

            #region 订单可申请售后（批量定制不支持售后）
            if (order.COrderStatus == COrderStatus.Accomplished && order.BCOrderID == 0)
            {
                canModel.CanSaleAfter = CanSaleAfterByAcceptDay(order, orderAutoAcceptDay);
            }
            #endregion

            #region 订单可确认收货
            if (order.COrderStatus == COrderStatus.Send)
            {
                canModel.CanConfirmSend = true;
            }
            #endregion
            if (orlOrder.OrderStatus == OrderStatus.Accomplished && !orlOrder.IsComment && !mallConfig.IsHideCommont)
            {
                canModel.CanComment = true;

            }
            canModel.IsComment = orlOrder.IsComment;
            if (order.COrderStatus == COrderStatus.UnPay && order.PayType == Mc.Mall.Enum.PayType.OfflineRemit)
            {
                canModel.CanRemitPay = CancRemitPay(order);
                canModel.CanPay = false;
                canModel.CanRefund = false;
            }
            if (order.OrderType == CustomOrderType.StaffBuy || order.OrderType == CustomOrderType.SellorBuy)
            {
                canModel.CanRefund = false;
                canModel.CanAgainOrder = false;
            }
            if (order.ActType == ActTypeEnum.TastWineBox || order.ActType == ActTypeEnum.TastWineBoxDeposit || order.ActType == ActTypeEnum.TasteWine)
            {
                canModel.CanAgainOrder = false;

            }
            //品鉴酒不支持退款
            if (order.ActType == ActTypeEnum.TasteWine)
            {
                canModel.CanRefund = false;
            }
            //品鉴酒、品鉴箱（押金）不支持评论
            if (order.ActType == ActTypeEnum.TasteWine || order.ActType == ActTypeEnum.TastWineBoxDeposit)
            {
                canModel.CanComment = false;
            }

            return canModel;
        }


        /// <summary>
        /// 获取订单对应的订单明细Model集合
        /// </summary>
        /// <param name="model"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="customizeDetailList"></param>
        /// <param name="photoList"></param>
        private void GetOrderDetailModelList(CustomOrderListModel model, List<CustomOrderDetail> orderDetailList
            , List<OrderCustomizeDetail> customizeDetailList, List<ShoppingMall.Entity.Photo> photoList, Dictionary<string, Tuple<string, string>> prePhotos)
        {
            if (orderDetailList.Count == 0) { return; }

            model.OrderDetailList = model.OrderDetailList ?? new List<CustomOrderDetailListModel>();
            foreach (var item in orderDetailList)
            {
                CustomOrderDetailListModel orderDetailModel = Mc.Util.ModelConverter.ConvertObject<CustomOrderDetail, CustomOrderDetailListModel>(item);

                var splits = orderDetailModel.PropertyValueNames.Split(',');
                orderDetailModel.Property1ValueName = splits[0];
                orderDetailModel.Property2ValueName = splits.Length > 1 ? splits[1] : "";
                orderDetailModel.Quantity = item.Quantity;
                orderDetailModel.SalePrice = item.OrlSalePrice;
                //商品默认图片
                orderDetailModel.Photo = photoList.FirstOrDefault(x => x.RID == item.ProductID)?.Url;
                if (model.ActType != ActTypeEnum.Normal && model.ActType != ActTypeEnum.Creation)
                {
                    model.OrderDetailList.Add(orderDetailModel);
                    continue;
                }
                //定制单明细
                List<OrderCustomizeDetail> customizeOrderListForOrderDetail = customizeDetailList.Where(x => x.COrderDetailID == orderDetailModel.ID).ToList();
                orderDetailModel.WinesLabelName = customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.Property2 ?? "";
                var key = $"{customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.CustomConfigID ?? 0}_{customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0}";
                if (prePhotos.ContainsKey(key))
                {
                    var wineBody = customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineBody) ?? new OrderCustomizeDetail();

                    orderDetailModel.Photo = GetPrePhoto(prePhotos[key], wineBody.Property4, orderDetailModel.Photo);
                }
                model.OrderDetailList.Add(orderDetailModel);
            }
        }

        /// <summary>
        /// 获取预览图片
        /// </summary>
        /// <param name="prePhotos"></param>
        /// <param name="wineBody"></param>
        /// <returns></returns>
        public string GetPrePhoto(Tuple<string, string> prePhotos, string bottleType, string defaultPhoto)
        {
            return CustomOrderBusiness.GetInstance.GetPrePhoto(prePhotos, bottleType, defaultPhoto);
        }

        /// <summary>
        /// 获取订单列表 接口入参校验
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="mallID"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        private ResponseModel CheckGetListRequest(long userID, long mallID, GetCustomOrderListRequest request)
        {
            if (userID == 0 || mallID == 0 || request == null)
            {
                return new ResponseModel() { Code = Code.CodeEnum.ParameterError, Message = Code.CodeEnum.ParameterError.GetDesc() };
            }

            if (request.OrderStatus < 0 || request.PageSize < 0 || request.PageSize > 100)
            {
                return new ResponseModel() { Code = Code.CodeEnum.ParameterError, Message = Code.CodeEnum.ParameterError.GetDesc() };
            }

            return new ResponseModel();
        }

        /// <summary>
        /// 获取订单列表
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="mallID"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        private List<CustomOrder> GetOrderList(long userID, long mallID, GetCustomOrderListRequest request, FilterDefinition<CustomOrder> customFilter = null)
        {
            List<CustomOrder> order;

            switch (request.OrderStatus)
            {
                case ListOrderStatus.All: //全部
                    order = CustomOrderRep.GetAll(mallID, userID, request.PageSize, request.PageIndex, customFilter);
                    break;
                case ListOrderStatus.UnPay:
                    order = CustomOrderRep.GetUnPay(mallID, userID, request.PageSize, request.PageIndex, customFilter);
                    break;
                case ListOrderStatus.UnSend: //待发货
                    order = CustomOrderRep.GetUnSend(mallID, userID, request.PageSize, request.PageIndex, customFilter);
                    break;
                case ListOrderStatus.Send: //待收货
                    order = CustomOrderRep.GetSend(mallID, userID, request.PageSize, request.PageIndex, customFilter);
                    break;
                case ListOrderStatus.Accomplished: //已完成
                    order = CustomOrderRep.GetAccomplished(mallID, userID, request.PageSize, request.PageIndex, customFilter);
                    break;
                case ListOrderStatus.Refund: //售后
                    order = CustomOrderRep.GetRefund(mallID, userID, request.PageSize, request.PageIndex, customFilter);
                    break;
                default:
                    order = new List<CustomOrder>();
                    break;
            }

            return order;
        }

        /// <summary>
        /// 获取对应订单明细集合
        /// </summary>
        /// <param name="orderIds"></param>
        /// <param name="orderStatus"></param>
        /// <returns></returns>
        private List<CustomOrderDetail> GetOrderDetailList(IEnumerable<long> orderIds, ListOrderStatus orderStatus)
        {
            List<CustomOrderDetail> orderDetailList;
            switch (orderStatus)
            {
                case ListOrderStatus.Refund: //售后
                    orderDetailList = CustomOrderDetailRep.GetRefundListByOrderIds(orderIds);
                    break;
                default:
                    orderDetailList = CustomOrderDetailRep.GetListByOrderIds(orderIds);
                    break;
            }

            return orderDetailList;
        }
        #endregion

        #region 获取用户订单详情
        /// <summary>
        /// 获取用户订单详情
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="pay_ExpireMintues">支付过期时间（分钟）</param>
        /// <param name="orderAutoAcceptDay">申请售后有效期（天）</param>
        /// <returns></returns>
        public ResponseModel<CustomOrderInfoModel> GetDetail(GetCustomDetailRequest request, long mallID, long userID
            , int pay_ExpireMintues = 15, int orderAutoAcceptDay = 15)
        {
            #region 入参校验
            if (request == null || (request.COrderId <= 0 && string.IsNullOrWhiteSpace(request.OrderTradeNo)))
            {
                return new ResponseModel<CustomOrderInfoModel>() { Code = Code.CodeEnum.ParameterError, Message = Code.CodeEnum.ParameterError.GetDesc() };
            }
            #endregion

            //获取相关订单信息
            Tuple<OrderTrade, List<CustomOrder>, List<CustomOrderDetail>, OrderStatus, List<Order>> orderJoinTup = GetOrderJoin(mallID, userID, request);
            if (orderJoinTup == null)
            {
                return new ResponseModel<CustomOrderInfoModel>() { Code = Code.CodeEnum.SomeIsNull, Message = "未找到对应订单数据" };
            }

            ResponseModel<CustomOrderInfoModel> response = new ResponseModel<CustomOrderInfoModel>();

            var mallConfig = MallConfigBusiness.GetInstance.GetByMallID(mallID);
            //结果集拼接
            response.Data = HandleDetailData(orderJoinTup.Item1, orderJoinTup.Item2, orderJoinTup.Item3, orderJoinTup.Item4, pay_ExpireMintues, orderAutoAcceptDay, orderJoinTup.Item5, mallConfig);

            return response;
        }

        /// <summary>
        /// 处理订单明细结果集
        /// </summary>
        /// <param name="orderTrade">订单交易</param>
        /// <param name="order">订单</param>
        /// <param name="orderDetailList">订单明细集合</param>
        /// <param name="pay_ExpireMintues">支付过期时间（分钟）</param>
        /// <param name="orderAutoAcceptDay"></param>
        /// <returns></returns>
        private CustomOrderInfoModel HandleDetailData(OrderTrade orderTrade, List<CustomOrder> orders, List<CustomOrderDetail> orderDetailList
                , OrderStatus orderStatus, int pay_ExpireMintues, int orderAutoAcceptDay, List<Order> orlOrders, MallConfig mallConfig)
        {
            var order = orders.FirstOrDefault();
            CustomOrderInfoModel model = Mc.Util.ModelConverter.ConvertObject<CustomOrder, CustomOrderInfoModel>(order);
            model.OrderTradeNo = orderTrade.OrderTradeNo;
            model.PayOrderID = orderTrade.PayOrderID;
            model.OrderStatus = orderStatus;
            model.ServerTime = DateTime.Now;
            #region 支付及收货剩余时间计算
            if (model.COrderStatus == COrderStatus.UnPay)
            {
                model.PayRemainTime = order.CreateTime.AddMinutes(pay_ExpireMintues);
            }
            if (order.COrderStatus == COrderStatus.Send && order.ShipTime.HasValue)
            {
                model.ReceiptRemainTime = order.ShipTime.Value.AddDays(orderAutoAcceptDay);
            }
            #endregion

            model.OrderStatusName = GetOrderStatusName(order); ;
            model.TransportFormTypeName = model.TransportFormType.GetDesc();
            model.OrderTime = order.CreateTime;
            //我的服务处理
            HandleOrderMyService(model, order);

            //订单可操作能力处理
            HandleOrderCan(model, order, orlOrders.FirstOrDefault(), mallConfig);

            var orderIds = orders.Select(x => x.OrderID).ToList();
            //订单总优惠金额处理
            var tuple = HandleOrderPromotionPrice(orderIds);
            model.PromotionPrice = tuple.Item1;
            model.SubPromotionPrice = tuple.Item2;

            //订单明细数据处理
            model.OrderDetailList = GetOrderDetailModels(order, orderDetailList, orderAutoAcceptDay);
            model.ProductID = orderDetailList.FirstOrDefault().ProductID;
            model.ActType = order.ActType;
            model.ServiceFee = model.OrderDetailList.Sum(x => x.ServiceFee);
            model.SubTotalPrice = (double)orders.Sum(x => Convert.ToDecimal(x.SubTotalPrice));
            model.SubTotalPoints = (double)orders.Sum(x => Convert.ToDecimal(x.SubTotalPoints));
            model.TotalPrice = (double)orders.Sum(x => Convert.ToDecimal(x.TotalPrice));
            model.TotalPoints = (double)orders.Sum(x => Convert.ToDecimal(x.TotalPoints));
            GetInvoice(model, orderTrade, order, orlOrders, orderDetailList);
            model.ShowCustom = order.ActType == ActTypeEnum.Normal || order.ActType == ActTypeEnum.Creation;
            return model;
        }

        /// <summary>
        /// 获取发票信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="orderTrade"></param>
        /// <param name="order"></param>
        private void GetInvoice(CustomOrderInfoModel model, OrderTrade orderTrade, CustomOrder order, List<Order> orlOrders, List<CustomOrderDetail> orderDetailList)
        {
            var invoices = OrderBusiness.GetInstance.GetInvoices(new List<long> { orderTrade.ID }, new List<long> { order.OrderID });

            model.Invoice = new InvoiceDto();
            //品鉴酒、品鉴箱押金 不支持开发票
            if (order.ActType == ActTypeEnum.TastWineBoxDeposit || order.ActType == ActTypeEnum.TasteWine)
            {
                model.SupportInvoice = false;
                model.Invoice.HaveInvoice = false;
                return;
            }
            //批量下单 生成的定制单 不支持补开发票
            if (order.BCOrderID > 0)
            {
                model.SupportInvoice = false;
                model.Invoice.HaveInvoice = false;
                return;
            }
            var invoice = invoices.FirstOrDefault(x => (x.OrderTradeID == order.OrderTradeID && x.OrderID == 0) || x.OrderID == order.OrderID);
            if (invoice == null)
            {
                model.Invoice.HaveInvoice = false;
            }
            else
            {
                model.Invoice.HaveInvoice = true;
                model.Invoice.InvoiceContent = invoice.InvoiceContent.ToString();
                model.Invoice.TaxNO = invoice.TaxNO;
                model.Invoice.TitleType = invoice.TitleType;
                model.Invoice.InvoiceType = invoice.InvoiceType;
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
            var orlOrder = orlOrders.FirstOrDefault();
            if (orlOrders.Sum(x => x.TotalPrice2) != 0 && orlOrder.OrderStatus != OrderStatus.Unpay && orlOrder.OrderStatus != OrderStatus.AuditClose && orlOrder.OrderStatus != OrderStatus.SystemClose && !orlOrder.IsRefunding && !orlOrder.IsAllRefund)
            {
                var config = MallConfigBusiness.GetInstance.GetByMallID(orderTrade.MallID) ?? new MallConfig();
                var shopBaseConfig = ShopBaseConfigBusiness.GetInstance.GetByShopId(orderTrade.MallID, order.ShopID);
                model.SupportInvoice = shopBaseConfig?.SupportInvoice ?? false;
                model.SupportVATInvoice = shopBaseConfig?.SupportVATInvoice ?? false;
                model.VATInvoiceTips = DataDict.VATInvoiceTips;
                var orederExpand = OrderBusiness.GetInstance.GetOrderExpand(orlOrder.ID);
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
        /// 我的服务处理
        /// </summary>
        /// <param name="model"></param>
        /// <param name="order"></param>
        private void HandleOrderMyService(CustomOrderInfoModel model, CustomOrder order)
        {
            #region 配送服务
            if (order.DeliverType == CDeliverTypeEnum.Logistics && (int)order.COrderStatus >= 10 && order.COrderStatus != COrderStatus.SystemClose && order.COrderStatus != COrderStatus.UserClose)
            {
                model.ExpressStatus = 1;
            }
            //如果是寄存单 酒窖全部发货 订单完成的时候展示 服务已完成
            if (order.DeliverType == CDeliverTypeEnum.Deposit && (order.COrderStatus == COrderStatus.Accomplished || order.COrderStatus == COrderStatus.SaleAftered || order.COrderStatus == COrderStatus.SaleAftering))
            {
                model.ExpressStatus = 1;
            }
            #endregion

            #region 寄存服务
            if (order.DeliverType == CDeliverTypeEnum.Deposit && (int)order.COrderStatus >= 20 && order.COrderStatus != COrderStatus.SystemClose && order.COrderStatus != COrderStatus.UserClose)
            {
                model.DepositStatus = 1;
            }

            #endregion
        }

        /// <summary>
        /// 获取订单对应的优惠金额
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        private Tuple<double, double> HandleOrderPromotionPrice(List<long> orderIds)
        {
            decimal promotionPrice = 0;
            decimal subPromotionPrice = 0;

            List<OrderPromotionDetail> promotionDetailList = OrderPromotionDetailRep.GetList(x => orderIds.Contains(x.OrderID) && x.Type == Enum.OrderPromotionDetailType.Order);
            if (promotionDetailList.Count == 0)
            {
                return new Tuple<double, double>(0, 0);
            }

            foreach (OrderPromotionDetail promotionDetail in promotionDetailList)
            {
                if (promotionDetail.PromotionItems == null || promotionDetail.PromotionItems.Count == 0)
                {
                    continue;
                }
                // 暂时只有优惠券优惠，如果有其它的优惠注意积分特殊情况
                subPromotionPrice += promotionDetail.PromotionItems.Sum(x => x.SubPromotionPrice);
                promotionPrice += promotionDetail.PromotionItems.Sum(x => x.PromotionPrice);
            }

            return new Tuple<double, double>(Convert.ToDouble(promotionPrice), Convert.ToDouble(subPromotionPrice));
        }

        /// <summary>
        /// 处理订单可支持的操作
        /// </summary>
        /// <param name="model"></param>
        /// <param name="order"></param>
        private void HandleOrderCan(CustomOrderInfoModel model, CustomOrder order, Order orlOrder, MallConfig mallConfig)
        {
            #region 订单可取消
            if (order.COrderStatus == COrderStatus.UnPay)
            {
                model.CanCancel = true;
            }
            #endregion

            #region 订单可支付
            if (order.COrderStatus == COrderStatus.UnPay)
            {
                model.CanPay = true;
            }
            #endregion

            #region 订单可再来一单
            if (order.COrderStatus != COrderStatus.UnPay && order.BCOrderID == 0)
            {
                model.CanAgainOrder = true;
            }
            #endregion

            #region 订单可确认收货
            if (order.COrderStatus == COrderStatus.Send)
            {
                model.CanConfirmSend = true;
            }
            #endregion

            #region 订单可查看酒窖通行证
            if (order.DeliverType == CDeliverTypeEnum.Deposit && order.COrderStatus != COrderStatus.UnPay && order.COrderStatus != COrderStatus.UserClose && order.COrderStatus != COrderStatus.SystemClose)
            {
                model.CanWineCellar = true;
            }
            #endregion

            #region 订单可查看物流信息
            if (order.DeliverType == CDeliverTypeEnum.Logistics && (order.COrderStatus == COrderStatus.Send || order.COrderStatus == COrderStatus.Accomplished))
            {
                model.CanExpress = true;
            }

            if (order.OrderType == CustomOrderType.SellorBuy || order.OrderType == CustomOrderType.StaffBuy)
            {
                model.CanAgainOrder = false;
            }
            #endregion
            if (orlOrder.OrderStatus == OrderStatus.Accomplished && !orlOrder.IsComment && !mallConfig.IsHideCommont)
            {
                model.CanComment = true;
            }
            model.IsComment = orlOrder.IsComment;

            if (order.PayType == Mc.Mall.Enum.PayType.OfflineRemit && order.COrderStatus == COrderStatus.UnPay)
            {
                model.CanRemitPay = CancRemitPay(order);
                model.CanPay = false;

            }

            #region 是否可修改物流地址和定制信息
            model.CanUpdateReceiveAddress = CustomUpdateBusiness.GetInstance.CanUpdateAddress(order);
            model.CanUpdateCustomInfo = CustomUpdateBusiness.GetInstance.CanUpdateCustomizeInfo(order);
            #endregion

            if (order.ActType == ActTypeEnum.TastWineBox || order.ActType == ActTypeEnum.TastWineBoxDeposit || order.ActType == ActTypeEnum.TasteWine)
            {
                model.CanAgainOrder = false;
            }

            //品鉴酒、品鉴箱（押金）不支持评论
            if (order.ActType == ActTypeEnum.TasteWine || order.ActType == ActTypeEnum.TastWineBoxDeposit)
            {
                model.CanComment = false;
            }
        }

        private bool CancRemitPay(CustomOrder order)
        {
            var upPayTask = OrderBusiness.GetInstance.GetUnPayTask(order.OrderID);

            if (upPayTask != null && order.RemitStatus == RemitStatusEnum.UpPay && upPayTask.CancelTime.Value > DateTime.Now)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 获取订单明细Model对象集合
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="orderAutoAcceptDay"></param>
        /// <returns></returns>
        private List<COrderDetailInfoModel> GetOrderDetailModels(CustomOrder order, List<CustomOrderDetail> orderDetailList
            , int orderAutoAcceptDay)
        {
            //获取订单对应商品默认图片
            List<ShoppingMall.Entity.Photo> photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(orderDetailList.Select(x => x.ProductID), PhotoType.ProductPhoto);

            //获取订单对应定制单明细集合
            List<OrderCustomizeDetail> customizeList = OrderCustomizeDetailRep.GetListByOrderItemId(orderDetailList.Select(x => x.ID).ToList());
            Dictionary<string, Tuple<string, string>> prePhotos = CustomPrePhotoBusiness.GetInstance.GetPhotos(order.MallID, customizeList);

            List<COrderDetailInfoModel> detailModelList = new List<COrderDetailInfoModel>(orderDetailList.Count());
            List<ReturnOrder> returnOrders = GetReturnOrders(order.OrderID);
            var orderDetailIds = orderDetailList.Select(x => x.ID).ToList();
            List<CustomPhoto> customPhotos = new List<CustomPhoto>();
            if (order.ActType == ActTypeEnum.Normal)
            {
                customPhotos = customPhotoRep.GetList(x => orderDetailIds.Contains(x.RID) &&
                (x.Type == CustomPhotoType.Order_WishContent || x.Type == CustomPhotoType.Order_WishTitle) && x.Status == Mc.Mall.Enum.Status.Normal);
            }
            foreach (CustomOrderDetail orderDetail in orderDetailList)
            {
                COrderDetailInfoModel detailModel = Mc.Util.ModelConverter.ConvertObject<CustomOrderDetail, COrderDetailInfoModel>(orderDetail);
                detailModelList.Add(detailModel);

                detailModel.PropertyValueNames = orderDetail.PropertyValueNames;

                var splits = detailModel.PropertyValueNames.Split(',');
                detailModel.Property1ValueName = splits[0];
                detailModel.Property2ValueName = splits.Length > 1 ? splits[1] : "";
                detailModel.Quantity = orderDetail.Quantity;
                //订单明细可支持能力处理
                HandleOrderDetailCan(order, detailModel, orderDetail, orderAutoAcceptDay, returnOrders);

                detailModel.SalePrice = orderDetail.OrlSalePrice;
                //商品默认图片
                detailModel.Photo = ImageUtility.GetPhotoUrl(photoList.FirstOrDefault(x => x.RID == detailModel.ProductID)?.Url);
                if (order.ActType != ActTypeEnum.Normal && order.ActType != ActTypeEnum.Creation)
                {
                    continue;
                }
                //定制单明细
                List<OrderCustomizeDetail> customizeOrderListForOrderDetail = customizeList.Where(x => x.COrderDetailID == detailModel.ID).ToList();
                detailModel.WinesLabelName = customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.Property2 ?? "";
                var wishs = customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.Wishes);
                detailModel.WinesTitle = wishs.Property1;
                detailModel.WinesContent = wishs.Property2;
                detailModel.ServiceFee = (double)orderDetail.OrlServiceFee;
                var key = $"{customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.CustomConfigID ?? 0}_{customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0}";
                if (prePhotos.ContainsKey(key))
                {
                    var wineBody = customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineBody) ?? new OrderCustomizeDetail();
                    detailModel.Photo = GetPrePhoto(prePhotos[key], wineBody.Property4, detailModel.Photo);
                }
                detailModel.WineTitlePreImg = wishs.Photo1;
                detailModel.WinesContentPreImg = wishs.Photo2;
                if (order.ActType == ActTypeEnum.Normal)
                {
                    detailModel.WineTitlePreImg = customPhotos.FirstOrDefault(x => x.RID == orderDetail.ID && x.Type == CustomPhotoType.Order_WishTitle)?.Url ?? "";
                    detailModel.WinesContentPreImg = customPhotos.FirstOrDefault(x => x.RID == orderDetail.ID && x.Type == CustomPhotoType.Order_WishContent)?.Url ?? "";
                }
            }

            return detailModelList;
        }

        private List<ReturnOrder> GetReturnOrders(long orderID)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ReturnOrderRep.GetList(x => x.OrderID == orderID && x.Status == Mc.Mall.Enum.Status.Normal && x.ReturnOrderStatus != ReturnOrderStatus.Canceled).ToList();
            }
        }

        /// <summary>
        /// 订单详情（sku）维度的可支持操作处理
        /// </summary>
        /// <param name="order"></param>
        /// <param name="detailModel"></param>
        /// <param name="orderDetail"></param>
        /// <param name="orderAutoAcceptDay"></param>
        private void HandleOrderDetailCan(CustomOrder order, COrderDetailInfoModel detailModel, CustomOrderDetail orderDetail
            , int orderAutoAcceptDay, List<ReturnOrder> returnOrders)
        {
            detailModel.ShowRefundBtn = false;
            ReturnOrderType returnOrderType = ReturnOrderType.ReturnAmount;
            if (order.COrderStatus == COrderStatus.Accomplished || order.COrderStatus == COrderStatus.SaleAftered || order.COrderStatus == COrderStatus.SaleAftering)
            {
                returnOrderType = ReturnOrderType.ReturnProduct;
            }
            ReturnOrder returnOrder = returnOrders.Where(x => x.OrderDetailID == orderDetail.OrderDetailID && x.ReturnOrderType == returnOrderType).OrderByDescending(x => x.ID).FirstOrDefault();
            detailModel.ShowRefundBtn = returnOrder != null;
            detailModel.ReturnOrderId = returnOrder?.ID ?? 0;

            #region sku可申请退款
            if ((order.COrderStatus == COrderStatus.UnCustom || order.COrderStatus == COrderStatus.Refunding) && HaveDetailQuantity(orderDetail))
            {
                detailModel.CanRefund = true;

                if (order.COrderStatus == COrderStatus.Refunding && returnOrder != null)
                {
                    detailModel.CanRefund = false;
                }
                //批量定制单不支持退款
                if (order.BCOrderID > 0)
                {
                    detailModel.CanRefund = false;
                }

            }
            #endregion
            //|| order.OrderType == CustomOrderType.SelfBuy 自用提货支持退款2023-08-23
            if (detailModel.CanRefund == true && (order.OrderType == CustomOrderType.StaffBuy))
            {
                detailModel.CanRefund = false;
            }
            #region sku可申请售后
            if ((order.COrderStatus == COrderStatus.Accomplished || order.COrderStatus == COrderStatus.SaleAftering) && HaveDetailQuantity(orderDetail))
            {
                detailModel.CanSaleAfter = CanSaleAfterByAcceptDay(order, orderAutoAcceptDay);
                if (order.COrderStatus == COrderStatus.SaleAftering && returnOrder != null)
                {
                    detailModel.CanSaleAfter = false;
                }

                //批量定制单不支持退款
                if (order.BCOrderID > 0)
                {
                    detailModel.CanSaleAfter = false;
                }
            }
            #endregion
            //品鉴酒不可以申请退款
            if (order.ActType == ActTypeEnum.TasteWine)
            {
                detailModel.CanRefund = false;
            }
        }

        /// <summary>
        /// 根据收货时间判断订单是否可申请售后
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderAutoAcceptDay"></param>
        /// <returns></returns>
        private bool CanSaleAfterByAcceptDay(CustomOrder order, int orderAutoAcceptDay)
        {
            //if (order.DeliverType == CDeliverTypeEnum.Logistics && order.ReceiptTime.HasValue)
            //{
            //    //距离收货时间在15天内
            //    //if (order.ReceiptTime.Value.AddDays(orderAutoAcceptDay) > DateTime.Now)
            //    //{
            //    //    return true;
            //    //}
            //}
            //else
            //{
            //    return true;
            //}

            //都不可以申请售后
            return false;
        }

        private bool HaveDetailQuantity(CustomOrderDetail orderDetail)
        {
            return orderDetail.Quantity > orderDetail.BackQuantity;
        }

        /// <summary>
        /// 获取对应订单明细信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="request">请求入参</param>
        /// <returns></returns>
        private Tuple<OrderTrade, List<CustomOrder>, List<CustomOrderDetail>, OrderStatus, List<Order>> GetOrderJoin(long mallID, long userID, GetCustomDetailRequest request)
        {
            OrderTrade orderTrade = null;
            List<CustomOrder> customOrders = null;
            List<Order> orders = null;
            List<CustomOrderDetail> customOrderDetailList = null;
            OrderStatus orderStatus = 0;

            //根据定制订单查询
            if (request.COrderId > 0)
            {
                customOrders = CustomOrderRep.GetDetailById(mallID, userID, request.COrderId);
                long orderTradeID = customOrders.Count != 0 ? customOrders.FirstOrDefault().OrderTradeID : 0;
                using (UnitOfWork work = new UnitOfWork())
                {
                    orderTrade = work.OrderTradeRep.Get(x => x.ID == orderTradeID);
                    orders = work.OrderRep.GetList(x => x.OrderTradeID == orderTradeID).ToList();
                    orderStatus = orders.FirstOrDefault().OrderStatus;
                }

            }
            else if (!string.IsNullOrWhiteSpace(request.OrderTradeNo))
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    orderTrade = work.OrderTradeRep.Get(x => x.OrderTradeNo == request.OrderTradeNo);
                    long orderTradeID = orderTrade != null ? orderTrade.ID : 0;
                    customOrders = CustomOrderRep.GetDetailByTradeId(mallID, userID, orderTradeID);
                    orders = work.OrderRep.GetList(x => x.OrderTradeID == orderTradeID).ToList();
                    orderStatus = orders.FirstOrDefault().OrderStatus;
                }

            }
            //获取对应定制订单明细
            List<long> cOrderIds = customOrders.Select(x => x.ID).ToList();
            customOrderDetailList = CustomOrderDetailRep.GetListByOrderId(cOrderIds);

            if (orderTrade == null || customOrders.Count == 0 || customOrderDetailList.Count == 0) { return null; }

            return new Tuple<OrderTrade, List<CustomOrder>, List<CustomOrderDetail>, OrderStatus, List<Order>>(orderTrade, customOrders, customOrderDetailList, orderStatus, orders);
        }
        #endregion

        /// <summary>
        /// 获取订单明细商品对应的图片
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public Dictionary<long, string> GetOrderDetailPhoto(long orderId)
        {
            Dictionary<long, string> dict = new Dictionary<long, string>();
            var customOrderDetailList = CustomOrderDetailRep.GetListByOrlOrderId(orderId);
            var customOrderDetail = customOrderDetailList.FirstOrDefault();
            //获取订单对应定制单明细集合
            List<OrderCustomizeDetail> customizeList = OrderCustomizeDetailRep.GetListByOrderId(customOrderDetail.COrderID);
            Dictionary<string, Tuple<string, string>> prePhotos = CustomPrePhotoBusiness.GetInstance.GetPhotos(customOrderDetail.MallID, customizeList);
            foreach (var item in customOrderDetailList)
            {
                //定制单明细
                List<OrderCustomizeDetail> customizeOrderListForOrderDetail = customizeList.Where(x => x.COrderDetailID == item.ID).ToList();


                var key = $"{customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.CustomConfigID ?? 0}_{customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0}";
                if (prePhotos.ContainsKey(key))
                {
                    if (dict.ContainsKey(item.OrderDetailID))
                    {
                        continue;
                    }
                    var wineBody = customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineBody) ?? new OrderCustomizeDetail();
                    var photo = GetPrePhoto(prePhotos[key], wineBody.Property4, "");
                    if (!string.IsNullOrWhiteSpace(photo))
                    {
                        dict.Add(item.OrderDetailID, photo);
                    }
                }
            }
            return dict;
        }


    }
}
