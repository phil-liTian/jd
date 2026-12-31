using Mall.Entity;
using Mallcoo.PMS.Client;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Config;
using ShoppingMall.CMS.BusinessModel.Label;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.Entity;
using ShoppingMall.Entity.VersionFunc;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    public class ShopProductController : BaseController
    {
        [CheckMaint(ProdCode)]
        [CheckPermission(PermissionType.ProductEdit, PermissionType.PCL_ProductList)]
        public ActionResult Add()
        {

            #region 获取渠道列表
            var productChannelResult = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelList, new ProductChannelSearch() { PageSize = 999 });
            #endregion

            #region 获取物流模板
            var deliverTempSearch = new DeliverTemplateSearch()
            {
                ShopId = this.ShopID,
                Status = 1,
                TierType = ViewBag.IsPCL == 1 ? TierType.Public : TierType.Self,
                PageIndex = 1,
                PageSize = 1000
            };
            var deliverTempResult = CMSAPIClient._client.Post<DeliverTemplateSearch, Result<DeliverTemplateDomain>>(CMSAPIUrlConfig.DeliverTemplate_Search, deliverTempSearch);
            #endregion

            #region 获取配置的商品金额与积分的转换比例
            var mallConfigGetUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, MallID);
            var mallConfigResult = CMSAPIClient._client.Get<Result<Entity.MallConfig>>(mallConfigGetUrl);
            if (mallConfigResult.Data == null)
            {
                mallConfigResult.Data = new Entity.MallConfig();
            }
            #endregion

            #region 获取自提配置
            var data = new Dictionary<string, string>();
            data.Add("mallID", this.MallID.ToString());
            data.Add("shopID", this.ShopID.ToString());
            var result = CMSAPIClient._client.Get<Result<List<StorePickUpConfigResponse>>>(CMSAPIUrlConfig.StorePickUpConfig_List, data);
            ViewBag.PickUpList = result.Data;
            #endregion

            #region 获取商户是否开启‘商场自营商户’配置

            var data2 = new Dictionary<string, string>
            {
                { "mallID", MallID.ToString() },
                { "shopID", ShopID.ToString() }
            };
            var shopShowConfigResult = CMSAPIClient._client.Get<Result<ShopShowListModel>>(CMSAPIUrlConfig.ShopConfig_GetShopShowConfigByShopID, data2);

            #endregion

            ViewBag.couponControlUrl = Core.WebConfig.CouponControl;
            var labelRes = CMSAPIClient._client.Get<Result<List<LabelModel>>>(CMSAPIUrlConfig.Label_GetServiceLabels + "?mallId=" + MallID);
            var viewMode = new ShopProducIndexModel()
            {
                DeliverTemplates = deliverTempResult.Data.DeliverTemplates,
                ShopCode = ViewBag.ShopCode as string,
                MallConfig = mallConfigResult.Data ?? new Entity.MallConfig(),
                ShopShowConfig = shopShowConfigResult.Data == null ? new ShopShowListModel() : shopShowConfigResult.Data,
                ProductChannels = productChannelResult.Data.ProductChannels,
                Labels = labelRes.Data,
            };
            ViewBag.DeliveryChannelType = 0;

            #region 商品服务标签开关
            CommonLogic.HandleLabelSwitch(viewMode, ViewBag.IsPCL);
            #endregion

            return View(viewMode);
        }

        /// <summary>
        /// 抖音商品新增
        /// </summary>
        /// <returns></returns>
        [CheckMaint(ProdCode)]
        [CheckPermission(PermissionType.TiktokProduct)]
        public ActionResult AddForDY()
        {

            #region 获取渠道列表
            var productChannelResult = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelList, new ProductChannelSearch() { PageSize = 999 });
            #endregion

            #region 获取物流模板
            var deliverTempSearch = new DeliverTemplateSearch()
            {
                ShopId = this.ShopID,
                Status = 1,
                TierType = ViewBag.IsPCL == 1 ? TierType.Public : TierType.Self,
                PageIndex = 1,
                PageSize = 1000
            };
            var deliverTempResult = CMSAPIClient._client.Post<DeliverTemplateSearch, Result<DeliverTemplateDomain>>(CMSAPIUrlConfig.DeliverTemplate_Search, deliverTempSearch);
            #endregion

            #region 获取配置的商品金额与积分的转换比例
            var mallConfigGetUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, MallID);
            var mallConfigResult = CMSAPIClient._client.Get<Result<Entity.MallConfig>>(mallConfigGetUrl);
            if (mallConfigResult.Data == null)
            {
                mallConfigResult.Data = new Entity.MallConfig();
            }
            #endregion

            #region 获取自提配置
            var data = new Dictionary<string, string>();
            data.Add("mallID", this.MallID.ToString());
            data.Add("shopID", this.ShopID.ToString());
            var result = CMSAPIClient._client.Get<Result<List<StorePickUpConfigResponse>>>(CMSAPIUrlConfig.StorePickUpConfig_List, data);
            ViewBag.PickUpList = result.Data;
            #endregion

            #region 获取商户是否开启‘商场自营商户’配置

            var data2 = new Dictionary<string, string>
            {
                { "mallID", MallID.ToString() },
                { "shopID", ShopID.ToString() }
            };
            var shopShowConfigResult = CMSAPIClient._client.Get<Result<ShopShowListModel>>(CMSAPIUrlConfig.ShopConfig_GetShopShowConfigByShopID, data2);

            #endregion

            ViewBag.couponControlUrl = Core.WebConfig.CouponControl;
            var labelRes = CMSAPIClient._client.Get<Result<List<LabelModel>>>(CMSAPIUrlConfig.Label_GetServiceLabels + "?mallId=" + MallID);
            var viewMode = new ShopProducIndexModel()
            {
                DeliverTemplates = deliverTempResult.Data.DeliverTemplates,
                ShopCode = ViewBag.ShopCode as string,
                MallConfig = mallConfigResult.Data ?? new Entity.MallConfig(),
                ShopShowConfig = shopShowConfigResult.Data == null ? new ShopShowListModel() : shopShowConfigResult.Data,
                ProductChannels = productChannelResult.Data.ProductChannels,
                Labels = labelRes.Data,
            };
            ViewBag.DeliveryChannelType = (int)DeliveryChannelType.TiktokApplet;

            return View("Add", viewMode);
        }

        /// <summary>
        /// 新增/编辑商品
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductEdit, PermissionType.PCL_ProductList)]
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult AddUpdate(ShopProductDataModel model)
        {
            try
            {
                var entity = model.ToEntity();
                //ConductAddUpdateEntity(entity);
                var result = CMSAPIClient._client.Post<ProductAddUpdateModel, Result<long>>(CMSAPIUrlConfig.ShopProduct_AddUpdate, entity);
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
        /// TODO 昂捷商品临时处理，之后删除
        /// </summary>
        /// <param name="entity"></param>
        //private void ConductAddUpdateEntity(ProductAddUpdateModel entity)
        //{
        //    if (MallID != WebConfig.RMIS_MallID)
        //    {
        //        return;
        //    }

        //    entity.Product.ProductSource3TP = ProductSource3TP.RMIS;
        //}

        [CheckPermission(PermissionType.ProductEdit, PermissionType.PCL_ProductList)]
        public ActionResult Update(long id, int IsImport = 0, int IsViewMode = 0, int IsCopyMode = 0, int IsPclToShop = 0)
        {
            ViewBag.IsViewMode = IsViewMode;//View模式
            ViewBag.IsCopyMode = IsCopyMode;//复制模式

            var search1 = new DeliverTemplateSearch()
            {
                ShopId = this.ShopID,
                Status = 1,
                TierType = ViewBag.IsPCL == 1 ? TierType.Public : TierType.Self,
                PageIndex = 1,
                PageSize = 1000
            };
            var result1 = CMSAPIClient._client.Post<DeliverTemplateSearch, Result<DeliverTemplateDomain>>(CMSAPIUrlConfig.DeliverTemplate_Search, search1);
            var result2 = CMSAPIClient._client.Get<Result<ProductOneDomain>>(string.Format(CMSAPIUrlConfig.ShopProduct_GetProductOneDomain, id));
            if (result2.Code != CodeEnum.Success)
            {
                throw result2.Throw();
            }
            #region 获取渠道列表
            var productChannelResult = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelList, new ProductChannelSearch() { PageSize = 999 });
            #endregion

            #region 获取配置的商品金额与积分的转换比例
            var mallConfigGetUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, MallID);
            var mallConfigResult = CMSAPIClient._client.Get<Result<Entity.MallConfig>>(mallConfigGetUrl);
            if (mallConfigResult.Data == null)
            {
                mallConfigResult.Data = new Entity.MallConfig();
            }
            #endregion

            #region 获取自提配置
            var data = new Dictionary<string, string>();
            data.Add("mallID", this.MallID.ToString());
            data.Add("shopID", this.ShopID.ToString());
            var result = CMSAPIClient._client.Get<Result<List<StorePickUpConfigResponse>>>(CMSAPIUrlConfig.StorePickUpConfig_List, data);
            ViewBag.PickUpList = result.Data;
            #endregion

            #region 复制时处理
            if (IsCopyMode == 1)
            {
                result2.Data.Product.ID = 0;//商品ID设置为0
                result2.Data.Product.Name = "";//商品名称设置为空
            }
            if (IsPclToShop == 1)
            {
                result2.Data.CustomerCategoryIDList = new List<long>();//公共商品库层复制到商户层时，需要清空掉一二级分类选择
                result2.Data.Product.DeliverTemplateID = 0;//公共商品库层复制到商户层时，需要清空掉运费模板
            }

            #endregion

            #region 获取商户是否开启‘商场自营商户’配置

            var data2 = new Dictionary<string, string>
            {
                { "mallID", MallID.ToString() },
                { "shopID", ShopID.ToString() }
            };
            var shopShowConfigResult = CMSAPIClient._client.Get<Result<ShopShowListModel>>(CMSAPIUrlConfig.ShopConfig_GetShopShowConfigByShopID, data2);

            #endregion

            #region 电子券商品校验
            if (shopShowConfigResult.Code == CodeEnum.Success && shopShowConfigResult.Data != null && result2.Data.Product.ProductPrepaidType == ProductPrepaidType.Coupon && result2.Data.SpecCoupons.Count > 0)
            {
                var productCouponType = result2.Data.SpecCoupons.FirstOrDefault().ProductCouponType;
                if ((productCouponType == ProductCouponType.MallCoupon || productCouponType == ProductCouponType.None) && shopShowConfigResult.Data.IsMallShop == false)
                {
                    //商户已转变为普通商户，不再支持编辑商场券绑定的商品
                    ViewBag.IsViewMode = 1;
                }
                else if (productCouponType == ProductCouponType.ShopCoupon && shopShowConfigResult.Data.IsMallShop)
                {
                    //商户已转变为商场自营商户，不再支持编辑商家券绑定的商品
                    ViewBag.IsViewMode = 1;
                }
            }
            #endregion

            ViewBag.couponControlUrl = Core.WebConfig.CouponControl;
            var labelRes = CMSAPIClient._client.Get<Result<List<LabelModel>>>(CMSAPIUrlConfig.Label_GetServiceLabels + "?mallId=" + MallID);
            var viewMode = new ShopProducIndexModel()
            {
                DeliverTemplates = result1.Data.DeliverTemplates,
                ProductOneDomain = result2.Data,
                MallConfig = mallConfigResult.Data,
                ShopCode = ViewBag.ShopCode as string,
                IsImport = IsImport,
                ProductChannels = productChannelResult.Data.ProductChannels,
                ShopShowConfig = shopShowConfigResult.Data == null ? new ShopShowListModel() : shopShowConfigResult.Data,
                Labels = labelRes.Data,

            };
            #region 商品服务标签开关
            CommonLogic.HandleLabelSwitch(viewMode, ViewBag.IsPCL);
            #endregion

            //return View(viewMode);

            return View("Update", viewMode);
        }

        /// <summary>
        /// 1. 商户层复制到本商户
        /// 2. 公共商品库复制到公共商品库
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionType.ProductCopy)]
        [CheckPermission(PermissionType.ProductEdit, PermissionType.PCL_ProductList)]
        public ActionResult Copy(long id)
        {
            return Update(id, IsCopyMode: 1);
        }

        /// <summary>
        /// 从公共商品库复制商品到商户
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductEdit, PermissionType.PCL_ProductList)]
        public ActionResult CopyFromPCLToShop(long id)
        {
            return Update(id, IsCopyMode: 1, IsPclToShop: 1);
        }

        [HttpPost]
        public ActionResult GetOutData(string code, string shopCode)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(code))
                {
                    var data = new ShoppingMall.Inventory.ItemInventory().GetItem(10050, shopCode, code);
                    if (data.Code == Inventory.CodeEnum.Success && data.Data != null)
                    {
                        return Json(data.Data);
                    }
                    else
                    {
                        throw new Exception(data.Message);
                    }
                }
                else
                {
                    throw new Exception("请输入编码");
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }


        /// <summary>
        /// 调整公共商品售价
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductEdit)]
        [HttpPost]
        public JsonResult AdjustPrice(AdjustPriceRequest request)
        {
            var adjustPriceResult = CMSAPIClient._client.Post<AdjustPriceRequest, Result>(CMSAPIUrlConfig.Product_AdjustPriceForShop, request);

            return Json(adjustPriceResult);
        }

        /// <summary>
        /// 选券弹窗Iframe
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public ActionResult SelectCouponIframe(long mallID, long? shopID, string type, string platformsToShow, long mgroupID = 0)
        {
            ViewBag.MallID = mallID;
            ViewBag.ShopID = shopID;
            ViewBag.Type = type;
            ViewBag.PlatformsToShow = platformsToShow;
            ViewBag.MgroupID = mgroupID;
            ViewBag.couponControlUrl = Core.WebConfig.CouponControl;
            return View();
        }

        /// <summary>
        /// 获取商户自提点列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetShopPickUp()
        {
            var data = new Dictionary<string, string>();
            data.Add("mallID", this.MallID.ToString());
            data.Add("shopID", this.ShopID.ToString());
            var result = CMSAPIClient._client.Get<Result<List<StorePickUpConfigResponse>>>(CMSAPIUrlConfig.StorePickUpConfig_List, data);
            return Json(result);
        }

        /// <summary>
        /// 税率保存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.ProductEdit)]
        public ActionResult SaveTax(SaveProductTaxRequest request)
        {
            var result = new Result();
            try
            {
                result = CMSAPIClient._client.Post<SaveProductTaxRequest, Result>(CMSAPIUrlConfig.ShopProduct_SaveTax, request);
            }
            catch (Exception ex)
            {
                result.SetError(ex.Message);
            }
            return Json(result);
        }

        /// <summary>
        /// 获取昂捷商品信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.ProductEdit)]
        public JsonResult GetRIMSProductInfo(GetRIMSProductInfoRequest request)
        {
            var result = new Result<GetRIMSProductInfoModel>();
            try
            {
                result = CMSAPIClient._client.Post<GetRIMSProductInfoRequest, Result<GetRIMSProductInfoModel>>(CMSAPIUrlConfig.ShopProduct_GetRIMSProductInfo, request);
            }
            catch (Exception ex)
            {
                result.SetError(ex.Message);
            }
            return Json(result);
        }
    }
}