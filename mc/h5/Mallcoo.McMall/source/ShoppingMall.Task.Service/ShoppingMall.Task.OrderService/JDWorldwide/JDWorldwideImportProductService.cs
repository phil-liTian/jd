using Mallcoo.Lib.Enum;
using Mc.HF.ContractModels;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Impl.UploadImg;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using ShoppingMall.ThirdParty.Service.Model.UploadImg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.JDWorldwide
{
    /// <summary>
    /// 京东全球购商品导入service
    /// </summary>
    public class JDWorldwideImportProductService
    {
        #region GetInstance
        private static Lazy<JDWorldwideImportProductService> lazy = new Lazy<JDWorldwideImportProductService>(() => { return new JDWorldwideImportProductService(); });
        private JDWorldwideImportProductService() { }
        public static JDWorldwideImportProductService GetInstance => lazy.Value;
        #endregion

        #region Init
        private JDProductImportTaskRepository JDProductImportTaskRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<JDProductImportTaskRepository>();
            }
        }

        private JDWorldwideSkuRepository JDWorldwideSkuRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<JDWorldwideSkuRepository>();
            }
        }

        private ThirdPartyProductRateRepository ThirdPartyProductRateRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ThirdPartyProductRateRepository>();
            }
        }


        private JDProductImportTaskService jdProductImportTaskService => new JDProductImportTaskService();
        #endregion



        #region 京东全球购商品导入
        /// <summary>
        /// 第三方商品导入
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> ImportProduct()
        {
            JDProductImportTask findOneImportTask = JDProductImportTaskRep.GetOneToProcess(ProductSource3TP.JDWorldwide);
            if (findOneImportTask == null) return JobResponse.Ok(null, "未获取到待处理任务");
            JDProductImportTaskRep.UpdateTaskProcessing(findOneImportTask.ID);
            string traceId = Loger.GetInstance.GetTraceId();
            Loger.GetInstance.LogInfo($"[京东全球购商品导入]ImportProduct：{findOneImportTask.ID}", traceId);
            await JDImportRun_JDWorldwide(findOneImportTask);

            return JobResponse.Ok(null, "处理结束");
        }


        private async System.Threading.Tasks.Task JDImportRun_JDWorldwide(JDProductImportTask findOneImportTask)
        {
            var productIDs = new List<long>();
            //var failedSkuList = findOneImportTask.FailedSkuList;
            var failedSkuList = new List<FailedSku>();

            try
            {
                JDProductImportTaskRep.ClearSpecfiedFailedSkuList(findOneImportTask.ID);

                #region 1.获取调价比例

                double raiseRate = ThirdPartyProductRateRep.GetByChannelID(findOneImportTask.ChannelID);

                #endregion

                #region 2.导入JD商品到公共商品库

                if (findOneImportTask.isAllImport)
                {
                    #region 1.全部导入

                    long totalCount = JDWorldwideSkuRep.GetCount();//获取总数量
                    int pageSize = 50;
                    long batchCount = (totalCount - 1) / pageSize + 1;
                    for (int i = 0; i < batchCount; i++)
                    {
                        var jdWorldwideSkuList = JDWorldwideSkuRep.GetList(1, i, pageSize);
                        var toImportSkuList = jdWorldwideSkuList.Where(x => !findOneImportTask.skuIDList.Contains(x.skuId)).ToList();//剔除掉用户反选的sku
                        var toImportSkuIDList = toImportSkuList.Select(x => x.skuId).Distinct().ToList();

                        productIDs.AddRange(await StartImport_JDWorldwide(toImportSkuIDList, findOneImportTask, raiseRate, failedSkuList));
                    }
                    #endregion
                }

                else
                {
                    productIDs.AddRange(await StartImport_JDWorldwide(findOneImportTask.skuIDList, findOneImportTask, raiseRate, failedSkuList));
                }

                #endregion

                #region 3.同步到各个商场
                using (UnitOfWork work = new UnitOfWork())
                {
                    var products = work.context.ProductDB.Where(x => productIDs.Distinct().ToList().Contains(x.ID)).ToList();

                    if (products != null && products.Count > 0)
                    {
                        #region 并行执行任务
                        ParallelOptions parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = 10 };
                        Parallel.ForEach(products, parallelOptions, product =>
                        {
                            //同步到各个商场
                            SkuSyncBusiness.GetInstance.ConductPublicProduct(product);
                        });
                        #endregion
                    }
                }
                #endregion

            }
            catch (Exception ex)
            {
                jdProductImportTaskService.UpdateFailedSkuList(failedSkuList, "", true, ex.Message.ToString());
            }

            finally
            {
                JDProductImportTaskRep.SetImportStatus(findOneImportTask.ID, failedSkuList);
            }
        }

        /// <summary>
        /// 京东全球购商品开始导入
        /// </summary>
        /// <param name="skuIDs"></param>
        /// <param name="importTask"></param>
        /// <param name="raiseRate"></param>
        /// <param name="failedSkuList"></param>
        /// <returns></returns>
        private async Task<List<long>> StartImport_JDWorldwide(List<string> skuIDs, JDProductImportTask importTask, double raiseRate, List<FailedSku> failedSkuList)
        {
            var productIDs = new List<long>();

            #region 批量获取sku价格信息
            CPT_GetSkuPriceInfoListRequest priceInfoRequest = GetSkuPriceInfoListService.GetInstance.GetRequest(skuIDs, ThirdApiType.JDCPT);
            var getSkuPriceInfoResponse = await GetSkuPriceInfoListService.GetInstance.Invoke(priceInfoRequest, 0, "", ThirdApiType.JDWorldwide);
            if (getSkuPriceInfoResponse.code != "0" || getSkuPriceInfoResponse.result.success == false)
            {
                jdProductImportTaskService.UpdateFailedSkuList(failedSkuList, "", true, getSkuPriceInfoResponse.code != "0" ? "获取价格详情失败" : getSkuPriceInfoResponse.result.errMsg);
                return productIDs;
            }

            #endregion

            foreach (var skuId in skuIDs)
            {
                SkuPrice skuPrice = getSkuPriceInfoResponse.result.data.skuPriceList.FirstOrDefault(x => x.skuId == skuId);

                if (skuPrice == null || skuPrice.isSuccess == false)
                {
                    jdProductImportTaskService.UpdateFailedSkuList(failedSkuList, skuId, true, (skuPrice == null || string.IsNullOrEmpty(skuPrice.errorMessage)) ? "未匹配到sku价格信息" : skuPrice.errorMessage);
                    continue;
                }

                #region 获取京东全球购商品详情
                CPT_GetSkuDetailRequest request = GetSkuDetailService.GetInstance.GetRequest(new List<string>() { skuId }, ThirdApiType.JDWorldwide);
                var getSkuDetailResponse = await GetSkuDetailService.GetInstance.Invoke(request, 0, skuId, ThirdApiType.JDWorldwide);
                #endregion

                if (getSkuDetailResponse.code == "0" && getSkuDetailResponse.result.success)
                {
                    //导入到猫酷数据库
                    using (UnitOfWork work = new UnitOfWork())
                    {
                        var result = await ImportSku_JDWorldwide(getSkuDetailResponse.result.data.FirstOrDefault(), importTask, raiseRate, skuPrice.skuPrice, work.context);

                        productIDs.Add(result.Item1);
                        jdProductImportTaskService.UpdateFailedSkuList(failedSkuList, skuId, !result.Item2, result.Item3);
                    }

                }
                else
                {
                    jdProductImportTaskService.UpdateFailedSkuList(failedSkuList, skuId, true, getSkuDetailResponse.code != "0" ? "获取详情失败" : getSkuDetailResponse.result.errMsg);
                }
            }
            return productIDs.Distinct().ToList();
        }

        /// <summary>
        /// 导入京东全球购sku
        /// </summary>
        /// <param name="skuInfo"></param>
        /// <param name="importTask"></param>
        /// <param name="raiseRate"></param>
        /// <returns>商品ID, 是否成功，错误原因</returns>
        private async Task<Tuple<long, bool, string>> ImportSku_JDWorldwide(CPT_GetSkuDetailResponse skuInfo, JDProductImportTask importTask, double raiseRate, string skuPrice, EFContext context)
        {
            //供货价需要按调价比例上浮，默认20%
            var raisedSkuPrice = Convert.ToDecimal(skuPrice) * (1 + (decimal)raiseRate / 100);

            #region sku校验

            //TODO: 需要拦截掉拥有三个销售属性的sku

            #endregion

            #region 由兄弟sku，查询已导入的商品信息，用于兄弟sku合并
            CPT_GetBrotherListRequest request = GetBrotherListService.GetInstance.GetRequest(new List<string>() { skuInfo.skuId }, ThirdApiType.JDWorldwide);
            var getBrotherListResponse = await GetBrotherListService.GetInstance.Invoke(request, 0, skuInfo.skuId, ThirdApiType.JDWorldwide);
            Tuple<bool, Product> getProductTuple = await jdProductImportTaskService.GetProduct(skuInfo.skuId, context, ProductSource3TP.JDWorldwide, getBrotherListResponse);

            if (getProductTuple.Item1 == false)
            {
                return new Tuple<long, bool, string>(0, false, "获取兄弟sku接口调用失败");
            }

            #endregion

            return jdProductImportTaskService.SaveProduct(getProductTuple.Item2, skuInfo, importTask, skuPrice, raisedSkuPrice, ProductSource3TP.JDWorldwide);
        }
        #endregion
    }
}
