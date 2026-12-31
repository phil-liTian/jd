using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

using ShoppingMall.Repository;
using ShoppingMall.Entity;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Enum;
using Mallcoo.Lib.Enum;
using ShoppingMall.CMS.Repository.MongoDB;
using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.ThirdParty.Service.Model.JD.JDProduct;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using MongoDB.Driver;
using ShoppingMall.ThirdParty.Service.Common;
using System.Configuration;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT;
//using CMS.Auth.ServiceModel;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 专用于京东开普勒商品
    /// </summary>
    public class JDCPTBusiness
    {
        #region GetInstance

        private static Lazy<JDCPTBusiness> _instance = new Lazy<JDCPTBusiness>(() => new JDCPTBusiness());
        public static JDCPTBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion
        private JDCPTBusiness()
        {
        }

        #region 仓储初始化

        /// <summary>
        /// JD商品导入任务表
        /// </summary>
        JDProductImportTaskRepository JDProductImportTaskRep { get { return RepositoryContainer.Resolve<JDProductImportTaskRepository>(); } }

        /// <summary>
        /// 开普勒sku中间库
        /// </summary>
        JDCPTSKuRepository JDCPTSKuRep { get { return RepositoryContainer.Resolve<JDCPTSKuRepository>(); } }

        /// <summary>
        /// 售后回寄地址
        /// </summary>
        ReturnAddressRepository ReturnAddressRep { get { return RepositoryContainer.Resolve<ReturnAddressRepository>(); } }

        #endregion

        #region 京东开普勒商品导入

        /// <summary>
        /// 查询开普勒渠道商品
        /// </summary>
        /// <param name="pageNo"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Result<FindSkusByGroupCodeResponse>> FindJDCPTSkus(string name, string sku, int pageNo = 1, int pageSize = 20)
        {
            Result<FindSkusByGroupCodeResponse> result = new Result<FindSkusByGroupCodeResponse>() { Data = new FindSkusByGroupCodeResponse() };

            try
            {
                var JDCPTSkuList = JDCPTSKuRep.GetList(name: name, sku: sku, pageIndex: pageNo, pageSize: pageSize);

                if (JDCPTSkuList.Count > 0)
                {
                    var skuIDList_local = JDCPTSkuList.Select(x => x.skuId).Distinct().ToList();
                    List<skuItem> skuList = new List<skuItem>();
                    Dictionary<string, IGrouping<string, ProductSpec>> importedProductSpecList = new Dictionary<string, IGrouping<string, ProductSpec>>();

                    #region 获取价格信息
                    CPT_GetSkuPriceInfoListRequest request = GetSkuPriceInfoListService.GetInstance.GetRequest(skuIDList_local,ThirdApiType.JDCPT);
                    var response = await GetSkuPriceInfoListService.GetInstance.Invoke(request, 0, string.IsNullOrEmpty(name) ? sku : name, ThirdApiType.JDCPT);
                    if (response.code != "0" || response.result.success == false)
                    {
                        result.SetException(new Exception("获取价格信息失败，请刷新重试"));
                        return result;
                    }

                    #endregion

                    #region 获取已导入productSpec记录

                    using (UnitOfWork work = new UnitOfWork())
                    {
                        importedProductSpecList = work.ProductSpec.GetList(x => x.ProductSource3TP == ProductSource3TP.JDCPT && skuIDList_local.Contains(x.Code) && x.Status == Status.Normal).GroupBy(x => x.Code).ToDictionary(x => x.Key);
                    }

                    #endregion

                    #region 拼接结果集

                    foreach (var skuItem in JDCPTSkuList)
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

                    result.Data.totalCount = Convert.ToInt32(JDCPTSKuRep.GetCount(name: name, sku: sku));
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


        /// <summary>
        /// 获取开普勒售后回寄地址
        /// </summary>
        /// <param name="returnOrder"></param>
        /// <param name="afsServiceId"></param>
        public void CreateReturnAddress(ReturnOrder returnOrder, string afsServiceId)
        {
            var returnAddress = ReturnAddressRep.Get(x => x.ReturnOrderID == returnOrder.ID);

            if (returnAddress != null)
            {
                return;//近在第一个售后服务单时加入回寄地址
            }
            try
            {
                #region 获取售后服务单回寄地址, 并新建ReturnAddress

                CPT_GetLogisticsAddressRequest request = new CPT_GetLogisticsAddressRequest()
                {
                    ctpProtocol = JDCPTService.GetInstance.GetProtocol(ThirdApiType.JDCPT),
                    logisticsAddressParam = new LogisticsAddressParam()
                    {
                        afsServiceId = Convert.ToInt64(afsServiceId),
                        pin = System.Configuration.ConfigurationManager.AppSettings["JDCPTOrder_Pin"]
                    }
                };

                var response = GetLogisticsAddressService.GetInstance.InvokeSync(request, returnOrder.MallID, afsServiceId, ThirdApiType.JDCPT);

                if (response.code == "0" && response.result.success)
                {
                    #region 新建ReturnAddress

                    returnAddress = new ReturnAddress()
                    {
                        MallID = returnOrder.MallID,
                        ShopID = returnOrder.ShopID,
                        OrderID = returnOrder.OrderID,
                        ReturnOrderID = returnOrder.ID,
                        Contact = response.result.data.contactsName,
                        Mobile = response.result.data.contactsMobile,
                        Phone = "",
                        ProvinceID = 0,
                        Province = "",
                        CityID = 0,
                        City = "",
                        DistrictID = 0,
                        District = "",
                        TownID = 0,
                        Town = "",
                        Address = response.result.data.address
                    };

                    ReturnAddressRep.Insert(returnAddress);

                    #endregion
                }

                #endregion
            }
            catch (Exception)
            {
                return;
            }
        }

    }
}
