using Gma.QrCodeNet.Encoding;
using Mallcoo.PMS.Client;
using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Config;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.CMS.WebSite.Util;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;
using System.Drawing;
using System.Web;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 商品相关
    /// </summary>
    public class ProductController : BaseController
    {
        /// <summary>
        /// 商品列表
        /// </summary>
        /// <returns></returns>
        [CheckMaint(ProdCode)]
        [CheckPermission(PermissionType.ProductList)]
        public ActionResult ProductList()
        {
            var resultChannel = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelList, new ProductChannelSearch() { PageSize = 999 });
            ViewBag.IsMallShop = false;

            if (ShopID > 0)
            {
                var data2 = new Dictionary<string, string> { { "mallID", MallID.ToString() }, { "shopID", ShopID.ToString() } };
                var shopShowConfigResult = CMSAPIClient._client.Get<Result<ShopShowListModel>>(CMSAPIUrlConfig.ShopConfig_GetShopShowConfigByShopID, data2);
                ViewBag.IsMallShop = shopShowConfigResult.Data?.IsMallShop ?? false;
            }
            ViewBag.ShopID = ShopID;
            ViewBag.DeliveryChannelType = 0;
            return View(resultChannel.Data.ProductChannels);
        }


        /// <summary>
        /// 商品列表
        /// </summary>
        /// <returns></returns>
        [CheckMaintBatch(TiktokProdCode, "")]
        [CheckPermission(PermissionType.TiktokProduct)]
        public ActionResult DYProductList()
        {
            var resultChannel = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelList, new ProductChannelSearch() { PageSize = 999 });
            ViewBag.IsMallShop = false;

            if (ShopID > 0)
            {
                var data2 = new Dictionary<string, string> { { "mallID", MallID.ToString() }, { "shopID", ShopID.ToString() } };
                var shopShowConfigResult = CMSAPIClient._client.Get<Result<ShopShowListModel>>(CMSAPIUrlConfig.ShopConfig_GetShopShowConfigByShopID, data2);
                ViewBag.IsMallShop = shopShowConfigResult.Data?.IsMallShop ?? false;
            }
            ViewBag.ShopID = ShopID;
            ViewBag.DeliveryChannelType = (int)DeliveryChannelType.TiktokApplet;
            return View("ProductList", model: resultChannel.Data.ProductChannels);
        }

        /// <summary>
        /// 商品列表查询
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductList)]
        public ActionResult ProductListView(ProductSearch model)
        {

            var result = CMSAPIClient._client.Post<ProductSearch, Result<ProductDomain>>(CMSAPIUrlConfig.MallProduct_Search, model);
            ViewBag.IsMallShop = false;
            if (result.Code == CodeEnum.Error)
            {
                return Json(new { success = false, err = "查询失败" });
            }
            else
            {
                var resultChannel = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelList, new ProductChannelSearch() { PageSize = 999 });

                ViewBag.Channels = resultChannel.Data?.ProductChannels ?? new List<ProductChannelModel>();

                var pager = new Pager().GetJumperForAjax(model.PageIndex, model.PageSize, result.Data.ProductCount, "getProductList({0})");

                var shop = MallShopClient.GetShopCompact(model.ShopID);
                if (shop != null)
                {
                    //var api = string.Format(CMSAPIUrlConfig.MallConfig_Get, shop.MallID);
                    //ViewBag.mallConfig = CMSAPIClient._client.Get<Result<MallConfig>>(api).Data;
                    var data2 = new Dictionary<string, string> { { "mallID", MallID.ToString() }, { "shopID", ShopID.ToString() } };
                    var shopShowConfigResult = CMSAPIClient._client.Get<Result<ShopShowListModel>>(CMSAPIUrlConfig.ShopConfig_GetShopShowConfigByShopID, data2);
                    ViewBag.ShopShowConfig = shopShowConfigResult?.Data ?? new ShopShowListModel();
                }
                ViewBag.pager = pager;
                ViewBag.IsMallShop = false;
                if (ShopID > 0)
                {
                    var data2 = new Dictionary<string, string> { { "mallID", MallID.ToString() }, { "shopID", ShopID.ToString() } };
                    var shopShowConfigResult = CMSAPIClient._client.Get<Result<ShopShowListModel>>(CMSAPIUrlConfig.ShopConfig_GetShopShowConfigByShopID, data2);
                    ViewBag.IsMallShop = shopShowConfigResult.Data?.IsMallShop ?? false;
                }
                ViewBag.DeliveryChannelType = (int)model.DeliveryChannelType;
                ViewBag.sf = model.sf;
                ViewBag.sd = model.sd;
                return View(result.Data);
            }
        }

        /// <summary>
        /// 商品列表查询
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.TiktokProduct)]
        public ActionResult ProductListViewForDY(ProductSearch model)
        {
            var result = CMSAPIClient._client.Post<ProductSearch, Result<ProductDomain>>(CMSAPIUrlConfig.DY_MallProduct_Search, model);
            ViewBag.IsMallShop = false;
            if (result.Code == CodeEnum.Error)
            {
                return Json(new { success = false, err = "查询失败" });
            }
            else
            {
                var resultChannel = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelList, new ProductChannelSearch() { PageSize = 999 });

                ViewBag.Channels = resultChannel.Data?.ProductChannels ?? new List<ProductChannelModel>();

                var pager = new Pager().GetJumperForAjax(model.PageIndex, model.PageSize, result.Data.ProductCount, "getProductList({0})");

                var shop = MallShopClient.GetShopCompact(model.ShopID);
                if (shop != null)
                {
                    //var api = string.Format(CMSAPIUrlConfig.MallConfig_Get, shop.MallID);
                    //ViewBag.mallConfig = CMSAPIClient._client.Get<Result<MallConfig>>(api).Data;
                    var data2 = new Dictionary<string, string> { { "mallID", MallID.ToString() }, { "shopID", ShopID.ToString() } };
                    var shopShowConfigResult = CMSAPIClient._client.Get<Result<ShopShowListModel>>(CMSAPIUrlConfig.ShopConfig_GetShopShowConfigByShopID, data2);
                    ViewBag.ShopShowConfig = shopShowConfigResult?.Data ?? new ShopShowListModel();
                }
                ViewBag.pager = pager;
                ViewBag.IsMallShop = false;
                if (ShopID > 0)
                {
                    var data2 = new Dictionary<string, string> { { "mallID", MallID.ToString() }, { "shopID", ShopID.ToString() } };
                    var shopShowConfigResult = CMSAPIClient._client.Get<Result<ShopShowListModel>>(CMSAPIUrlConfig.ShopConfig_GetShopShowConfigByShopID, data2);
                    ViewBag.IsMallShop = shopShowConfigResult.Data?.IsMallShop ?? false;
                }
                ViewBag.DeliveryChannelType = (int)model.DeliveryChannelType;
                ViewBag.sf = model.sf;
                ViewBag.sd = model.sd;
                return View("ProductListView", result.Data);
            }
        }

        /// <summary>
        /// 获取商品
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.ProductList)]
        public ActionResult ProductGetOne(long id)
        {
            try
            {
                var result = CMSAPIClient._client.Get<Result<ProductOneDomain>>(string.Format(CMSAPIUrlConfig.ShopProduct_GetProductOneDomain, id, MallID));
                if (result.Code == CodeEnum.Success)
                {
                    return Json(result.Data.Product);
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
        /// 公共商品库导入
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductList)]
        public ActionResult ImportPCL(ProductSearch model)
        {
            try
            {
                var result = CMSAPIClient._client.Post<ProductSearch, Result<ProductDomain>>(CMSAPIUrlConfig.PCL_ProductList, model);
                if (result.Code == CodeEnum.Success)
                {
                    ViewBag.ShopID = model.ShopID;

                    ViewBag.Page = new Pager().GetJumperForAjax(model.PageIndex, model.PageSize, result.Data.ProductCount, "searchItemData" + "({0})");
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
        ///  商品列表导出
        /// </summary>
        /// <param name="search"></param>
        [HttpPost]
        [CheckPermissions(PermissionType.ProductList, PermissionType.TiktokProduct)]
        public async Task<JsonResult> MallExport(ProductSearch search)
        {
            try
            {
                search.IsIncludeOffline = true;
                search.IsMall = true;
                var result = await CMSAPIClient._client.PostAsync<ProductSearch, Result>(CMSAPIUrlConfig.Product_Export, search);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        ///  商品列表导出
        /// </summary>
        /// <param name="search"></param>
        [HttpPost]
        [CheckPermissions(PermissionType.ProductList, PermissionType.TiktokProduct)]
        public async Task<JsonResult> ShopExport(ProductSearch search)
        {
            try
            {
                search.IsIncludeOffline = true;
                search.IsMall = false;
                var result = await CMSAPIClient._client.PostAsync<ProductSearch, Result>(CMSAPIUrlConfig.Product_Export, search);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        ///// <summary>
        ///// 品牌
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <returns></returns>
        //[Obsolete]
        //public ActionResult BrandListView(long mallID)
        //{
        //    return View();
        //}

        ///// <summary>
        ///// 商品类型编辑也
        ///// </summary>
        ///// <returns></returns>
        //[HttpGet]
        //[CheckPermission(PermissionType.ProductEdit)]
        //[Obsolete]
        //public ActionResult ProductEdit(long shopID)
        //{
        //    Core.Util.ProductJson entity = GetTypeList(MallID, 0);
        //    ViewBag.ArrProductJson = entity;
        //    return View();
        //}

        /// <summary>
        ///商户层 商品标签管理
        /// </summary>
        /// <returns></returns>
        public ActionResult ProductLabel()
        {
            ViewBag.MallID = MallID;
            ViewBag.ShopID = ShopID;
            return View();
        }

        /// <summary>
        /// 商品标签活动页面
        /// </summary>
        /// <returns></returns>
        public ActionResult ProductLabelEdit(long id = 0)
        {
            ViewBag.MallID = MallID;
            ViewBag.ShopID = ShopID;
            ViewBag.Id = id;
            return View();
        }

        #region 加载商品分类数据
        /// <summary>
        /// 加载商品分类数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parentID"></param>
        /// <returns></returns>
        //[HttpGet]
        //[Obsolete]
        //public Core.Util.ProductJson GetTypeList(long mallID, long parentID)
        //{
        //    var rankUrl = string.Format(CMSAPIUrlConfig.ProductType_TwoStage_Get, mallID, parentID);
        //    var returnList = CMSAPIClient._client.Get<Result<List<ProductType>>>(rankUrl);
        //    if (returnList.Code == CodeEnum.Success)
        //    {
        //        //获取一二级目录
        //        var entityList = returnList.Data;
        //        //把数据格式化
        //        Core.Util.ProductJson pjson = new Core.Util.ProductJson();
        //        pjson.Sid = "0";
        //        pjson.PName = "类目";
        //        pjson.IsBrand = 0;
        //        foreach (var item in entityList)
        //        {
        //            if (item.ParentPositionTypeBasicID == 0)
        //            {
        //                Core.Util.ProductJsonJsonTypes.Datum d1 = new Core.Util.ProductJsonJsonTypes.Datum();
        //                d1.Id = item.PositionTypeBasicID;
        //                d1.Name = item.Name;

        //                #region 二级分类
        //                foreach (var item1 in entityList)
        //                {
        //                    //子类
        //                    if (item1.ParentPositionTypeBasicID != 0 && item1.ParentPositionTypeBasicID == item.PositionTypeBasicID)
        //                    {
        //                        Core.Util.ProductJsonJsonTypes.Datum2 d2 = new Core.Util.ProductJsonJsonTypes.Datum2();
        //                        d2.Sid = item1.PositionTypeBasicID.ToString();
        //                        d2.Name = item1.Name;
        //                        d2.Spell = Core.Util.Common.GetSpellCode(item1.Name);
        //                        d2.Leaf = item1.IsParent == true ? 1 : 0;
        //                        d2.IsParent = item1.IsParent == true ? 1 : 0;
        //                        d2.Status = item1.Status == Status.Normal ? 1 : 0;
        //                        d1.Data.Add(d2);
        //                    }
        //                }
        //                //if (entityList.Count <= 0)
        //                //{
        //                //    var brandUrl = string.Format(CMSAPIUrlConfig.Brand_Get, parentID);
        //                //    var brandList = CMSAPIClient._client.Get<Result<List<Brand>>>(brandUrl);
        //                //    if (brandList.Code == CodeEnum.Success)
        //                //    {
        //                //        foreach (var item1 in brandList.Data)
        //                //        {
        //                //            Core.Util.ProductJsonJsonTypes.Datum2 d2 = new Core.Util.ProductJsonJsonTypes.Datum2();
        //                //            d2.Sid = item1.ProductTypeBasicID.ToString();
        //                //            d2.Name = item1.Name;
        //                //            d2.Spell = Core.Util.Common.GetSpellCode(item1.Name);
        //                //            d2.Leaf = 0;
        //                //            d2.IsParent = 0;
        //                //            d2.Status = item1.Status == Status.Normal ? 1 : 0;
        //                //            d1.Data.Add(d2);
        //                //        }
        //                //    }
        //                //}
        //                #endregion


        //                pjson.Data.Add(d1);
        //            }
        //        }
        //        return pjson;
        //    }
        //    else
        //    {
        //        return new Core.Util.ProductJson();
        //    }
        //}

        /// <summary>
        /// 获取子分类
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parentID"></param>
        /// <returns></returns>
        //[Obsolete]
        //public JsonResult GetChildren(long mallID, long parentID)
        //{
        //    var rankUrl = string.Format(CMSAPIUrlConfig.ProductType_Get, mallID, parentID);
        //    var returnList = CMSAPIClient._client.Get<Result<List<ProductType>>>(rankUrl);
        //    if (returnList.Code == CodeEnum.Success)
        //    {
        //        //获取一二级目录
        //        var entityList = returnList.Data;
        //        //把数据格式化
        //        Core.Util.ProductJson pjson = new Core.Util.ProductJson();
        //        pjson.Sid = "0";
        //        pjson.PName = "类目";
        //        pjson.IsBrand = 0;

        //        Core.Util.ProductJsonJsonTypes.Datum d1 = new Core.Util.ProductJsonJsonTypes.Datum();

        //        foreach (var item in entityList)
        //        {
        //            Core.Util.ProductJsonJsonTypes.Datum2 d2 = new Core.Util.ProductJsonJsonTypes.Datum2();
        //            d2.Sid = item.PositionTypeBasicID.ToString();
        //            d2.Name = item.Name;
        //            d2.Spell = Core.Util.Common.GetSpellCode(item.Name);
        //            d2.Leaf = 0;
        //            d2.IsParent = item.IsParent == true ? 1 : 0;
        //            d2.Status = item.Status == Status.Normal ? 1 : 0;
        //            d1.Data.Add(d2);
        //        }

        //        if (entityList.Count > 0)
        //        {
        //            pjson.Data.Add(d1);
        //        }
        //        //if (entityList.Count <= 0)
        //        //{
        //        //    var brandUrl = string.Format(CMSAPIUrlConfig.Brand_Get,parentID);
        //        //    var brandList = CMSAPIClient._client.Get<Result<List<Brand>>>(brandUrl);
        //        //    if (brandList.Code == CodeEnum.Success)
        //        //    {
        //        //        foreach (var item in brandList.Data)
        //        //        {
        //        //            Core.Util.ProductJsonJsonTypes.Datum2 d2 = new Core.Util.ProductJsonJsonTypes.Datum2();
        //        //            d2.Sid = item.ID.ToString();
        //        //            d2.Name = item.Name;
        //        //            d2.Spell = Core.Util.Common.GetSpellCode(item.Name);
        //        //            d2.Leaf = 0;
        //        //            d2.IsParent = 0;
        //        //            d2.Status = item.Status == Status.Normal ? 1 : 0;
        //        //            d1.Data.Add(d2);
        //        //        }
        //        //    }
        //        //}
        //        return Json(new APIResult<Core.Util.ProductJson>(pjson));
        //    }
        //    else
        //    {
        //        return Json(new APIResult<Core.Util.ProductJson>(new Core.Util.ProductJson()));
        //    }
        //}

        #endregion

        #region 商品属性
        ///// <summary>
        ///// 商品属性编辑
        ///// </summary>
        ///// <param name="typeid">类型</param>
        ///// <param name="shopid">商户</param>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //[ShoppingMall.CMS.WebSite.Filters.CheckPermission(PermissionType.ProductEdit)]
        //[Obsolete]
        //public ActionResult ShopProductEdit(long typeid, long shopid, int t = 0, long id = 0, long u = 0)
        //{
        //    ViewBag.u = u;
        //    if (id > 0)
        //    {
        //        //查询规格与计费信息
        //        var interfixUrl = string.Format(CMSAPIUrlConfig.ProductInterfix_Get, shopid, id);
        //        var interfixM = CMSAPIClient._client.Get<Result<ShopProductModel>>(interfixUrl);
        //        if (interfixM.Code == CodeEnum.Success)
        //        {
        //            ViewBag.InterfixBag = interfixM.Data;
        //        }

        //        if (typeid > 0)
        //        {
        //            var entityUrl = string.Format(CMSAPIUrlConfig.ProductType_Get_Entity, MallID, typeid, 0);
        //            var productTypeEnt = CMSAPIClient._client.Get<Result<ProductType>>(entityUrl);
        //            if (productTypeEnt.Code == CodeEnum.Success)
        //            {
        //                var productTypeEntity = productTypeEnt.Data;
        //                ViewBag.TypeID = typeid.ToString();
        //                ViewBag.TypeName = productTypeEntity.Name;
        //                typeid = productTypeEntity.PositionTypeBasicID;
        //            }
        //        }

        //    }
        //    else
        //    {
        //        if (typeid > 0)
        //        {
        //            var entityUrl = string.Format(CMSAPIUrlConfig.ProductType_Get_Entity, MallID, 0, typeid);
        //            var productTypeEnt = CMSAPIClient._client.Get<Result<ProductType>>(entityUrl);
        //            if (productTypeEnt.Code == CodeEnum.Success)
        //            {
        //                var productTypeEntity = productTypeEnt.Data;
        //                ViewBag.TypeID = productTypeEntity.ID;
        //                ViewBag.TypeName = productTypeEntity.Name;
        //            }
        //        }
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
        //    ViewBag.t = t;
        //    return View();
        //}

        ///// <summary>
        ///// 商品新增、修改【注：应该废弃了吧】
        ///// </summary>
        ///// <returns></returns>
        //[ValidateInput(false)]
        //[HttpPost]
        //[CheckPermission(PermissionType.ProductEdit)]
        //[Obsolete]
        //public JsonResult ShopProductDoEdit(string postData, string chkArrayData, string valueArrayData, string specArrayData, string photoListData, string desc, string mapList)
        //{
        //    Product model = JsonConvert.DeserializeObject<Product>(postData, settings);
        //    long currentProductID = 0;
        //    if (model.ID <= 0)
        //    {
        //        model.CreatorID = CurrentCMSUser.ID;
        //        model.Creator = CurrentCMSUser.Name;
        //        model.UpdatorID = CurrentCMSUser.ID;
        //        model.Updator = CurrentCMSUser.Name;
        //        long totalStoreCount = 0;
        //        //新增商品
        //        try
        //        {
        //            #region 新增
        //            //商品新增
        //            Result<bool> returnBool = CMSAPIClient._client.Post<Product, Result<bool>>(CMSAPIUrlConfig.ProductAddEntity_Post, model);
        //            if (returnBool.Code == CodeEnum.Success)
        //            {
        //                ShopProductModel addModel = new ShopProductModel();

        //                #region 商品属性 商品属性值 商品规格 商品规格计费
        //                long productID = Convert.ToInt64(returnBool.Message);
        //                currentProductID = productID;
        //                if (model.ID <= 0) model.ID = productID;
        //                List<ProductProperty> propertyList = JsonConvert.DeserializeObject<List<ProductProperty>>(chkArrayData, settings);
        //                List<ProductProperty> PropertyItemList = new List<ProductProperty>();
        //                foreach (var item in propertyList)
        //                {
        //                    item.ProductID = productID;
        //                    item.CreatorID = model.CreatorID;
        //                    item.Creator = model.Creator;
        //                    item.UpdatorID = model.UpdatorID;
        //                    item.Updator = model.Updator;
        //                    PropertyItemList.Add(item);
        //                }
        //                addModel.PropertyList = PropertyItemList;//属性
        //                //属性新增

        //                List<ProductPropertyValue> propertyValueList = JsonConvert.DeserializeObject<List<ProductPropertyValue>>(valueArrayData, settings);
        //                List<ProductPropertyValue> ValueList = new List<ProductPropertyValue>();
        //                foreach (var item in propertyValueList)
        //                {
        //                    item.ProductID = productID;
        //                    item.CreatorID = model.CreatorID;
        //                    item.Creator = model.Creator;
        //                    item.UpdatorID = model.UpdatorID;
        //                    item.Updator = model.Updator;
        //                    ValueList.Add(item);
        //                }
        //                addModel.ValueList = ValueList;//属性值
        //                //序列化
        //                List<SpecAndExpenses> specAndExpensesJsonList = JsonConvert.DeserializeObject<List<SpecAndExpenses>>(specArrayData, settings);

        //                //序列化规格  ProductSpec
        //                List<ProductSpec> specJsonList = JsonConvert.DeserializeObject<List<ProductSpec>>(specArrayData, settings);
        //                List<ProductSpec> specList = new List<ProductSpec>();//商品规格
        //                foreach (var item in specJsonList)
        //                {
        //                    item.ProductID = productID;
        //                    item.CreatorID = model.CreatorID;
        //                    item.MallID = model.MallID;
        //                    item.ShopID = model.ShopID;
        //                    item.Creator = model.Creator;
        //                    item.UpdatorID = model.UpdatorID;
        //                    item.Updator = model.Updator;
        //                    totalStoreCount += item.StoreCount;

        //                    specList.Add(item);
        //                }

        //                #region 没有规格时手动增加一条记录
        //                if (specList.Count == 0)
        //                {
        //                    var item = new ProductSpec();
        //                    item.BasePropertyIds = "-1";
        //                    item.BasePropertyValueIds = "-1";
        //                    item.Code = "";
        //                    item.CreateTime = model.CreateTime;
        //                    item.CreatorID = model.CreatorID;
        //                    item.Creator = model.Creator;
        //                    item.UpdatorID = model.UpdatorID;
        //                    item.Updator = model.Updator;
        //                    item.IsDefault = true;
        //                    item.MallID = model.MallID;
        //                    item.ProductID = productID;
        //                    item.PropertyIds = "-1";
        //                    item.PropertyValueIds = "-1";
        //                    item.ShopID = model.ShopID;
        //                    item.StoreCount = model.StoreCount;
        //                    totalStoreCount = model.StoreCount;
        //                    specList.Add(item);
        //                }
        //                #endregion

        //                addModel.Spec = specList;
        //                addModel.SpecAndExpenses = specAndExpensesJsonList;

        //                model.StoreCount = totalStoreCount;
        //                addModel.ProductEntity = model;

        //                List<ProductSpecExpenses> specExp = new List<ProductSpecExpenses>();//商品规格计费方式
        //                #endregion

        //                #region 图片
        //                List<Photo> returnPhoto = JsonConvert.DeserializeObject<List<Photo>>(photoListData, settings);
        //                List<Photo> photoList = new List<Photo>();
        //                foreach (var item in returnPhoto)
        //                {
        //                    if (!string.IsNullOrWhiteSpace(item.Url))
        //                    {
        //                        item.RID = productID;
        //                        item.Type = Enum.PhotoType.ProductPhoto;
        //                        photoList.Add(item);
        //                    }
        //                }
        //                addModel.Photo = photoList;

        //                #endregion

        //                #region 对应关系
        //                ProductCategoryMap productCategoryMap = new ProductCategoryMap();
        //                productCategoryMap.ProductID = productID;
        //                List<long> categoryMapList = new List<long>();
        //                string[] mapArr = mapList.Split(',');
        //                for (int i = 0; i < mapArr.Length; i++)
        //                {
        //                    categoryMapList.Add(Convert.ToInt64(mapArr[i]));
        //                }
        //                productCategoryMap.CustomerCategoryIDList = categoryMapList;
        //                productCategoryMap.CreateTIme = DateTime.Now;
        //                addModel.ProductCategoryMapEntity = productCategoryMap;
        //                #endregion

        //                #region 描述

        //                ProductDesc descModel = JsonConvert.DeserializeObject<ProductDesc>(postData, settings);

        //                descModel.ProductID = productID;
        //                //descModel.Desc = desc;
        //                addModel.Desc = descModel;
        //                #endregion

        //                Result<bool> rePhoto = CMSAPIClient._client.Post<ShopProductModel, Result<bool>>(CMSAPIUrlConfig.ProductInterfixAdd_Post, addModel);
        //                return Json(new { success = true, err = currentProductID });

        //            }
        //            else
        //            {
        //                return Json(new { success = false, err = returnBool.Message });
        //            }

        //            #endregion
        //        }
        //        catch
        //        {
        //            return Json(new { success = false, err = "商品" });
        //        }
        //    }
        //    else
        //    {
        //        model.UpdatorID = CurrentCMSUser.ID;
        //        model.Updator = CurrentCMSUser.Name;
        //        model.UpdateTime = DateTime.Now;
        //        currentProductID = model.ID;
        //        ShopProductModel entity = new ShopProductModel();
        //        entity.ProductEntity = model;

        //        #region 商品属性
        //        List<ProductProperty> propertyList = JsonConvert.DeserializeObject<List<ProductProperty>>(chkArrayData, settings);
        //        List<ProductProperty> propertyItemList = new List<ProductProperty>();
        //        foreach (var item in propertyList)
        //        {
        //            item.ProductID = model.ID;
        //            item.CreatorID = model.CreatorID;
        //            item.Creator = model.Creator;
        //            item.UpdatorID = model.UpdatorID;
        //            item.Updator = model.Updator;
        //            propertyItemList.Add(item);
        //        }
        //        entity.PropertyList = propertyItemList;
        //        #endregion

        //        #region 商品属性值
        //        List<ProductPropertyValue> propertyValueList = JsonConvert.DeserializeObject<List<ProductPropertyValue>>(valueArrayData, settings);
        //        List<ProductPropertyValue> valueList = new List<ProductPropertyValue>();
        //        foreach (var item in propertyValueList)
        //        {
        //            item.ProductID = model.ID;
        //            item.CreatorID = model.CreatorID;
        //            item.Creator = model.Creator;
        //            item.UpdatorID = model.UpdatorID;
        //            item.Updator = model.Updator;
        //            valueList.Add(item);
        //        }
        //        entity.ValueList = valueList;
        //        #endregion

        //        #region 对应关系
        //        ProductCategoryMap productCategoryMap = new ProductCategoryMap();
        //        productCategoryMap.ProductID = model.ID;
        //        List<long> categoryMapList = new List<long>();
        //        string[] mapArr = mapList.Split(',');
        //        for (int i = 0; i < mapArr.Length; i++)
        //        {
        //            categoryMapList.Add(Convert.ToInt64(mapArr[i]));
        //        }
        //        productCategoryMap.CustomerCategoryIDList = categoryMapList;
        //        productCategoryMap.CreateTIme = DateTime.Now;
        //        entity.ProductCategoryMapEntity = productCategoryMap;

        //        #endregion

        //        List<SpecAndExpenses> specAndExpensesJsonList = JsonConvert.DeserializeObject<List<SpecAndExpenses>>(specArrayData, settings);

        //        long totalStoreCount = 0;//总共多少个规格
        //        entity.SpecAndExpenses = specAndExpensesJsonList;
        //        #region 规格
        //        List<ProductSpec> specJsonList = JsonConvert.DeserializeObject<List<ProductSpec>>(specArrayData, settings);
        //        List<ProductSpec> specList = new List<ProductSpec>();//商品规格
        //        foreach (var item in specJsonList)
        //        {
        //            item.ProductID = model.ID;
        //            item.CreatorID = model.CreatorID;
        //            item.MallID = model.MallID;
        //            item.ShopID = model.ShopID;
        //            item.Creator = model.Creator;
        //            item.UpdatorID = model.UpdatorID;
        //            item.Updator = model.Updator;
        //            totalStoreCount += item.StoreCount;

        //            specList.Add(item);
        //        }

        //        #region 没有规格时手动增加一条记录
        //        if (specList.Count == 0)
        //        {
        //            var item = new ProductSpec();
        //            item.BasePropertyIds = "-1";
        //            item.BasePropertyValueIds = "-1";
        //            item.Code = "";
        //            item.CreateTime = model.CreateTime;
        //            item.CreatorID = model.CreatorID;
        //            item.Creator = model.Creator;
        //            item.UpdatorID = model.UpdatorID;
        //            item.Updator = model.Updator;
        //            item.IsDefault = true;
        //            item.MallID = model.MallID;
        //            item.ProductID = model.ID;
        //            item.PropertyIds = "-1";
        //            item.PropertyValueIds = "-1";
        //            item.ShopID = model.ShopID;
        //            item.StoreCount = model.StoreCount;
        //            totalStoreCount = model.StoreCount;
        //            specList.Add(item);
        //        }

        //        #endregion
        //        entity.Spec = specList;
        //        #endregion

        //        #region 图片
        //        List<Photo> returnPhoto = JsonConvert.DeserializeObject<List<Photo>>(photoListData, settings);
        //        List<Photo> photoList = new List<Photo>();
        //        foreach (var item in returnPhoto)
        //        {
        //            if (!string.IsNullOrWhiteSpace(item.Url))
        //            {
        //                item.RID = model.ID;
        //                item.Type = Enum.PhotoType.ProductPhoto;
        //                photoList.Add(item);
        //            }
        //        }
        //        entity.Photo = photoList;
        //        #endregion

        //        #region 描述

        //        //ProductDesc descModel = new ProductDesc();
        //        ProductDesc descModel = JsonConvert.DeserializeObject<ProductDesc>(postData, settings);
        //        descModel.ProductID = model.ID;
        //        descModel.ID = 0;
        //        //descModel.Desc = desc;

        //        entity.Desc = descModel;

        //        #endregion

        //        //规格数总和
        //        entity.ProductEntity.StoreCount = totalStoreCount;

        //        Result<bool> spcExReturn = CMSAPIClient._client.Post<ShopProductModel, Result<bool>>(CMSAPIUrlConfig.ProductInterfix_Post, entity);

        //        return Json(new { success = true, err = currentProductID });
        //    }

        //}


        /// <summary>
        /// 商品状态修改
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductEdit)]
        public ActionResult ProductChangeStatus(long id, Status status)
        {
            var flag = false;
            var err = "";
            try
            {
                var itemUrl = string.Format(CMSAPIUrlConfig.ProductGetEntity_Get, id, MallID);
                var itemResult = CMSAPIClient._client.Get<Result<Product>>(itemUrl);
                if (itemResult.Code == CodeEnum.Success)
                {
                    var item = itemResult.Data;
                    if (item != null)
                    {
                        item.Status = status;
                        var productUpdateResult = CMSAPIClient._client.Post<Product, Result<Product>>(CMSAPIUrlConfig.ProductUpdateEntity_Update, item);
                        if (productUpdateResult.Code == CodeEnum.Success)
                        {
                            flag = true;
                        }
                        else
                        {
                            err = productUpdateResult.Exception != null ? productUpdateResult.Exception.Message : productUpdateResult.Message;
                        }
                    }
                }


            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag, err = err });
        }

        /// <summary>
        /// 商品上下架操作
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductPublish)]
        public ActionResult ProductChangeOnSaleStatus(long id, OnSaleStatus status)
        {
            var flag = false;
            string err = "";
            try
            {
                var itemUrl = string.Format(CMSAPIUrlConfig.ProductGetEntity_Get, id, MallID);
                var itemResult = CMSAPIClient._client.Get<Result<Product>>(itemUrl);
                if (itemResult.Code == CodeEnum.Success)
                {
                    var item = itemResult.Data;
                    if (item != null)
                    {
                        item.OnSaleStatus = status;
                        var productUpdateResult = CMSAPIClient._client.Post<Product, Result<Product>>(CMSAPIUrlConfig.ProductUpdateEntity_Update, item);
                        if (productUpdateResult.Code == CodeEnum.Success)
                        {
                            flag = true;
                        }
                        else
                        {
                            err = productUpdateResult.Exception != null ? productUpdateResult.Exception.Message : productUpdateResult.Message;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag, err = err });
        }

        /// <summary>
        /// 批量上下架
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductPublish)]
        public ActionResult ProductChangeOnSaleStatusBatch(UpdateOnSaleStatusBatchModel model)
        {
            try
            {
                if (model.ProductIDs == null || model.ProductIDs.Count <= 0)
                {
                    throw new Exception("未选择任何商品");
                }

                var post = new UpdateOnSaleStatusBatchRequest()
                {
                    MallID = model.MallID,
                    ProductIDs = model.ProductIDs,
                    BatchOnSaleStatus = (BatchOnSaleStatus)model.BatchOnSaleStatus,

                };

                var result = CMSAPIClient._client.Post<UpdateOnSaleStatusBatchRequest, Result>(CMSAPIUrlConfig.Product_UpdateOnSaleStatusBatch, post);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    return Json(new { AlertMessage = result.Message });
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }
        /// <summary>
        /// 申请上下架操作
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductPublish)]
        public ActionResult ProductApplyOnSale(long id)
        {
            var flag = false;
            var err = "";
            try
            {
                var api = string.Format(CMSAPIUrlConfig.Product_ApplyOnSale, id, MallID);
                //var result = CMSAPIClient._client.Post<Result>(api, null);
                var result = CMSAPIClient._client.Post<Raven.Rpc.IContractModel.RequestModel, Result>(api, CMSAPIClient.RequestModel);
                if (result.Code == CodeEnum.Success)
                {
                    flag = true;
                }
                else
                {
                    err = result.Exception != null ? result.Exception.Message : result.Message;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag, err = err });
        }


        #endregion

        #region 生成二维码 CreateCode

        /// <summary>
        /// 生成二维码
        /// </summary>
        /// <param name="itemID"></param>
        /// <param name="mid"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        //[Obsolete]
        //public FileContentResult CreateCode(long itemID, long mid, long sid)
        //{
        //    string url = string.Empty;
        //    //拼接二维码具体内容
        //    string strItemCodeUrl = WebConfig.SiteDoamin_Shopping_M;
        //    //url = "mallcooapp://webview/openpage?url=" + strItemCodeUrl + mid + "/Product/detail?id=" + itemID + "&sid=" + sid;
        //    url = strItemCodeUrl + mid + "/Product/detail?id=" + itemID + "&sid=" + sid;
        //    //获取二维码尺寸大小
        //    string strCodeSize = System.Configuration.ConfigurationManager.AppSettings["CodeSize"];
        //    int nWidth = 0;
        //    int nHeight = 0;
        //    string[] CodeSizes = string.IsNullOrEmpty(strCodeSize) ? new string[] { } : strCodeSize.Split(',');
        //    if (CodeSizes.Length > 1)
        //    {
        //        //返回二维码的宽度
        //        int.TryParse(CodeSizes[0], out nWidth);
        //        //返回二维码的高度
        //        int.TryParse(CodeSizes[1], out nHeight);
        //    }

        //    //如果尺寸大小不存在或是有问题使用默认的272作为二维码尺寸大小
        //    return QrCode(url, nWidth == 0 ? 300 : nWidth, nHeight == 0 ? 300 : nHeight);
        //}

        /// <summary>
        /// 生成二维码图片
        /// </summary>
        /// <param name="qr"></param>
        /// <param name="w"></param>
        /// <param name="h"></param>
        /// <param name="l"></param>
        /// <returns></returns>
        //[Obsolete]
        //public FileContentResult QrCode(string qr, int w, int h, ErrorCorrectionLevel l = ErrorCorrectionLevel.M)
        //{
        //    //MemoryStream strem = QRCode.CreateQrStream(qr, new Point(w, h), l);

        //    //return File(strem.ToArray(), "image/png");
        //    throw new NotImplementedException();
        //}

        #endregion

        #region 商品列表修改库存
        /// <summary>
        /// 修改商品库存  正数表示新增库存 负数表示扣减库存
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductEdit)]
        public ActionResult UpdateStoreCount(long specID, int storeCount)
        {
            try
            {
                var api = string.Format("Product/UpdateStoreCount/{0}", specID);

                var dic = new Dictionary<string, string>();
                dic.Add("id", specID.ToString());
                dic.Add("storeCount", storeCount.ToString());
                dic.Add("mallId", MallID.ToString());

                var result = CMSAPIClient._client.Post<Result>(api, new Dictionary<string, string>(), dic);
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
        #endregion

        #region 商品标签相关

        /// <summary>
        /// 获取商品Spu 弹框选择数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetProductForSelectData(ProductForSelectViewRequest request)
        {
            var result = new Result<string, List<ProductForSelectViewModel>>();
            request.MallId = MallID;
            request.ShopId = ShopID;
            var res = CMSAPIClient._client.Post<ProductForSelectViewRequest, PageResult<List<ProductForSelectViewModel>>>(CMSAPIUrlConfig.Product_GetProductForSelectView + "?shopid=" + ShopID, request);
            result.Data2 = res.Data;
            var pager = new Pager().GetJumperForAjax(request.PageIndex, request.PageSize, res.Count, "productLabelEdit.getProducts({0})");
            result.Data = pager;
            return Json(result);
        }

        /// <summary>
        /// 商品标签活动保存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SaveProductLabelActivity(SaveProductLabelRequest request)
        {
            request.MallId = MallID;
            request.ShopId = ShopID;
            var res = CMSAPIClient._client.Post<SaveProductLabelRequest, Result>(CMSAPIUrlConfig.Product_SaveProductLabelActivity + "?shopid=" + ShopID, request);
            return Json(res);
        }

        /// <summary>
        /// 获取商户 商品标签活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetLabelActivity(GetProductLabelRequest request)
        {
            var result = new Result<string, List<GetProductLabelModel>>();
            request.MallId = MallID;
            request.ShopId = ShopID;
            var res = CMSAPIClient._client.Post<GetProductLabelRequest, PageResult<List<GetProductLabelModel>>>(CMSAPIUrlConfig.Product_GetLabelActivity + "?shopid=" + ShopID, request);
            result.Data2 = res.Data;
            var pager = new Pager().GetJumperForAjax(request.PageIndex, request.PageSize, res.Count, "label.getList({0})");
            result.Data = pager;
            return Json(result);
        }

        /// <summary>
        /// 标签活动状态调整
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult UpdLabelActivityStatus(UpdLabelActivityStatusRequest request)
        {
            request.ShopId = ShopID;
            request.MallId = MallID;
            var res = CMSAPIClient._client.Post<UpdLabelActivityStatusRequest, Result>(CMSAPIUrlConfig.Product_UpdLabelActivityStatus + "?shopid=" + ShopID, request);
            return Json(res);
        }

        /// <summary>
        /// 获取单个活动信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetProductLabelActivity(GetLabelActivityRequest request)
        {
            request.ShopId = ShopID;
            request.MallId = MallID;
            var res = CMSAPIClient._client.Post<GetLabelActivityRequest, Result<GetLabelActivityModel>>(CMSAPIUrlConfig.Product_GetProductLabelActivity + "?shopid=" + ShopID, request);
            return Json(res);
        }
        #endregion


        #region 商品选择弹框

        /// <summary>
        /// 选择商品sku 弹框数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ActionResult SelectSku()
        {
            return View();
        }

        /// <summary>
        /// 获取商户列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetShops(long mallId,bool includeGroup=false)
        {
            var url = string.Format(CMSAPIUrlConfig.MallProduct_GetShops, mallId, true, includeGroup);
            var result = CMSAPIClient._client.Get<Result<List<Mall.Entity.Shop>>>(url);
            return Json(result);
        }


        /// <summary>
        /// 获取商品列表(sku) 
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetProductForModal(GetSkuForSelectRequest search)
        {
            var result = new Result<List<SelectProductItem>, string>();
            var productResult = CMSAPIClient._client.Post<GetSkuForSelectRequest, Result<SelectProductModel>>(CMSAPIUrlConfig.Product_GetSkuForSelect, search);
            if (productResult.Code != CodeEnum.Success)
            {
                return Json(result);
            }
            var pager = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, productResult.Data.Total, "select_Sku.getProduct({0})");

            result.Data = productResult.Data.Products;
            result.Data2 = pager;
            return Json(result);
        }
        #endregion


        /// <summary>
        /// 税率导入
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.ProductList, PermissionType.TiktokProduct)]
        public async Task<ActionResult> ShopImportExcel([FromQuery] long mallId, IFormFile cusFile)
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
            result = await FileStreamUitl.PostFileStreamAsync(WebConfig.SiteDomain_CMSService + "product/ShopImportTaxData?mallId=" + mallId, cusFile, name, Request.Cookies);
            return Json(result);
        }

        #region 公共库

        /// <summary>
        /// 商品上下架操作
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductEdit)]
        public ActionResult ProductChangeOnSaleStatusForPCL(long id, OnSaleStatus status)
        {
            var flag = false;
            string err = "";
            try
            {
                var itemUrl = string.Format(CMSAPIUrlConfig.PCL_ProductGetEntity_Get, id, MallID);
                var itemResult = CMSAPIClient._client.Get<Result<Product>>(itemUrl);
                if (itemResult.Code == CodeEnum.Success)
                {
                    var item = itemResult.Data;
                    if (item != null)
                    {
                        item.OnSaleStatus = status;
                        var productUpdateResult = CMSAPIClient._client.Post<Product, Result<Product>>(CMSAPIUrlConfig.PCL_ProductUpdateEntity_Update, item);
                        if (productUpdateResult.Code == CodeEnum.Success)
                        {
                            flag = true;
                        }
                        else
                        {
                            err = productUpdateResult.Exception != null ? productUpdateResult.Exception.Message : productUpdateResult.Message;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag, err = err });
        }

        /// <summary>
        /// 批量上下架
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductEdit)]
        public ActionResult ProductChangeOnSaleStatusBatchForPCL(UpdateOnSaleStatusBatchModel model)
        {
            try
            {
                if (model.ProductIDs == null || model.ProductIDs.Count <= 0)
                {
                    throw new Exception("未选择任何商品");
                }

                var post = new UpdateOnSaleStatusBatchRequest()
                {
                    MallID = model.MallID,
                    ProductIDs = model.ProductIDs,
                    BatchOnSaleStatus = (BatchOnSaleStatus)model.BatchOnSaleStatus,

                };

                var result = CMSAPIClient._client.Post<UpdateOnSaleStatusBatchRequest, Result>(CMSAPIUrlConfig.PCL_Product_UpdateOnSaleStatusBatch, post);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    return Json(new { AlertMessage = result.Message });
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        ///  商品列表导出
        /// </summary>
        /// <param name="search"></param>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_ProductList)]
        public async Task<JsonResult> PCLShopExport(ProductSearch search)
        {
            try
            {
                search.IsIncludeOffline = true;
                search.IsMall = false;
                var result = await CMSAPIClient._client.PostAsync<ProductSearch, Result>(CMSAPIUrlConfig.PCL_Product_Export, search);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// 修改商品库存  正数表示新增库存 负数表示扣减库存
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductEdit)]
        public ActionResult UpdateStoreCountForPCL(long specID, int storeCount)
        {
            try
            {
                var api = string.Format("Product/UpdateStoreCountForPCL/{0}", specID);

                var dic = new Dictionary<string, string>();
                dic.Add("id", specID.ToString());
                dic.Add("storeCount", storeCount.ToString());
                dic.Add("mallId", MallID.ToString());

                var result = CMSAPIClient._client.Post<Result>(api, new Dictionary<string, string>(), dic);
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
        #endregion


        /// <summary>
        ///  商品排序更新
        /// </summary>
        /// <param name="search"></param>
        [HttpPost]
        public async Task<JsonResult> UpdateRank([FromBody]UpdateProductRankRequest request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<UpdateProductRankRequest, Result>(CMSAPIUrlConfig.ShopProduct_UpdateRank, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        #region 集团层

        /// <summary>
        /// 商品上下架操作
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult ProductChangeOnSaleStatusForGroup(long id, long mgroupId,OnSaleStatus status)
        {
            var flag = false;
            string err = "";
            try
            {
                var itemUrl = string.Format(CMSAPIUrlConfig.Group_ProductGetEntity_Get, id, GroupID);
                var itemResult = CMSAPIClient._client.Get<Result<Product>>(itemUrl);
                if (itemResult.Code == CodeEnum.Success)
                {
                    var item = itemResult.Data;
                    if (item != null)
                    {
                        item.OnSaleStatus = status;
                        var productUpdateResult = CMSAPIClient._client.Post<Product, Result<Product>>(CMSAPIUrlConfig.Group_ProductUpdateEntity_Update, item);
                        if (productUpdateResult.Code == CodeEnum.Success)
                        {
                            flag = true;
                        }
                        else
                        {
                            err = productUpdateResult.Exception != null ? productUpdateResult.Exception.Message : productUpdateResult.Message;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag, err = err });
        }

        /// <summary>
        /// 批量上下架
        /// </summary>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult ProductChangeOnSaleStatusBatchForGroup(UpdateOnSaleStatusBatchModel model)
        {
            try
            {
                if (model.ProductIDs == null || model.ProductIDs.Count <= 0)
                {
                    throw new Exception("未选择任何商品");
                }

                var post = new UpdateOnSaleStatusBatchRequest()
                {
                    MallID = model.MallID,
                    ProductIDs = model.ProductIDs,
                    BatchOnSaleStatus = (BatchOnSaleStatus)model.BatchOnSaleStatus,
                    GroupID=model.GroupID
                };

                var result = CMSAPIClient._client.Post<UpdateOnSaleStatusBatchRequest, Result>(CMSAPIUrlConfig.Group_Product_UpdateOnSaleStatusBatch, post);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    return Json(new { AlertMessage = result.Message });
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 商品状态修改
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult ProductChangeStatusForGroup(long id,long mgroupId, Status status)
        {
            var flag = false;
            var err = "";
            try
            {
                var itemUrl = string.Format(CMSAPIUrlConfig.Group_ProductGetEntity_Get, id, GroupID);
                var itemResult = CMSAPIClient._client.Get<Result<Product>>(itemUrl);
                if (itemResult.Code == CodeEnum.Success)
                {
                    var item = itemResult.Data;
                    if (item != null)
                    {
                        item.Status = status;
                        var productUpdateResult = CMSAPIClient._client.Post<Product, Result<Product>>(CMSAPIUrlConfig.Group_ProductUpdateEntity_Update, item);
                        if (productUpdateResult.Code == CodeEnum.Success)
                        {
                            flag = true;
                        }
                        else
                        {
                            err = productUpdateResult.Exception != null ? productUpdateResult.Exception.Message : productUpdateResult.Message;
                        }
                    }
                }


            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag, err = err });
        }


        /// <summary>
        /// 修改商品库存  正数表示新增库存 负数表示扣减库存
        /// </summary>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult UpdateStoreCountForGroup(long specID,long mgroupId, int storeCount)
        {
            try
            {
                var api = string.Format("Product/UpdateStoreCountForGroup/{0}", specID);

                var dic = new Dictionary<string, string>();
                dic.Add("id", specID.ToString());
                dic.Add("storeCount", storeCount.ToString());
                dic.Add("mallId", MallID.ToString());
                dic.Add("groupId", GroupID.ToString());

                var result = CMSAPIClient._client.Post<Result>(api, new Dictionary<string, string>(), dic);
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
        ///  商品列表导出
        /// </summary>
        /// <param name="search"></param>
        [HttpPost]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public async Task<JsonResult> GroupShopExport(ProductSearch search)
        {
            try
            {
                search.IsIncludeOffline = true;
                search.IsMall = false;
                var result = await CMSAPIClient._client.PostAsync<ProductSearch, Result>(CMSAPIUrlConfig.Group_Product_Export, search);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

    }
}