using Mc.Mall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using ShoppingMall.ThirdParty.Service.Model.JD.JDProduct;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.JD
{
    /// <summary>
    /// 专用于京东全球购service业务
    /// </summary>
    public class JDWorldwideBusiness
    {
        #region GetInstance
        private static Lazy<JDWorldwideBusiness> lazy = new Lazy<JDWorldwideBusiness>(() => { return new JDWorldwideBusiness(); });
        private JDWorldwideBusiness() { }
        public static JDWorldwideBusiness GetInstance => lazy.Value;
        #endregion

        #region Init
        private JDWorldwideSkuRepository jdWorldWideSkuRep => RepositoryContainer.Resolve<JDWorldwideSkuRepository>();
        #endregion


        #region 京东全球购商品导入

        /// <summary>
        /// 查询京东全球购渠道商品
        /// </summary>
        /// <param name="pageNo"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Result<FindSkusByGroupCodeResponse>> FindJDWorldwideSkus(string name, string sku, int pageNo = 1, int pageSize = 20)
        {
            Result<FindSkusByGroupCodeResponse> result = new Result<FindSkusByGroupCodeResponse>() { Data = new FindSkusByGroupCodeResponse() };

            try
            {
                var jdWorldWideSkuList = jdWorldWideSkuRep.GetList(name: name, sku: sku, pageIndex: pageNo, pageSize: pageSize);

                if (jdWorldWideSkuList.Count > 0)
                {
                    var skuIDList_local = jdWorldWideSkuList.Select(x => x.skuId).Distinct().ToList();
                    List<skuItem> skuList = new List<skuItem>();
                    Dictionary<string, IGrouping<string, ProductSpec>> importedProductSpecList = new Dictionary<string, IGrouping<string, ProductSpec>>();

                    #region 获取价格信息
                    CPT_GetSkuPriceInfoListRequest request = GetSkuPriceInfoListService.GetInstance.GetRequest(skuIDList_local,ThirdApiType.JDWorldwide);
                    var response = await GetSkuPriceInfoListService.GetInstance.Invoke(request, 0, string.IsNullOrEmpty(name) ? sku : name, ThirdApiType.JDWorldwide);
                    if (response.code != "0" || response.result.success == false)
                    {
                        result.SetException(new Exception("获取价格信息失败，请刷新重试"));
                        return result;
                    }

                    #endregion

                    #region 获取已导入productSpec记录

                    using (UnitOfWork work = new UnitOfWork())
                    {
                        importedProductSpecList = work.ProductSpec.GetList(x => x.ProductSource3TP == ProductSource3TP.JDWorldwide && skuIDList_local.Contains(x.Code) && x.Status == Status.Normal).GroupBy(x => x.Code).ToDictionary(x => x.Key);
                    }

                    #endregion

                    #region 拼接结果集

                    foreach (var skuItem in jdWorldWideSkuList)
                    {
                        var isImported = importedProductSpecList.ContainsKey(skuItem.skuId) ? true : false;

                        var skuPrice_JD = response.result.data != null && response.result.data.skuPriceList != null ? response.result.data.skuPriceList.FirstOrDefault(x => x.skuId == skuItem.skuId) : null;

                        skuList.Add(new skuItem()
                        {
                            skuId = skuItem.skuId,
                            skuName = skuItem.skuName,
                            mainImg = skuItem.mainImg,
                            firstCategoryName = skuItem.firstCategoryName,
                            secondCategoryName = skuItem.secondCategoryName,
                            thirdCategoryName = skuItem.thirdCategoryName,
                            distributionPrice = skuPrice_JD != null && skuPrice_JD.isSuccess ? skuPrice_JD.skuPrice : "",//对应到成本价
                            isImported = isImported
                        });
                    }

                    #endregion

                    result.Data.totalCount = Convert.ToInt32(jdWorldWideSkuRep.GetCount(name: name, sku: sku));
                    result.Data.skuList = skuList;
                }

            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }
        #endregion
    }
}
