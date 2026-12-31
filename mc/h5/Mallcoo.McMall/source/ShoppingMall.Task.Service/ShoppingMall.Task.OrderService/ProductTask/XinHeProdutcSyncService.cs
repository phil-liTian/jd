using Mallcoo.Lib.Enum;
using Mc.HF.ContractModels;
using ShoppingMall.Entity;
using ShoppingMall.General.Kuaidi100.SDK.Request;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ProductTask
{
    /// <summary>
    /// 新河商品信息同步任务
    /// </summary>
    public class XinHeProdutcSyncService
    {
        #region GetInstance
        private static Lazy<XinHeProdutcSyncService> _instance = new Lazy<XinHeProdutcSyncService>(() => new XinHeProdutcSyncService());
        public static XinHeProdutcSyncService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        private static XinHeProdutcSyncTaskRepository xinHeProdutcSyncTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<XinHeProdutcSyncTaskRepository>();

        private static SeckillRepository seckillRep => MongoDB.Repository.RepositoryContainer.Resolve<SeckillRepository>();

        private static GroupActivityRepository groupActivityRep => MongoDB.Repository.RepositoryContainer.Resolve<GroupActivityRepository>();

        private static GroupItemsRepository groupItemsRep => MongoDB.Repository.RepositoryContainer.Resolve<GroupItemsRepository>();
        #endregion

        private int limit = 5;
        private int maxExecuteCount = 5;

        public JobResponse<string> Job()
        {

            var tasks = xinHeProdutcSyncTaskRep.GetList(limit, maxExecuteCount);
            if (tasks.Count == 0)
            {
                return JobResponse<string>.Ok("暂无任务数据");
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                foreach (var task in tasks)
                {
                    UpdateProductInfo(work, task);
                }
            }

            return JobResponse<string>.Ok($"执行成功，共执行{tasks.Count}条任务");

        }
        /// <summary>
        /// 更新商品信息
        /// </summary>
        /// <param name="work"></param>
        /// <param name="task"></param>
        private void UpdateProductInfoBak(UnitOfWork work, XinHeProdutcSyncTask task)
        {
            var productSpec = work.ProductSpec.Get(x => x.MallID == task.MallID && x.Code == task.SkuCode && x.Status == Status.Normal);
            if (productSpec == null)
            {
                xinHeProdutcSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, task.ExecuteTime, "未查询到指定SKU");
                return;
            }
            var product = work.ProductRep.Get(x => x.ID == productSpec.ProductID && x.Status == Status.Normal);
            if (product == null)
            {
                xinHeProdutcSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, task.ExecuteTime, "商品信息有误，无需同步");
                return;
            }
            var productExpenses = work.ProductSpecExpenses.Get(x => x.ProductSpecID == productSpec.ID && x.Status == Status.Normal);
            if (productExpenses == null)
            {
                xinHeProdutcSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, task.ExecuteTime, "价格信息有误，无需同步");
                return;
            }
            product.Name = task.ProductName;
            product.UpdateTime = DateTime.Now;
            product.Updator = "信息变更通知";
            product.UpdatorID = 0;
            productExpenses.CostPrice = task.SkuCostPrice;
            productExpenses.SumPrice = task.SkuSumPrice;
            productExpenses.Price = task.SkuSumPrice;
            productExpenses.Points = 0;
            productExpenses.UpdateTime = DateTime.Now;
            productExpenses.Updator = "信息变更通知";
            productExpenses.UpdatorID = 0;
            productSpec.StoreCount = task.SkuStoreCount;
            productSpec.UpdateTime = DateTime.Now;
            productSpec.Updator = "信息变更通知";
            productSpec.UpdatorID = 0;
            var stockLIst = work.ProductSpec.GetList(x => x.MallID == task.MallID && x.ID != productSpec.ID && x.ProductID == product.ID && x.Status == Status.Normal).Select(x => x.StoreCount).ToList();
            product.StoreCount = task.SkuStoreCount + stockLIst.Sum();
            try
            {
                work.ProductSpec.Update(productSpec);
                work.ProductRep.Update(product);
                work.ProductSpecExpenses.Update(productExpenses);
                work.Save();
                xinHeProdutcSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, "更新成功");
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError($"新河商品信息同步任务失败，taskId-{task.ID}", ex);
                xinHeProdutcSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.WaitExecute, task.ExecuteTime, "同步失败:" + ex.Message);
                return;
            }
        }

        /// <summary>
        /// 更新商品信息
        /// </summary>
        /// <param name="work"></param>
        /// <param name="task"></param>
        private void UpdateProductInfo(UnitOfWork work, XinHeProdutcSyncTask task)
        {
            var productSpecs = work.ProductSpec.GetList(x => x.MallID == task.MallID && x.Code == task.SkuCode && x.Status != Status.Deleted).ToList();
            if (productSpecs.Count == 0)
            {
                xinHeProdutcSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, task.ExecuteTime, "未查询到指定SKU");
                return;
            }
            var productIds = productSpecs.Select(x => x.ProductID).ToList();
            var products = work.ProductRep.GetList(x => productIds.Contains(x.ID) && x.Status != Status.Deleted).ToList();
            if (products.Count == 0)
            {
                xinHeProdutcSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, task.ExecuteTime, "商品信息有误，无需同步");
                return;
            }
            var productSepcIds = productSpecs.Select(x => x.ID).ToList();
            var productExpenses = work.ProductSpecExpenses.GetList(x => productSepcIds.Contains(x.ProductSpecID) && x.Status != Status.Deleted).ToList();
            if (productExpenses.Count == 0)
            {
                xinHeProdutcSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, task.ExecuteTime, "价格信息有误，无需同步");
                return;
            }
            bool isError = false;
            string errorMsg = "";
            var specIds = productSpecs.Select(x => x.ID).ToList();
            var putInProducts = work.PutInProductRep.GetList(x => specIds.Contains(x.SkuID) && x.MallID == task.MallID && x.Status == Status.Normal && x.StoreOverCount > 0).ToList();
            foreach (var productSpec in productSpecs)
            {
                var product = products.FirstOrDefault(x => x.ID == productSpec.ProductID);
                if (product == null) { continue; }

                var productExpense = productExpenses.FirstOrDefault(x => x.ProductSpecID == productSpec.ID);
                if (productExpense == null) { continue; }
                //先更新秒杀、拼团库存
                var temp_PutIns = putInProducts.Where(x => x.SkuID == productSpec.ID).OrderBy(x => x.PutType).ThenBy(x => x.ID).ToList();
                try
                {
                    long storeCount = task.SkuStoreCount;
                    foreach (var putIn in temp_PutIns)
                    {
                        if (storeCount >= putIn.StoreOverCount)
                        {
                            storeCount -= putIn.StoreOverCount;
                        }
                        else
                        {
                            var reduceStore = putIn.StoreOverCount - storeCount;
                            storeCount = 0;
                            if (reduceStore >= putIn.StoreOverCount)
                            {
                                work.PutInProductRep.ResetStock(work, putIn.ID, putIn.MallID, "信息变更通知", 0);
                                continue;
                            }
                            bool isSuccess = work.PutInProductRep.UpdStock(work, putIn.ID, putIn.MallID, reduceStore, "信息变更通知", 0);
                            if (!isSuccess)
                            {
                                throw new Exception("更新活动库存失败");
                            }
                        }
                    }
                    bool updPrice = task.SkuSumPrice != productExpense.SumPrice || task.SkuCostPrice != productExpense.CostPrice;
                    if (updPrice)
                    {
                        work.ProductSpecExpenses.UpdatePrice(work, productExpense.ID, task.SkuSumPrice, task.SkuCostPrice, productExpense.MarketPrice, "信息变更通知", 0);
                    }
                    work.ProductSpec.UpdateStock(work, productSpec.ID, storeCount, "信息变更通知", 0);

                    work.ProductRep.UpdateNameAndStock(work, product.ID, task.ProductName, "信息变更通知", 0);
                    if (productSpec.IsDefault && updPrice)
                    {
                        work.ProductRep.UpdatePrice(work, product.ID, task.SkuSumPrice, productExpense.MarketPrice, "信息变更通知", 0);
                    }

                    work.Save();
                }
                catch (Exception ex)
                {
                    Loger.GetInstance.LogError($"新河商品信息同步任务失败，taskId-{task.ID}", ex);
                    isError = true;
                    errorMsg = ex.Message;
                }
            }
            if (isError)
            {
                xinHeProdutcSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.WaitExecute, task.ExecuteTime, "同步失败:" + errorMsg);
            }
            else
            {
                xinHeProdutcSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, "更新成功");
            }
        }
    }
}
