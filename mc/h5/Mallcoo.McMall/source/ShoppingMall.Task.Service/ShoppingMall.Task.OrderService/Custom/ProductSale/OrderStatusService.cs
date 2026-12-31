using MySql.Data.MySqlClient;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.Curve;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Custom;
using ShoppingMall.Task.Repository.Custom.Curve;
using ShoppingMall.Web.Util.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace ShoppingMall.Task.OrderService.Custom.ProductSale
{
    /// <summary>
    /// 下单商品数据统计
    /// </summary>
    public class OrderStatusService : IStatsBase
    {
        #region GetInstance
        private static Lazy<OrderStatusService> _instance = new Lazy<OrderStatusService>(() => new OrderStatusService());
        public static OrderStatusService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion


        #region 仓储
        CustomOrderRepository customOrderRep => MongoDB.Repository.RepositoryContainer.Resolve<CustomOrderRepository>();
        CustomOrderDetailRepository customOrderDetailRep => MongoDB.Repository.RepositoryContainer.Resolve<CustomOrderDetailRepository>();
        OrderBatchRecordRepository orderBatchRecordRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderBatchRecordRepository>();
        #endregion

        public void StatsProductSale(ProductSaleTask task)
        {
            var dateStr = task.CreateTime.ToString("yyyyMMdd");
            var orderDetail = customOrderDetailRep.Get(x => x.ID == task.TargetID);
            var order = customOrderRep.Get(x => x.ID == orderDetail.COrderID);
            if (string.IsNullOrWhiteSpace(task.SkuID))
            {
                task.SkuID = orderDetail.PropertyValueIds;
            }
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                using (EFContext context = new EFContext())
                {
                    var batch = GetBarCode(context, task, order.ActType == ActTypeEnum.Creation);
                    var barCode = BatchHelper.GetBatch(orderDetail.ProductSpecCode, batch);
                    var productSaleDetail = new ProductSaleDetail(task.MallID, task.ShopID, task.ProductID, task.TargetID, task.Type, order.DeliverType == CDeliverTypeEnum.Deposit ? 2 : 1, task.SkuID, barCode, dateStr);

                    productSaleDetail.Batch = batch;
                    context.ProductSaleDetail.Add(productSaleDetail);
                    ProductSaleDaily productSaleDaily = context.ProductSaleDaily.FirstOrDefault(x => x.SkuID == task.SkuID && x.Batch == productSaleDetail.Batch && x.DateStr == dateStr);
                    if (productSaleDaily == null)
                    {
                        productSaleDaily = new ProductSaleDaily(task.MallID, task.ShopID, task.ProductID, task.SkuID, productSaleDetail.Batch, dateStr);
                        productSaleDaily.SaleQty = 1;
                        productSaleDaily.DepositQty = order.DeliverType == CDeliverTypeEnum.Deposit ? 1 : 0;
                        context.ProductSaleDaily.Add(productSaleDaily);
                        context.SaveChanges();
                    }
                    else
                    {
                        var count = UpdateQtyForSaleDaily(context, task.SkuID, productSaleDetail.Batch, dateStr, order.DeliverType == CDeliverTypeEnum.Deposit ? -1 : 0, -1);
                        if (count < 1)
                        {
                            throw new Exception("更新UpdateQtyForSaleDaily失败");
                        }
                    }

                    ProductSaleTotal productSaleTotal = context.ProductSaleTotal.FirstOrDefault(x => x.SkuID == task.SkuID && x.Batch == productSaleDetail.Batch);
                    if (productSaleTotal == null)
                    {
                        productSaleTotal = new ProductSaleTotal(task.MallID, task.ShopID, task.ProductID, task.SkuID, productSaleDetail.Batch);
                        productSaleTotal.SaleQty = 1;
                        productSaleTotal.DepositQty = order.DeliverType == CDeliverTypeEnum.Deposit ? 1 : 0;
                        context.ProductSaleTotal.Add(productSaleTotal);
                        context.SaveChanges();
                    }
                    else
                    {
                        var count = UpdateQtySaleTotal(context, task.SkuID, productSaleDetail.Batch, order.DeliverType == CDeliverTypeEnum.Deposit ? -1 : 0, -1);
                        if (count < 1)
                        {
                            throw new Exception("更新UpdateQtySaleTotal失败");
                        }
                    }

                    context.SaveChanges();
                    scope.Complete();
                    SaveOrderBatchRecord(orderDetail, batch);
                }
            }

          
        }

        private void SaveOrderBatchRecord(CustomOrderDetail orderDetail, string batch)
        {
            var orderBatchRecord = new OrderBatchRecord();

            orderBatchRecordRep.Insert(new OrderBatchRecord(orderDetail.MallID, orderDetail.COrderID, orderDetail.ID, orderDetail.PropertyValueIds,batch));
        }

        public int UpdateQtySaleTotal(EFContext context, string skuId, string batch, int d_qty, int s_qty)
        {
            string sqlStr = "update product_sale_total set deposit_qty=deposit_qty-@d_qty,sale_qty=sale_qty-@s_qty,update_time=@updateTime where sku_id=@skuId and batch=@batch";
            if (d_qty > 0)
            {
                sqlStr += " and deposit_qty>=@d_qty ";
            }
            if (s_qty > 0)
            {
                sqlStr += " and sale_qty>=@s_qty";
            }
            sqlStr += ";";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@d_qty",d_qty),
                new MySqlParameter("@s_qty",s_qty),
                new MySqlParameter("@skuId",skuId),
                new MySqlParameter("@batch",batch),
                new MySqlParameter("@updateTime",DateTime.Now) };
            return context.Database.ExecuteSqlCommand(sqlStr, parms);
        }

        public int UpdateQtyForSaleDaily(EFContext context, string skuId, string batch, string dateStr, int d_qty, int s_qty)
        {
            string sqlStr = "update product_sale_daily set deposit_qty=deposit_qty-@d_qty,sale_qty=sale_qty-@s_qty,update_time=@updateTime where sku_id=@skuId and batch=@batch and date_str=@dateStr; ";

            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@d_qty",d_qty),
                new MySqlParameter("@s_qty",s_qty),
                new MySqlParameter("@skuId",skuId),
                new MySqlParameter("@batch",batch),
                new MySqlParameter("@dateStr",dateStr),
                new MySqlParameter("@updateTime",DateTime.Now) };
            return context.Database.ExecuteSqlCommand(sqlStr, parms);
        }

        private string GetBarCode(EFContext context, ProductSaleTask task, bool isCreation)
        {
            var query = (from a in context.CustomProductBatch.AsNoTracking()
                         join b in context.ProductSaleTotal.AsNoTracking()
                                on new { a.SkuID, a.Batch } equals new { b.SkuID, b.Batch } into c
                         from d in c.DefaultIfEmpty()
                         where !a.IsDelete && a.ProductID == task.ProductID && a.SkuID == task.SkuID
                         group new { a, d } by new { a.SkuID, a.Batch } into gp
                         select new
                         {
                             Batch = gp.Key.Batch,
                             Total = gp.Sum(t => t.a.Total),
                             SaleQty = gp.Where(x => x.d != null).Count() == 0 ? 0 : gp.Where(x => x.d != null).Sum(t => t.d.SaleQty),
                         }).Where(t => t.Total > t.SaleQty).OrderBy(x => x.Batch).FirstOrDefault();
            if (query != null)
            {
                return query.Batch;
            }
            var customProductBatch = context.CustomProductBatch.Where(x => x.Total == 0 && !x.IsDelete && x.ProductID == task.ProductID && x.SkuID == task.SkuID).OrderBy(x => x.Batch).FirstOrDefault();
            if (customProductBatch != null)
            {
                return customProductBatch.Batch;
            }
            customProductBatch = context.CustomProductBatch.Where(x => !x.IsDelete && x.ProductID == task.ProductID && x.SkuID == task.SkuID).OrderByDescending(x => x.Batch).FirstOrDefault() ?? new CustomProductBatch();
            int.TryParse(customProductBatch.Batch, out int _bacth);
            if (!isCreation)
            {
                _bacth += 1;
            }
            string batchStr = _bacth.ToString("000");
            var productBatch = new CustomProductBatch(task.MallID, task.ShopID, task.ProductID, task.SkuID, 0, batchStr);
            long.TryParse(task.SkuID.Split(',')[0], out long wineBadyId);
            productBatch.WineBodyID = wineBadyId;
            context.CustomProductBatch.Add(productBatch);
            context.SaveChanges();
            return batchStr;
        }
    }
}
