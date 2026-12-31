using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Group;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.CMS.WebSite.Util;
using ShoppingMall.Entity.JDHK;
using ShoppingMall.Entity.Record;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Model.JD.JDProduct;
using System.Web;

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
                CustomerCategorys = categoryResult.Data?.CustomerCategorys ?? new List<Entity.CustomerCategory>(),
                ProductChannels = channelResult.Data?.ProductChannels ?? new List<ProductChannelModel>(),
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
                var url = string.Format("PCL/FixProductSpecData/{0}?mallId={1}", productID, MallID);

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
        [HttpPost]
        public JsonResult BatchChange3TPPrice([FromBody] BatchChange3TPPriceRequest request)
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
        [CheckPermission(PermissionType.PCL_ProductList)]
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
        public async Task<ActionResult> ImportExcel(IFormFile cusFile)
        {
            var result = new Result();
            if (cusFile == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "请选择文件";
                return Json(result);
            }
            string name = cusFile.FileName;
            //判断是不是Excel文件
            string currFileExtension = Path.GetExtension(name);
            if (currFileExtension != ".xlsx" && currFileExtension != ".xls")
            {
                result.Code = CodeEnum.Error;
                result.Message = "请上传Excel文件";
                return Json(result);
            }
            result = await FileStreamUitl.PostFileStreamAsync(WebConfig.SiteDomain_CMSService + "product/ImportTaxData", cusFile, name, Request.Cookies);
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
                request.MallId = MallID;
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
        public async Task<ActionResult> ProductImport(IFormFile file, [FromForm] string categoryIds)
        {
            var result = new Result();



            string name = file.FileName;
            //判断是不是Excel文件
            string currFileExtension = Path.GetExtension(name);
            if (currFileExtension != ".xlsx" && currFileExtension != ".xls")
            {
                result.Code = CodeEnum.Error;
                result.Message = "请上传Excel文件";
                return Json(result);
            }
            var postDict = new Dictionary<string, string>();
            postDict.Add("categoryIds", categoryIds);
            result = await FileStreamUitl.PostFileStreamAsync(WebConfig.SiteDomain_CMSService + "PCL/JDPOPProductImport",
                file, name, Request.Cookies, postDict: postDict);
            return Json(result);
        }

        #endregion

        #region 集团层

        /// <summary>
        ///  首页
        /// </summary>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult GroupIndex()
        {
            //获取所有的渠道信息
            var url = string.Format(CMSAPIUrlConfig.Group_GetChannels, 0) + GroupID;
            var channelResult = CMSAPIClient._client.Get<Result<ProductChannelDomain>>(url);


            //获取所有的商品二级分类信息
            CustomerCategorySearch search = new CustomerCategorySearch() { MallID = 0, GroupID = GroupID, IsParent = false, PageSize = 10000, Status = Status.Normal, };
            var categoryResult = CMSAPIClient._client.Post<CustomerCategorySearch, Result<CustomerCategoryDomain>>(CMSAPIUrlConfig.Group_CustomerCategory_Search, search);

            var viewMode = new ShopProducIndexModel()
            {
                CustomerCategorys = categoryResult.Data?.CustomerCategorys ?? new List<Entity.CustomerCategory>(),
                ProductChannels = channelResult.Data?.ProductChannels ?? new List<ProductChannelModel>(),
            };
            ViewBag.ShopID = ShopID;
            return View("Index", viewMode);
        }


        /// <summary>
        /// 商品列表
        /// </summary>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult ProductsForGroup(ProductSearch model)
        {
            try
            {
                model.ProductSource = ProductSource.GroupPublicProduct;
                var result = CMSAPIClient._client.Post<ProductSearch, Result<ProductDomain>>(CMSAPIUrlConfig.Group_ProductList, model);
                if (result.Code == CodeEnum.Success)
                {
                    ViewBag.Page = new Pager().GetJumperForAjax(model.PageIndex, model.PageSize, result.Data.ProductCount, "getProductList({0})");
                    return View("Products", result.Data);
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

        [HttpPost]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult GroupImportProduct()
        {
            //获取所有的渠道信息
            var url = string.Format(CMSAPIUrlConfig.Group_GetChannels, 0) + GroupID;
            var channelResult = CMSAPIClient._client.Get<Result<ProductChannelDomain>>(url);


            //获取所有的商品二级分类信息
            //CustomerCategorySearch search = new CustomerCategorySearch() { MallID = 0, GroupID = GroupID, IsParent = false, PageSize = 10000, Status = Status.Normal, };
            //var categoryResult = CMSAPIClient._client.Post<CustomerCategorySearch, Result<CustomerCategoryDomain>>(CMSAPIUrlConfig.Group_CustomerCategory_Search, search);

            var viewMode = new ShopProducIndexModel()
            {
                CustomerCategorys = new List<Entity.CustomerCategory>(),
                ProductChannels = channelResult.Data?.ProductChannels ?? new List<ProductChannelModel>(),
            };
            ViewBag.ShopID = ShopID;
            ViewBag.groupID = GroupID;
            //获取商场列表
            var resultMalls = CMSAPIClient._client.Get<Result<List<MallInfoModel>>>(CMSAPIUrlConfig.Group_Order_GetOpenedMalls + GroupID);
            ViewBag.Malls = resultMalls.Data;
            return View(viewMode);
        }

        /// <summary>
        /// 获取集团商场自建商品
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public JsonResult GetGroupMallProduct(GetGroupMallProductRequest request)
        {
            var result = new Result<List<GetGroupMallProductModel>, string>();
            var productResult = CMSAPIClient._client.Post<GetGroupMallProductRequest, PageResult<List<GetGroupMallProductModel>>>(CMSAPIUrlConfig.Group_GetGroupMallProduct, request);
            if (productResult.Code != CodeEnum.Success)
            {
                return Json(result);
            }
            var pager = new Pager().GetJumperForAjax(request.PageIndex, request.PageSize, productResult.Count, "groupImportProduct.searchMallProduct({0})");

            result.Data = productResult.Data;
            result.Data2 = pager;
            return Json(result);
        }

        /// <summary>
        /// 集团导入项目商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public JsonResult GroupImportMallProduct(GroupImportMallProductRequest request)
        {

            var result = CMSAPIClient._client.Post<GroupImportMallProductRequest, Result>(CMSAPIUrlConfig.Group_GroupImportMallProduct, request);
            return Json(result);
        }

        /// <summary>
        /// 集团导入项目商品记录
        /// </summary>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult GroupImportRecord()
        {
            //获取所有的渠道信息
            var url = string.Format(CMSAPIUrlConfig.Group_GetChannels, 0) + GroupID;
            var channelResult = CMSAPIClient._client.Get<Result<ProductChannelDomain>>(url);

            var viewMode = new ShopProducIndexModel()
            {
                CustomerCategorys = new List<Entity.CustomerCategory>(),
                ProductChannels = channelResult.Data?.ProductChannels ?? new List<ProductChannelModel>(),
            };
            ViewBag.ShopID = ShopID;
            ViewBag.groupID = GroupID;
            //获取商场列表
            var resultMalls = CMSAPIClient._client.Get<Result<List<MallInfoModel>>>(CMSAPIUrlConfig.Group_Order_GetOpenedMalls + GroupID);
            ViewBag.Malls = resultMalls.Data;
            return View(viewMode);
        }

        /// <summary>
        ///  集团导入项目商品记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult GroupImportRecordView(GroupImportProductRecordRequest request)
        {
            var res = CMSAPIClient._client.Post<GroupImportProductRecordRequest, PageResult<List<GroupImportProductRecordModel>>>(CMSAPIUrlConfig.Group_GroupImportRecord, request);
            if (res.Code != CodeEnum.Success)
            {
                return View(new PageResult<List<GroupImportProductRecordModel>>());
            }
            var pager = new Pager().GetJumperForAjax(request.PageIndex, request.PageSize, res.Count, "getList({0})");
            ViewBag.pager = pager;
            return View(res.Data);
        }

        /// <summary>
        /// 项目商品移出公共库
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public JsonResult RemoveFromGroup(RemoveFromGroupRequest request)
        {
            var res = CMSAPIClient._client.Post<RemoveFromGroupRequest, Result>(CMSAPIUrlConfig.Group_RemoveFromGroup, request);
            return Json(res);
        }

        #endregion
    }
}