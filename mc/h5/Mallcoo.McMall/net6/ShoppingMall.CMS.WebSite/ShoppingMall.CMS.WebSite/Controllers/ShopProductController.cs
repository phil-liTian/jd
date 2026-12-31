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
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    public class ShopProductController : BaseController
    {
        [CheckMaint(ProdCode)]
        [CheckPermission(PermissionType.ProductEdit)]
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
                PageSize = 1000,
                MallID = this.MallID,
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
                DeliverTemplates = deliverTempResult.Data?.DeliverTemplates ?? new List<DeliverTemplate>(),
                ShopCode = ViewBag.ShopCode as string,
                MallConfig = mallConfigResult.Data ?? new Entity.MallConfig(),
                ShopShowConfig = shopShowConfigResult.Data ?? new ShopShowListModel(),
                ProductChannels = productChannelResult.Data?.ProductChannels ?? new List<ProductChannelModel>(),
                Labels = labelRes.Data ?? new List<LabelModel>(),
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
        [CheckMaintBatch(TiktokProdCode, "")]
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
                PageSize = 1000,
                MallID = this.MallID,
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
                DeliverTemplates = deliverTempResult.Data?.DeliverTemplates ?? new List<DeliverTemplate>(),
                ShopCode = ViewBag.ShopCode as string,
                MallConfig = mallConfigResult.Data ?? new Entity.MallConfig(),
                ShopShowConfig = shopShowConfigResult.Data ?? new ShopShowListModel(),
                ProductChannels = productChannelResult.Data?.ProductChannels ?? new List<ProductChannelModel>(),
                Labels = labelRes.Data ?? new List<LabelModel>(),
            };
            ViewBag.DeliveryChannelType = (int)DeliveryChannelType.TiktokApplet;

            //获取抖音配置
            var douYinConfigRes = CMSAPIClient._client.Get<Result<TiktokAppletConfig>>(string.Format(CMSAPIUrlConfig.TiktokApplet_GetOne, MallID));
            ViewBag.DouYinConfig = douYinConfigRes.Data;

            return View("Add", viewMode);
        }

        /// <summary>
        /// 新增/编辑商品
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductEdit)]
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
        /// 新增/编辑商品前数据校验
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductEdit)]
        [HttpPost]
        [ValidateInput(false)]
        public JsonResult PreCheck(ShopProductDataModel model)
        {
            var result = new Result();
            try
            {
                var entity= model.ToEntity();
                result = CMSAPIClient._client.Post<ProductAddUpdateModel, Result>(CMSAPIUrlConfig.ShopProduct_AddUpdate_PreCheck, entity);
                return Json(result);
            }
            catch (Exception ex)
            {
                result.SetError(ex.Message);
                return Json(result);
            }
        }

        /// <summary>
        /// 商品编辑
        /// </summary>
        /// <param name="id"></param>
        /// <param name="IsImport"></param>
        /// <param name="IsViewMode"></param>
        /// <param name="IsCopyMode"></param>
        /// <param name="IsPclToShop"></param>
        /// <param name="isTiktok"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductEdit)]
        public ActionResult Update(long id, int IsImport = 0, int IsViewMode = 0, int IsCopyMode = 0, int IsPclToShop = 0, bool isTiktok = false)
        {
            ViewBag.IsViewMode = IsViewMode;//View模式
            ViewBag.IsCopyMode = IsCopyMode;//复制模式

            var search1 = new DeliverTemplateSearch()
            {
                ShopId = this.ShopID,
                Status = 1,
                TierType = ViewBag.IsPCL == 1 ? TierType.Public : TierType.Self,
                PageIndex = 1,
                PageSize = 1000,
                MallID = MallID
            };
            var result1 = CMSAPIClient._client.Post<DeliverTemplateSearch, Result<DeliverTemplateDomain>>(CMSAPIUrlConfig.DeliverTemplate_Search, search1);
            var result2 = CMSAPIClient._client.Get<Result<ProductOneDomain>>(string.Format((isTiktok ? CMSAPIUrlConfig.DY_ShopProduct_GetProductOneDomain : CMSAPIUrlConfig.ShopProduct_GetProductOneDomain), id, MallID));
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

            ViewBag.PickUpList = result2.Data?.StorePickUpConfigList ?? new List<StorePickUpConfigResponse>();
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
            if (isTiktok && result2.Data != null)
            {
                result2.Data.ProductDeliveryChannels = new ProductDeliveryChannels
                {
                    ChannelType = DeliveryChannelType.TiktokApplet
                };
                foreach (var item in result2.Data.ProductSpecExpensess)
                {
                    item.Price = item.SumPrice;
                    item.Points = 0;
                }
            }
            var viewMode = new ShopProducIndexModel()
            {
                DeliverTemplates = result1.Data?.DeliverTemplates ?? new List<DeliverTemplate>(),
                ProductOneDomain = result2.Data ?? new ProductOneDomain(),
                MallConfig = mallConfigResult.Data ?? new MallConfig(),
                ShopCode = ViewBag.ShopCode as string,
                IsImport = IsImport,
                ProductChannels = productChannelResult.Data?.ProductChannels ?? new List<ProductChannelModel>(),
                ShopShowConfig = shopShowConfigResult.Data ?? new ShopShowListModel(),
                Labels = labelRes.Data ?? new List<LabelModel>(),

            };
            #region 商品服务标签开关
            CommonLogic.HandleLabelSwitch(viewMode, ViewBag.IsPCL);
            #endregion

            //return View(viewMode);

            return View("Update", viewMode);
        }

        /// <summary>
        /// 商品编辑
        /// </summary>
        /// <param name="id"></param>
        /// <param name="IsImport"></param>
        /// <param name="IsViewMode"></param>
        /// <param name="IsCopyMode"></param>
        /// <param name="IsPclToShop"></param>
        /// <param name="isTiktok"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.TiktokProduct)]
        public ActionResult UpdateForDY(long id, int IsImport = 0, int IsViewMode = 0, int IsCopyMode = 0, int IsPclToShop = 0, bool isTiktok = false)
        {
            ViewBag.IsViewMode = IsViewMode;//View模式
            ViewBag.IsCopyMode = IsCopyMode;//复制模式

            var search1 = new DeliverTemplateSearch()
            {
                ShopId = this.ShopID,
                Status = 1,
                TierType = ViewBag.IsPCL == 1 ? TierType.Public : TierType.Self,
                PageIndex = 1,
                PageSize = 1000,
                MallID = MallID
            };
            var result1 = CMSAPIClient._client.Post<DeliverTemplateSearch, Result<DeliverTemplateDomain>>(CMSAPIUrlConfig.DeliverTemplate_Search, search1);
            var result2 = CMSAPIClient._client.Get<Result<ProductOneDomain>>(string.Format(CMSAPIUrlConfig.DY_ShopProduct_GetProductOneDomain, id, MallID));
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

            ViewBag.PickUpList = result2.Data?.StorePickUpConfigList ?? new List<StorePickUpConfigResponse>();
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
            if (isTiktok && result2.Data != null)
            {
                result2.Data.ProductDeliveryChannels = new ProductDeliveryChannels
                {
                    ChannelType = DeliveryChannelType.TiktokApplet
                };
                foreach (var item in result2.Data.ProductSpecExpensess)
                {
                    item.Price = item.SumPrice;
                    item.Points = 0;
                }
            }
            var viewMode = new ShopProducIndexModel()
            {
                DeliverTemplates = result1.Data?.DeliverTemplates ?? new List<DeliverTemplate>(),
                ProductOneDomain = result2.Data ?? new ProductOneDomain(),
                MallConfig = mallConfigResult.Data ?? new MallConfig(),
                ShopCode = ViewBag.ShopCode as string,
                IsImport = IsImport,
                ProductChannels = productChannelResult.Data?.ProductChannels ?? new List<ProductChannelModel>(),
                ShopShowConfig = shopShowConfigResult.Data ?? new ShopShowListModel(),
                Labels = labelRes.Data ?? new List<LabelModel>(),

            };
            #region 商品服务标签开关
            CommonLogic.HandleLabelSwitch(viewMode, ViewBag.IsPCL);
            #endregion

            //获取抖音配置
            var douYinConfigRes = CMSAPIClient._client.Get<Result<TiktokAppletConfig>>(string.Format(CMSAPIUrlConfig.TiktokApplet_GetOne, MallID));
            ViewBag.DouYinConfig = douYinConfigRes.Data;

            return View("Update", viewMode);
        }

        /// <summary>
        /// 1. 商户层复制到本商户
        /// 2. 公共商品库复制到公共商品库
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionType.ProductCopy)]
        [CheckPermission(PermissionType.ProductEdit)]
        public ActionResult Copy(long id)
        {
            return Update(id, IsCopyMode: 1);
        }


        /// <summary>
        /// 1. 商户层复制到本商户
        /// 2. 公共商品库复制到公共商品库
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionType.ProductCopy)]
        [CheckPermission(PermissionType.TiktokProduct)]
        public ActionResult TiktokCopy(long id)
        {
            return UpdateForDY(id, IsCopyMode: 1, isTiktok: true);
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
        public JsonResult AdjustPrice([FromBody] AdjustPriceRequest request)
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
        [CheckPermissions(PermissionType.ProductEdit, PermissionType.TiktokProduct)]
        public ActionResult SaveTax(SaveProductTaxRequest request)
        {
            var result = new Result();
            try
            {
                request.MallId = this.MallID;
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



        #region 公共商品库

        /// <summary>
        /// 商品新增
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductList)]
        public ActionResult PCLAdd()
        {

            #region 获取渠道列表
            var productChannelResult = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_PCL_ChannelList, new ProductChannelSearch() { PageSize = 999 });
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
            var deliverTempResult = CMSAPIClient._client.Post<DeliverTemplateSearch, Result<DeliverTemplateDomain>>(CMSAPIUrlConfig.PCL_DeliverTemplate_Search, deliverTempSearch);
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
            //var data = new Dictionary<string, string>();
            //data.Add("mallID", this.MallID.ToString());
            //data.Add("shopID", this.ShopID.ToString());
            //var result = CMSAPIClient._client.Get<Result<List<StorePickUpConfigResponse>>>(CMSAPIUrlConfig.StorePickUpConfig_List, data);
            ViewBag.PickUpList = new List<StorePickUpConfigResponse>();
            #endregion

            #region 获取商户是否开启‘商场自营商户’配置

            //var data2 = new Dictionary<string, string>
            //{
            //    { "mallID", MallID.ToString() },
            //    { "shopID", ShopID.ToString() }
            //};
            //var shopShowConfigResult = CMSAPIClient._client.Get<Result<ShopShowListModel>>(CMSAPIUrlConfig.ShopConfig_GetShopShowConfigByShopID, data2);

            #endregion

            ViewBag.couponControlUrl = Core.WebConfig.CouponControl;
            //var labelRes = CMSAPIClient._client.Get<Result<List<LabelModel>>>(CMSAPIUrlConfig.Label_GetServiceLabels + "?mallId=" + MallID);
            var viewMode = new ShopProducIndexModel()
            {
                DeliverTemplates = deliverTempResult.Data.DeliverTemplates,
                ShopCode = ViewBag.ShopCode as string,
                MallConfig = mallConfigResult.Data ?? new Entity.MallConfig(),
                ShopShowConfig = new ShopShowListModel(),
                ProductChannels = productChannelResult.Data.ProductChannels,
                Labels = new List<LabelModel>(),
            };
            ViewBag.DeliveryChannelType = 0;

            #region 商品服务标签开关
            CommonLogic.HandleLabelSwitch(viewMode, ViewBag.IsPCL);
            #endregion

            return View("Add", viewMode);
        }



        /// <summary>
        /// 新增/编辑商品
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductList)]
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult AddUpdatePCL(ShopProductDataModel model)
        {
            try
            {
                var entity = model.ToEntity();
                var result = CMSAPIClient._client.Post<ProductAddUpdateModel, Result<long>>(CMSAPIUrlConfig.PCL_ShopProduct_AddUpdate, entity);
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
        /// 商品编辑
        /// </summary>
        /// <param name="id"></param>
        /// <param name="IsImport"></param>
        /// <param name="IsViewMode"></param>
        /// <param name="IsCopyMode"></param>
        /// <param name="IsPclToShop"></param>
        /// <param name="isTiktok"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductList)]
        public ActionResult UpdatePCL(long id, int IsImport = 0, int IsViewMode = 0, int IsCopyMode = 0, int IsPclToShop = 0, bool isTiktok = false)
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
            var result1 = CMSAPIClient._client.Post<DeliverTemplateSearch, Result<DeliverTemplateDomain>>(CMSAPIUrlConfig.PCL_DeliverTemplate_Search, search1);
            var result2 = CMSAPIClient._client.Get<Result<ProductOneDomain>>(string.Format(CMSAPIUrlConfig.PCL_ShopProduct_GetProductOneDomain, id, MallID));
            if (result2.Code != CodeEnum.Success)
            {
                throw result2.Throw();
            }
            #region 获取渠道列表
            var productChannelResult = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_PCL_ChannelList, new ProductChannelSearch() { PageSize = 999 });
            #endregion

            #region 获取配置的商品金额与积分的转换比例
            //var mallConfigGetUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, MallID);
            //var mallConfigResult = CMSAPIClient._client.Get<Result<Entity.MallConfig>>(mallConfigGetUrl);
            //if (mallConfigResult.Data == null)
            //{
            //    mallConfigResult.Data = new Entity.MallConfig();
            //}
            #endregion

            #region 获取自提配置
            //var data = new Dictionary<string, string>();
            //data.Add("mallID", this.MallID.ToString());
            //data.Add("shopID", this.ShopID.ToString());
            //var result = CMSAPIClient._client.Get<Result<List<StorePickUpConfigResponse>>>(CMSAPIUrlConfig.StorePickUpConfig_List, data);
            ViewBag.PickUpList = new List<StorePickUpConfigResponse>();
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
            //var shopShowConfigResult = CMSAPIClient._client.Get<Result<ShopShowListModel>>(CMSAPIUrlConfig.ShopConfig_GetShopShowConfigByShopID, data2);

            #endregion

            //#region 电子券商品校验
            //if (shopShowConfigResult.Code == CodeEnum.Success && shopShowConfigResult.Data != null && result2.Data.Product.ProductPrepaidType == ProductPrepaidType.Coupon && result2.Data.SpecCoupons.Count > 0)
            //{
            //    var productCouponType = result2.Data.SpecCoupons.FirstOrDefault().ProductCouponType;
            //    if ((productCouponType == ProductCouponType.MallCoupon || productCouponType == ProductCouponType.None) && shopShowConfigResult.Data.IsMallShop == false)
            //    {
            //        //商户已转变为普通商户，不再支持编辑商场券绑定的商品
            //        ViewBag.IsViewMode = 1;
            //    }
            //    else if (productCouponType == ProductCouponType.ShopCoupon && shopShowConfigResult.Data.IsMallShop)
            //    {
            //        //商户已转变为商场自营商户，不再支持编辑商家券绑定的商品
            //        ViewBag.IsViewMode = 1;
            //    }
            //}
            //#endregion

            ViewBag.couponControlUrl = Core.WebConfig.CouponControl;
            //var labelRes = CMSAPIClient._client.Get<Result<List<LabelModel>>>(CMSAPIUrlConfig.Label_GetServiceLabels + "?mallId=" + MallID);
            if (isTiktok && result2.Data != null)
            {
                result2.Data.ProductDeliveryChannels = new ProductDeliveryChannels
                {
                    ChannelType = DeliveryChannelType.TiktokApplet
                };
                foreach (var item in result2.Data.ProductSpecExpensess)
                {
                    item.Price = item.SumPrice;
                    item.Points = 0;
                }
            }
            var viewMode = new ShopProducIndexModel()
            {
                DeliverTemplates = result1.Data.DeliverTemplates,
                ProductOneDomain = result2.Data,
                MallConfig = new MallConfig(),
                ShopCode = ViewBag.ShopCode as string,
                IsImport = IsImport,
                ProductChannels = productChannelResult.Data.ProductChannels,
                ShopShowConfig = new ShopShowListModel(),
                Labels = new List<LabelModel>(),

            };
            #region 商品服务标签开关
            CommonLogic.HandleLabelSwitch(viewMode, ViewBag.IsPCL);
            #endregion

            //return View(viewMode);

            return View("Update", viewMode);
        }


        [CheckPermission(PermissionType.PCL_ProductList)]
        public ActionResult PCLCopy(long id)
        {
            return UpdatePCL(id, IsCopyMode: 1);
        }


        #endregion


        /// <summary>
        /// 新增/编辑商品--抖音
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.TiktokProduct)]
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult AddUpdateDY(ShopProductDataModel model)
        {
            try
            {
                var entity = model.ToEntity();
                var result = CMSAPIClient._client.Post<ProductAddUpdateModel, Result<long>>(CMSAPIUrlConfig.DY_ShopProduct_AddUpdate, entity);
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


        #region 集团层

        /// <summary>
        /// 抖音商品新增
        /// </summary>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult AddForGroup()
        {
            #region 获取渠道列表
            var productChannelResult = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.Group_ChannelList, new ProductChannelSearch() { PageSize = 999, GroupID = GroupID });
            #endregion

            #region 获取物流模板
            var deliverTempSearch = new DeliverTemplateSearch()
            {
                ShopId = this.ShopID,
                GroupID = this.GroupID,
                Status = 1,
                TierType = TierType.Group,
                PageIndex = 1,
                PageSize = 1000,
                MallID = this.MallID,
            };
            var deliverTempResult = CMSAPIClient._client.Post<DeliverTemplateSearch, Result<DeliverTemplateDomain>>(CMSAPIUrlConfig.Group_DeliverTemplate_Search, deliverTempSearch);
            #endregion



            #region 获取自提配置
            var data = new Dictionary<string, string>();
            data.Add("mallID", this.MallID.ToString());
            data.Add("shopID", this.ShopID.ToString());
            data.Add("groupId", this.GroupID.ToString());
            var result = CMSAPIClient._client.Get<Result<List<StorePickUpConfigResponse>>>(CMSAPIUrlConfig.Group_StorePickUpConfig_List, data);
            ViewBag.PickUpList = result.Data;
            #endregion

            ViewBag.couponControlUrl = Core.WebConfig.CouponControl;
            var labelRes = CMSAPIClient._client.Get<Result<List<LabelModel>>>(CMSAPIUrlConfig.Group_Label_GetServiceLabels + "?groupId=" + GroupID);
            var viewMode = new ShopProducIndexModel()
            {
                DeliverTemplates = deliverTempResult.Data?.DeliverTemplates ?? new List<DeliverTemplate>(),
                ShopCode = ViewBag.ShopCode as string,
                MallConfig = new Entity.MallConfig(),
                ShopShowConfig = new ShopShowListModel(),
                ProductChannels = productChannelResult.Data?.ProductChannels ?? new List<ProductChannelModel>(),
                Labels = labelRes.Data ?? new List<LabelModel>(),
            };
            ViewBag.DeliveryChannelType = 0;

            return View("Add", viewMode);
        }


        /// <summary>
        /// 新增/编辑商品
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckGroup]
        [ValidateInput(false)]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult AddUpdateGroup(ShopProductDataModel model)
        {
            try
            {
                var entity = model.ToEntity();
                var result = CMSAPIClient._client.Post<ProductAddUpdateModel, Result<long>>(CMSAPIUrlConfig.Group_ShopProduct_AddUpdate, entity);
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
        /// 商品编辑
        /// </summary>
        /// <param name="id"></param>
        /// <param name="IsImport"></param>
        /// <param name="IsViewMode"></param>
        /// <param name="IsCopyMode"></param>
        /// <param name="IsPclToShop"></param>
        /// <param name="isTiktok"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.GroupProduct)]
        [CheckGroup]
        public ActionResult UpdateGroup(long id, int IsImport = 0, int IsViewMode = 0, int IsCopyMode = 0, int IsPclToShop = 0, bool isTiktok = false)
        {
            ViewBag.IsViewMode = IsViewMode;//View模式
            ViewBag.IsCopyMode = IsCopyMode;//复制模式

            var search1 = new DeliverTemplateSearch()
            {
                ShopId = this.ShopID,
                GroupID = GroupID,
                Status = 1,
                TierType = TierType.Group,
                PageIndex = 1,
                PageSize = 1000
            };
            var result1 = CMSAPIClient._client.Post<DeliverTemplateSearch, Result<DeliverTemplateDomain>>(CMSAPIUrlConfig.Group_DeliverTemplate_Search, search1);
            var result2 = CMSAPIClient._client.Get<Result<ProductOneDomain>>(string.Format(CMSAPIUrlConfig.Group_ShopProduct_GetProductOneDomain, id, GroupID));
            if (result2.Code != CodeEnum.Success)
            {
                throw result2.Throw();
            }
            #region 获取渠道列表
            var productChannelResult = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.Group_ChannelList, new ProductChannelSearch() { PageSize = 999, GroupID = GroupID });
            #endregion


            #region 获取自提配置

            ViewBag.PickUpList = result2.Data?.StorePickUpConfigList ?? new List<StorePickUpConfigResponse>();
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


            ViewBag.couponControlUrl = Core.WebConfig.CouponControl;
            var labelRes = CMSAPIClient._client.Get<Result<List<LabelModel>>>(CMSAPIUrlConfig.Group_Label_GetServiceLabels + "?groupId=" + GroupID);
            if (isTiktok && result2.Data != null)
            {
                result2.Data.ProductDeliveryChannels = new ProductDeliveryChannels
                {
                    ChannelType = DeliveryChannelType.TiktokApplet
                };
                foreach (var item in result2.Data.ProductSpecExpensess)
                {
                    item.Price = item.SumPrice;
                    item.Points = 0;
                }
            }
            var viewMode = new ShopProducIndexModel()
            {
                DeliverTemplates = result1.Data.DeliverTemplates,
                ProductOneDomain = result2.Data,
                MallConfig = new MallConfig(),
                ShopCode = ViewBag.ShopCode as string,
                IsImport = IsImport,
                ProductChannels = productChannelResult.Data.ProductChannels,
                ShopShowConfig = new ShopShowListModel(),
                Labels = labelRes.Data ?? new List<LabelModel>(),

            };
            #region 商品服务标签开关
            CommonLogic.HandleLabelSwitch(viewMode, ViewBag.IsPCL);
            #endregion

            //return View(viewMode);

            return View("Update", viewMode);
        }

        /// <summary>
        /// 1. 集团层、商户层复制到本商户
        /// 2. 公共商品库复制到公共商品库
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult GroupCopy(long id)
        {
            return UpdateGroup(id, IsCopyMode: 1);
        }

        /// <summary>
        /// 获取商户自提点列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public JsonResult GetShopPickUpForGroup()
        {
            var data = new Dictionary<string, string>();
            data.Add("mallID", this.MallID.ToString());
            data.Add("shopID", this.ShopID.ToString());
            data.Add("groupID", this.GroupID.ToString());
            var result = CMSAPIClient._client.Get<Result<List<StorePickUpConfigResponse>>>(CMSAPIUrlConfig.Group_StorePickUpConfig_List, data);
            return Json(result);
        }

        #endregion

    }
}