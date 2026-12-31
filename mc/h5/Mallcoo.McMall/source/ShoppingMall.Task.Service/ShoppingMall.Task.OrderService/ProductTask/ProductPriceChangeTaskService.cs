using Mc.HF.ContractModels;
using ShoppingMall.Entity;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ProductTask
{
    /// <summary>
    /// 公共库商品批量调价任务
    /// </summary>
    public class ProductPriceChangeTaskService
    {
        #region GetInstance
        private static Lazy<ProductPriceChangeTaskService> _instance = new Lazy<ProductPriceChangeTaskService>(() => new ProductPriceChangeTaskService());
        public static ProductPriceChangeTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        private PCLProductPriceChangeTaskRepository pCLProductPriceChangeTaskRep => RepositoryContainer.Resolve<PCLProductPriceChangeTaskRepository>();
        #endregion


        private int PageSize = 10;

        public JobResponse<string> Job()
        {

            var task = pCLProductPriceChangeTaskRep.GetOne();
            if (task == null)
            {
                return JobResponse<string>.Ok("暂无可执行任务");
            }

            using (UnitOfWork work = new UnitOfWork())
            {
                //1、获取公共库商品
                var productList = work.ProductRep.GetList(x => x.ChannelID == task.ChannelID && x.MallID == 0 && x.Status != Mallcoo.Lib.Enum.Status.Deleted).OrderBy(x => x.ID).Skip((task.PageIndex - 1) * PageSize).Take(PageSize).ToList();
                if (productList.Count == 0)
                {
                    pCLProductPriceChangeTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.ExecuteSuccess, "执行结束", 0);
                    return JobResponse<string>.Ok("执行完成");
                }
                if (productList.Exists(x => x.ProductSource3TP == Enum.ProductSource3TP.XKCUN))
                {
                    pCLProductPriceChangeTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.ExecuteFail, "享库存商品不支持调整价格", 0);
                    return JobResponse<string>.Ok("执行完成");
                }
                var productIds = productList.Select(x => x.ID).ToList();
                //2、获取公共库商品默认sku 
                var productSpecList = work.ProductSpec.GetList(x => productIds.Contains(x.ProductID) && x.IsDefault && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.MallID == 0);
                //3、获取公共库商品SKU价格
                var productSpecExpenses = work.ProductSpecExpenses.GetList(x => productIds.Contains(x.ProductID) && x.MallID == 0 && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
                List<MallConfig> mallConfigList = SkuSyncBusiness.GetInstance.GetUsePCLMallConfig(productList.FirstOrDefault().ProductSource3TP);
                foreach (var product in productList)
                {
                    Dictionary<long, bool> specExpensesUpdateDic = new Dictionary<long, bool>();
                    var _specExpenses = productSpecExpenses.Where(x => x.ProductID == product.ID).ToList();
                    foreach (var specExpense in _specExpenses)
                    {
                        decimal sumPrice = Convert.ToDecimal(specExpense.CostPrice) * (1 + (decimal)task.Scale / 100);
                        decimal incMarketPrice = specExpense.MarketPrice - specExpense.SumPrice;

                        var marketPrice = sumPrice + incMarketPrice;
                        specExpense.SumPrice = sumPrice;
                        if (specExpense.SumPrice > marketPrice)
                        {
                            marketPrice = specExpense.MarketPrice;
                        }
                        if (specExpense.MarketPrice <= 0) { marketPrice = 0; }
                        specExpense.MarketPrice = marketPrice;
                        work.ProductSpecExpenses.UpdateSumPrice(work, specExpense.ID, sumPrice, marketPrice);
                        if (specExpensesUpdateDic.ContainsKey(specExpense.ID))
                        {
                            continue;
                        }
                        specExpensesUpdateDic.Add(specExpense.ID, true);
                    }
                    var defaultSpec = productSpecList.FirstOrDefault(x => x.ProductID == product.ID);
                    if (defaultSpec == null)
                    {
                        continue;
                    }
                    var _specExpense = _specExpenses.FirstOrDefault(x => x.ProductSpecID == defaultSpec.ID);
                    if (_specExpense == null)
                    {
                        continue;
                    }
                    product.MarketPrice = _specExpense.MarketPrice;
                    product.Price = _specExpense.SumPrice;
                    //公共商品库上仅需要调整一次
                    if (task.PageIndex == 1 || _specExpense!=null)
                    {
                        work.ProductRep.UpdateSumPrice(work, product.ID, _specExpense.SumPrice, _specExpense.MarketPrice);
                        work.Save();
                    }
                    SkuSyncBusiness.GetInstance.PclProductPriceSync(product, mallConfigList, specExpensesUpdateDic);
                }
                if (productList.Count < PageSize)
                {
                    pCLProductPriceChangeTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.ExecuteSuccess, "执行结束", 0);
                }
                else
                {
                    pCLProductPriceChangeTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.Executing, "执行中", 1);
                }
            }

            return JobResponse<string>.Ok("执行完成");
        }

    }
}
