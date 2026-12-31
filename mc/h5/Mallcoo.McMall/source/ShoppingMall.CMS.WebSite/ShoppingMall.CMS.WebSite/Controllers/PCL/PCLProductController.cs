using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using Mallcoo.Lib.Enum;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Raven.AspNetWebApiClient.IContractModel;
using ShoppingMall.Entity.Record;
using ShoppingMall.ThirdParty.Service.Model.JD.JDProduct;
using ShoppingMall.CMS.WebSite.Util;
using ShoppingMall.CMS.BusinessModel.Request;
using Mall.Entity;
using ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX.Request;
using ShoppingMall.Entity.JDHK;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 商场 商品列表
    /// </summary>
    public class PCLProductController : BaseController
    {
        /// <summary>
        ///  首页
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductList)]
        public ActionResult Index()
        {
            //获取所有的渠道信息
            var url = string.Format(CMSAPIUrlConfig.PCL_GetChannels, 0);
            var channelResult = CMSAPIClient._client.Get<Result<ProductChannelDomain>>(url);

            //获取所有的商品二级分类信息
            CustomerCategorySearch search = new CustomerCategorySearch() { MallID = 0, IsParent = false, PageSize = 10000, Status = Status.Normal, };
            var categoryResult = CMSAPIClient._client.Post<CustomerCategorySearch, Result<CustomerCategoryDomain>>(CMSAPIUrlConfig.CustomerCategory_Search, search);

            var viewMode = new ShopProducIndexModel()
            {
                CustomerCategorys = categoryResult.Data.CustomerCategorys,
                ProductChannels = channelResult.Data.ProductChannels,
            };
            ViewBag.ShopID = WebConfig.VirtulShopID;
            return View(viewMode);
        }

        /// <summary>
        /// 商品列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductList)]
        public ActionResult Products(ProductSearch model)
        {
            try
            {
                var result = CMSAPIClient._client.Post<ProductSearch, Result<ProductDomain>>(CMSAPIUrlConfig.PCL_ProductList, model);
                if (result.Code == CodeEnum.Success)
                {
                    ViewBag.Page = new Pager().GetJumperForAjax(model.PageIndex, model.PageSize, result.Data.ProductCount, "getProductList({0})");
                    return View(result.Data);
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
        /// 用于修复价格同步时的问题 - 后期修复价格同步异常后，需要删除该接口
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.FixData)]
        [HttpPost]
        public ActionResult FixProductSpecData(long productID)
        {
            try
            {
                var url = string.Format("PCL/FixProductSpecData/{0}", productID);

                var result = CMSAPIClient._client.Get<Result>(url);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        #region 按渠道改价
        /// <summary>
        /// 展示调整渠道价页面
        /// </summary>
        /// <param name="ChannelID"></param>
        /// <returns></returns>
        public ActionResult ShowChannelScale()
        {
            //获取所有的第三方渠道信息
            var resultChannel = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelList,
                new ProductChannelSearch() { PageSize = 999, SourceType = -2 });

            ViewBag.ThridPartyChannels = resultChannel.Data.ProductChannels;

            #region 获取渠道价格
            var ChannelID = resultChannel.Data.ProductChannels.FirstOrDefault().ID;

            string getChannelScaleUrl = string.Format(CMSAPIUrlConfig.GetChannelScale, ChannelID);

            var resultBatchPriceSetting = CMSAPIClient._client.Post<Result<ThirdPartyProductRate>>(getChannelScaleUrl, new Dictionary<string, string>());

            if (resultBatchPriceSetting.Code != CodeEnum.Success)
            {
                return Json(resultBatchPriceSetting);
            }

            #endregion

            return View(resultBatchPriceSetting.Data);
        }

        /// <summary>
        /// 获取按渠道调整价格记录
        /// </summary>
        /// <param name="ChannelID"></param>
        /// <returns></returns>
        public JsonResult GetChannelScale(long ChannelID)
        {
            string getChannelScaleUrl = string.Format(CMSAPIUrlConfig.GetChannelScale, ChannelID);

            var resultBatchPriceSetting = CMSAPIClient._client.Post<Result<ThirdPartyProductRate>>(getChannelScaleUrl, new Dictionary<string, string>());

            if (resultBatchPriceSetting.Code != CodeEnum.Success)
            {
                return Json(resultBatchPriceSetting);
            }

            return Json(new { scale = resultBatchPriceSetting.Data.Scale });
        }

        /// <summary>
        /// 按渠道改价（第三方商品）
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductEdit)]
        public JsonResult BatchChange3TPPrice(BatchChange3TPPriceRequest request)
        {
            var batchChange3TPPriceResult = CMSAPIClient._client.Post<BatchChange3TPPriceRequest, Result>(CMSAPIUrlConfig.BatchChange3TPPrice, request);

            return Json(batchChange3TPPriceResult);
        }
        #endregion

        #region 获取JD商品组

        /// <summary>
        /// 商品列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductList)]
        public JsonResult JDFindWareGroups(int pageNo = 1, int pageSize = 20)
        {
            try
            {
                var findWareGroupsUrl = string.Format(CMSAPIUrlConfig.JD_FindWareGroups, pageNo, pageSize);
                var result = CMSAPIClient._client.Post<Result<List<FindWareGroupsResponse>>>(findWareGroupsUrl, new Dictionary<string, string>());
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { model = result.Data });
                }
                else
                {
                    return Json(new { msg = "查询失败" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { msg = "查询失败" });
            }
        }

        #region JD sku列表
        /// <summary>
        ///  JD sku列表， 支持江湖商品和开普勒商品
        /// </summary>
        /// <param name="groupCode">商品组code</param>
        /// <param name="jsFunc"></param>
        /// <param name="pageNo"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductList)]
        public ActionResult JDSkuListView(string groupCode, string name, string sku, string jsFunc, int pageNo = 1, int pageSize = 20, bool isAllImport = true, int sourceType = 0)
        {

            var findSkusByGroupCodeUrl = string.Format(CMSAPIUrlConfig.JD_FindSkusByGroupCode, groupCode, pageNo, pageSize, sourceType);
            findSkusByGroupCodeUrl += $"&name={name}";
            findSkusByGroupCodeUrl += $"&sku={sku}";
            var result = CMSAPIClient._client.Post<Result<FindSkusByGroupCodeResponse>>(findSkusByGroupCodeUrl, new Dictionary<string, string>());
            if (result.Code == CodeEnum.Success)
            {
                long count = 0;
                count = result.Data.totalCount;

                var pager = new Pager().GetJumperForAjax(pageNo, pageSize, (int)count, jsFunc + "({0}," + groupCode + ")");

                ViewBag.itemList = result.Data.skuList;
                ViewBag.pager = pager;
                ViewBag.totalCount = count;
            }
            ViewBag.isAllImport = isAllImport;
            ViewBag.sourceType = sourceType;
            return View();
        }

        /// <summary>
        /// 导入JD商品
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductList)]
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult ImportJDProducts(ImportJDProductRequest model)
        {
            try
            {
                var result = CMSAPIClient._client.Post<ImportJDProductRequest, Result>(CMSAPIUrlConfig.JD_ImportJDProducts, model);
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

        #endregion

        #endregion

        /// <summary>
        /// 税率导入
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_ProductList)]
        public ActionResult ImportExcel()
        {
            var result = new Result();
            HttpPostedFileBase files = Request.Files["cusFile"];
            if (files == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "请选择文件";
                return Json(result);
            }
            string name = files.FileName;
            //判断是不是Excel文件
            string currFileExtension = name.Substring(name.LastIndexOf("."));
            if (currFileExtension != ".xlsx" && currFileExtension != ".xls")
            {
                result.Code = CodeEnum.Error;
                result.Message = "请上传Excel文件";
                return Json(result);
            }
            result = FileStreamUitl.PostFileStream(WebConfig.SiteDomain_CMSService + "product/ImportTaxData", files, name, Request.Cookies);
            return Json(result);
        }

        /// <summary>
        /// 税率保存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_ProductList)]
        public ActionResult SaveTax(SaveProductTaxRequest request)
        {
            var result = new Result();
            try
            {
                result = CMSAPIClient._client.Post<SaveProductTaxRequest, Result>(CMSAPIUrlConfig.Product_SaveTax, request);
            }
            catch (Exception ex)
            {
                result.SetError(ex.Message);
            }
            return Json(result);
        }


        #region 海库 京东pop店商品相关

        /// <summary>
        /// 海库 京东pop店商品导入
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public ActionResult JDPOPImport()
        {
            return View();
        }

        /// <summary>
        /// 获取导入记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public ActionResult GetImportList(GetJDPOPHKRecordRequest request)
        {
            var result = new PageResult<List<JDPOPHKImportRecord>>();
            try
            {
                result = CMSAPIClient._client.Post<GetJDPOPHKRecordRequest, PageResult<List<JDPOPHKImportRecord>>>("/PCL/GetImportList", request);
            }
            catch (Exception ex)
            {
                result.SetError(ex.Message);
            }
            return Json(result);
        }

        /// <summary>
        /// 商品导入
        /// </summary>
        /// <returns></returns>

        [HttpPost]
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public ActionResult ProductImport()
        {
            var result = new Result();
            if (Request.Files.Count == 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "请选择文件";
                return Json(result);
            }

            HttpPostedFileBase files = Request.Files[0];

            string name = files.FileName;
            //判断是不是Excel文件
            string currFileExtension = name.Substring(name.LastIndexOf("."));
            if (currFileExtension != ".xlsx" && currFileExtension != ".xls")
            {
                result.Code = CodeEnum.Error;
                result.Message = "请上传Excel文件";
                return Json(result);
            }
            string categoryIds = Request.Form["categoryIds"];
            var postDict = new Dictionary<string, string>();
            postDict.Add("categoryIds", categoryIds);
            result = FileStreamUitl.PostFileStream(WebConfig.SiteDomain_CMSService + "PCL/JDPOPProductImport",
                files, name, Request.Cookies, postDict: postDict);
            return Json(result);
        }

        #endregion
    }
}