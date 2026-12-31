using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using ShoppingMall.Entity;
using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.Web.Util;
using ShoppingMall.Code;
using MongoDB.Driver;
using ShoppingMall.General;
using Newtonsoft.Json;
using ShoppingMall.ThirdParty.Service.Model.JD;
using System.Text.RegularExpressions;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using System.Threading.Tasks;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;

namespace ShoppingMall.Task.OrderService
{
    /// <summary>
    /// 同步京东全球购sku
    /// </summary>
    public class JDWorldwideProductSyncService
    {
        #region GetInstance
        private static Lazy<JDWorldwideProductSyncService> lazy = new Lazy<JDWorldwideProductSyncService>(() => { return new JDWorldwideProductSyncService(); });
        private JDWorldwideProductSyncService() { }
        public static JDWorldwideProductSyncService GetInstance => lazy.Value;
        #endregion

        #region 仓储
        private JDWorldwideProductSyncRecordRepository JDWorldwideProductSyncRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<JDWorldwideProductSyncRecordRepository>();
            }
        }

        private JDWorldwideSkuRepository JDWorldwideSkuRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<JDWorldwideSkuRepository>();
            }
        }

        private JDWorldwideJCQ_SkuChangeTaskRepository JDWorldwideJCQ_SkuChangeTaskRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<JDWorldwideJCQ_SkuChangeTaskRepository>();
            }
        }

        private ProductChosenRepository ProductChosenRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ProductChosenRepository>();
            }
        }

        private ThirdPartyProductRateRepository ThirdPartyProductRateRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ThirdPartyProductRateRepository>();
            }
        }
        #endregion

        #region 同步京东全球购sku到本地中间库，本任务仅作新增，不做更新

        /// <summary>
        /// 同步京东全球购sku到本地中间库，本任务仅作新增，不做更新
        /// </summary>
        public async System.Threading.Tasks.Task SyncProduct()
        {
            var record = JDWorldwideProductSyncRep.GetRecord();
            string traceId = Loger.GetInstance.GetTraceId();
            Loger.GetInstance.LogInfo($"同步京东全球购sku到本地中间库[SyncProduct]--record:{JsonConvert.SerializeObject(record)}", traceId);
            //同步京东全球购商品到本地中间库
            var lastSyncTime = await InsertJDCPTSku(record.LastSyncTime, "", traceId);

            // 更新最后更新时间
            JDWorldwideProductSyncRep.UpdateOne(x => x.ID == record.ID, u => u.Set(x => x.LastSyncTime, lastSyncTime));
        }

        /// <summary>
        /// 循环迭代插入数据
        /// </summary>
        /// <param name="lastSyncTime"></param>
        /// <param name="scrollId"></param>
        /// <returns></returns>
        private async Task<DateTime> InsertJDCPTSku(DateTime lastSyncTime, string scrollId, string traceId)
        {
            CPT_GetSkuListRequest request = GetSkuListService.GetInstance.GetRequest(scrollId, lastSyncTime, ThirdApiType.JDWorldwide);
            Loger.GetInstance.LogInfo($"同步京东全球购sku到本地中间库[SyncProduct]--JD接口[{JDUrlConfig.CPT_GetSkuList}]入参:{JsonConvert.SerializeObject(request)}", traceId);
            var response = await GetSkuListService.GetInstance.Invoke(request, 0, "", ThirdApiType.JDWorldwide);
            Loger.GetInstance.LogInfo($"同步京东全球购sku到本地中间库[SyncProduct]--JD接口[{JDUrlConfig.CPT_GetSkuList}]出参:{JsonConvert.SerializeObject(response)}", traceId);
            if (response.code == "0" && response.result.success && response.result.data != null && response.result.data.entries != null && response.result.data.entries.Count > 0)
            {
                #region 批量新增数据

                //获取到的京东全球购sku集合
                var skuIDList = response.result.data.entries.Select(x => x.skuId).Distinct().ToList();

                //获取本地中间库记录
                var localSkuList = JDWorldwideSkuRep.GetList(skuIDList);
                List<JDWorldwideSku> toInsertList = new List<JDWorldwideSku>();

                foreach (var skuItem in response.result.data.entries)
                {
                    //已经导入的不作处理
                    if (localSkuList.Any(x => x.skuId == skuItem.skuId))
                    {
                        continue;
                    }

                    JDWorldwideSku localSku = new JDWorldwideSku();
                    localSku.skuId = skuItem.skuId;
                    localSku.skuName = skuItem.skuName;
                    localSku.mainImg = skuItem.imgUrl;
                    localSku.firstCategoryName = skuItem.categoryName1;
                    localSku.secondCategoryName = skuItem.categoryName2;
                    localSku.thirdCategoryName = skuItem.categoryName;
                    localSku.Status = Status.Normal;
                    toInsertList.Add(localSku);
                }

                if (toInsertList.Count > 0)
                {
                    JDWorldwideSkuRep.InsertBatch(toInsertList);//批量插入新数据
                }

                #endregion

                scrollId = response.result.data.scrollId;//游标ID
                string maxTimeSpan = response.result.data.entries.Max(x => x.modified);//获取最大修改时间
                return TimeHelper.ConvertStringToDateTime(maxTimeSpan);//最后修改时间
            }
            else
            {
                return lastSyncTime;//获取失败后则返回，同时返回最后更新时间
            }
        }

        #endregion

        #region 接受到JCQ通知后，反查商品变更内容，进行更新

        /// <summary>
        /// 1 | 基础信息更新，由云交易商品信息变更MQ生成
        /// 2 | 价格信息变更，由云交易商品价格变更MQ生成
        /// </summary>
        public async System.Threading.Tasks.Task JCQ_SkuChange()
        {
            var list = JDWorldwideJCQ_SkuChangeTaskRep.GetList(filterExp: o => o.ExcuteCount < 3, limit: 10);
            if (list != null && list.Count > 0)
            {
                string traceId = Loger.GetInstance.GetTraceId();
                foreach (var task in list)
                {
                    try
                    {
                        if (task.Type == 1)
                        {
                            Loger.GetInstance.LogInfo($"京东全球购JCQ基础信息变更任务[JCQ_SkuChange]--{JsonConvert.SerializeObject(task)}", traceId);
                            await UpdateSkuBaseInfo(task, traceId);
                        }
                        else if (task.Type == 2)
                        {
                            Loger.GetInstance.LogInfo($"京东全球购JCQ价格信息变更任务[JCQ_SkuChange]--{JsonConvert.SerializeObject(task)}", traceId);
                            await updateSkuPriceInfo(task, traceId);
                        }
                    }
                    catch (Exception ex)
                    {
                        FailJCQ_SkuChangeTask(task, ex.Message.ToString());
                        Loger.GetInstance.LogError($"京东全球购JCQ信息变更任务[JCQ_SkuChange]--{JsonConvert.SerializeObject(task)}", ex, traceId);
                        throw;
                    }
                }
            }
        }

        /// <summary>
        ///  1 | 基础信息更新，由云交易商品信息变更MQ生成
        /// </summary>
        /// <param name="task"></param>
        private async System.Threading.Tasks.Task UpdateSkuBaseInfo(JDWorldwideJCQ_SkuChangeTask task, string traceId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var productSpec = work.ProductSpec.Get(x => x.Code == task.skuId.ToString() && x.Status == Status.Normal && x.ProductSource3TP == ProductSource3TP.JDWorldwide);
                //基础数据获取和校验
                if (productSpec == null)
                {
                    FailJCQ_SkuChangeTask(task, "不支持修改未同步过的sku");
                    Loger.GetInstance.LogInfo($"京东全球购JCQ基础信息变更任务[JCQ_SkuChange]--不支持修改未同步过的sku", traceId);
                    return;
                }
                var product = work.ProductRep.GetByIDAnd3rd(productSpec.ProductID, ProductSource3TP.JDWorldwide);
                //京东全球购商品详情获取和校验

                CPT_GetSkuDetailRequest request = GetSkuDetailService.GetInstance.GetRequest(new List<string>() { task.skuId.ToString() }, ThirdApiType.JDWorldwide);
                Loger.GetInstance.LogInfo($"京东全球购JCQ基础信息变更任务[JCQ_SkuChange]--JCQ接口[{JDUrlConfig.CPT_GetSkuDetail}]入参：{JsonConvert.SerializeObject(request)}", traceId);
                var getSkuDetailResponse = await GetSkuDetailService.GetInstance.Invoke(request, product.MallID, task.skuId.ToString(), ThirdApiType.JDWorldwide);
                Loger.GetInstance.LogInfo($"京东全球购JCQ基础信息变更任务[JCQ_SkuChange]--JCQ接口[{JDUrlConfig.CPT_GetSkuDetail}]返回结果：{JsonConvert.SerializeObject(getSkuDetailResponse)}", traceId);
                if (getSkuDetailResponse.code != "0" || getSkuDetailResponse.result.success == false)
                {
                    FailJCQ_SkuChangeTask(task, "获取京东Sku失败，请重试");
                    return;
                }

                //上下架状态
                int skuStatus = getSkuDetailResponse.result.data.FirstOrDefault().skuBaseInfo.skuStatus;
                if (skuStatus == 1) { SetOnSale(work, productSpec, product, "京东全球购JCQ基础信息变更任务[JCQ_SkuChange]", traceId); }
                else if (skuStatus == 0) { SetOffline(work, productSpec, product, "京东全球购JCQ基础信息变更任务[JCQ_SkuChange]", traceId); }
                SuccessJCQ_SkuChangeTask(task);
                work.Save();
                return;
            }
        }

        /// <summary>
        /// 商品下架
        /// </summary>
        /// <param name="work"></param>
        /// <param name="productSpec"></param>
        /// <param name="product"></param>
        /// <param name="msgId"></param>
        /// <param name="traceId"></param>
        internal void SetOffline(UnitOfWork work, ProductSpec productSpec, Product product, string msgId, string traceId)
        {
            productSpec.IsSale = false;
            productSpec.UpdateTime = DateTime.Now;
            productSpec.Updator = msgId;
            productSpec.UpdatorID = 0;

            var remainProductSpec = work.ProductSpec.GetList(x => x.ProductID == productSpec.ProductID && x.ID != productSpec.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.IsSale).ToList();

            //如果sku全部不售卖，则将该商品下架
            if (remainProductSpec.Count == 0)
            {
                product.OnSaleStatus = OnSaleStatus.Offline;
                product.OnSaleTime = DateTime.Now;
                product.UpdateTime = DateTime.Now;
                product.Updator = msgId;
                product.UpdatorID = 0;
                //注意 执行顺序 防止死锁
                work.ProductSpec.Update(productSpec);
                work.ProductRep.Update(product);
                ProductChosenRep.UpdateIsDisplayByProductID(product.ID, false); //操作精选商品的“是否在首页显示”
                Loger.GetInstance.LogInfo($"{msgId}--商品下架：{JsonConvert.SerializeObject(product)}", traceId);
            }
            //如果下架的是默认规格
            else if (remainProductSpec.Count > 0 && productSpec.IsDefault)
            {
                remainProductSpec[0].IsDefault = true;//设置第一个有效的sku为默认值
                work.ProductSpec.Update(remainProductSpec[0]);
                work.ProductSpec.Update(productSpec);
                Loger.GetInstance.LogInfo($"{msgId}--重新设置默认规格：{JsonConvert.SerializeObject(remainProductSpec[0])}", traceId);
            }
            else
            {
                work.ProductSpec.Update(productSpec);
            }
            Loger.GetInstance.LogInfo($"{msgId}--商品规格下架：{JsonConvert.SerializeObject(productSpec)}", traceId);
        }

        /// <summary>
        /// 商品上架
        /// </summary>
        /// <param name="work"></param>
        /// <param name="productSpec"></param>
        /// <param name="msgId"></param>
        /// <param name="product"></param>
        /// <param name="traceId"></param>
        internal void SetOnSale(UnitOfWork work, ProductSpec productSpec, Product product, string msgId, string traceId)
        {
            productSpec.IsSale = true;
            productSpec.UpdateTime = DateTime.Now;
            productSpec.Updator = msgId;
            productSpec.UpdatorID = 0;
            if (!productSpec.IsDefault)
            {
                productSpec.IsDefault = true;
                var defaultProductSpec = work.ProductSpec.Get(x => x.ProductID == productSpec.ProductID && x.IsDefault && x.ID != productSpec.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                if (defaultProductSpec != null)
                {
                    defaultProductSpec.IsDefault = false;
                    work.ProductSpec.Update(defaultProductSpec);
                }

            }
            //注意 执行顺序 防止死锁
            work.ProductSpec.Update(productSpec);
            if (product.OnSaleStatus == OnSaleStatus.Offline)
            {
                product.OnSaleStatus = OnSaleStatus.OnSale;
                product.OnSaleTime = DateTime.Now;
                product.UpdateTime = DateTime.Now;
                product.Updator = msgId;
                product.UpdatorID = 0;
                work.ProductRep.Update(product);
            }
            //更新开京东全球购商品中间库 记录状态
            JDWorldwideSkuRep.UpdateOne(x => x.skuId == productSpec.Code && x.Status != Status.Normal, x => x.Set(t => t.Status, Status.Normal));
            Loger.GetInstance.LogInfo($"{msgId}--商品规格上架：{JsonConvert.SerializeObject(productSpec)}", traceId);
        }

        /// <summary>
        /// 2 | 价格信息变更，由云交易商品价格变更MQ生成
        /// </summary>
        /// <param name="task"></param>
        private async System.Threading.Tasks.Task updateSkuPriceInfo(JDWorldwideJCQ_SkuChangeTask task, string traceId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                #region 基础数据获取和校验

                var productSpec = work.ProductSpec.Get(x => x.Code == task.skuId.ToString() && x.Status == Status.Normal && x.ProductSource3TP == ProductSource3TP.JDWorldwide);

                if (productSpec == null)
                {
                    FailJCQ_SkuChangeTask(task, "不支持修改未同步过的sku");
                    Loger.GetInstance.LogInfo($"京东全球购JCQ价格信息变更任务[JCQ_SkuChange]--不支持修改未同步过的sku", traceId);
                    return;
                }

                var productSpecExpenses = work.ProductSpecExpenses.Get(x => x.ProductSpecID == productSpec.ID && x.MallID == 0);
                if (productSpecExpenses == null)
                {
                    FailJCQ_SkuChangeTask(task, "获取猫酷数据异常，请重试");
                    Loger.GetInstance.LogError($"京东全球购JCQ价格信息变更任务[JCQ_SkuChange]--获取猫酷数据异常", traceId);
                    return;
                }

                var product = work.ProductRep.Get(x => x.ID == productSpecExpenses.ProductID && x.ProductSource3TP == Enum.ProductSource3TP.JDWorldwide);

                #endregion

                #region 京东全球购商品价格信息获取和校验
                CPT_GetSkuPriceInfoListRequest priceInfoRequest = GetSkuPriceInfoListService.GetInstance.GetRequest(new List<string>() { task.skuId.ToString() }, ThirdApiType.JDWorldwide);
                Loger.GetInstance.LogInfo($"京东全球购JCQ价格信息变更任务[JCQ_SkuChange]--JCQ接口[{JDUrlConfig.CPT_GetSkuPriceInfoList}]入参：{JsonConvert.SerializeObject(priceInfoRequest)}", traceId);

                var getSkuPriceInfoResponse = await GetSkuPriceInfoListService.GetInstance.Invoke(priceInfoRequest, 0, task.skuId.ToString(), ThirdApiType.JDWorldwide);
                Loger.GetInstance.LogInfo($"京东全球购JCQ价格信息变更任务[JCQ_SkuChange]--JCQ接口[{JDUrlConfig.CPT_GetSkuPriceInfoList}]出参：{JsonConvert.SerializeObject(getSkuPriceInfoResponse)}", traceId);
                if (getSkuPriceInfoResponse.code != "0" || getSkuPriceInfoResponse.result.success == false)
                {
                    FailJCQ_SkuChangeTask(task, "获取京东全球购价格信息失败，请重试");
                    return;
                }
                if (productSpecExpenses.CostPrice.HasValue && productSpecExpenses.CostPrice.Value == Convert.ToDecimal(getSkuPriceInfoResponse.result.data.skuPriceList.FirstOrDefault().skuPrice))
                {
                    FailJCQ_SkuChangeTask(task, "价格未做变更，无需同步");
                    Loger.GetInstance.LogInfo($"京东全球购JCQ价格信息变更任务[JCQ_SkuChange]--价格未做变更，无需同步", traceId);
                    return;
                }

                #endregion

                decimal skuPrice = Convert.ToDecimal(getSkuPriceInfoResponse.result.data.skuPriceList.FirstOrDefault().skuPrice);
                double raiseRate = ThirdPartyProductRateRep.GetByChannelID(product.ChannelID);//获取调价比例
                ///供货价需要按调价比例上浮，默认20%
                var raisedSkuPrice = Convert.ToDecimal(skuPrice) * (1 + (decimal)raiseRate / 100);

                #region 更新公共库层的JD商品sku的价格信息

                productSpecExpenses.UpdateTime = DateTime.Now;
                productSpecExpenses.CostPrice = Convert.ToDecimal(skuPrice);
                productSpecExpenses.SumPrice = raisedSkuPrice;
                productSpecExpenses.Price = raisedSkuPrice;
                productSpecExpenses.Points = 0;

                work.ProductSpecExpenses.Update(productSpecExpenses);

                #endregion

                work.Save();
                Loger.GetInstance.LogInfo($"京东全球购JCQ价格信息变更任务[JCQ_SkuChange]--productSpecExpenses:{JsonConvert.SerializeObject(productSpecExpenses)}", traceId);

                #region 同步到各个商场
                Dictionary<long, bool> specExpensesUpdateDic = new Dictionary<long, bool>();
                specExpensesUpdateDic.Add(productSpecExpenses.ID, true);

                SkuSyncBusiness.GetInstance.ConductPublicProduct(product, null, specExpensesUpdateDic);
                #endregion

                SuccessJCQ_SkuChangeTask(task);
            }
        }

        /// <summary>
        /// Fail Task
        /// </summary>
        /// <param name="task"></param>
        /// <param name="message"></param>
        private void FailJCQ_SkuChangeTask(JDWorldwideJCQ_SkuChangeTask task, string message)
        {
            int excuteCount = task.ExcuteCount + 1;
            JDWorldwideJCQ_SkuChangeTaskRep.UpdateOne(x => x.ID == task.ID, u => u
                .Set(x => x.ExcuteCount, excuteCount)
                .Set(x => x.ExcuteMessage, message)
                .Set(x => x.UpdateTime, DateTime.Now)
            );
        }

        /// <summary>
        /// 成功后直接删除
        /// </summary>
        /// <param name="task"></param>
        private void SuccessJCQ_SkuChangeTask(JDWorldwideJCQ_SkuChangeTask task)
        {
            //同时删除相同skuId， 相同type的任务数据
            JDWorldwideJCQ_SkuChangeTaskRep.DeleteMany(x => x.skuId == task.skuId && x.Type == task.Type);
        }

        #endregion

        #region 京东京东全球购中间库信息同步任务

        /// <summary>
        /// 更新京东京东全球购中间商品库信息 是否已被删除
        /// </summary>
        /// <param name="pageIndex"></param>
        public async System.Threading.Tasks.Task JDWorldwideSkuSync(int pageIndex = 1, int pageSize = 100)
        {

            List<string> skuIds = GetJDWorldwideSkuIds(pageIndex, pageSize);
            if (skuIds.Count == 0)
            {
                return;
            }

            var errorSkuIds = await CheckSkuIds(skuIds);

            //数据 修改status
            UpdateJDWorldwideSku(errorSkuIds);

            if (pageSize == skuIds.Count)
            {
                await JDWorldwideSkuSync(pageIndex + 1, pageSize);
            }
        }

        /// <summary>
        /// 修改jdcsku 值
        /// </summary>
        /// <param name="errorSkuIds"></param>
        private void UpdateJDWorldwideSku(List<string> errorSkuIds)
        {
            if (errorSkuIds.Count == 0)
            {
                return;
            }
            JDWorldwideSkuRep.UpdateMany(x => errorSkuIds.Contains(x.skuId), x => x.Set(t => t.Status, Status.Deleted));
        }

        /// <summary>
        /// 检查skuids 是否有效
        /// </summary>
        /// <param name="skuIds"></param>
        /// <returns></returns>
        private async Task<List<string>> CheckSkuIds(List<string> skuIds)
        {
            ///只能根据获取商品价格接口判断商品是否存在 
            JDCPT_Response<JDCPTResponseBase<CPT_GetSkuPriceInfoListResponse>> response = await GetProductPrice(skuIds);
            ///错说明有skuid 不再京东京东全球购商品库中需要处理
            if (response.code == "0" && response.result.success == false)
            {

                if (skuIds.Count == 1)
                {
                    Loger.GetInstance.LogInfo($"中间商品库扫描任务【JDWorldwideSku】--查找到skuid:{JsonConvert.SerializeObject(skuIds)}");
                    return skuIds;
                }
                return await GetErrorSkuIds(skuIds);

            }
            return new List<string>();
        }

        /// <summary>
        /// 对半查找 
        /// </summary>
        /// <param name="skuIds"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task<List<string>> GetErrorSkuIds(List<string> skuIds)
        {
            if (skuIds.Count == 0)
            {
                return new List<string>();
            }
            int mid = skuIds.Count() / 2;
            var errorList = new List<string>();
            List<string> leftList = skuIds.Take(mid).ToList();
            List<string> rightList = skuIds.Skip(mid).ToList();

            if (leftList.Count > 0)
            {
                var _leftError = await CheckSkuIds(leftList);
                errorList.AddRange(_leftError);
            }
            if (rightList.Count > 0)
            {
                var _rigthError = await CheckSkuIds(rightList);
                errorList.AddRange(_rigthError);
            }

            return errorList;
        }

        /// <summary>
        /// 批量获取商品价格 最多支持100skuid
        /// </summary>
        /// <param name="skuIds"></param>
        /// <returns></returns>
        private async Task<JDCPT_Response<JDCPTResponseBase<CPT_GetSkuPriceInfoListResponse>>> GetProductPrice(List<string> skuIds)
        {
            CPT_GetSkuPriceInfoListRequest request = GetSkuPriceInfoListService.GetInstance.GetRequest(skuIds, ThirdApiType.JDWorldwide);
            return await GetSkuPriceInfoListService.GetInstance.Invoke(request, 0, "", ThirdApiType.JDWorldwide);
        }

        /// <summary>
        /// 获取京东京东全球购商品 中间库的 skuid
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private List<string> GetJDWorldwideSkuIds(int pageIndex = 1, int pageSize = 20)
        {
            return JDWorldwideSkuRep.GetSkuIds(pageIndex, pageSize);
        }

        #endregion
    }
}
