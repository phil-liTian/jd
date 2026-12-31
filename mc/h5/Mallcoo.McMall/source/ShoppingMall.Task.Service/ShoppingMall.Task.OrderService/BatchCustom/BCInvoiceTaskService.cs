using Mallcoo.Lib.Enum;
using Mc.HF.ContractModels;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel;
using Mc.InvoiceCenter.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Enum;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.AlarmCenter;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.BatchCustom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.BatchCustom
{
    /// <summary>
    /// 批量下单开票任务
    /// </summary>
    public class BCInvoiceTaskService
    {
        #region GetInstance
        private static Lazy<BCInvoiceTaskService> _instance = new Lazy<BCInvoiceTaskService>(() => new BCInvoiceTaskService());
        public static BCInvoiceTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        BCOrderInvoiceTaskRepository bCOrderInvoiceTaskRep => RepositoryContainer.Resolve<BCOrderInvoiceTaskRepository>();
        BCOrderInvoiceRepository bCOrderInvoiceRep => RepositoryContainer.Resolve<BCOrderInvoiceRepository>();
        BatchCustomDrpRepository batchCustomDrpRep => RepositoryContainer.Resolve<BatchCustomDrpRepository>();
        OrderTradeInvoiceCommonRepository orderTradeInvoiceRep => RepositoryContainer.Resolve<OrderTradeInvoiceCommonRepository>();
        ProductExpandRepository productExpandRep => RepositoryContainer.Resolve<ProductExpandRepository>();

        #endregion

       
        public async Task<JobResponse> Job()
        {
            var response = new JobResponse();
            var tasks = bCOrderInvoiceTaskRep.GetTasks(3, 7);
            if (tasks.Count == 0)
            {
                response.Message = "暂无可执行任务";
                return response;
            }
            using (EFContext context = new EFContext())
            {
                foreach (var task in tasks)
                {
                    var bCOrderInvoice = bCOrderInvoiceRep.Get(x => x.BCOrderTradeID == task.OrderTradeID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    if (bCOrderInvoice == null)
                    {
                        FinishTask(task.ID, false, "未查到bCOrderInvoice信息");
                        continue;
                    }
                    var order = context.BatchCustomOrder.FirstOrDefault(x => x.OrderTradeID == task.OrderTradeID);
                    if (order == null)
                    {
                        FinishTask(task.ID, true, "参数错误未查询到订单信息");
                        UpdateBCOrderInvoice(bCOrderInvoice.ID, InvoiceStatusEnum.None, "");
                        continue;
                    }
                    if (order.BCOrderStatus != BCOrderStatus.Completed && order.BCOrderStatus != BCOrderStatus.PartCompleted)
                    {
                        FinishTask(task.ID, false, "当前订单还未定制，稍后执行", DateTime.Now.AddMinutes(30), 0);
                        continue;
                    }
                    if (order.AllRefund)
                    {
                        FinishTask(task.ID, true, "订单已退款完成无法开票");
                        UpdateBCOrderInvoice(bCOrderInvoice.ID, InvoiceStatusEnum.None, "");
                        continue;
                    }
                    if (order.HasRefunding)
                    {
                        FinishTask(task.ID, false, "订单正在退款，稍后再执行", DateTime.Now.AddMinutes(30), 0);
                        continue;
                    }
                    var bcDrp = batchCustomDrpRep.Get(x => x.OrderTradeID == task.OrderTradeID && x.Type == 1);
                    if (bcDrp == null)
                    {
                        FinishTask(task.ID, true, "未查询到相关信息");
                        UpdateBCOrderInvoice(bCOrderInvoice.ID, InvoiceStatusEnum.None, "");
                        continue;
                    }

                    var items = bcDrp.Items?.Where(x => x.StockItemID == 0).ToList() ?? new List<BatchCustomDrpItem>();
                    if (items.Count == 0)
                    {
                        FinishTask(task.ID, true, "无可开票商品");
                        UpdateBCOrderInvoice(bCOrderInvoice.ID, InvoiceStatusEnum.None, "");
                        continue;
                    }
                    var orderdetailIds = items.Select(x => x.OrderDetailID).Distinct().ToList();
                    var orderDetails = context.BatchCustomOrderDetail.Where(x => x.BCOrderID == order.ID && orderdetailIds.Contains(x.ID)).ToList();
                    var productIds = orderDetails.Select(x => x.ProductID).Distinct().ToList();
                    var products = context.ProductDB.Where(x => productIds.Contains(x.ID)).ToList();
                    var orderTrade = context.OrderTrades.FirstOrDefault(x => x.ID == task.OrderTradeID);
                    var productExpands = productExpandRep.GetList(x => productIds.Contains(x.ProductId) && !x.BanTax && x.Tax > 0 && !string.IsNullOrEmpty(x.TaxCategoryCode));
                    if (productExpands.Count == 0)
                    {
                        FinishTask(task.ID, true, "商品未设置税号等信息，不可开发票");
                        UpdateBCOrderInvoice(bCOrderInvoice.ID, InvoiceStatusEnum.None, "");
                        continue;
                    }

                    var invoice = orderTradeInvoiceRep.GetOrderInvoice(order.OrderTradeID, order.ID);
                    if (invoice == null)
                    {
                        FinishTask(task.ID, true, "无开票信息");
                        continue;
                    }
                    if (invoice.InvoiceType == Enum.InvoiceIssuedType.VATInvoice)
                    {
                        FinishTask(task.ID, true, "暂不支持开增值税发票");

                        continue;
                    }
                    CreateInvoiceOrderResponse res = null;
                    ///若有开票单号标识已经预开票
                    if (string.IsNullOrWhiteSpace(task.InvoiceNo))
                    {
                        try
                        {
                            var tuple = await PreCreateInvoice(order, orderDetails, products, orderTrade, productExpands, items);
                            if (!tuple.Item2)
                            {
                                FinishTask(task.ID, true, "当前商品均不可开票");
                                UpdateBCOrderInvoice(bCOrderInvoice.ID, InvoiceStatusEnum.Fail, "");
                                continue;
                            }
                            res = tuple.Item1;
                        }
                        catch (Exception ex)
                        {
                            FinishTask(task.ID, false, ex.Message);
                            await AlarmService.GetInstance.ThirdOrderAlarm($"【批量定制开票】预开票接口失败：{order.BCOrderNo}-{ ex.Message}");
                            continue;
                        }
                        if (res.Code != 1)
                        {
                            FinishTask(task.ID, false, res.Message);
                            await AlarmService.GetInstance.ThirdOrderAlarm($"【批量定制开票】预开票接口失败：{order.BCOrderNo}-{ res.Message}");
                            continue;
                        }
                        task.InvoiceNo = res.Data.InvoiceOrderNo;

                        UpdateInvoiceNo(task.ID, res.Data.InvoiceOrderNo);
                    }
                    OpenInvoiceResponse result = null;
                    if (string.IsNullOrEmpty(task.InvoiceNo))
                    {
                        FinishTask(task.ID, false, "无开票订单号",DateTime.Now.AddMinutes(30));
                        continue;
                    }

                    try { result = await OpenInvoice(order, task, invoice); }
                    catch (Exception ex)
                    {
                        FinishTask(task.ID, false, ex.Message);
                        await AlarmService.GetInstance.ThirdOrderAlarm($"【开票】开票接口失败：{order.BCOrderNo}-{ ex.Message}");
                        continue;
                    }

                    if (result.Code != 1)
                    {
                        FinishTask(task.ID, false, result.Message);
                        await AlarmService.GetInstance.ThirdOrderAlarm($"【开票】开票接口失败：{order.BCOrderNo}-{ result.Message}");
                        continue;
                    }
                    UpdateBCOrderInvoice(bCOrderInvoice.ID, InvoiceStatusEnum.Success, task.InvoiceNo);
                    FinishTask(task.ID, true, "");

                }
            }

            return response;

        }

        private void UpdateBCOrderInvoice(long id, InvoiceStatusEnum invoiceStatus, string invoiceNo)
        {
            bCOrderInvoiceRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.InvoiceStatus, invoiceStatus).Set(t => t.InvoiceNo, invoiceNo).Set(t => t.UpdateTime, DateTime.Now));
        }

        private async Task<OpenInvoiceResponse> OpenInvoice(BatchCustomOrder order, BCOrderInvoiceTask task, OrderTradeInvoice invoice)
        {
            //安全协议
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            //证书问题
            ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;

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
            return await Mc.InvoiceCenter.Client.APIClient.GetInstance.OpenInvoiceAsync(new OpenInvoiceRequest
            {
                InvoiceOrderNo = task.InvoiceNo,
                InvoiceType = invoice.TitleType == Enum.InvoiceTitleType.Company ? 1 : 2,
                MallID = mallID,
                UID = order.UID,
                Purchaser = new TaxInfoModel
                {
                    Address = invoice.CompanyAddress,
                    BankAccount = invoice.BackAccount,
                    DepositBank = invoice.CompanyBank,
                    InvoiceTitle = invoice.Title,
                    Phone = invoice.CompanyMobile,
                    TaxPayerNo = invoice.TaxNO,
                    Remark = ""
                }
            });
        }

        private void UpdateInvoiceNo(long taskId, string invoiceOrderNo)
        {
            bCOrderInvoiceTaskRep.UpdateOne(x => x.ID == taskId, x => x.Set(t => t.InvoiceNo, invoiceOrderNo)
              .Set(t => t.UpdateTime, DateTime.Now));
        }

        private async Task<Tuple<CreateInvoiceOrderResponse, bool>> PreCreateInvoice(BatchCustomOrder order, List<BatchCustomOrderDetail> orderDetails, List<Product> products, OrderTrade orderTrade
            , List<ProductExpand> productExpands, List<BatchCustomDrpItem> items)
        {
            var businessOrderModel = new List<BusinessOrderModel>();
            List<InvoiceProjectModel> invoiceProjectModel = GetInvokeModel(order, orderDetails, productExpands, items, products);

            if (invoiceProjectModel.Count == 0)
            {
                return new Tuple<CreateInvoiceOrderResponse, bool>(new CreateInvoiceOrderResponse(), false);
            }
            businessOrderModel.Add(new BusinessOrderModel
            {
                OrderNo = order.BCOrderNo.Replace("bco", "inv"),
                PayNo = orderTrade?.PayOrderID ?? ""
            });
            //安全协议
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            //证书问题
            ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
            var mallID = order.MallID;
            BusinessType businessType = BusinessType.ECSelf;
            if (order.ShopID == WebConfig.VirtulShopID)
            {
                mallID = Convert.ToInt64(WebConfig.InvoiceMall);
                businessType = BusinessType.ECPL;
            }

            var request = new CreateInvoiceOrderRequest
            {
                BusinessOrderNo = order.BCOrderNo,
                Busnumber = "",
                BusinessType = businessType,
                InvoiceAmount = (int)(items.Sum(x => x.Amount) * 100),
                MallID = mallID,
                OrderNum = 1,
                OrderList = businessOrderModel,
                ProjectList = invoiceProjectModel,
                OrderTime = order.CreateTime,
                UID = order.UID,
                ExpireMinutes = 15,
            };
            var result = await Mc.InvoiceCenter.Client.APIClient.GetInstance.CreateInvoiceOrderAsync(request);

            return new Tuple<CreateInvoiceOrderResponse, bool>(result, true);
        }

        private List<InvoiceProjectModel> GetInvokeModel(BatchCustomOrder order, List<BatchCustomOrderDetail> orderDetails, List<ProductExpand> productExpands, List<BatchCustomDrpItem> items, List<Product> products)
        {
            List<InvoiceProjectModel> invoiceProjectModel = new List<InvoiceProjectModel>();
            var gpList = (from a in items
                          group a by a.RefSkuID into gp
                          select new
                          {
                              skuID = gp.Key,
                              orderDetailID = gp.FirstOrDefault().OrderDetailID,
                              amount = gp.Sum(x => x.Amount),
                              quantity = gp.Sum(x => x.Quantity)
                          }).ToList();
            foreach (var item in gpList)
            {
                var orderDetail = orderDetails.FirstOrDefault(x => x.ID == item.orderDetailID);
                var productExpand = productExpands.FirstOrDefault(x => x.ProductId == orderDetail.ProductID);
                long ProductSpecCode = 0;
                if (string.IsNullOrWhiteSpace(productExpand.TaxProductCode))
                {
                    long.TryParse(orderDetail.ProductSpecCode, out ProductSpecCode);
                }
                else
                {
                    long.TryParse(productExpand.TaxProductCode, out ProductSpecCode);
                }
                invoiceProjectModel.Add(new InvoiceProjectModel
                {
                    dj = (double)(item.amount / item.quantity),
                    dw = products.FirstOrDefault(x => x.ID == orderDetail.ProductID)?.Unit ?? "",
                    flbm = productExpand.TaxCategoryCode,
                    ggxh = orderDetail.PropertyValueNames,
                    je = (double)(item.amount * 100),
                    se = (double)(productExpand.Tax * item.amount),
                    sl = item.quantity,
                    slv = (double)productExpand.Tax / 100,
                    spbm = ProductSpecCode,
                    spmc = orderDetail.ProductName,
                });
            }
            return invoiceProjectModel;
        }

        private void FinishTask(long taskId, bool isFinish, string msg, DateTime? executeTime = null,int executeCount=1)
        {
            if (!executeTime.HasValue)
            {
                executeTime = DateTime.Now;
            }
            var status = isFinish ? Status.Deleted : Status.Normal;
            bCOrderInvoiceTaskRep.UpdateOne(x => x.ID == taskId, x => x.Set(t => t.Status, status)
            .Set(t => t.ExecuteTime, executeTime.Value)
             .Set(t => t.Msg, msg).Set(t => t.UpdateTime, DateTime.Now).Inc(t => t.ExecuteCount, executeCount));
        }
    }
}
