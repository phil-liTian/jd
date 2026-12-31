using ShoppingMall.Entity.Custom.Curve;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Custom.ProductSale
{
    /// <summary>
    /// 售后数据
    /// </summary>
    public class RefundStatsService : IStatsBase
    {
        #region GetInstance
        private static Lazy<RefundStatsService> _instance = new Lazy<RefundStatsService>(() => new RefundStatsService());
        public static RefundStatsService GetInstance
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
        #endregion

        public void StatsProductSale(ProductSaleTask task)
        {

            return;
            var dateStr = task.CreateTime.ToString("yyyyMMdd");
            var orderDetail = customOrderDetailRep.Get(x => x.ID == task.TargetID);
            var order = customOrderRep.Get(x => x.ID == orderDetail.COrderID);
            if (string.IsNullOrWhiteSpace(task.SkuID)) { task.SkuID = orderDetail.PropertyValueIds; }
            var productSaleDetail = new ProductSaleDetail(task.MallID, task.ShopID, task.ProductID, task.TargetID, task.Type, order.DeliverType==CDeliverTypeEnum.Deposit?2:1, task.SkuID, task.BarCode, dateStr);
            if (string.IsNullOrEmpty(task.BarCode)) { return; }
            productSaleDetail.Batch = task.BarCode.Substring(0, task.BarCode.Length - 4);
            productSaleDetail.Batch = productSaleDetail.Batch.Substring(productSaleDetail.Batch.Length - 3, 3);
            using (UnitOfWork work = new UnitOfWork())
            {
                work.ProductSaleDetailRep.Insert(productSaleDetail);
                ProductSaleDaily productSaleDaily = work.ProductSaleDailyRep.Get(x => x.SkuID == task.SkuID && x.Batch == productSaleDetail.Batch && x.DateStr == dateStr);
                if (productSaleDaily == null)
                {
                    productSaleDaily = new ProductSaleDaily(task.MallID, task.ShopID, task.ProductID, task.SkuID, productSaleDetail.Batch, dateStr);
                    productSaleDaily.DepositQty = order.DeliverType == CDeliverTypeEnum.Deposit ? -1 : 0;
                    productSaleDaily.SaleQty = -1;
                    work.ProductSaleDailyRep.Insert(productSaleDaily);
                }
                else
                {
                    work.ProductSaleDailyRep.UpdateQty(work, task.SkuID, productSaleDetail.Batch, dateStr, order.DeliverType == CDeliverTypeEnum.Deposit ? 1 : 0, 1);
                }

                ProductSaleTotal productSaleTotal = work.ProductSaleTotalRep.Get(x => x.SkuID == task.SkuID && x.Batch == productSaleDetail.Batch);
                if (productSaleTotal == null)
                {
                    productSaleTotal = new ProductSaleTotal(task.MallID, task.ShopID, task.ProductID, task.SkuID, productSaleDetail.Batch);
                    work.ProductSaleTotalRep.Insert(productSaleTotal);
                }
                else
                {
                    work.ProductSaleTotalRep.UpdateQty(work, task.SkuID, productSaleDetail.Batch, order.DeliverType == CDeliverTypeEnum.Deposit ? 1 : 0, 1);
                }
                work.Save();
            }

        }
    }
}
