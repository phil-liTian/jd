using Mc.Mall.Enum;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Std;
using MySql.Data.MySqlClient;
using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Custom.dto;
using ShoppingMall.ContractModel.Custom.request;
using ShoppingMall.ContractModel.Custom.YOD.Request;
using ShoppingMall.ContractModel.Custom.YOD.VO;
using ShoppingMall.ContractModel.OrderModel;
using ShoppingMall.Entity;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Enum;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Service.Repository.Mongo.BatchCustom;
using ShoppingMall.Service.Repository.Mongo.Custom;
using ShoppingMall.Service.Repository.Mongo.Custom.YOD;
using ShoppingMall.Web.Util;
using ShoppingMallService.Business;
using ShoppingMallService.Business.BatchCustom;
using ShoppingMallService.Business.Custom;
using ShoppingMallService.Business.MallShop;
using ShoppingMallService.Business.Other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace ShoppingMall.Service.BatchCustom
{
    /// <summary>
    /// 定制商品相关
    /// </summary>
    public class BatchCustomOrderService
    {
        #region GetInstance
        private static Lazy<BatchCustomOrderService> _lazy = new Lazy<BatchCustomOrderService>(() => { return new BatchCustomOrderService(); });
        public static BatchCustomOrderService GetInstance
        {
            get { return _lazy.Value; }
        }
        private BatchCustomOrderService() { }

        #endregion

        #region 仓储
        /// <summary>
        /// 分账支付相关信息
        /// </summary>
        DrpSubAccountRepository drpSubAccountRep => RepositoryContainer.Resolve<DrpSubAccountRepository>();

        /// <summary>
        /// 定制单
        /// </summary>
        CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        #endregion

        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel CancelOrder(CancelOrderRequest request)
        {
            var result = new ResponseModel();
            if (request.MallID <= 0 || request.OrderTradeID <= 0 || (request.bCOrderStatus != (int)BCOrderStatus.CancelByUser && request.bCOrderStatus != (int)BCOrderStatus.CancelBySystem))
            {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }
            return BatchCustomOrderBussiness.GetInstance.CancelOrder(request.OperatorID, request.Operator, request.MallID, request.OrderTradeID, request.bCOrderStatus);
        }

        /// <summary>
        /// 确认打款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel BCustomDelivered(BCustomDeliveredRequest request)
        {
            var result = new ResponseModel();
            if (request.MallID <= 0 || request.BCReturnOrderID <= 0)
            {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                using (EFContext context = new EFContext())
                {
                    var bcReturnOrder = context.BatchCustomReturnOrder.FirstOrDefault(x => x.ID == request.BCReturnOrderID && x.MallID == request.MallID && x.Status == Mc.Mall.Enum.Status.Normal);
                    if (bcReturnOrder == null)
                    {
                        result.Code = -1;
                        result.Message = "参数错误:未查询到有效退单";
                        return result;
                    }
                    if (bcReturnOrder.ReturnStatus != BCReturnStatus.Approved)
                    {
                        result.Code = -1;
                        result.Message = $"当前退单状态不可操作：{bcReturnOrder.ReturnStatus.GetDesc()}";
                        return result;
                    }
                    if (bcReturnOrder.ReturnAmount == 0 || bcReturnOrder.PayType == PayType.OfflineRemit)
                    {
                        var refundNotify = new AppRefundNotify();
                        refundNotify.Success = true;
                        refundNotify.RefundTime = DateTime.Now;
                        refundNotify.RefundNo = bcReturnOrder.RefundNo;
                        refundNotify.RefundId = "";
                        refundNotify.TransactionId = "";
                        result = BatchCustomReturnOrderBussiness.GetInstance.RefundOrderComplete(context, refundNotify, request.Operator, request.OperatorID);
                        scope.Complete();
                        return result;
                    }
                    var bcOrder = context.BatchCustomOrder.FirstOrDefault(x => x.ID == bcReturnOrder.BCOrderID);
                    if (bcOrder == null)
                    {
                        result.Code = -1;
                        result.Message = "未查询到对应得订单信息";
                        return result;
                    }
                    var orderTrade = context.OrderTrades.FirstOrDefault(x => x.ID == bcOrder.OrderTradeID);
                    result = CreateRefund(bcReturnOrder, bcOrder, orderTrade, request.OperatorID, request.Operator);
                    if (result.Code != 1) { return result; }
                    bcReturnOrder.ReturnStatus = BCReturnStatus.WaitReturn;
                    bcReturnOrder.UpdateTime = DateTime.Now;
                    bcReturnOrder.Updator = request.Operator;
                    bcReturnOrder.UpdatorID = request.OperatorID;
                    UpdateOrderReturn(context, bcReturnOrder);
                    scope.Complete();
                }
            }
            return result;
        }

        /// <summary>
        /// 更新退单状态
        /// </summary>
        /// <param name="context"></param>
        /// <param name="bcReturnOrder"></param>
        private void UpdateOrderReturn(EFContext context, BatchCustomReturnOrder bcReturnOrder)
        {
            string sqlUpdate = "update `batch_custom_return_order` set return_status = @OrderStatus,updator_id = @uid,updator = @updator,update_time = @updateTime where id = @id and return_status=@conditionStatus";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@OrderStatus",(int)bcReturnOrder.ReturnStatus),
                new MySqlParameter("@uid",bcReturnOrder.UpdatorID),
                new MySqlParameter("@updator",bcReturnOrder.Updator),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@conditionStatus",(int)BCReturnStatus.Approved),
                new MySqlParameter("@id",bcReturnOrder.ID)
           };
            context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }

        /// <summary>
        /// 创建退款单
        /// </summary>
        /// <param name="bcReturnOrder"></param>
        /// <param name="bcOrder"></param>
        /// <param name="orderTrade"></param>
        private ResponseModel CreateRefund(BatchCustomReturnOrder bcReturnOrder, BatchCustomOrder bcOrder, OrderTrade orderTrade, long operatorID, string @operator)
        {
            var res = new ResponseModel();
            List<NewRefundRequest> requests = new List<NewRefundRequest>();
            var drpSubAccounts = drpSubAccountRep.GetList(x => x.OrderTradeID == bcOrder.OrderTradeID);
            foreach (var dprSubAccount in drpSubAccounts)
            {
                requests.Add(new NewRefundRequest
                {
                    RefundNo = bcReturnOrder.RefundNo,
                    OrderNo = dprSubAccount.TradeRebateNo,
                    Amount = dprSubAccount.TotalPrice,
                    OperatorUserId = operatorID,
                    OperatorName = @operator,
                    RefundDes = bcReturnOrder.ReturnReason
                });
            }
            if (drpSubAccounts.Count == 0)
            {
                res.Code = -1;
                res.Message = "无交易单号记录";
                return res;
            }
            foreach (var item in requests)
            {
                var refundResponse = Mc.PayCenter.Client.PayService.Instance.Refund(item);
                if (refundResponse.Code != (int)CodeEnum.Success)
                {
                    res.Code = -1;
                    res.Message = "发起退款失败";
                    return res;
                }
            }
            return res;
        }


        /// <summary>
        /// 申请退款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<BatchCustomReturnOrderDto> ApplyReturnOrder(BCApplyReturnOrderRequest request)
        {
            var res = new ResponseModel<BatchCustomReturnOrderDto>();
            var result = BatchCustomOrderBussiness.GetInstance.ApplyReturnOrder(request);
            res.Code = result.Code;
            res.Message = result.Message;
            if (result.Data != null)
            {
                res.Data = ModelConverter.ConvertObject<BatchCustomReturnOrder, BatchCustomReturnOrderDto>(result.Data);
            }
            return res;
        }

        /// <summary>
        /// 获取用户订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<GetBatchOrdersVO>> GetBatchOrders(YODGetBatchOrderRequest request)
        {
            var result = new ResponseModel<List<GetBatchOrdersVO>>();
            result.Data = new List<GetBatchOrdersVO>();
            var startTime = DateTime.Now;
            var endTime = DateTime.Now;
            //数据校验
            if (request.MallID <= 0 || request.UserID <= 0 || (!request.OrderID.HasValue && string.IsNullOrWhiteSpace(request.OrderTime)))
            {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }
            if (request.OrderID.HasValue)
            {
                var customOrder = customOrderRep.Get(x => x.MallID == request.MallID && x.UID == request.UserID && x.OrderID == request.OrderID.Value);
                if (customOrder == null)
                {
                    result.Code = -1;
                    result.Message = "参数错误:未查询到指定订单信息";
                    return result;
                }
                startTime = Convert.ToDateTime(customOrder.CreateTime.ToString("yyyy-MM-dd 00:00:00"));
                endTime = startTime.AddDays(1).AddSeconds(-1);
            }
            else
            {
                DateTime.TryParse(request.OrderTime, out DateTime orderTime);
                if (orderTime == default(DateTime))
                {
                    result.Code = -1;
                    result.Message = "参数错误:时间格式不正确";
                    return result;
                }
                startTime = Convert.ToDateTime(request.OrderTime);
                endTime = startTime.AddDays(1).AddSeconds(-1);
            }
            var _customOrders = customOrderRep.GetListByUId(request.MallID, request.UserID, startTime, endTime);
            var customOrderList = _customOrders.Where(x => x.BCOrderID == 0).ToList();
            if (customOrderList.Count > 0)
            {
                result.Data.Add(new GetBatchOrdersVO
                {
                    IsBatchOrder = false,
                    BatchOrderAmount = 0,
                    BatchOrderID = 0,
                    OrderTime = startTime.ToString("yyyy-MM-dd"),
                    OrderIDs = customOrderList.Select(x => x.OrderID).ToList()
                });
            }
            var batchIds = _customOrders.Where(x => x.BCOrderID > 0).Select(x => x.BCOrderID).ToList();
            var batchOrders = BatchCustomOrderBussiness.GetInstance.GetOrderByIds(request.MallID, request.UserID, batchIds);
            if (batchOrders.Count > 0)
            {
                var bactchOrderIds = batchOrders.Select(x => x.ID).ToList();
                var customOrders = customOrderRep.GetList(x => bactchOrderIds.Contains(x.BCOrderID) && x.Status == Status.Normal);
                foreach (var batchOrder in batchOrders)
                {
                    var orders = customOrders.Where(x => x.BCOrderID == batchOrder.ID).ToList();
                    result.Data.Add(new GetBatchOrdersVO
                    {
                        IsBatchOrder = true,
                        BatchOrderAmount = batchOrder.TotalPrice,
                        BatchOrderID = batchOrder.ID,
                        OrderTime = startTime.ToString("yyyy-MM-dd"),
                        OrderIDs = orders.Select(x => x.OrderID).ToList()
                    });
                }
            }
            return result;
        }

        /// <summary>
        /// 获取批量订单发票信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<YODGetBatchOrderInvoiceVO>> GetBatchOrderInvoice(YODBatchOrderInvoiceRequest request)
        {
            if (request.MallID <= 100 || request.OrderIDList == null || request.OrderIDList.Count == 0)
            {
                return ResponseModel<List<YODGetBatchOrderInvoiceVO>>.Fail("参数错误");
            }
            var list = new List<YODGetBatchOrderInvoiceVO>();
            using (UnitOfWork work = new UnitOfWork())
            {
                var drpShopInvoices = work.DrpShopInvoiceRep.GetList(x => x.MallID == request.MallID && request.OrderIDList.Contains(x.OrderID) && x.Status == Status.Normal).ToList();
                if (drpShopInvoices.Count == 0)
                {
                    return ResponseModel<List<YODGetBatchOrderInvoiceVO>>.Success(new List<YODGetBatchOrderInvoiceVO>());
                }
                var drpShopInvoiceItems = work.DrpShopInvoiceItemRep.GetList(x => request.OrderIDList.Contains(x.OrderID) && x.Status == Status.Normal).ToList();
                var bcOrders = work.BatchCustomOrderRep.GetList(x => x.MallID == request.MallID
                   && request.OrderIDList.Contains(x.ID) && x.Status == Status.Normal && (x.BCOrderStatus == BCOrderStatus.PartCompleted || x.BCOrderStatus == BCOrderStatus.Completed)).ToList();
                var orderItemIds = drpShopInvoiceItems.Select(x => x.OrderDetailID).ToList();
                List<long> orderTradeIds = bcOrders.Select(x => x.OrderTradeID).ToList();
                var bcOrderIds = bcOrders.Select(x => x.ID).ToList();
                var bcOrderItems = work.BatchCustomOrderDetailRep.GetList(x => x.MallID == request.MallID && orderItemIds.Contains(x.ID) && x.Status == Status.Normal).ToList();
                var invoices = OrderBusiness.GetInstance.GetInvoices(orderTradeIds, new List<long>());
                //获取订单对应商品默认图片
                List<Photo> photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(bcOrderItems.Select(x => x.ProductID).Distinct().ToList(), ShoppingMall.Enum.PhotoType.ProductPhoto);
                foreach (var item in drpShopInvoices)
                {
                    var bcOrder = bcOrders.FirstOrDefault(x => x.ID == item.OrderID);
                    var shopInvoiceItems = drpShopInvoiceItems.Where(x => x.DrpShopInvoiceID == item.ID).ToList();
                    var model = new YODGetBatchOrderInvoiceVO(bcOrder.ID, bcOrder.BCOrderNo, shopInvoiceItems.Sum(x => x.Amount));
                    model.BatchSkuListSpecList = GetBatchSkuListSpecList(shopInvoiceItems, bcOrderItems, photoList);
                    model.Invoice = GetInvoice(invoices.FirstOrDefault(t => t.OrderTradeID == bcOrder.OrderTradeID));
                    list.Add(model);
                }
            }
            return ResponseModel<List<YODGetBatchOrderInvoiceVO>>.Success(list);
        }

        /// <summary>
        /// 获取开票信息
        /// </summary>
        /// <param name="orderTradeInvoice"></param>
        /// <returns></returns>
        private InvoiceDto GetInvoice(OrderTradeInvoice invoice)
        {
            var _invoice = new InvoiceDto();
            if (invoice == null)
            {
                _invoice.HaveInvoice = false;
            }
            else
            {
                _invoice.HaveInvoice = true;
                _invoice.InvoiceContent = invoice.InvoiceContent.ToString();
                _invoice.TitleType = invoice.TitleType;
                _invoice.InvoiceType = invoice.InvoiceType;
                _invoice.TaxNO = invoice.TaxNO;
                _invoice.Title = invoice.Title;
                _invoice.Email = invoice.Email;
                _invoice.UserName = invoice.Receiver;
                _invoice.Mobile = invoice.ReceiverTel;
                _invoice.Address = invoice.Province + invoice.City + invoice.District + invoice.Town + invoice.Address;
                _invoice.BackAccount = invoice.BackAccount;
                _invoice.CompanyAddress = invoice.CompanyAddress;
                _invoice.CompanyBank = invoice.CompanyBank;
                _invoice.CompanyMobile = invoice.CompanyMobile;
            }
            return _invoice;
        }

        /// <summary>
        /// 获取开票商品
        /// </summary>
        /// <param name="shopInvoiceItems"></param>
        /// <param name="bcOrderItems"></param>
        /// <returns></returns>
        private List<BatchSkuListSpec> GetBatchSkuListSpecList(List<DrpShopInvoiceItem> shopInvoiceItems
            , List<BatchCustomOrderDetail> bcOrderItems, List<Photo> photoList)
        {
            var list = new List<BatchSkuListSpec>();
            var orderItemIds = shopInvoiceItems.Select(x => x.OrderDetailID).Distinct().ToList();
            var orderItems = bcOrderItems.Where(x => orderItemIds.Contains(x.ID)).ToList();
            foreach (var item in orderItems)
            {
                var _shopInvoiceItems = shopInvoiceItems.Where(x => x.OrderDetailID == item.ID).ToList();
                list.Add(new BatchSkuListSpec
                {
                    Price = item.SumPrice,
                    ProductName = item.ProductName,
                    PropertyValueIds = item.PropertyValueIds,
                    PropertyValueNames = item.PropertyValueNames,
                    InvoiceQuantity = _shopInvoiceItems.Sum(t => t.Quantity),
                    InvoiceTotalAmount = _shopInvoiceItems.Sum(t => t.Amount),
                    Photo = photoList.FirstOrDefault(x => x.RID == item.ProductID)?.Url ?? "",
                });
            }
            return list;
        }
    }
}
