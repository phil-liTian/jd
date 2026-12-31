using Mallcoo.PMS.Client;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Config;
using ShoppingMall.CMS.BusinessModel.Fulu;
using ShoppingMall.CMS.BusinessModel.Label;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.CMS.WebSite.Service;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Record;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Response.Product;
using ShoppingMall.Web.Util;
using System.Web;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 商场 商品列表
    /// </summary>
    public class MallProductController : BaseController
    {
        /// <summary>
        ///  首页
        /// </summary>
        /// <returns></returns>
        [CheckMaint(ProdCode)]
        [CheckPermission(PermissionType.MallProductList)]
        public ActionResult Index()
        {
            var url = string.Format(CMSAPIUrlConfig.MallProduct_GetShops, this.MallID, true, true);
            var result = CMSAPIClient._client.Get<Result<List<Mall.Entity.Shop>>>(url);

            #region 获取公共商品层的 所有商品渠道
            var resultChannel = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelList, new ProductChannelSearch() { MallID = this.MallID, IncludeGroup = true, PageSize = 999 });
            ViewData["Channels"] = resultChannel.Data.ProductChannels;
            #endregion

            #region 批量改价设置记录（默认取全部的改价记录）
            string getBatchPriceSettingUrl = string.Format(CMSAPIUrlConfig.Record_GetMallPriceScale, this.MallID, -2);
            var resultBatchPriceSetting = CMSAPIClient._client.Post<Result<List<PriceScaleRecord>>>(getBatchPriceSettingUrl, new Dictionary<string, string>());
            ViewBag.batchPriceScale = resultBatchPriceSetting.Data.FirstOrDefault(x => x.ScaleType == ScaleType.Point)?.Scale ?? 0;
            ViewBag.batchSumPriceScale = resultBatchPriceSetting.Data.FirstOrDefault(x => x.ScaleType == ScaleType.SumPrice)?.Scale ?? 0;
            #endregion

            #region 获取商场基础配置
            var mallConfigGetUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, MallID);
            var mallConfigResult = CMSAPIClient._client.Get<Result<Entity.MallConfig>>(mallConfigGetUrl);
            if (mallConfigResult.Data == null) { mallConfigResult.Data = new Entity.MallConfig(); }
            ViewBag.MallConfig = mallConfigResult.Data;
            #endregion

            ViewBag.MaintDesc = GetMallMaint(MallID, ProdCode);
            ViewBag.DeliveryChannelType = 0;
            return View(result.Data);
        }

        /// <summary>
        /// 商场层 商品审批页面
        /// </summary>
        /// <returns></returns>
        [CheckMaint(ProdCode)]
        [CheckPermission(PermissionType.MallProductCheck)]
        public ActionResult Approve()
        {
            var url = string.Format(CMSAPIUrlConfig.MallProduct_GetShops, this.MallID, true, false);
            var result = CMSAPIClient._client.Get<Result<List<Mall.Entity.Shop>>>(url);

            #region 获取公共商品层的 所有商品渠道
            var resultChannel = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelList, new ProductChannelSearch() { PageSize = 999 });
            ViewData["Channels"] = resultChannel.Data.ProductChannels;
            #endregion

            #region 批量改价设置记录（默认取全部的改价记录）
            string getBatchPriceSettingUrl = string.Format(CMSAPIUrlConfig.Record_GetMallPriceScale, this.MallID, -2);
            var resultBatchPriceSetting = CMSAPIClient._client.Post<Result<List<PriceScaleRecord>>>(getBatchPriceSettingUrl, new Dictionary<string, string>());
            ViewBag.batchPriceScale = resultBatchPriceSetting.Data.FirstOrDefault(x => x.ScaleType == ScaleType.Point)?.Scale ?? 0;
            ViewBag.batchSumPriceScale = resultBatchPriceSetting.Data.FirstOrDefault(x => x.ScaleType == ScaleType.SumPrice)?.Scale ?? 0;
            #endregion

            #region 获取商场基础配置
            var mallConfigGetUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, MallID);
            var mallConfigResult = CMSAPIClient._client.Get<Result<Entity.MallConfig>>(mallConfigGetUrl);
            if (mallConfigResult.Data == null) { mallConfigResult.Data = new Entity.MallConfig(); }
            ViewBag.MallConfig = mallConfigResult.Data;
            #endregion

            ViewBag.MaintDesc = GetMallMaint(MallID, ProdCode);
            ViewBag.DeliveryChannelType = 0;
            ViewBag.ApprovePage = true;
            return View("Index", result.Data);
        }

        /// <summary>
        ///  首页
        /// </summary>
        /// <returns></returns>
        [CheckMaint(TiktokProdCode)]
        [CheckPermission(PermissionType.TiktokProduct)]
        public ActionResult DouYin()
        {
            var url = string.Format(CMSAPIUrlConfig.MallProduct_GetShops, this.MallID, true, false);
            var result = CMSAPIClient._client.Get<Result<List<Mall.Entity.Shop>>>(url);

            #region 获取公共商品层的 所有商品渠道
            var resultChannel = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelList, new ProductChannelSearch() { PageSize = 999 });
            ViewData["Channels"] = resultChannel.Data.ProductChannels;
            #endregion

            #region 批量改价设置记录（默认取全部的改价记录）
            string getBatchPriceSettingUrl = string.Format(CMSAPIUrlConfig.Record_GetMallPriceScale, this.MallID, -2);
            var resultBatchPriceSetting = CMSAPIClient._client.Post<Result<List<PriceScaleRecord>>>(getBatchPriceSettingUrl, new Dictionary<string, string>());
            ViewBag.batchPriceScale = resultBatchPriceSetting.Data?.FirstOrDefault(x => x.ScaleType == ScaleType.Point)?.Scale ?? 0;
            ViewBag.batchSumPriceScale = resultBatchPriceSetting.Data?.FirstOrDefault(x => x.ScaleType == ScaleType.SumPrice)?.Scale ?? 0;
            #endregion

            #region 获取商场基础配置
            var mallConfigGetUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, MallID);
            var mallConfigResult = CMSAPIClient._client.Get<Result<Entity.MallConfig>>(mallConfigGetUrl);
            if (mallConfigResult.Data == null) { mallConfigResult.Data = new Entity.MallConfig(); }
            ViewBag.MallConfig = mallConfigResult.Data;
            #endregion

            //获取抖音配置
            var douYinConfigRes = CMSAPIClient._client.Get<Result<TiktokAppletConfig>>(string.Format(CMSAPIUrlConfig.TiktokApplet_GetOne, MallID));
            ViewBag.DouYinConfig = douYinConfigRes?.Data??new TiktokAppletConfig();

            ViewBag.MaintDesc = GetMallMaint(MallID, TiktokProdCode);
            ViewBag.DeliveryChannelType = (int)DeliveryChannelType.TiktokApplet;

            return View("Index", result.Data);
        }

        /// <summary>
        /// 获取批量改价记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ChannelID"></param>
        /// <returns></returns>
        public JsonResult GetPriceScale(long mallID, long ChannelID, ScaleType scaleType = ScaleType.Point)
        {
            string getBatchPriceSettingUrl = string.Format(CMSAPIUrlConfig.Record_GetPriceScaleByMallID, mallID, ChannelID);
            getBatchPriceSettingUrl += "&scaleType=" + scaleType;
            var resultBatchPriceSetting = CMSAPIClient._client.Post<Result<PriceScaleRecord>>(getBatchPriceSettingUrl, new Dictionary<string, string>());
            return Json(new { scale = resultBatchPriceSetting.Data.Scale });
        }

        #region 商品列表
        /// <summary>
        /// 商品列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallProductList)]
        public ActionResult Products(ProductSearch model)
        {
            try
            {
                model.IsMall = true;
                var viewModel = new MallProductModel();
                model.IsIncludeOffline = true;
                var result = CMSAPIClient._client.Post<ProductSearch, Result<ProductDomain>>(CMSAPIUrlConfig.MallProduct_Search, model);
                if (result.Code == CodeEnum.Success && result.Data != null && result.Data.ProductCount > 0)
                {
                    ViewBag.Page = new Pager().GetJumperForAjax(model.PageIndex, model.PageSize, result.Data.ProductCount, "getProductList({0})");

                    var resultChannel = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelList, new ProductChannelSearch() { MallID = this.MallID, IncludeGroup = true, PageSize = 999 });
                    ViewData["Channels"] = resultChannel.Data.ProductChannels;

                    var resultShops = CMSAPIClient._client.Get<Result<List<Mall.Entity.Shop>>>(string.Format(CMSAPIUrlConfig.MallProduct_GetShops, model.MallID, false, true));
                    ViewData["Shops"] = resultShops.Data;

                    GetCategoryMapListByProductIDsRequest categoryMapSearch = new GetCategoryMapListByProductIDsRequest() { MallID = model.MallID, ProductIDList = result.Data.Products.Select(x => x.ID).ToList() };
                    var resultCategoryMaps = CMSAPIClient._client.Post<GetCategoryMapListByProductIDsRequest, Result<List<ProductCategoryMap>>>(CMSAPIUrlConfig.Product_GetCategoryMapListByProductIDs, categoryMapSearch);
                    ViewBag.CategoryMaps = resultCategoryMaps.Data;

                    #region 获取商场配置
                    var mallConfigGetUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, model.MallID);
                    var mallConfigResult = CMSAPIClient._client.Get<Result<Entity.MallConfig>>(mallConfigGetUrl);
                    if (mallConfigResult.Data == null) { mallConfigResult.Data = new Entity.MallConfig(); }
                    ViewBag.MallConfig = mallConfigResult.Data;
                    #endregion

                    #region 获取京东国际商品对应的商户配置
                    ViewBag.PbConfigList = GetPlatformConfigShop(model, result);
                    #endregion

                    ViewBag.mallID = model.MallID;
                }
                ViewBag.sf = model.sf;
                ViewBag.sd = model.sd;
                ViewBag.DeliveryChannelType = (int)model.DeliveryChannelType;
                return View(result.Data);
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }


        /// <summary>
        /// 待审核商品列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallProductCheck)]
        public ActionResult ProductsForApprove(ProductSearch model)
        {
            try
            {
                model.IsMall = true;
                var viewModel = new MallProductModel();
                model.IsIncludeOffline = true;
                var result = CMSAPIClient._client.Post<ProductSearch, Result<ProductDomain>>(CMSAPIUrlConfig.MallProductApprove_Search, model);
                if (result.Code == CodeEnum.Success && result.Data != null && result.Data.ProductCount > 0)
                {
                    ViewBag.Page = new Pager().GetJumperForAjax(model.PageIndex, model.PageSize, result.Data.ProductCount, "getProductList({0})");

                    var resultChannel = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelList, new ProductChannelSearch() { PageSize = 999 });
                    ViewData["Channels"] = resultChannel.Data.ProductChannels;

                    var resultShops = CMSAPIClient._client.Get<Result<List<Mall.Entity.Shop>>>(string.Format(CMSAPIUrlConfig.MallProduct_GetShops, model.MallID, false, false));
                    ViewData["Shops"] = resultShops.Data;

                    GetCategoryMapListByProductIDsRequest categoryMapSearch = new GetCategoryMapListByProductIDsRequest() { MallID = model.MallID, ProductIDList = result.Data.Products.Select(x => x.ID).ToList() };
                    var resultCategoryMaps = CMSAPIClient._client.Post<GetCategoryMapListByProductIDsRequest, Result<List<ProductCategoryMap>>>(CMSAPIUrlConfig.Product_GetCategoryMapListByProductIDs, categoryMapSearch);
                    ViewBag.CategoryMaps = resultCategoryMaps.Data;

                    #region 获取商场配置
                    var mallConfigGetUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, model.MallID);
                    var mallConfigResult = CMSAPIClient._client.Get<Result<Entity.MallConfig>>(mallConfigGetUrl);
                    if (mallConfigResult.Data == null) { mallConfigResult.Data = new Entity.MallConfig(); }
                    ViewBag.MallConfig = mallConfigResult.Data;
                    #endregion

                    #region 获取京东国际商品对应的商户配置
                    ViewBag.PbConfigList = GetPlatformConfigShop(model, result);
                    #endregion

                    ViewBag.mallID = model.MallID;
                }
                ViewBag.sf = model.sf;
                ViewBag.sd = model.sd;
                ViewBag.DeliveryChannelType = (int)model.DeliveryChannelType;
                ViewBag.ApprovePage = true;
                return View("Products", result.Data);
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        private readonly List<ProductSource3TP> pbConfigSource3TPList = new List<ProductSource3TP>() { ProductSource3TP.JDInternational, ProductSource3TP.JDWorldwide };
        /// <summary>
        /// 获取指定第三方渠道对应的平台商户配置
        /// </summary>
        /// <param name="model"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        private List<PlatformBrokerageConfigListModel> GetPlatformConfigShop(ProductSearch model, Result<ProductDomain> result)
        {
            List<long> channelIDs = result.Data.Products.Where(x => pbConfigSource3TPList.Contains(x.ProductSource3TP)).Select(x => x.ChannelID).ToList();
            if (channelIDs.Count == 0)
            {
                return new List<PlatformBrokerageConfigListModel>();
            }

            GetShopIDsByMallAndChannelRequest getShopIDsByMCRequest = new GetShopIDsByMallAndChannelRequest()
            {
                MallID = model.MallID,
                ChannelIDs = channelIDs
            };
            Result<List<PlatformBrokerageConfigListModel>> getShopIDsByMCResponse = CMSAPIClient._client.Post<GetShopIDsByMallAndChannelRequest, Result<List<PlatformBrokerageConfigListModel>>>(CMSAPIUrlConfig.PlatformShareConfig_GetShopIDsByMallAndChannel, getShopIDsByMCRequest);
            return getShopIDsByMCResponse.Data;
        }

        /// <summary>
        /// 商品列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.TiktokProduct)]
        public ActionResult ProductsForDY(ProductSearch model)
        {
            try
            {
                model.IsMall = true;
                var viewModel = new MallProductModel();
                model.IsIncludeOffline = true;
                var result = CMSAPIClient._client.Post<ProductSearch, Result<ProductDomain>>(CMSAPIUrlConfig.DY_MallProduct_Search, model);
                if (result.Code == CodeEnum.Success && result.Data != null && result.Data.ProductCount > 0)
                {
                    ViewBag.Page = new Pager().GetJumperForAjax(model.PageIndex, model.PageSize, result.Data.ProductCount, "getProductList({0})");

                    var resultChannel = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelList, new ProductChannelSearch() { PageSize = 999 });
                    ViewData["Channels"] = resultChannel.Data.ProductChannels;

                    var resultShops = CMSAPIClient._client.Get<Result<List<Mall.Entity.Shop>>>(string.Format(CMSAPIUrlConfig.MallProduct_GetShops, model.MallID, false, false));
                    ViewData["Shops"] = resultShops.Data;

                    GetCategoryMapListByProductIDsRequest categoryMapSearch = new GetCategoryMapListByProductIDsRequest() { MallID = model.MallID, ProductIDList = result.Data.Products.Select(x => x.ID).ToList() };
                    var resultCategoryMaps = CMSAPIClient._client.Post<GetCategoryMapListByProductIDsRequest, Result<List<ProductCategoryMap>>>(CMSAPIUrlConfig.Product_GetCategoryMapListByProductIDs, categoryMapSearch);
                    ViewBag.CategoryMaps = resultCategoryMaps.Data;

                    #region 获取商场配置
                    var mallConfigGetUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, model.MallID);
                    var mallConfigResult = CMSAPIClient._client.Get<Result<Entity.MallConfig>>(mallConfigGetUrl);
                    if (mallConfigResult.Data == null) { mallConfigResult.Data = new Entity.MallConfig(); }
                    ViewBag.MallConfig = mallConfigResult.Data;
                    #endregion

                    #region 获取京东国际商品对应的商户配置
                    ViewBag.PbConfigList = GetPlatformConfigShop(model, result);
                    #endregion

                    ViewBag.mallID = model.MallID;
                }
                ViewBag.sf = model.sf;
                ViewBag.sd = model.sd;
                ViewBag.DeliveryChannelType = (int)model.DeliveryChannelType;
                return View("Products", result.Data);
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }
        #endregion

        #region Excel导出

        /// <summary>
        /// Excel导出
        /// </summary>
        /// <param name="model"></param>
        [CheckPermission(PermissionType.ProductList)]
        public void Export(ProductSearch model, ExportType exportType)
        {
            model.IsMall = model.ProductSource == ProductSource.PublicProduct ? false : true;
            //导出商品列表到Excel
            ExportProduct(model, exportType, Response);
        }

        /// <summary>
        /// 导出订单列表（临时处理）
        /// </summary>
        /// <param name="model"></param>
        public static void ExportProduct(ProductSearch model, ExportType exportType, HttpResponseBase Response)
        {
            try
            {
                model.PageIndex = 1;
                model.PageSize = 100000;
                var resultChannel = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelList, new ProductChannelSearch() { PageSize = 999 });

                var workbook = new HSSFWorkbook();

                if (exportType == ExportType.PCL)
                {
                    var result = CMSAPIClient._client.Post<ProductSearch, Result<ProductDomain>>(CMSAPIUrlConfig.PCL_ProductList, model);
                    BuildPCLProductTemplate(workbook, result, resultChannel);
                }
                else
                {
                    model.IsIncludeOffline = true;
                    var result = CMSAPIClient._client.Post<ProductSearch, Result<ProductDomain>>(CMSAPIUrlConfig.MallProduct_Search, model);
                    if (exportType == ExportType.Mall)
                    {
                        BuildMallProductTemplate(model.MallID, workbook, result, resultChannel);
                    }
                    else if (exportType == ExportType.Shop)
                    {
                        BuildShopProductTemplate(workbook, result, resultChannel);
                    }
                }

                string random = DateTime.Now.ToString("yyyyMMddHHmmss") + new Random().Next(100);
                string fileName = HttpUtility.UrlEncode("商品列表导出" + random + ".xls", System.Text.Encoding.UTF8);
                using (MemoryStream ms = new MemoryStream())
                {
                    workbook.Write(ms);
                    ms.Flush();
                    ms.Position = 0;
                    // 设置编码和附件格式
                    Response.Charset = "UTF-8";
                    Response.AppendHeader("Content-Disposition", "attachment;filename=" + fileName);
                    Response.ContentType = "application/ms-excel";
                    ms.WriteTo(Response.OutputStream);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void BuildPCLProductTemplate(HSSFWorkbook workbook, Result<ProductDomain> result, Result<ProductChannelDomain> resultChannel)
        {
            ISheet worksheet = workbook.CreateSheet();
            IRow headerRow = worksheet.CreateRow(0);
            headerRow.CreateCell(0).SetCellValue("商品标题");
            headerRow.CreateCell(1).SetCellValue("商品编码");
            headerRow.CreateCell(2).SetCellValue("市场价");
            headerRow.CreateCell(3).SetCellValue("售价");

            headerRow.CreateCell(4).SetCellValue("库存");
            headerRow.CreateCell(5).SetCellValue("规格名称");
            headerRow.CreateCell(6).SetCellValue("商品sku编码");
            headerRow.CreateCell(7).SetCellValue("销售数量");

            headerRow.CreateCell(8).SetCellValue("所属渠道");
            headerRow.CreateCell(9).SetCellValue("创建时间");
            headerRow.CreateCell(10).SetCellValue("状态");
            headerRow.CreateCell(11).SetCellValue("上架状态");
            headerRow.CreateCell(12).SetCellValue("自动上线时间");
            headerRow.CreateCell(13).SetCellValue("自动下线时间");
            var index = 1;
            foreach (var data in result.Data.Products)
            {
                IRow dataRow = null;
                try
                {
                    var specs = result.Data.ProductSaleDescs.Where(r => r.ProductID == data.ID).ToList();
                    for (int j = 0; j < specs.Count; j++)
                    {
                        dataRow = worksheet.CreateRow(index);
                        index = index + 1;

                        var specExpenses = result.Data.ProductSpecExpenses.FirstOrDefault(x => x.ProductID == data.ID && x.ProductSpecID == specs[j].ID);
                        dataRow.CreateCell(2).SetCellValue(specExpenses.MarketPrice.ToString());
                        dataRow.CreateCell(3).SetCellValue(ProductHelper.GetPriceDesc(specExpenses.Price, specExpenses.Points));
                        dataRow.CreateCell(4).SetCellValue(specs[j].StoreCount.ToString());
                        SetCellPropertyValueNames(dataRow, 5, specs[j]);
                        dataRow.CreateCell(6).SetCellValue(specs[j].SkuCode);
                        dataRow.CreateCell(7).SetCellValue(specs[j].SaleCount);

                        if (j == 0)
                        {
                            dataRow.CreateCell(0).SetCellValue(data.Name);
                            dataRow.CreateCell(1).SetCellValue(data.Code);

                            dataRow.CreateCell(8).SetCellValue(resultChannel.Data.ProductChannels.Where(A => A.ID == data.ChannelID).FirstOrDefault().Name);
                            dataRow.CreateCell(9).SetCellValue(data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"));
                            dataRow.CreateCell(10).SetCellValue(data.Status.GetDescription());
                            dataRow.CreateCell(11).SetCellValue(data.OnSaleStatus.GetDescription());
                            dataRow.CreateCell(12).SetCellValue(data.PutawayStartTime.ToString("yyyy-MM-dd HH:mm:ss"));
                            dataRow.CreateCell(13).SetCellValue(data.PutawayEndTime.ToString("yyyy-MM-dd HH:mm:ss"));
                        }
                    }
                }
                catch (Exception ex)
                {
                    dataRow.CreateCell(1).SetCellValue(ex.Message);
                }
            }

        }
        public static void BuildMallProductTemplate(long mallID, HSSFWorkbook workbook, Result<ProductDomain> result, Result<ProductChannelDomain> resultChannel)
        {
            var resultShops = CMSAPIClient._client.Get<Result<List<Mall.Entity.Shop>>>(string.Format(CMSAPIUrlConfig.MallProduct_GetShops, mallID, false, true));

            ISheet worksheet = workbook.CreateSheet();
            IRow headerRow = worksheet.CreateRow(0);
            headerRow.CreateCell(0).SetCellValue("商品标题");
            headerRow.CreateCell(1).SetCellValue("商品编码");
            headerRow.CreateCell(2).SetCellValue("商品库");
            headerRow.CreateCell(3).SetCellValue("商户名");

            headerRow.CreateCell(4).SetCellValue("市场价");
            headerRow.CreateCell(5).SetCellValue("售价");
            headerRow.CreateCell(6).SetCellValue("库存");
            headerRow.CreateCell(7).SetCellValue("规格名称");
            headerRow.CreateCell(8).SetCellValue("商品sku编码");
            headerRow.CreateCell(9).SetCellValue("销售数量");

            headerRow.CreateCell(10).SetCellValue("备用字段1");
            headerRow.CreateCell(11).SetCellValue("排序");
            headerRow.CreateCell(12).SetCellValue("创建时间");
            headerRow.CreateCell(13).SetCellValue("状态");
            headerRow.CreateCell(14).SetCellValue("上架状态");
            headerRow.CreateCell(15).SetCellValue("自动上线时间");
            headerRow.CreateCell(16).SetCellValue("自动下线时间");
            var index = 1;
            foreach (var data in result.Data.Products)
            {
                IRow dataRow = null;
                try
                {
                    var specs = result.Data.ProductSaleDescs.Where(r => r.ProductID == data.ID).ToList();
                    for (int j = 0; j < specs.Count; j++)
                    {
                        dataRow = worksheet.CreateRow(index);
                        index = index + 1;

                        var specExpenses = result.Data.ProductSpecExpenses.FirstOrDefault(x => x.ProductID == data.ID && x.ProductSpecID == specs[j].ID);

                        dataRow.CreateCell(4).SetCellValue(specExpenses != null ? specExpenses.MarketPrice.ToString() : "");
                        dataRow.CreateCell(5).SetCellValue(specExpenses != null ? ProductHelper.GetPriceDesc(specExpenses.Price, specExpenses.Points) : "");
                        dataRow.CreateCell(6).SetCellValue(specs[j].StoreCount.ToString());
                        SetCellPropertyValueNames(dataRow, 7, specs[j]);
                        dataRow.CreateCell(8).SetCellValue(specs[j].SkuCode);
                        dataRow.CreateCell(9).SetCellValue(specs[j].SaleCount);

                        if (j == 0)
                        {
                            dataRow.CreateCell(0).SetCellValue(data.Name);
                            dataRow.CreateCell(1).SetCellValue(data.Code);

                            dataRow.CreateCell(2).SetCellValue(resultChannel.Data.ProductChannels.Where(A => A.ID == data.ChannelID).Count() > 0 ? "公共商品库-" + resultChannel.Data.ProductChannels.Where(A => A.ID == data.ChannelID).FirstOrDefault().Name.ToString() : "自建");
                            dataRow.CreateCell(3).SetCellValue(resultShops.Data.FirstOrDefault(A => A.ID == data.ShopID).Name);

                            dataRow.CreateCell(10).SetCellValue(data.Remark1);
                            dataRow.CreateCell(11).SetCellValue(data.Rank.ToString());
                            dataRow.CreateCell(12).SetCellValue(data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"));
                            dataRow.CreateCell(13).SetCellValue(data.Status.GetDescription());
                            dataRow.CreateCell(14).SetCellValue(data.OnSaleStatus.GetDescription());
                            dataRow.CreateCell(15).SetCellValue(data.PutawayStartTime.ToString("yyyy-MM-dd HH:mm:ss"));
                            dataRow.CreateCell(16).SetCellValue(data.PutawayEndTime.ToString("yyyy-MM-dd HH:mm:ss"));
                        }
                    }
                }
                catch (Exception ex)
                {
                    dataRow.CreateCell(1).SetCellValue(ex.Message);
                }
            }
        }
        public static void BuildShopProductTemplate(HSSFWorkbook workbook, Result<ProductDomain> result, Result<ProductChannelDomain> resultChannel)
        {
            ISheet worksheet = workbook.CreateSheet();
            IRow headerRow = worksheet.CreateRow(0);
            headerRow.CreateCell(0).SetCellValue("商品标题");
            headerRow.CreateCell(1).SetCellValue("商品编码");
            headerRow.CreateCell(2).SetCellValue("商品库");
            headerRow.CreateCell(3).SetCellValue("市场价");
            headerRow.CreateCell(4).SetCellValue("售价");
            headerRow.CreateCell(5).SetCellValue("库存");

            headerRow.CreateCell(6).SetCellValue("规格名称");
            headerRow.CreateCell(7).SetCellValue("商品sku编码");
            headerRow.CreateCell(8).SetCellValue("销售数量");

            headerRow.CreateCell(9).SetCellValue("备用字段1");
            headerRow.CreateCell(10).SetCellValue("排序");
            headerRow.CreateCell(11).SetCellValue("创建时间");
            headerRow.CreateCell(12).SetCellValue("状态");
            headerRow.CreateCell(13).SetCellValue("上架状态");
            headerRow.CreateCell(14).SetCellValue("自动上线时间");
            headerRow.CreateCell(15).SetCellValue("自动下线时间");
            var index = 1;
            foreach (var data in result.Data.Products)
            {
                IRow dataRow = null;
                try
                {
                    var specs = result.Data.ProductSaleDescs.Where(r => r.ProductID == data.ID).ToList();
                    for (int j = 0; j < specs.Count; j++)
                    {
                        dataRow = worksheet.CreateRow(index);
                        index = index + 1;

                        var specExpenses = result.Data.ProductSpecExpenses.FirstOrDefault(x => x.ProductID == data.ID && x.ProductSpecID == specs[j].ID);
                        dataRow.CreateCell(3).SetCellValue(specExpenses.MarketPrice.ToString());
                        dataRow.CreateCell(4).SetCellValue(ProductHelper.GetPriceDesc(specExpenses.Price, specExpenses.Points));
                        dataRow.CreateCell(5).SetCellValue(specs[j].StoreCount.ToString());
                        SetCellPropertyValueNames(dataRow, 6, specs[j]);
                        dataRow.CreateCell(7).SetCellValue(specs[j].SkuCode);
                        dataRow.CreateCell(8).SetCellValue(specs[j].SaleCount);

                        if (j == 0)
                        {
                            dataRow.CreateCell(0).SetCellValue(data.Name);
                            dataRow.CreateCell(1).SetCellValue(data.Code);
                            dataRow.CreateCell(2).SetCellValue(resultChannel.Data.ProductChannels.Where(A => A.ID == data.ChannelID).Count() > 0 ? "公共商品库-" + resultChannel.Data.ProductChannels.Where(A => A.ID == data.ChannelID).FirstOrDefault().Name.ToString() : "自建");

                            dataRow.CreateCell(9).SetCellValue(data.Remark1);
                            dataRow.CreateCell(10).SetCellValue(data.Rank.ToString());
                            dataRow.CreateCell(11).SetCellValue(data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"));
                            dataRow.CreateCell(12).SetCellValue(data.Status.GetDescription());
                            dataRow.CreateCell(13).SetCellValue(data.OnSaleStatus.GetDescription());
                            dataRow.CreateCell(14).SetCellValue(data.PutawayStartTime.ToString("yyyy-MM-dd HH:mm:ss"));
                            dataRow.CreateCell(15).SetCellValue(data.PutawayEndTime.ToString("yyyy-MM-dd HH:mm:ss"));
                        }
                    }
                }
                catch (Exception ex)
                {
                    dataRow.CreateCell(1).SetCellValue(ex.Message);
                }
            }
        }

        /// <summary>
        /// 设置导出Excel中的规格值
        /// </summary>
        /// <param name="dataRow">当前行</param>
        /// <param name="cellIndex">规格所在列索引</param>
        /// <param name="spec">规格描述实体</param>
        private static void SetCellPropertyValueNames(IRow dataRow, int cellIndex, ProductSaleDesc spec)
        {
            if (!string.IsNullOrWhiteSpace(spec.PropertyValueNames))
            {
                if (spec.Status == Status.Deleted || spec.Status == Status.Freezed)
                {
                    dataRow.CreateCell(cellIndex).SetCellValue(spec.PropertyValueNames + "(" + spec.Status.GetDescription() + ")");
                }
                else
                {
                    dataRow.CreateCell(cellIndex).SetCellValue(spec.PropertyValueNames);
                }
            }
            else
            {
                dataRow.CreateCell(cellIndex).SetCellValue("");
            }
        }

        #endregion


        #region 申请上下架操作
        /// <summary>
        /// 申请上下架操作 - 审核同意
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallProductCheck)]
        public ActionResult ApproveOnSale(long id)
        {
            try
            {
                var api = string.Format(CMSAPIUrlConfig.MallProduct_ApproveOnSale, id, MallID);
                var result = CMSAPIClient._client.Post<Raven.Rpc.IContractModel.RequestModel, Result>(api, CMSAPIClient.RequestModel);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Exception;
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 申请上下架操作 - 审核驳回
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallProductCheck)]
        public ActionResult RejctOnSale(long id)
        {
            try
            {
                var api = string.Format(CMSAPIUrlConfig.MallProduct_RejctOnSale, id, MallID);
                var result = CMSAPIClient._client.Post<Raven.Rpc.IContractModel.RequestModel, Result>(api, CMSAPIClient.RequestModel);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Exception;
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 申请上下架操作 - 审核驳回
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallProductCheck)]
        public ActionResult RejctOnSaleNew(RejctOnSaleRequest request)
        {
            try
            {
                var result = CMSAPIClient._client.Post<RejctOnSaleRequest, Result>(CMSAPIUrlConfig.MallProduct_RejctOnSaleNew, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new Result() { Code = CodeEnum.Error, Message = ex.Message });
            }
        }

        /// <summary>
        /// 商品的商场排序修改
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallProductList)]
        public JsonResult ChangeMallRank(ChangeMallRankRequest request)
        {
            Result result = CMSAPIClient._client.Post<ChangeMallRankRequest, Result>(CMSAPIUrlConfig.MallProduct_ChangeMallRank, request);

            if (result.Code == CodeEnum.Success)
            {
                result.Message = "操作成功";
            }

            return Json(result);
        }


        #endregion


        ///// <summary>
        ///// 查看
        ///// </summary>
        ///// <param name="typeid"></param>
        ///// <param name="shopid"></param>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //[CheckPermission(PermissionType.MallProductList)]
        //[Obsolete]
        //public ActionResult Show(long typeid, long shopid, long id)
        //{
        //    //查询规格与计费信息
        //    var interfixUrl = string.Format(CMSAPIUrlConfig.ProductInterfix_Get, shopid, id);
        //    var interfixM = CMSAPIClient._client.Get<Result<ShopProductModel>>(interfixUrl);
        //    if (interfixM.Code == CodeEnum.Success)
        //    {
        //        ViewBag.InterfixBag = interfixM.Data;
        //    }

        //    //通过productTypeID查询PositionTypeBasicID
        //    var entityUrl = string.Format(CMSAPIUrlConfig.ProductType_Get_Entity, MallID, typeid, 0);
        //    var productTypeEnt = CMSAPIClient._client.Get<Result<ProductType>>(entityUrl);
        //    if (productTypeEnt.Code == CodeEnum.Success)
        //    {
        //        var productTypeEntity = productTypeEnt.Data;
        //        ViewBag.TypeID = typeid.ToString();
        //        ViewBag.TypeName = productTypeEntity.Name;
        //        typeid = productTypeEntity.PositionTypeBasicID;
        //    }

        //    //查询属性、属性值、品牌信息
        //    var proAndValURL = string.Format(CMSAPIUrlConfig.categorybasicGetPropertyAndValueList_Get, typeid, MallID, shopid, id);
        //    var returnProAndValueList = CMSAPIClient._client.Get<Result<PropertyBasicModel>>(proAndValURL);

        //    List<ProductTypePropertyBasic> productBasic = new List<ProductTypePropertyBasic>();
        //    List<ProductTypePropertyValueBasic> productBasicValue = new List<ProductTypePropertyValueBasic>();

        //    List<object> specList = new List<object>();//销售属性

        //    if (returnProAndValueList.Code == CodeEnum.Success)
        //    {
        //        ViewBag.TemplateModel = returnProAndValueList.Data.DeliverTemplateList;
        //        ViewBag.CurrentCustomerCategoryList = returnProAndValueList.Data.CustomerCategoryList;
        //        ViewBag.ProductCategoryMap = returnProAndValueList.Data.ProductCategoryMapEntity;
        //        productBasic = returnProAndValueList.Data.PropertyList;
        //        productBasicValue = returnProAndValueList.Data.PropertyValueList;
        //        //ViewBag.BrandList = returnProAndValueList.Data.BrandList;
        //        foreach (var item in productBasic)
        //        {
        //            if (item.IsSale)
        //            {
        //                specList.Add(new
        //                {
        //                    //属性ID
        //                    AttributeID = item.PropertyID,
        //                    //值名称
        //                    AttributeName = item.Name,
        //                    IsColor = item.IsColor,
        //                    //是否必填项
        //                    Required = item.IsMust,
        //                    //是否销售属性
        //                    SpecificationProperties = item.IsSale,
        //                    //是否可手动输入
        //                    IfHands = item.IsInput,
        //                    //是否枚举
        //                    IsEnum = item.IsEnum,
        //                    //是否多选
        //                    IsMulti = item.IsMulti,
        //                    //属性值list
        //                    PropertyList = productBasicValue.FindAll(x => x.PropertyID == item.PropertyID && x.ProductTypeBasicID == item.ProductTypeBasicID),
        //                });
        //            }
        //        }
        //    }
        //    ViewBag.ObjSale = specList;
        //    ViewBag.TypePropertyBasic = productBasic;
        //    ViewBag.TypePropertyBasicValue = productBasicValue;
        //    ViewBag.ProductIDBag = id.ToString();
        //    return View();
        //}

        #region 查看商品详情
        /// <summary>
        /// 查看商品详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList)]
        public ActionResult NewShow(long id)
        {
            //获取商品相关信息
            var result2 = CMSAPIClient._client.Get<Result<ProductOneDomain>>(string.Format(CMSAPIUrlConfig.ShopProduct_GetProductOneDomain, id, MallID));
            if (result2.Code != CodeEnum.Success)
            {
                throw result2.Throw();
            }

            ShopProducIndexModel viewModel = new ShopProducIndexModel() { ProductOneDomain = result2.Data };
            var search1 = new DeliverTemplateSearch() { ShopId = viewModel.ProductOneDomain.Product.ShopID, Status = 1, PageIndex = 1, PageSize = 1000, MallID = MallID };
            #region 商场自建商品/第三方导入 进入时获取“商品分组”，公共商品进入时获取“渠道”
            if (result2.Data.Product.ProductSource == ProductSource.PublicProduct)
            {
                #region 获取渠道列表
                viewModel.ProductChannels = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelList, new ProductChannelSearch() { PageSize = 999 }).Data.ProductChannels;
                #endregion
                search1.TierType = TierType.Public;
            }
            else
            {
                var search = new CustomerCategorySearch() { MallID = this.MallID, ShopID = this.ShopID, PageSize = 10000, Status = Status.Normal, PageIndex = 1 };
                viewModel.CustomerCategorys = CMSAPIClient._client.Post<CustomerCategorySearch, Result<CustomerCategoryDomain>>(CMSAPIUrlConfig.CustomerCategory_Search, search).Data.CustomerCategorys;

                search1.TierType = TierType.Self;
            }
            #endregion


            viewModel.DeliverTemplates = CMSAPIClient._client.Post<DeliverTemplateSearch, Result<DeliverTemplateDomain>>(CMSAPIUrlConfig.DeliverTemplate_Search, search1).Data.DeliverTemplates;

            #region 获取配置的商品金额与积分的转换比例
            var mallConfigGetUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, MallID);
            var mallConfigResult = CMSAPIClient._client.Get<Result<Entity.MallConfig>>(mallConfigGetUrl);
            if (mallConfigResult.Data == null) { mallConfigResult.Data = new Entity.MallConfig(); }
            viewModel.MallConfig = mallConfigResult.Data;
            #endregion

            #region 自提信息
            //var data = new Dictionary<string, string>();
            //data.Add("mallID", this.MallID.ToString());
            //data.Add("shopID", this.ShopID.ToString());
            //var result = CMSAPIClient._client.Get<Result<List<StorePickUpConfigResponse>>>(CMSAPIUrlConfig.StorePickUpConfig_List, data);
            ViewBag.PickUpList = result2.Data?.StorePickUpConfigList??new List<StorePickUpConfigResponse>();

            #endregion

            #region 获取商户是否开启‘商场自营商户’配置

            var data2 = new Dictionary<string, string>
            {
                { "mallID", MallID.ToString() },
                { "shopID", ShopID.ToString() }
            };
            var shopShowConfigResult = CMSAPIClient._client.Get<Result<ShopShowListModel>>(CMSAPIUrlConfig.ShopConfig_GetShopShowConfigByShopID, data2);
            viewModel.ShopShowConfig = shopShowConfigResult.Data == null ? new ShopShowListModel() : shopShowConfigResult.Data;
            #endregion

            var labelRes = CMSAPIClient._client.Get<Result<List<LabelModel>>>(CMSAPIUrlConfig.Label_GetServiceLabels + "?mallId=" + result2.Data.Product.MallID);
            viewModel.Labels = labelRes.Data ?? new List<LabelModel>();

            #region 商品服务标签开关
            CommonLogic.HandleLabelSwitch(viewModel, ViewBag.IsPCL);
            #endregion

          
            return View(viewModel);
        }


        /// <summary>
        /// 查看商品详情--抖音
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.TiktokProduct)]
        public ActionResult ShowForDY(long id)
        {
            //获取商品相关信息
            var result2 = CMSAPIClient._client.Get<Result<ProductOneDomain>>(string.Format(CMSAPIUrlConfig.DY_ShopProduct_GetProductOneDomain, id, MallID));
            if (result2.Code != CodeEnum.Success)
            {
                throw result2.Throw();
            }

            ShopProducIndexModel viewModel = new ShopProducIndexModel() { ProductOneDomain = result2.Data };
            var search1 = new DeliverTemplateSearch() { ShopId = viewModel.ProductOneDomain.Product.ShopID, Status = 1, PageIndex = 1, PageSize = 1000, MallID = MallID };
            #region 商场自建商品/第三方导入 进入时获取“商品分组”，公共商品进入时获取“渠道”
            if (result2.Data.Product.ProductSource == ProductSource.PublicProduct)
            {
                #region 获取渠道列表
                viewModel.ProductChannels = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelList, new ProductChannelSearch() { PageSize = 999 }).Data.ProductChannels;
                #endregion
                search1.TierType = TierType.Public;
            }
            else
            {
                var search = new CustomerCategorySearch() { MallID = this.MallID, ShopID = this.ShopID, PageSize = 10000, Status = Status.Normal, PageIndex = 1 };
                viewModel.CustomerCategorys = CMSAPIClient._client.Post<CustomerCategorySearch, Result<CustomerCategoryDomain>>(CMSAPIUrlConfig.CustomerCategory_Search, search).Data.CustomerCategorys;

                search1.TierType = TierType.Self;
            }
            #endregion


            viewModel.DeliverTemplates = CMSAPIClient._client.Post<DeliverTemplateSearch, Result<DeliverTemplateDomain>>(CMSAPIUrlConfig.DeliverTemplate_Search, search1).Data?.DeliverTemplates ?? new List<DeliverTemplate>();

            #region 获取配置的商品金额与积分的转换比例
            var mallConfigGetUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, MallID);
            var mallConfigResult = CMSAPIClient._client.Get<Result<Entity.MallConfig>>(mallConfigGetUrl);
            if (mallConfigResult.Data == null) { mallConfigResult.Data = new Entity.MallConfig(); }
            viewModel.MallConfig = mallConfigResult.Data;
            #endregion

            #region 自提信息
            var data = new Dictionary<string, string>();
            data.Add("mallID", this.MallID.ToString());
            data.Add("shopID", this.ShopID.ToString());
            var result = CMSAPIClient._client.Get<Result<List<StorePickUpConfigResponse>>>(CMSAPIUrlConfig.StorePickUpConfig_List, data);
            ViewBag.PickUpList = result.Data ?? new List<StorePickUpConfigResponse>();
            #endregion

            #region 获取商户是否开启‘商场自营商户’配置

            var data2 = new Dictionary<string, string>
            {
                { "mallID", MallID.ToString() },
                { "shopID", ShopID.ToString() }
            };
            var shopShowConfigResult = CMSAPIClient._client.Get<Result<ShopShowListModel>>(CMSAPIUrlConfig.ShopConfig_GetShopShowConfigByShopID, data2);
            viewModel.ShopShowConfig = shopShowConfigResult.Data == null ? new ShopShowListModel() : shopShowConfigResult.Data;
            #endregion

            var labelRes = CMSAPIClient._client.Get<Result<List<LabelModel>>>(CMSAPIUrlConfig.Label_GetServiceLabels + "?mallId=" + MallID);
            viewModel.Labels = labelRes.Data ?? new List<LabelModel>();

            #region 商品服务标签开关
            CommonLogic.HandleLabelSwitch(viewModel, ViewBag.IsPCL);
            #endregion

            //获取抖音配置
            var douYinConfigRes = CMSAPIClient._client.Get<Result<TiktokAppletConfig>>(string.Format(CMSAPIUrlConfig.TiktokApplet_GetOne, MallID));
            ViewBag.DouYinConfig = douYinConfigRes.Data;

            return View("NewShow",viewModel);
        }

        #endregion

        #region 调整公共商品售价
        /// <summary>
        /// 调整公共商品售价 页面展示
        /// </summary>
        /// <param name="productID">商品ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductEdit)]
        public ActionResult ShowSpecInfo(long mallID, long productID, long shopID = 0, bool isMall = false)
        {
            #region 获取配置的商品金额与积分的转换比例
            var mallConfigGetUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, mallID);
            var mallConfigResult = CMSAPIClient._client.Get<Result<Entity.MallConfig>>(mallConfigGetUrl);
            if (mallConfigResult.Data == null)
            {
                mallConfigResult.Data = new Entity.MallConfig();
            }
            #endregion

            Dictionary<string, string> dicParams = new Dictionary<string, string>();
            dicParams.Add("mallID", mallID.ToString());
            dicParams.Add("productID", productID.ToString());
            var specInfoResult = CMSAPIClient._client.Get<Result<List<GetPubSpecInfoByProductIDModel>>>(CMSAPIUrlConfig.Product_GetPubSpecInfoByProductID, dicParams);

            if (specInfoResult.Code != CodeEnum.Success)
            {
                return Json(specInfoResult);
            }
            ViewBag.ModalTitle = "售价调整（猫酷商品库商品仅支持修改支付金额，商品总价不变）";
            if (isMall)
            {
                ViewBag.ModalTitle = "售价调整";
            }
            if (shopID > 0)
            {
                ViewBag.ModalTitle = "售价调整";
            }
            ViewBag.MallConfig = mallConfigResult.Data;
            ViewBag.ProductID = productID;
            ViewBag.IsMall = isMall;
            return View(specInfoResult.Data);
        }
        /// <summary>
        /// 商场层调整公共商品售价
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductEdit)]
        [HttpPost]
        public JsonResult AdjustPrice([FromBody] AdjustPriceRequest request)
        {
            var adjustPriceResult = CMSAPIClient._client.Post<AdjustPriceRequest, Result>(CMSAPIUrlConfig.Product_AdjustPrice, request);

            return Json(adjustPriceResult);
        }


        #endregion

        #region 调整会员权限
        /// <summary>
        /// 调整会员权限 页面展示
        /// </summary>
        /// <param name="productID">商品ID</param>
        /// <returns></returns>
        [CheckPermissions(PermissionType.ProductEdit, PermissionType.TiktokProduct)]
        public ActionResult GetVipRights(UpdateVipRightsRequest request)
        {
            CardLevelModel cardLevelModel = MallCardService.GetInstance.GetCardLevelByMallID(request.MallID);

            ViewBag.MallCardLevelList = cardLevelModel.MallCardLevelList;
            ViewBag.VIPCardLevelList = cardLevelModel.MemberCardConfig;

            if (request.ProductIDs == null || request.ProductIDs.Count == 0)
            {
                throw new Exception("请选择商品");
            }

            if (request.ProductIDs.Count > 1)
            {
                ViewBag.ProductAuth = null;
            }
            else
            {
                #region 获取该商品支持的会员权限列表
                var apiUrl = string.Format(CMSAPIUrlConfig.Product_GetVipRights, request.ProductIDs.FirstOrDefault());
                Dictionary<string, string> dicParams = new Dictionary<string, string>();
                dicParams.Add("productID", request.ProductIDs.FirstOrDefault().ToString());
                dicParams.Add("mallID", request.MallID.ToString());
                var productAuth = CMSAPIClient._client.Get<Result<ProductAuth>>(apiUrl, dicParams);
                ViewBag.ProductAuth = productAuth.Data;
                #endregion
            }

            ViewBag.ProductIDs = request.ProductIDs;
            return View();
        }
        /// <summary>
        /// 调整会员权限
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [CheckPermissions(PermissionType.ProductEdit, PermissionType.TiktokProduct)]
        public JsonResult UpdateVipRights(UpdateVipRightsRequest request)
        {
            if (request.MallCardLevels == null)
            {
                request.MallCardLevels = "";
            }
            if (request.VIPCardLevels == null)
            {
                request.VIPCardLevels = "";
            }

            var adjustPriceResult = CMSAPIClient._client.Post<UpdateVipRightsRequest, Result>(CMSAPIUrlConfig.Product_UpdateVipRights, request);

            return Json(adjustPriceResult);
        }
        #endregion


        #region 批量改价
        /// <summary>
        /// 批量改价（公共商品）
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductEdit)]
        [HttpPost]
        public JsonResult BatchChangePrice([FromBody] BatchChangePriceRequest request)
        {
            var batchChangePriceResult = CMSAPIClient._client.Post<BatchChangePriceRequest, Result<decimal, decimal>>(CMSAPIUrlConfig.Product_BatchChangePrice, request);

            return Json(batchChangePriceResult);
        }
        #endregion

        #region 隐藏/展示 公共商品
        /// <summary>
        /// 隐藏/展示 公共商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult ProductDisplay(ProductDisplayRequest request)
        {
            Result resultDisplay = CMSAPIClient._client.Post<ProductDisplayRequest, Result>(CMSAPIUrlConfig.Product_ProductDisplay, request);
            return Json(resultDisplay);
        }
        #endregion

        #region  商场层批量审核/批量驳回

        [CheckPermission(PermissionType.MallProductCheck)]
        public JsonResult ProductExamine(ProductExamineBacthRequest request)
        {
            Result result = CMSAPIClient._client.Post<ProductExamineBacthRequest, Result>(CMSAPIUrlConfig.MallProduct_ProductExamineBatch, request);
            result.Message = "操作成功";
            return Json(result);
        }

        #endregion


        #region 第三方商品导入，目前用于昂捷，后期可以改造该方法支持其它第三方玩法

        /// <summary>
        /// 第三方商品列表展示
        /// </summary>
        /// <param name="jsFunc"></param>
        /// <param name="pageNo"></param>
        /// <param name="pageSize"></param>
        /// <param name="isAllImport"></param>
        /// <param name="sourceType"></param>
        /// <param name="name"></param>
        /// <param name="sku"></param>
        /// <returns></returns>       
        [CheckPermission(PermissionType.MallProductList)]
        public ActionResult ThirdSkuListView(long mallId, string jsFunc, string name, string sku, int pageNo = 1, int pageSize = 20, bool isAllImport = true, int sourceType = 0)
        {
            if (sourceType == (int)ProductSource3TP.RMIS)
            {
                var findRMISPrdBaseInfoListUrl = string.Format(CMSAPIUrlConfig.RMIS_FindRMISProductList, mallId, pageNo, pageSize);
                findRMISPrdBaseInfoListUrl += $"&name={name}";
                findRMISPrdBaseInfoListUrl += $"&sku={sku}";
                var result = CMSAPIClient._client.Post<Result<GetPrdBaseInfoResponse>>(findRMISPrdBaseInfoListUrl, new Dictionary<string, string>());
                if (result.Code == CodeEnum.Success)
                {
                    long count = result.Data.RowsCount;

                    var pager = new Pager().GetJumperForAjax(pageNo, pageSize, (int)count, jsFunc + "({0}," + pageNo + ")");

                    ViewBag.itemList = result.Data.ReturnObject;
                    ViewBag.pager = pager;
                    ViewBag.totalCount = count;
                }
                ViewBag.isAllImport = isAllImport;
                ViewBag.sourceType = sourceType;

            }
            return View();
        }

        /// <summary>
        /// 导入第三方商品
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallProductList)]
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Import3tpProducts(Import3tpProductRequest model)
        {
            try
            {
                var result = CMSAPIClient._client.Post<Import3tpProductRequest, Result>(CMSAPIUrlConfig.Third_ImportProducts, model);
                if (result.Code != CodeEnum.Success)
                {
                    throw result.Throw();
                }
                else
                {
                    return Json(new { });
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }


        /// <summary>
        /// /同步渠道商品
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductEdit)]
        public ActionResult Sync3tpProduct(long mallId)
        {
            var flag = false;
            var err = "";
            try
            {
                var post = new Sync3tpProductRequest()
                {
                    MallID = mallId,
                };

                var sync3tpProductResult = CMSAPIClient._client.Post<Sync3tpProductRequest, Result>(CMSAPIUrlConfig.Sync3tpProduct, post);
                if (sync3tpProductResult.Code == CodeEnum.Success)
                {
                    flag = true;
                }
                else
                {
                    err = sync3tpProductResult.Exception != null ? sync3tpProductResult.Exception.Message : sync3tpProductResult.Message;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag, err = err });
        }
        #endregion

        #region 福禄商品导入

        /// <summary>
        /// 第三方商品列表展示
        /// </summary>
        /// <param name="jsFunc"></param>
        /// <param name="pageNo"></param>
        /// <param name="pageSize"></param>
        /// <param name="isAllImport"></param>
        /// <param name="sourceType"></param>
        /// <param name="name"></param>
        /// <param name="sku"></param>
        /// <returns></returns>       
        [CheckPermission(PermissionType.MallProductList)]
        public ActionResult FuluProductListView(GetFuluProductListRequest request)
        {
            var result = CMSAPIClient._client.Post<GetFuluProductListRequest, PageResult<List<GetFuluProductListModel>>>(CMSAPIUrlConfig.Fulu_FindProductList, request);
            if (result.Code == CodeEnum.Success)
            {
                long count = result.Count;
                var pager = new Pager().GetJumperForAjax(request.PageIndex, request.PageSize, (int)count, "searchFuLuProductList" + "({0}," + request.PageIndex + ")");

                ViewBag.itemList = result.Data;
                ViewBag.pager = pager;
                ViewBag.totalCount = count;
            }
            ViewBag.isAllImport = false;
            ViewBag.sourceType = (int)ProductSource3TP.Fulu;
            return View();
        }
        #endregion



        #region 公共商品库

        /// <summary>
        /// 查看商品详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public ActionResult NewShowPCL(long id)
        {
            //获取商品相关信息
            var result2 = CMSAPIClient._client.Get<Result<ProductOneDomain>>(string.Format(CMSAPIUrlConfig.PCL_ShopProduct_GetProductOneDomain, id, MallID));
            if (result2.Code != CodeEnum.Success)
            {
                throw result2.Throw();
            }

            ShopProducIndexModel viewModel = new ShopProducIndexModel() { ProductOneDomain = result2.Data };
            var search1 = new DeliverTemplateSearch() { ShopId = viewModel.ProductOneDomain.Product.ShopID, Status = 1, PageIndex = 1, PageSize = 1000 };
            #region 商场自建商品/第三方导入 进入时获取“商品分组”，公共商品进入时获取“渠道”
            if (result2.Data.Product.ProductSource == ProductSource.PublicProduct)
            {
                #region 获取渠道列表
                viewModel.ProductChannels = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_PCL_ChannelList, new ProductChannelSearch() { PageSize = 999 }).Data.ProductChannels;
                #endregion
                search1.TierType = TierType.Public;
            }
            else
            {
                var search = new CustomerCategorySearch() { MallID = this.MallID, ShopID = this.ShopID, PageSize = 10000, Status = Status.Normal, PageIndex = 1 };
                viewModel.CustomerCategorys = CMSAPIClient._client.Post<CustomerCategorySearch, Result<CustomerCategoryDomain>>(CMSAPIUrlConfig.PCL_CustomerCategory_Search, search).Data.CustomerCategorys;

                search1.TierType = TierType.Self;
            }
            #endregion


            viewModel.DeliverTemplates = CMSAPIClient._client.Post<DeliverTemplateSearch, Result<DeliverTemplateDomain>>(CMSAPIUrlConfig.PCL_DeliverTemplate_Search, search1).Data.DeliverTemplates;

            #region 获取配置的商品金额与积分的转换比例
            //var mallConfigGetUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, MallID);
            //var mallConfigResult = CMSAPIClient._client.Get<Result<Entity.MallConfig>>(mallConfigGetUrl);
            //if (mallConfigResult.Data == null) { mallConfigResult.Data = new Entity.MallConfig(); }
            viewModel.MallConfig = new Entity.MallConfig();
            #endregion

            #region 自提信息
            //var data = new Dictionary<string, string>();
            //data.Add("mallID", this.MallID.ToString());
            //data.Add("shopID", this.ShopID.ToString());
            //var result = CMSAPIClient._client.Get<Result<List<StorePickUpConfigResponse>>>(CMSAPIUrlConfig.StorePickUpConfig_List, data);
            ViewBag.PickUpList = result2.Data?.StorePickUpConfigList ?? new List<StorePickUpConfigResponse>();
            #endregion

            #region 获取商户是否开启‘商场自营商户’配置

            //var data2 = new Dictionary<string, string>
            //{
            //    { "mallID", MallID.ToString() },
            //    { "shopID", ShopID.ToString() }
            //};
            //var shopShowConfigResult = CMSAPIClient._client.Get<Result<ShopShowListModel>>(CMSAPIUrlConfig.ShopConfig_GetShopShowConfigByShopID, data2);
            //viewModel.ShopShowConfig = shopShowConfigResult.Data == null ? new ShopShowListModel() : shopShowConfigResult.Data;
            viewModel.ShopShowConfig = new ShopShowListModel();
            #endregion

            //var labelRes = CMSAPIClient._client.Get<Result<List<LabelModel>>>(CMSAPIUrlConfig.Label_GetServiceLabels + "?mallId=" + MallID);
            //viewModel.Labels = labelRes.Data ?? new List<LabelModel>();
            viewModel.Labels = new List<LabelModel>();

            #region 商品服务标签开关
            CommonLogic.HandleLabelSwitch(viewModel, 1);
            #endregion

            return View("NewShow", viewModel);
        }

        #endregion

        #region 集团层
        /// <summary>
        /// 查看商品详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult NewShowGroup(long id)
        {
            //获取商品相关信息
            var result2 = CMSAPIClient._client.Get<Result<ProductOneDomain>>(string.Format(CMSAPIUrlConfig.Group_ShopProduct_GetProductOneDomain, id, GroupID));
            if (result2.Code != CodeEnum.Success)
            {
                throw result2.Throw();
            }

            ShopProducIndexModel viewModel = new ShopProducIndexModel() { ProductOneDomain = result2.Data };
            var search1 = new DeliverTemplateSearch() { ShopId = viewModel.ProductOneDomain.Product.ShopID, GroupID = GroupID, Status = 1, PageIndex = 1, PageSize = 1000 };

            #region 获取渠道列表
            viewModel.ProductChannels = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.Group_ChannelList, new ProductChannelSearch() { PageSize = 999, GroupID = GroupID }).Data.ProductChannels;
            #endregion
            search1.TierType = TierType.Group;


            viewModel.DeliverTemplates = CMSAPIClient._client.Post<DeliverTemplateSearch, Result<DeliverTemplateDomain>>(CMSAPIUrlConfig.Group_DeliverTemplate_Search, search1).Data.DeliverTemplates;

            #region 获取配置的商品金额与积分的转换比例
            //var mallConfigGetUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, MallID);
            //var mallConfigResult = CMSAPIClient._client.Get<Result<Entity.MallConfig>>(mallConfigGetUrl);
            //if (mallConfigResult.Data == null) { mallConfigResult.Data = new Entity.MallConfig(); }
            viewModel.MallConfig = new Entity.MallConfig();
            #endregion

            #region 自提信息
            //var data = new Dictionary<string, string>();
            //data.Add("mallID", this.MallID.ToString());
            //data.Add("shopID", this.ShopID.ToString());
            //data.Add("groupID", this.GroupID.ToString());
            //var result = CMSAPIClient._client.Get<Result<List<StorePickUpConfigResponse>>>(CMSAPIUrlConfig.Group_StorePickUpConfig_List, data);
            ViewBag.PickUpList = result2.Data?.StorePickUpConfigList ?? new List<StorePickUpConfigResponse>();
            #endregion

            #region 获取商户是否开启‘商场自营商户’配置

            //var data2 = new Dictionary<string, string>
            //{
            //    { "mallID", MallID.ToString() },
            //    { "shopID", ShopID.ToString() }
            //};
            //var shopShowConfigResult = CMSAPIClient._client.Get<Result<ShopShowListModel>>(CMSAPIUrlConfig.ShopConfig_GetShopShowConfigByShopID, data2);
            //viewModel.ShopShowConfig = shopShowConfigResult.Data == null ? new ShopShowListModel() : shopShowConfigResult.Data;
            viewModel.ShopShowConfig = new ShopShowListModel();
            #endregion
            string labelUrl = CMSAPIUrlConfig.Group_Label_GetServiceLabels + "?groupId=" + GroupID;
            if (result2.Data.Product.MallID > 0) {
                labelUrl = CMSAPIUrlConfig.Label_GetServiceLabels + "?mallId=" + result2.Data.Product.MallID;
            }
            var labelRes = CMSAPIClient._client.Get<Result<List<LabelModel>>>(labelUrl);
            viewModel.Labels = labelRes.Data ?? new List<LabelModel>();

            #region 商品服务标签开关
            CommonLogic.HandleLabelSwitch(viewModel, 1);
            #endregion

            return View("NewShow", viewModel);
        }

        #endregion
    }
}