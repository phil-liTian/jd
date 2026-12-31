using Mc.HF.ContractModels;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using ShoppingMall.Entity.Custom.Curve;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Task.OrderService.Custom.ProductSale;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Custom;
using ShoppingMall.Task.Repository.Custom.Curve;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Custom
{
    /// <summary>
    /// 交易曲线图相关任务
    /// </summary>
    public class CurveService
    {
        #region GetInstance
        private static Lazy<CurveService> _instance = new Lazy<CurveService>(() => new CurveService());
        public static CurveService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion


        #region 仓储

        /// <summary>
        /// 商品码生成记录
        /// </summary>        
        CustomBarCodeRecordRepository customBarCodeRecordRep => MongoDB.Repository.RepositoryContainer.Resolve<CustomBarCodeRecordRepository>();

        /// <summary>
        /// 每日商品价格统计任务
        /// </summary>
        SkuPriceRecordTaskRepository skuPriceRecordTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<SkuPriceRecordTaskRepository>();

        /// <summary>
        /// 商品销量数据统计
        /// </summary>
        ProductSaleTaskRepository productSaleTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<ProductSaleTaskRepository>();


        #endregion

        /// <summary>
        /// 商品价格统计任务
        /// </summary>
        /// <returns></returns>
        public JobResponse SkuPriceRecordTask()
        {
            var res = new JobResponse();
            var taskList = skuPriceRecordTaskRep.GetList();
            List<CustomProductBatch> batchList = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                batchList = work.CustomProductBatchRep.GetList(x => !x.IsDelete).ToList();
            }
            List<SkuPriceRecordTask> newTasks = SaveTask(batchList);
            taskList.AddRange(newTasks);
            taskList = taskList.Where((x, i) => taskList.FindIndex(z => z.UniqueID == x.UniqueID) == i).ToList();
            var appID = WebConfig.TSPAppID;
            var request = new List<StagingRequestInt64>();
            foreach (var task in taskList)
            {
                long mallID = task.MallID;
                long clientDataID = task.ID;
                request.Add(new StagingRequestInt64()
                {
                    AppID = appID,
                    Data = clientDataID,
                    MallID = mallID,
                    RouteUrl = "/Stats/Daily/SkuPrice",
                    Suffix = "statsprice",
                    TraceID = Loger.GetInstance.GetTraceId(),
                });
            }
            var result = StagingServiceFactory.Instance.SendBatch(request);
            if (!result.IsSuccess)
            {
                res.Code = -1;
                res.Message = $"执行错误";
            }
            return res;
        }

        /// <summary>
        /// 保存新的任务
        /// </summary>
        /// <param name="records"></param>
        /// <returns></returns>
        private List<SkuPriceRecordTask> SaveTask(List<CustomProductBatch> records)
        {
            var list = new List<SkuPriceRecordTask>();
            foreach (var item in records)
            {
                try
                {
                    var task = new SkuPriceRecordTask(item.MallID, item.ShopID, item.ProductID, item.SkuID, item.Batch);
                    task.UniqueID = $"{item.Batch}_{item.SkuID}";
                    skuPriceRecordTaskRep.Insert(task);
                    list.Add(task);
                }
                catch (Exception ex)
                {


                }
            }
            return list;
        }


        /// <summary>
        /// 保存每日sku价格记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="taskId"></param>
        /// <returns></returns>
        public JobResponse SetSkuPriceDaily(long mallId, long taskId)
        {
            var result = new JobResponse();
            var now = DateTime.Now.AddDays(-1);
            var task = skuPriceRecordTaskRep.Get(x => x.MallID == mallId && x.ID == taskId);
            if (task == null)
            {
                result.Code = -1;
                result.Message = "未查找到指定任务";
                return result;
            }
            string dateStr = now.ToString("yyyyMMdd");
            var entity = new SkuPriceDaily(task.MallID, task.ShopID, task.ProductID, task.SkuID, task.Batch, dateStr);
            entity.CreateTime = DateTime.Now.AddDays(-1);
            using (UnitOfWork work = new UnitOfWork())
            {
                bool batchOver = CheckBatchOver(work, task);
                var productSpec = work.ProductSpec.Get(x => x.MallID == task.MallID && x.PropertyValueIds == task.SkuID && x.ProductID == task.ProductID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                if (productSpec == null)
                {
                    result.Code = -1;
                    result.Message = "未查找到指定Sku价格";
                    return result;
                }
                var productExpense = work.ProductSpecExpenses.Get(x => x.ProductSpecID == productSpec.ID);
                if (productExpense == null)
                {
                    result.Code = -1;
                    result.Message = "未查找到指定Sku价格";
                    return result;
                }
                var detail = work.SkuPriceDailyRep.Get(x => x.SkuID == task.SkuID && x.Batch == task.Batch && x.DateStr == dateStr);
                if (detail != null)
                {
                    return result;
                }
                entity.SalePrice = productExpense.SumPrice;
                //查找昨日销量数据
                var productSaleDaily = work.ProductSaleDailyRep.Get(x => x.MallID == task.MallID && x.DateStr == dateStr && x.ProductID == task.ProductID && x.SkuID == task.SkuID && x.Batch == task.Batch) ?? new ProductSaleDaily();
                string dateStr1 = now.AddDays(-1).ToString("yyyyMMdd");
                //查找前日sku价格数据
                var skuPriceDaily = work.SkuPriceDailyRep.Get(x => x.MallID == task.MallID && x.DateStr == dateStr1 && x.ProductID == task.ProductID && x.SkuID == task.SkuID && x.Batch == task.Batch) ?? new SkuPriceDaily();
                entity.SaleQty = productSaleDaily.SaleQty + skuPriceDaily.SaleQty;
                entity.DepositQty = productSaleDaily.DepositQty + skuPriceDaily.DepositQty;
                entity.DepositRate = entity.SaleQty == 0 ? 0 : Math.Floor(Convert.ToDecimal(entity.DepositQty * 10000 / entity.SaleQty)) / 100;
                //若批次（酒体级别）的总库存已销售完 则按照公式计算，否则按照销售价来----20221102
                if (batchOver)
                {
                    entity.GuidePrice = entity.SalePrice * (1M + 1.5M * (1M - entity.DepositRate / 100M));
                }
                else
                {
                    entity.GuidePrice = entity.SalePrice;
                }
                work.SkuPriceDailyRep.Insert(entity);
                work.Save();
            }
            return result;
        }

        /// <summary>
        /// 检查对应批次的库存是否销售完
        /// </summary>
        /// <param name="work"></param>
        /// <param name="task"></param>
        /// <returns></returns>
        private bool CheckBatchOver(UnitOfWork work, SkuPriceRecordTask task)
        {
            long.TryParse(task.SkuID.Split(',')[0], out long wineBodyId);
            var productBatchCount = work.CustomProductBatchRep.Count(x => x.MallID == task.MallID && x.ShopID == task.ShopID && x.Batch == task.Batch && x.WineBodyID == wineBodyId &&x.SaleOver);
            if (productBatchCount>0)
            {
                return true;
            }
            var productBatchQuery = work.CustomProductBatchRep.GetList(x => x.MallID == task.MallID && x.ShopID == task.ShopID && x.Batch == task.Batch && x.WineBodyID == wineBodyId &&x.Total>0);
           
            var productBatchTotal = productBatchQuery.Sum(x => (long?)x.Total)??0;
            //若该批次无创建批次库存，则判定为未销售完，等待创建批次销量
            if (productBatchTotal == 0)
            {
                return false;
            }
            var skuids = productBatchQuery.Select(x => x.SkuID).ToList();
            var productSaleTotal = work.ProductSaleTotalRep.GetList(x => x.MallID == task.MallID && x.ShopID == task.ShopID && skuids.Contains(x.SkuID)&& x.Batch == task.Batch && x.WineBodyID == wineBodyId).Sum(x => (int?)x.SaleQty)??0;
            bool isOver = productBatchTotal <= productSaleTotal;
            if (isOver) {
                work.CustomProductBatchRep.UpdateSaleOver(work,task.MallID, task.Batch, wineBodyId);
                work.Save();
            }
            return isOver;
        }


        /// <summary>
        /// 统计商品销量
        /// </summary>
        /// <returns></returns>
        public void StatsProductSale()
        {
            var tasks = productSaleTaskRep.GetList(50);
            using (UnitOfWork work = new UnitOfWork())
            {
                foreach (var item in tasks)
                {
                    var service = StatsFactory.GetService(item.Type);
                    if (service == null)
                    {
                        productSaleTaskRep.UpdateTask(item.ID, 3, "数据类型不正确");
                        continue;
                    }
                    try
                    {
                        service.StatsProductSale(item);
                        productSaleTaskRep.UpdateTask(item.ID, 2, "");
                    }
                    catch (Exception ex)
                    {
                        productSaleTaskRep.UpdateTask(item.ID, 3, ex.Message);
                    }
                }

            }

        }
    }
}
