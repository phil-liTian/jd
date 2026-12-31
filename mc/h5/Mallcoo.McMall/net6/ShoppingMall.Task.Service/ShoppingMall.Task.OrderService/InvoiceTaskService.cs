using Jd.Api.Request;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel;
using Mc.InvoiceCenter.Enum;
using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.AlarmCenter;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Config;
using ShoppingMall.Web.Util;
using System.Net;

namespace ShoppingMall.Task.OrderService
{
    /// <summary>
    /// 开票任务
    /// </summary>
    public class InvoiceTaskService
    {
        #region GetInstance
        private static Lazy<InvoiceTaskService> _lazy = new Lazy<InvoiceTaskService>(() => { return new InvoiceTaskService(); });
        public static InvoiceTaskService GetInstance => _lazy.Value;
        private InvoiceTaskService() { }
        #endregion

        #region 仓储
        private static InvoiceTaskRepository invoiceTaskRep => RepositoryContainer.Resolve<InvoiceTaskRepository>();

        private static ProductExpandRepository productExpandRep => RepositoryContainer.Resolve<ProductExpandRepository>();

        private static General.Respository.OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<General.Respository.OrderExpandRepository>();
        private static OrderTradeInvoiceCommonRepository orderTradeInvoiceRep => RepositoryContainer.Resolve<OrderTradeInvoiceCommonRepository>();

        private static OrderDetailExpandRepository orderDetailExpandRep => RepositoryContainer.Resolve<OrderDetailExpandRepository>();

        private static MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        private ShopBaseConfigRepository shopBaseConfigRep => RepositoryContainer.Resolve<ShopBaseConfigRepository>();

        private Repository.ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<Repository.ShopShowConfigRepository>();

        private CouponOrderDetailRepository couponOrderDetailRep => RepositoryContainer.Resolve<CouponOrderDetailRepository>();

        private OrderInvoiceDetailRepository orderInvoiceDetailRep => RepositoryContainer.Resolve<OrderInvoiceDetailRepository>();

        #endregion

        public async System.Threading.Tasks.Task Excute()
        {
            var task = invoiceTaskRep.Get(x => x.Status == Status.Normal && x.ExecuteCount < 3 && x.ExecuteTime < DateTime.Now);
            if (task == null) { return; }
            Order order = null;
            List<OrderDetail> orderDetails = new List<OrderDetail>();
            var orderExpand = orderExpandRep.Get(x => x.OrderID == task.OrderID, readPreference: ReadPreference.PrimaryPreferred);
            if (orderExpand == null)
            {
                FinishTask(task.ID, true, "未查到OrderExpand信息");
                return;
            }
            if (orderExpand.InvoiceStatus == Enum.InvoiceStatusEnum.Success || orderExpand.WaitInvoiceNotify)
            {
                FinishTask(task.ID, true, "已开票成功");
                return;
            }
            if (orderExpand.IsSupportInvoice.HasValue && !orderExpand.IsSupportInvoice.Value)
            {
                FinishTask(task.ID, true, "当前订单不支持线上开票");
                return;
            }
          
            OrderTrade orderTrade = null;
            List<Product> products = new List<Product>();
            List<long> productIds = new List<long>();
            MallConfig mallConfig = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.ID == task.OrderID);
                if (order == null) { FinishTask(task.ID, true, "未找到订单数据"); return; }
                if (order.GroupID > 0 && order.SourceMallID == 0)
                {
                    FinishTask(task.ID, true, "集团公共库自建商品不支持线上开票");
                    return;
                }
                //卓悦汇小程序钱包支付 不支持开票
                if (order.PayType == PayType.Injoyminwallet)
                {
                    FinishTask(task.ID, true, "卓悦汇小程序钱包支付，不支持开票");
                    return;
                }
                if (order.PayType == PayType.XinHeValueCard)
                {
                    FinishTask(task.ID, true, "星河储值卡支付，不支持开票");
                    return;
                }
                if (order.MallID == 11958 && order.CreateTime < Convert.ToDateTime("2023-07-01 00:00:00"))
                {
                    FinishTask(task.ID, true, "尊敬的顾客，7月1日之前的订单请到卓悦汇B1层客服台进行线下开票"); return;
                }
                var mallId = order.SourceMallID > 0 ? order.SourceMallID : order.MallID;
                mallConfig = mallConfigRep.GetByMallID(mallId) ?? new MallConfig();
                if (task.ShopID != WebConfig.VirtulShopID)
                {
                    if (mallConfig.IsSupportInvoice && !orderExpand.IsSupportInvoice.HasValue)
                    {
                        FinishTask(task.ID, true, "暂不支持线上开票");
                        return;
                    }
                    var shopShowConfig = shopShowConfigRep.Get(x => x.MallID == task.MallID && x.ShopID == task.ShopID) ?? new ShopShowConfig();
                    if (!shopShowConfig.IsMallShop)
                    {
                        FinishTask(task.ID, true, "非自营商户暂不支持开票");
                        return;
                    }
                }
                
                if (order.IsRefunding) { UpdateExecuteTime(task.ID, task.ExecuteTime.AddDays(1), "订单正在退款中"); return; }
                if (order.TotalPrice3 == 0)
                {
                    FinishTask(task.ID, true, "订单无实际支付金额");
                    orderExpandRep.UpdateOne(x => x.ID == orderExpand.ID, x => x.Set(t => t.InvoiceStatus, Enum.InvoiceStatusEnum.None).Set(t => t.UpdateTime, DateTime.Now));
                    return;
                }
                if (order.IsAllRefund)
                {
                    FinishTask(task.ID, true, "订单已全部退款");
                    orderExpandRep.UpdateOne(x => x.ID == orderExpand.ID, x => x.Set(t => t.InvoiceStatus, Enum.InvoiceStatusEnum.None).Set(t => t.UpdateTime, DateTime.Now));
                    return;
                }
                orderDetails = work.OrderDetailRep.GetList(x => x.OrderID == task.OrderID && x.OrderMode == Enum.OrderMode.Order).ToList();
                orderTrade = work.OrderTradeRep.Get(x => x.ID == order.OrderTradeID);
                productIds = orderDetails.Select(x => x.ProductID).Distinct().ToList();
                products = work.ProductRep.GetList(x => productIds.Contains(x.ID)).ToList();
            }

            if (orderDetails.Count == 0)
            {
                FinishTask(task.ID, true, "无开票商品");
                orderExpandRep.UpdateOne(x => x.ID == orderExpand.ID, x => x.Set(t => t.InvoiceStatus, Enum.InvoiceStatusEnum.None).Set(t => t.UpdateTime, DateTime.Now));
                return;
            }
            if (order.DeliverType == Enum.DeliverType.Coupon)
            {
                var couponOrderDetailList = couponOrderDetailRep.GetList(x => x.OrderID == order.ID, readPreference: ReadPreference.PrimaryPreferred);
                //使用BusinessID 来区分每份sku（一个sku 可以关联多张券，只要有一张券核销了，就不能退了；一笔订单可以有多个sku）
                //需要判断整笔订单所有券是否都不可以退
                var dict = couponOrderDetailList.GroupBy(x => x.BusinessID).ToDictionary(x => x.Key, x => x.ToList());
                foreach (var item in dict)
                {
                    //如可以退，那么就需要判断是否还可以退
                    if (item.Value.All(x => x.ExpireAutoRefund || x.AnyRefund))
                    {
                        //如存在一个核销了，就不能退了，或者全部都退了
                        if (item.Value.Exists(x => x.CODetailStatus == CODetailStatus.Used) || item.Value.All(x => x.CODetailStatus == CODetailStatus.Returned))
                        {
                            continue;
                        }
                        FinishTask(task.ID, false, "券未全部核销或退款", 0, _executeTime: DateTime.Now.AddDays(1));
                        return;
                    }
                    //如券不可以退 就可以直接开票
                }
            }

            var invoice = orderTradeInvoiceRep.GetOrderInvoice(order.OrderTradeID, order.ID);
            var productExpands = productExpandRep.GetList(x => productIds.Contains(x.ProductId) && !x.BanTax && x.Tax > 0 && !string.IsNullOrEmpty(x.TaxCategoryCode));
            var orderInvoiceDetailList = orderInvoiceDetailRep.GetList(x => x.OrderID == order.ID);
            //若是增值税开票，则判断增值税税率
            if (invoice.InvoiceType == Enum.InvoiceIssuedType.VATInvoice && (!orderExpand.IsSupportInvoice.HasValue || order.OrderType == Enum.OrderType.Custom || order.OrderType == Enum.OrderType.CustomCreation))
            {
                productExpands = productExpandRep.GetList(x => productIds.Contains(x.ProductId) && !x.BanTax && x.VATTax > 0 && !string.IsNullOrEmpty(x.TaxCategoryCode));
                if (productExpands.Count == 0)
                {
                    FinishTask(task.ID, true, "商品未设置税号等信息，不可开发票");
                    orderExpandRep.UpdateOne(x => x.ID == orderExpand.ID, x => x.Set(t => t.InvoiceStatus, Enum.InvoiceStatusEnum.Apply).Set(t => t.UpdateTime, DateTime.Now));
                    return;
                }
            }
            else if (orderExpand.IsSupportInvoice.HasValue && invoice.InvoiceType == Enum.InvoiceIssuedType.VATInvoice)
            {
                if (orderInvoiceDetailList.Count(x => !x.BanTax && x.VATTax > 0 && !string.IsNullOrEmpty(x.TaxCategoryCode)) == 0)
                {
                    FinishTask(task.ID, true, "商品未设置税号等信息，不可开发票");
                    orderExpandRep.UpdateOne(x => x.ID == orderExpand.ID, x => x.Set(t => t.InvoiceStatus, Enum.InvoiceStatusEnum.Apply).Set(t => t.UpdateTime, DateTime.Now));
                    return;
                }
            }

            if (invoice == null)
            {
                FinishTask(task.ID, true, "无开票信息");
                return;
            }
            if (invoice.InvoiceType == Enum.InvoiceIssuedType.VATInvoice)
            {

                if (!mallConfig.IsSupportVAT && !orderExpand.IsSupportInvoice.HasValue)
                {
                    FinishTask(task.ID, true, "暂不支持开增值税发票");
                    return;
                }
                else if (orderExpand.IsSupportInvoice.HasValue && !orderExpand.IsSupportVAT.Value)
                {
                    FinishTask(task.ID, true, "暂不支持开增值税发票");
                    return;
                }
            }
            CreateInvoiceOrderResponse res = null;

            ///若有开票单号标识已经预开票
            if (string.IsNullOrWhiteSpace(task.InvoiceNo))
            {
                string orderNo = order.OrderNo;
                if (!string.IsNullOrWhiteSpace(task.BusinessNo))
                {
                    orderNo = $"{order.OrderNo}{DateTime.Now.ToString("yyyyMMddHHmmss")}";
                }
                try
                {
                    var tuple = await PreCreateInvoice(orderNo, order, orderDetails, products, orderTrade, productExpands, invoice.InvoiceType, orderInvoiceDetailList);
                    if (!tuple.Item2)
                    {
                        FinishTask(task.ID, true, "当前商品均不可开票");
                        orderExpandRep.UpdateOne(x => x.ID == orderExpand.ID, x => x.Set(t => t.InvoiceStatus, Enum.InvoiceStatusEnum.Fail).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.InvoiceFailMsg, "当前商品均不可开票"));
                        return;
                    }
                    res = tuple.Item1;
                }
                catch (Exception ex)
                {
                    FinishTask(task.ID, false, ex.Message);
                    orderExpandRep.UpdateOne(x => x.ID == orderExpand.ID, x => x.Set(t => t.InvoiceStatus, Enum.InvoiceStatusEnum.Fail).Set(t => t.InvoiceFailMsg, "开票接口失败").Set(t => t.UpdateTime, DateTime.Now));
                    await AlarmService.GetInstance.ThirdOrderAlarm($"【开票】预开票接口失败：{order.OrderNo}-{ex.Message}");
                    return;
                }
                if (res.Code != 1)
                {
                    FinishTask(task.ID, false, res.Message);
                    orderExpandRep.UpdateOne(x => x.ID == orderExpand.ID, x => x.Set(t => t.InvoiceStatus, Enum.InvoiceStatusEnum.Fail).Set(t => t.InvoiceFailMsg, "请认真核对填写的发票信息是否准确，确认后可点击页面底部请按钮再次提交开票申请，如有疑惑可咨询商场客服人员").Set(t => t.UpdateTime, DateTime.Now));
                    await AlarmService.GetInstance.ThirdOrderAlarm($"【开票】预开票接口失败：{order.OrderNo}-{res.Message}");
                    return;
                }
                task.InvoiceNo = res.Data.InvoiceOrderNo;

                updateInvoiceNo(task.ID, res.Data.InvoiceOrderNo, orderNo);
                orderExpandRep.UpdateOne(x => x.ID == orderExpand.ID, x => x.Set(t => t.InvoiceNo, task.InvoiceNo).Set(t => t.UpdateTime, DateTime.Now));
            }
            OpenInvoiceResponse result = null;
            if (string.IsNullOrEmpty(task.InvoiceNo))
            {
                FinishTask(task.ID, false, "无开票订单号");
                return;
            }

            try { result = await OpenInvoice(order, task, invoice); }
            catch (Exception ex)
            {
                FinishTask(task.ID, false, ex.Message);
                orderExpandRep.UpdateOne(x => x.ID == orderExpand.ID, x => x.Set(t => t.InvoiceStatus, Enum.InvoiceStatusEnum.Fail).Set(t => t.InvoiceFailMsg, "请认真核对填写的发票信息是否准确，确认后可点击页面底部请按钮再次提交开票申请，如有疑惑可咨询商场客服人员").Set(t => t.UpdateTime, DateTime.Now));
                await AlarmService.GetInstance.ThirdOrderAlarm($"【开票】开票接口失败：{order.OrderNo}-{ex.Message}");
                return;
            }

            if (result.Code != 1)
            {
                FinishTask(task.ID, false, result.Message);
                orderExpandRep.UpdateOne(x => x.ID == orderExpand.ID, x => x.Set(t => t.InvoiceStatus, Enum.InvoiceStatusEnum.Fail).Set(t => t.InvoiceFailMsg, "请认真核对填写的发票信息是否准确，确认后可点击页面底部请按钮再次提交开票申请，如有疑惑可咨询商场客服人员").Set(t => t.UpdateTime, DateTime.Now));
                await AlarmService.GetInstance.ThirdOrderAlarm($"【开票】开票接口失败：{order.OrderNo}-{result.Message}");
                return;
            }
            orderExpandRep.UpdateOne(x => x.ID == orderExpand.ID, x => x.Set(t => t.InvoiceStatus, Enum.InvoiceStatusEnum.Apply).Set(t => t.WaitInvoiceNotify, true).Set(t => t.InvoiceFailMsg, "").Set(t => t.InvoiceNo, task.InvoiceNo).Set(t => t.UpdateTime, DateTime.Now));
            FinishTask(task.ID, true, "");
            return;
        }

        /// <summary>
        /// 开票
        /// </summary>
        /// <param name="order"></param>
        /// <param name="task"></param>
        /// <returns></returns>
        private async Task<OpenInvoiceResponse> OpenInvoice(Order order, InvoiceTask task, OrderTradeInvoice invoice)
        {

            var mallID = order.MallID;
            if (order.ShopID == WebConfig.VirtulShopID)
            {
                mallID = Convert.ToInt64(WebConfig.InvoiceMall);
            }

            //若用户没有填写手机号，则直接用下单人的手机号
            if (string.IsNullOrEmpty(invoice.CompanyMobile))
            {
                invoice.CompanyMobile = order.Mobile;
            }
            invoice.TaxNO = StringUtility.RemoveBlankSpace(invoice.TaxNO);
            return await Mc.InvoiceCenter.Client.APIClient.GetInstance.OpenInvoiceAsync(new OpenInvoiceRequest
            {
                InvoiceOrderNo = task.InvoiceNo,
                InvoicingType = invoice.InvoiceType == Enum.InvoiceIssuedType.VATInvoice ? InvoicingType.VATESI : InvoicingType.VATEI,
                InvoiceType = invoice.TitleType == Enum.InvoiceTitleType.Company ? 1 : 2,
                MallID = mallID,
                Email = invoice.Email,
                UID = order.UID,
                Purchaser = new TaxInfoModel
                {
                    Address = invoice.CompanyAddress ?? "",
                    BankAccount = invoice.BackAccount ?? "",
                    DepositBank = invoice.CompanyBank ?? "",
                    InvoiceTitle = invoice.Title ?? "",
                    Phone = invoice.CompanyMobile ?? "",
                    TaxPayerNo = invoice.TaxNO ?? "",
                    Remark = ""
                }
            });
        }



        /// <summary>
        /// 预开票接口
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetails"></param>
        /// <param name="products"></param>
        /// <param name="orderTrade"></param>
        /// <param name="productExpands"></param>
        /// <returns></returns>
        private async Task<Tuple<CreateInvoiceOrderResponse, bool>> PreCreateInvoice(string orderNo, Order order, List<OrderDetail> orderDetails, List<Product> products, OrderTrade orderTrade, List<ProductExpand> productExpands, Enum.InvoiceIssuedType invoiceType, List<OrderInvoiceDetail> orderInvoiceDetailList)
        {
            var orderDetailExpand = orderDetailExpandRep.GetList(x => x.OrderID == order.ID);
            var businessOrderModel = new List<BusinessOrderModel>();
            var orderDetailList = new List<OrderDetail>();
            List<long> orderDetailExpandIds = new List<long>();
            List<InvoiceProjectModel> invoiceProjectModel = GetInvokeModel(order, orderDetails, productExpands, orderDetailExpand, products, orderDetailExpandIds, orderDetailList, invoiceType, orderInvoiceDetailList);

            if (orderDetailList.Count == 0)
            {
                return new Tuple<CreateInvoiceOrderResponse, bool>(new CreateInvoiceOrderResponse(), false);
            }
            businessOrderModel.Add(new BusinessOrderModel
            {
                OrderNo = order.OrderNo.Replace("smo", "inv"),
                PayNo = orderTrade?.PayOrderID ?? ""
            });
            var mallID = order.MallID;
            BusinessType businessType = BusinessType.ECSelf;
            if (order.ShopID == WebConfig.VirtulShopID)
            {
                mallID = Convert.ToInt64(WebConfig.InvoiceMall);
                businessType = BusinessType.ECPL;
            }

            var request = new CreateInvoiceOrderRequest
            {
                BusinessOrderNo = orderNo,
                Busnumber = "",
                BusinessType = businessType,
                InvoiceAmount = (int)(orderDetailList.Sum(x => x.SubTotalPrice2) * 100),
                MallID = mallID,
                OrderNum = 1,
                OrderList = businessOrderModel,
                ProjectList = invoiceProjectModel,
                OrderTime = order.CreateTime,
                OrderEndTime = order.CreateTime,
                UID = order.UID,
                ExpireMinutes = 15,
            };
            var result = await Mc.InvoiceCenter.Client.APIClient.GetInstance.CreateInvoiceOrderAsync(request);
            if (result.Code == 1)
            {
                orderDetailExpandRep.UpdateMany(x => orderDetailExpandIds.Contains(x.ID), x => x.Set(t => t.IsTax, true).Set(t => t.UpdateTime, DateTime.Now));
            }
            return new Tuple<CreateInvoiceOrderResponse, bool>(result, true);

        }

        private List<InvoiceProjectModel> GetInvokeModel(Order order, List<OrderDetail> orderDetails, List<ProductExpand> productExpands, List<OrderDetailExpand> orderDetailExpand, List<Product> products, List<long> orderDetailExpandIds, List<OrderDetail> orderDetailList, Enum.InvoiceIssuedType invoiceType, List<OrderInvoiceDetail> orderInvoiceDetailList)
        {
            if (order.OrderType == Enum.OrderType.Custom || order.OrderType == Enum.OrderType.CustomCreation)
            {
                return GetCustomOrderInvokeMode(order, orderDetails, productExpands, orderDetailExpand, products, orderDetailExpandIds, orderDetailList, invoiceType);
            }
            else
            {
                return GetOrderInvokeMode(orderDetails, productExpands, orderDetailExpand, products, orderDetailExpandIds, orderDetailList, invoiceType, orderInvoiceDetailList);
            }
        }

        /// <summary>
        /// 定制单订单获取开票实体
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetails"></param>
        /// <param name="productExpands"></param>
        /// <param name="orderDetailExpand"></param>
        /// <param name="products"></param>
        /// <param name="orderDetailExpandIds"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        private List<InvoiceProjectModel> GetCustomOrderInvokeMode(Order order, List<OrderDetail> orderDetails, List<ProductExpand> productExpands, List<OrderDetailExpand> orderDetailExpand, List<Product> products, List<long> orderDetailExpandIds, List<OrderDetail> orderDetailList, Enum.InvoiceIssuedType invoiceType)
        {
            List<InvoiceProjectModel> invoiceProjectModel = new List<InvoiceProjectModel>();
            using (UnitOfWork work = new UnitOfWork())
            {
                var drpOrderItems = work.DrpOrderItemRep.GetList(x => x.RefOrderID == order.ID && x.StockItemID == 0).ToList();
                var gpItems = (from a in drpOrderItems
                               group a by a.RefOrderItemID into gp
                               select new
                               {
                                   RefOrderItemID = gp.Key,
                                   Quantity = gp.Sum(x => x.Quantity - x.ReturnQuantity),
                                   Amount = gp.Sum(x => x.Amount - x.ReturnAmount)
                               }).ToList();
                Dictionary<string, InvoiceProjectModel> dict = new Dictionary<string, InvoiceProjectModel>();
                Dictionary<long, Tuple<int, decimal>> orderDetailDict = new Dictionary<long, Tuple<int, decimal>>();
                foreach (var item in gpItems)
                {
                    if (item.Amount <= 0) { continue; }
                    var orderDetail = orderDetails.FirstOrDefault(x => x.ID == item.RefOrderItemID);
                    var productExpand = productExpands.FirstOrDefault(x => x.ProductId == orderDetail.ProductID);
                    if (productExpand == null) { continue; }
                    int quantity = item.Quantity;
                    if (quantity == 0) { continue; }
                    decimal salePrice = Math.Floor(Convert.ToDecimal(item.Amount) * 100 / quantity) / 100;
                    long ProductSpecCode = 0;
                    if (string.IsNullOrWhiteSpace(productExpand.TaxProductCode))
                    {
                        long.TryParse(orderDetail.ProductSpecCode, out ProductSpecCode);
                    }
                    else
                    {
                        long.TryParse(productExpand.TaxProductCode, out ProductSpecCode);
                    }
                    decimal tax = invoiceType == Enum.InvoiceIssuedType.VATInvoice ? productExpand.VATTax : productExpand.Tax;
                    orderDetailDict.Add(item.RefOrderItemID, new Tuple<int, decimal>(item.Quantity, item.Amount));
                    if (dict.ContainsKey(orderDetail.PropertyValueIds))
                    {
                        dict[orderDetail.PropertyValueIds].je = (double)(Convert.ToDecimal(dict[orderDetail.PropertyValueIds].je) + Convert.ToDecimal(item.Amount) * 100);
                        dict[orderDetail.PropertyValueIds].se = (double)(tax * Convert.ToDecimal(dict[orderDetail.PropertyValueIds].je) / 100m);
                    }
                    else
                    {
                        dict.Add(orderDetail.PropertyValueIds, new InvoiceProjectModel
                        {
                            dj = (double)salePrice,
                            dw = products.FirstOrDefault(x => x.ID == orderDetail.ProductID)?.Unit ?? "",
                            flbm = productExpand.TaxCategoryCode,
                            ggxh = orderDetail.PropertyValueNames,
                            je = (double)(Convert.ToDecimal(item.Amount) * 100),
                            se = (double)(tax * Convert.ToDecimal(item.Amount)),
                            sl = quantity,
                            slv = (double)tax / 100,
                            spbm = ProductSpecCode,
                            spmc = orderDetail.ProductName,
                        });
                    }

                    orderDetailList.Add(orderDetail);

                }
                if (dict.Count == 0)
                {
                    return invoiceProjectModel;
                }
                invoiceProjectModel = dict.Values.ToList();
                foreach (var item in orderDetailDict)
                {
                    var orderDetail = orderDetails.FirstOrDefault(x => x.ID == item.Key);
                    var productExpand = productExpands.FirstOrDefault(x => x.ProductId == orderDetail.ProductID);
                    long.TryParse(orderDetail.ProductSpecCode, out long ProductSpecCode);
                    var expandId = SaveOrderDetailExpand(orderDetail, item.Value, productExpand, ProductSpecCode, orderDetailExpand);
                    orderDetailExpandIds.Add(expandId);
                }

                return invoiceProjectModel;
            }

        }

        /// <summary>
        /// 订单明细 扩展表记录
        /// </summary>
        /// <param name="item"></param>
        /// <param name="tuple"></param>
        /// <param name="productExpand"></param>
        /// <param name="productSpecCode"></param>
        /// <param name="orderDetailExpand"></param>
        /// <returns></returns>
        private long SaveOrderDetailExpand(OrderDetail item, Tuple<int, decimal> tuple, ProductExpand productExpand, long productSpecCode, List<OrderDetailExpand> orderDetailExpand)
        {
            var expand = orderDetailExpand.FirstOrDefault(x => x.OrderDetailID == item.ID);
            int quantity = tuple.Item1;
            decimal amount = tuple.Item2;
            if (expand == null)
            {
                expand = new OrderDetailExpand();
                expand.ChannelType = Enum.ChannelTypeEnum.None;
                expand.OrderDetailID = item.ID;
                expand.OrderID = item.OrderID;
                expand.Tax = (double)productExpand.Tax;
                expand.TaxAmount = (double)amount;
                expand.TaxQuantity = quantity;
                expand.TaxProductCode = productSpecCode;
                expand.TaxCategoryCode = productExpand.TaxCategoryCode;
                orderDetailExpandRep.Insert(expand);
            }
            else
            {

                orderDetailExpandRep.UpdateOne(x => x.OrderDetailID == item.ID, x => x.Set(t => t.Tax, (double)productExpand.Tax)
                 .Set(t => t.TaxAmount, (double)amount).Set(t => t.TaxProductCode, productSpecCode)
                 .Set(t => t.TaxQuantity, quantity)
                 .Set(t => t.TaxCategoryCode, productExpand.TaxCategoryCode).Set(t => t.UpdateTime, DateTime.Now));

            }
            return expand.ID;
        }

        /// <summary>
        /// 标准版订单获取开票实体
        /// </summary>
        /// <param name="orderDetails"></param>
        /// <param name="productExpands"></param>
        /// <param name="orderDetailExpand"></param>
        /// <param name="products"></param>
        /// <param name="orderDetailExpandIds"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        private List<InvoiceProjectModel> GetOrderInvokeMode(List<OrderDetail> orderDetails, List<ProductExpand> productExpands, List<OrderDetailExpand> orderDetailExpand, List<Product> products, List<long> orderDetailExpandIds, List<OrderDetail> orderDetailList, Enum.InvoiceIssuedType invoiceType, List<OrderInvoiceDetail> orderInvoiceDetailList)
        {
            List<InvoiceProjectModel> invoiceProjectModel = new List<InvoiceProjectModel>();
            foreach (var item in orderDetails)
            {
                var orderInvoiceDetail = orderInvoiceDetailList.FirstOrDefault(x => x.OrderDetailID == item.ID);
                if (orderInvoiceDetail != null)
                {
                    GetInvoiceProjectModelItem(orderDetailExpand, products, orderDetailExpandIds, orderDetailList, invoiceType, invoiceProjectModel, item, orderInvoiceDetail);
                    continue;
                }
                var productExpand = productExpands.FirstOrDefault(x => x.ProductId == item.ProductID);
                if (productExpand == null) { continue; }
                int quantity = item.Quantity - item.BackQuantity;
                if (quantity == 0) { continue; }
                if (item.SubTotalPrice2 == 0) { continue; }
                decimal salePrice = Math.Floor(Convert.ToDecimal(item.SubTotalPrice2) * 100 / quantity) / 100;
                long ProductSpecCode = 0;
                if (string.IsNullOrWhiteSpace(productExpand.TaxProductCode))
                {
                    long.TryParse(item.ProductSpecCode, out ProductSpecCode);
                }
                else
                {
                    long.TryParse(productExpand.TaxProductCode, out ProductSpecCode);
                }
                decimal tax = invoiceType == Enum.InvoiceIssuedType.VATInvoice ? productExpand.VATTax : productExpand.Tax;
                invoiceProjectModel.Add(new InvoiceProjectModel
                {
                    dj = (double)salePrice,
                    dw = products.FirstOrDefault(x => x.ID == item.ProductID)?.Unit ?? "",
                    flbm = productExpand.TaxCategoryCode,
                    ggxh = item.PropertyValueNames,
                    je = (double)(Convert.ToDecimal(item.SubTotalPrice2) * 100),
                    se = (double)(tax * Convert.ToDecimal(item.SubTotalPrice2)),
                    sl = quantity,
                    slv = (double)tax / 100,
                    spbm = ProductSpecCode,
                    spmc = item.ProductName,
                });
                orderDetailList.Add(item);
                var expandId = SaveOrderDetailExpand(item, productExpand, ProductSpecCode, orderDetailExpand);
                orderDetailExpandIds.Add(expandId);
            }
            return invoiceProjectModel;
        }

        private void GetInvoiceProjectModelItem(List<OrderDetailExpand> orderDetailExpand, List<Product> products, List<long> orderDetailExpandIds, List<OrderDetail> orderDetailList, InvoiceIssuedType invoiceType, List<InvoiceProjectModel> invoiceProjectModel, OrderDetail item, OrderInvoiceDetail orderInvoiceDetail)
        {
            int quantity = item.Quantity - item.BackQuantity;
            if (quantity == 0) { return; }
            if (item.SubTotalPrice2 == 0) { return; }
            if (string.IsNullOrWhiteSpace(orderInvoiceDetail.TaxCategoryCode) || orderInvoiceDetail.BanTax)
            {
                return;
            }
            decimal salePrice = Math.Floor(Convert.ToDecimal(item.SubTotalPrice2) * 100 / quantity) / 100;
            long ProductSpecCode = 0;
            if (string.IsNullOrWhiteSpace(orderInvoiceDetail.TaxProductCode))
            {
                long.TryParse(item.ProductSpecCode, out ProductSpecCode);
            }
            else
            {
                long.TryParse(orderInvoiceDetail.TaxProductCode, out ProductSpecCode);
            }
            decimal tax = invoiceType == Enum.InvoiceIssuedType.VATInvoice ? orderInvoiceDetail.VATTax : orderInvoiceDetail.Tax;
            invoiceProjectModel.Add(new InvoiceProjectModel
            {
                dj = (double)salePrice,
                dw = products.FirstOrDefault(x => x.ID == item.ProductID)?.Unit ?? "",
                flbm = orderInvoiceDetail.TaxCategoryCode,
                ggxh = item.PropertyValueNames,
                je = (double)(Convert.ToDecimal(item.SubTotalPrice2) * 100),
                se = (double)(tax * Convert.ToDecimal(item.SubTotalPrice2)),
                sl = quantity,
                slv = (double)tax / 100,
                spbm = ProductSpecCode,
                spmc = item.ProductName,
            });
            orderDetailList.Add(item);
            var expandId = SaveOrderDetailExpand(item, orderInvoiceDetail, ProductSpecCode, orderDetailExpand);
            orderDetailExpandIds.Add(expandId);
        }

        private long SaveOrderDetailExpand(OrderDetail item, OrderInvoiceDetail orderInvoiceDetail, long productSpecCode, List<OrderDetailExpand> orderDetailExpand)
        {
            var expand = orderDetailExpand.FirstOrDefault(x => x.OrderDetailID == item.ID);
            var quantity = item.Quantity - item.BackQuantity;
            if (expand == null)
            {
                expand = new OrderDetailExpand();
                expand.ChannelType = Enum.ChannelTypeEnum.None;
                expand.OrderDetailID = item.ID;
                expand.OrderID = item.OrderID;
                expand.Tax = (double)orderInvoiceDetail.Tax;
                expand.TaxAmount = item.SubTotalPrice2;
                expand.TaxQuantity = quantity;
                expand.TaxProductCode = productSpecCode;
                expand.TaxCategoryCode = orderInvoiceDetail.TaxCategoryCode;
                orderDetailExpandRep.Insert(expand);
            }
            else
            {

                orderDetailExpandRep.UpdateOne(x => x.OrderDetailID == item.ID, x => x.Set(t => t.Tax, (double)orderInvoiceDetail.Tax)
                 .Set(t => t.TaxAmount, item.SubTotalPrice2).Set(t => t.TaxProductCode, productSpecCode)
                 .Set(t => t.TaxQuantity, quantity)
                 .Set(t => t.TaxCategoryCode, orderInvoiceDetail.TaxCategoryCode).Set(t => t.UpdateTime, DateTime.Now));

            }
            return expand.ID;
        }

        /// <summary>
        /// 保存订单税率相关
        /// </summary>
        /// <param name="item"></param>
        /// <param name="productExpand"></param>
        /// <param name="productSpecCode"></param>
        /// <param name="orderDetailExpand"></param>
        private long SaveOrderDetailExpand(OrderDetail item, ProductExpand productExpand, long productSpecCode, List<OrderDetailExpand> orderDetailExpand)
        {
            var expand = orderDetailExpand.FirstOrDefault(x => x.OrderDetailID == item.ID);
            var quantity = item.Quantity - item.BackQuantity;
            if (expand == null)
            {
                expand = new OrderDetailExpand();
                expand.ChannelType = Enum.ChannelTypeEnum.None;
                expand.OrderDetailID = item.ID;
                expand.OrderID = item.OrderID;
                expand.Tax = (double)productExpand.Tax;
                expand.TaxAmount = item.SubTotalPrice2;
                expand.TaxQuantity = quantity;
                expand.TaxProductCode = productSpecCode;
                expand.TaxCategoryCode = productExpand.TaxCategoryCode;
                orderDetailExpandRep.Insert(expand);
            }
            else
            {

                orderDetailExpandRep.UpdateOne(x => x.OrderDetailID == item.ID, x => x.Set(t => t.Tax, (double)productExpand.Tax)
                 .Set(t => t.TaxAmount, item.SubTotalPrice2).Set(t => t.TaxProductCode, productSpecCode)
                 .Set(t => t.TaxQuantity, quantity)
                 .Set(t => t.TaxCategoryCode, productExpand.TaxCategoryCode).Set(t => t.UpdateTime, DateTime.Now));

            }
            return expand.ID;
        }

        /// <summary>
        /// 订单正在退款的情况下 往后延迟一天执行
        /// </summary>
        /// <param name="taskId"></param>
        /// <param name="executeTime"></param>
        /// <param name="msg"></param>
        private void UpdateExecuteTime(long taskId, DateTime executeTime, string msg)
        {
            invoiceTaskRep.UpdateOne(x => x.ID == taskId, x => x.Set(t => t.ExecuteTime, executeTime)
              .Set(t => t.Msg, msg).Set(t => t.UpdateTime, DateTime.Now));
        }

        /// <summary>
        /// 任务结束
        /// </summary>
        /// <param name="taskId"></param>
        /// <param name="isOk"></param>
        /// <param name="msg"></param>
        private void FinishTask(long taskId, bool isFinish, string msg, int executeCount = 1, DateTime? _executeTime = null)
        {
            var status = isFinish ? Status.Deleted : Status.Normal;
            if (!isFinish)
            {
                var executeTime = _executeTime.HasValue ? _executeTime.Value : DateTime.Now.AddMinutes(10);
                invoiceTaskRep.UpdateOne(x => x.ID == taskId, x => x.Set(t => t.Status, status)
               .Set(t => t.Msg, msg).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.ExecuteTime, executeTime).Inc(t => t.ExecuteCount, executeCount));
                return;
            }
            invoiceTaskRep.UpdateOne(x => x.ID == taskId, x => x.Set(t => t.Status, status)
             .Set(t => t.Msg, msg).Set(t => t.UpdateTime, DateTime.Now).Inc(t => t.ExecuteCount, executeCount));
        }

        /// <summary>
        /// 保存开发票单号
        /// </summary>
        /// <param name="taskId"></param>
        /// <param name="invoiceOrderNo"></param>
        private void updateInvoiceNo(long taskId, string invoiceOrderNo, string orderNo)
        {
            invoiceTaskRep.UpdateOne(x => x.ID == taskId, x => x.Set(t => t.InvoiceNo, invoiceOrderNo)
                .Set(t => t.BusinessNo, orderNo)
                .Set(t => t.UpdateTime, DateTime.Now));
        }
    }
}
