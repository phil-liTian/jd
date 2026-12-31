using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.Curve;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Custom;
using ShoppingMall.Task.Repository.Custom.Curve;
using ShoppingMall.Web.Util.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Custom.ProductSale
{
    /// <summary>
    /// 寄送数据统计
    /// </summary>
    public class SendStatsService : IStatsBase
    {
        #region GetInstance
        private static Lazy<SendStatsService> _instance = new Lazy<SendStatsService>(() => new SendStatsService());
        public static SendStatsService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        CellarDeliveryDetailRepository cellarDeliveryDetailRep => MongoDB.Repository.RepositoryContainer.Resolve<CellarDeliveryDetailRepository>();
        CustomOrderDetailRepository customOrderDetailRep => MongoDB.Repository.RepositoryContainer.Resolve<CustomOrderDetailRepository>();


        OrderBatchRecordRepository orderBatchRecordRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderBatchRecordRepository>();
        #endregion

        public void StatsProductSale(ProductSaleTask task)
        {
            var dateStr = task.CreateTime.ToString("yyyyMMdd");
            OrderBatchRecord batchRecod = null;
            CustomOrderDetail customOrderDetail = null;
            var detail = cellarDeliveryDetailRep.Get(x => x.ID == task.TargetID);
            customOrderDetail = customOrderDetailRep.Get(x => x.ID == detail.COrderDetailID);
            task.SkuID = customOrderDetail.PropertyValueIds;
            batchRecod = orderBatchRecordRep.Get(x => x.COrderDetailID == detail.COrderDetailID && x.SkuID == task.SkuID && x.Status == Mallcoo.Lib.Enum.Status.Normal, sortExp: x => x.Batch, sortType: MongoDB.Repository.SortType.Descending);
            if (batchRecod == null) {
                throw new Exception("未查到下单是批次记录");
            }
            var barCode = BatchHelper.GetBatch(customOrderDetail.ProductSpecCode, batchRecod.Batch);
            var productSaleDetail = new ProductSaleDetail(task.MallID, task.ShopID, task.ProductID, task.TargetID, task.Type, 3, task.SkuID, barCode, dateStr);
            
            productSaleDetail.Batch = batchRecod.Batch;
            using (UnitOfWork work = new UnitOfWork())
            {
                work.ProductSaleDetailRep.Insert(productSaleDetail);
                ProductSaleDaily productSaleDaily = work.ProductSaleDailyRep.Get(x => x.SkuID == task.SkuID && x.Batch == productSaleDetail.Batch && x.DateStr == dateStr);
                if (productSaleDaily == null)
                {
                    productSaleDaily = new ProductSaleDaily(task.MallID, task.ShopID, task.ProductID, task.SkuID, productSaleDetail.Batch, dateStr);
                    productSaleDaily.DepositQty = -1;
                    work.ProductSaleDailyRep.Insert(productSaleDaily);
                }
                else
                {
                    work.ProductSaleDailyRep.UpdateQty(work, task.SkuID, productSaleDetail.Batch, dateStr, 1, 0);
                }

                ProductSaleTotal productSaleTotal = work.ProductSaleTotalRep.Get(x => x.SkuID == task.SkuID && x.Batch == productSaleDetail.Batch);
                if (productSaleTotal == null)
                {
                    productSaleTotal = new ProductSaleTotal(task.MallID, task.ShopID, task.ProductID, task.SkuID, productSaleDetail.Batch);
                    work.ProductSaleTotalRep.Insert(productSaleTotal);
                }
                else
                {
                    work.ProductSaleTotalRep.UpdateQty(work, task.SkuID, productSaleDetail.Batch, 1, 0);
                }
                work.Save();
            }
            orderBatchRecordRep.UpdateOne(x => x.ID == batchRecod.ID, x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now));
        }
    }
}
