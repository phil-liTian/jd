using ShoppingMall.Enum;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Entity.Coupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Entity;
using Mallcoo.PMS.Client;
using System.Threading.Tasks;
using ShoppingMall.CMS.BusinessModel.Config;
using ShoppingMall.CMS.BusinessModel.Request;

namespace ShoppingMall.CMS.WebSite.Controllers
{

    public class PromotionCouponController : BaseController
    {
        #region 视图

        [CheckMaint(ProdCode)]
        public ActionResult Index()
        {
            ViewBag.mallID = this.MallID;
            ViewBag.mallName = this.MallName;

            #region 获取商场配置

            var api = string.Format(CMSAPIUrlConfig.MallConfig_Get, this.MallID);
            var result = CMSAPIClient._client.Get<Result<MallConfig>>(api);
            MallConfig config = result.Data;
            if (config == null)
            {
                config = new MallConfig()
                {
                    MallID = this.MallID,
                    IsOpenRebate = false,
                };
            }

            #endregion

            return View(config);
        }

        [CheckMaint(ProdCode)]
        [CheckPermission(PermissionType.CouponPromotionList)]
        public ActionResult DiscountCouponList()
        {
            ViewBag.mallID = this.MallID;
            ViewBag.mallName = this.MallName;
            CMSAPIClient._client.Post<Mc.MPUserIdentity.ContractModel.CMSUserSModel, Result<bool>>(CMSAPIUrlConfig.DCoupon_SetPromotionSetting + "?mallId=" + this.Identity.MallID, this.Identity.CMSUser);
            return View();
        }
        [CheckMaint(ProdCode)]
        [CheckPermission(PermissionType.CouponPromotionList)]
        public ActionResult DiscountCouponView(DiscountCouponSearch search)
        {
            search.MallId = this.Identity.MallID;
            var result = CMSAPIClient._client.Post<DiscountCouponSearch, Result<PromotionCouponDomain>>(CMSAPIUrlConfig.DCoupon_GetList + "?mallId=" + this.Identity.MallID, search);
            var pager = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, (int)result.Data.Count, "getList({0})");
            ViewBag.pager = pager;
            ViewBag.IsFold = search.IsFold;
            return View(result.Data.List);
        }

        [CheckPermission(PermissionType.CouponPromotionEdit)]
        public ActionResult CouponSetting(long id = 0, long type = 1)
        {
            ViewBag.id = id;
            ViewBag.mallID = this.MallID;
            ViewBag.couponControlUrl = Core.WebConfig.CouponControl;
            if (id != 0)
            {
                var result = CMSAPIClient._client.Get<Result<PromotionCouponDto>>(CMSAPIUrlConfig.DCoupon_Get + "?mallId=" + this.Identity.MallID + "&id=" + id);
                ViewBag.MCoupon = result.Data ?? new PromotionCouponDto();
            }
            var api = string.Format(CMSAPIUrlConfig.MallConfig_Get, this.MallID);
            var res = CMSAPIClient._client.Get<Result<MallConfig>>(api);
            ViewBag.MallConfig = res.Data ?? new MallConfig();

            return View();
        }

        [CheckMaint(ProdCode)]
        [CheckPermission(PermissionType.SendCouponConfig)]
        public ActionResult CouponPutSetting()
        {
            ViewBag.mallID = this.MallID;
            return View();
        }
        [CheckPermission(PermissionType.SendCouponConfig)]
        public ActionResult CouponPutSettingView(DiscountCouponReceiveSearch search)
        {
            var result = CMSAPIClient._client.Post<DiscountCouponReceiveSearch, Result<DiscountCouponReceiveDomain>>(CMSAPIUrlConfig.DCoupon_GetReceiveList + "?mallId=" + this.Identity.MallID, search);
            var pager = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, (int)result.Data.Count, "getList({0})");
            ViewBag.pager = pager;
            return View(result.Data.List);
        }
        #endregion

        #region 获取数据
        /// <summary>
        /// 获取实体
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.CouponPromotionList)]
        public ActionResult Get(long mallId, long id)
        {
            var result = CMSAPIClient._client.Get<Result<DiscountCoupon>>(CMSAPIUrlConfig.DCoupon_Get + "?mallId=" + this.Identity.MallID + "&&id=" + id);
            return Json(result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="couponCode"></param>
        /// <param name="couponCategory">1 商场券  2 集团券</param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.CouponPromotionList)]
        public ActionResult GetCouponInfo(long mallID, string couponCode, CouponCategoryEnum couponCategory = CouponCategoryEnum.Mall)
        {
            var result = CMSAPIClient._client.Get<Result<CouponDomain>>(CMSAPIUrlConfig.DCoupon_GetCouponInfo + "?mallID=" + this.Identity.MallID + "&couponCode=" + couponCode + "&couponCategory=" + couponCategory);
            return Json(result);
        }
        #endregion

        #region 保存数据

        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.CouponPromotionEdit)]
        public ActionResult Save(DiscountCoupon model)
        {
            model.MallID = this.Identity.MallID;
            model.Creator = this.Identity.CMSUser.Name;
            model.CreatorID = this.Identity.CMSUser.ID;
            var result = CMSAPIClient._client.Post<DiscountCoupon, Result<DiscountCoupon>>(CMSAPIUrlConfig.DCoupon_AddOrUpdate + "?mallId=" + this.Identity.MallID, model);
            return Json(result);
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.CouponPromotionEdit)]
        public ActionResult UpdateStatus(long id, Enum.DiscountCouponStatus status)
        {
            var result = CMSAPIClient._client.Post<DiscountCouponUpdateStatus, Result<bool>>(CMSAPIUrlConfig.DCoupon_UpdateStatus + "?mallId=" + this.Identity.MallID, new DiscountCouponUpdateStatus
            {
                MallId = this.Identity.MallID,
                Id = id,
                Status = status,
                UserId = base.Identity.CMSUser.ID,
                UserName = base.Identity.CMSUser.Name

            });
            return Json(result);
        }

        /// <summary>
        /// 选择优惠券时 验证是否已经存在
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="couponId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.CouponPromotionEdit)]
        public ActionResult CheckCouponExist(long mallId, long couponId)
        {
            var dic = new Dictionary<string, string>();
            dic.Add("couponId", couponId + "");
            var result = CMSAPIClient._client.Get<Result<bool>>(CMSAPIUrlConfig.DCoupon_CheckCouponExist + "?mallId=" + this.Identity.MallID, dic);
            return Json(result);
        }

        /// <summary>
        /// 券投放
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.SendCouponPut)]
        public ActionResult CouponReceive(CouponReceiveParam param)
        {
            param.UserId = base.Identity.CMSUser.ID;
            param.UserName = base.Identity.CMSUser.Name;
            var result = CMSAPIClient._client.Post<CouponReceiveParam, Result<bool>>(CMSAPIUrlConfig.DCoupon_CouponReceive + "?mallId=" + this.Identity.MallID, param);
            return Json(result);
        }
        #endregion


        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> Export(DiscountCouponSearch request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<DiscountCouponSearch, Result>(CMSAPIUrlConfig.PromotionCoupon_Export, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 优惠是否叠加配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [CheckPermission(PermissionType.CouponPromotionEdit)]
        public async Task<JsonResult> SavePromotionFold(SavePromotionFoldRequest request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<SavePromotionFoldRequest, Result>(CMSAPIUrlConfig.MallConfig_SavePromotionFold, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(Result.Error(CodeEnum.Error, "接口错误"));
            }
        }

        /// <summary>
        /// 批量上架
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CouponPromotionEdit)]
        [HttpPost]
        public async Task<JsonResult> BatchOnline(DiscountCouponBatchRequest request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<DiscountCouponBatchRequest, Result>(CMSAPIUrlConfig.PromotionCoupon_BatchOnline, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(Result.Error(CodeEnum.Error, "接口错误"));
            }
        }


        /// <summary>
        /// 批量下架
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CouponPromotionEdit)]
        [HttpPost]
        public async Task<JsonResult> BatchOffline(DiscountCouponBatchRequest request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<DiscountCouponBatchRequest, Result>(CMSAPIUrlConfig.PromotionCoupon_BatchOffline, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(Result.Error(CodeEnum.Error, "接口错误"));
            }
        }
    }
}