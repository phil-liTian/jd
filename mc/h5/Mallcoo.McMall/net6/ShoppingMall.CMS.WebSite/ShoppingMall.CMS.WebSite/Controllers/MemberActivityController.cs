using Mallcoo.PMS.Client;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Ocsp;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.CMS.WebSite.Service;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 会员权益活动列表
    /// </summary>
    [CheckMaint(ProdCode)]
    public class MemberActivityController : BaseController
    {
        /// <summary>
        /// 会员权益列表
        /// </summary>
        public ActionResult Index()
        {
            CMSAPIClient._client.Post<Mc.MPUserIdentity.ContractModel.CMSUserSModel, Result<bool>>(CMSAPIUrlConfig.DCoupon_SetPromotionSetting + "?mallId=" + this.Identity.MallID, this.Identity.CMSUser);
            return View();
        }

        /// <summary>
        /// 勋章活动新增页面
        /// </summary>
        /// <returns></returns>
        public ActionResult Medal(long id = 0)
        {
            ViewBag.mallID = MallID;
            ViewBag.ID = id;
            ViewBag.IsEdit = true;
            return View();
        }

        /// <summary>
        /// 勋章活动查看页面
        /// </summary>
        /// <returns></returns>
        public ActionResult MedalView(long id = 0)
        {
            ViewBag.mallID = MallID;
            ViewBag.ID = id;
            ViewBag.IsEdit = false;
            return View("Medal");
        }

        /// <summary>
        /// 获取活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetList(GetMedalsRequest request)
        {
            request.MallId = MallID;
            var result = CMSAPIClient._client.Post<GetMedalsRequest, PageResult<List<GetMedalsDto>>>(CMSAPIUrlConfig.Member_MedalList, request);
            return Json(result);
        }

        /// <summary>
        /// 勋章活动保存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult SaveMedal(SaveMedalActivityRequest request)
        {
            request.MallId = MallID;
            var result = CMSAPIClient._client.Post<SaveMedalActivityRequest, Result>(CMSAPIUrlConfig.Member_MedalSave, request);
            return Json(result);
        }


        /// <summary>
        /// 获取勋章活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetMedal(GetInfoRequest request)
        {
            request.MallId = MallID;
            var result = CMSAPIClient._client.Post<GetInfoRequest, Result<MedalDto>>(CMSAPIUrlConfig.Member_MedalInfo, request);
            return Json(result);
        }

        /// <summary>
        /// 获取商场勋章列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetMallMedals()
        {
            var result = CMSAPIClient._client.Post<object, Result<List<MallMedalDto>>>(CMSAPIUrlConfig.Member_MallMedals + "?mallId=" + MallID, null);
            return Json(result);
        }

        /// <summary>
        ///活动上下架
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult Online(MemberActOnlineRequest request)
        {
            var result = CMSAPIClient._client.Post<MemberActOnlineRequest, Result>(CMSAPIUrlConfig.Member_Online + "?mallId=" + MallID, request);
            return Json(result);
        }

        /// <summary>
        /// 活动删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult Delete(MemberActDelRequest request)
        {
            var result = CMSAPIClient._client.Post<MemberActDelRequest, Result>(CMSAPIUrlConfig.Member_DelActivity + "?mallId=" + MallID, request);
            return Json(result);
        }

        /// <summary>
        /// 获取相同时段参与的商品与商户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetSamePeriod(MemberSamePeriodRequest request)
        {
            request.MallId = MallID;
            var result = CMSAPIClient._client.Post<MemberSamePeriodRequest, Result<MemberSamePeriodDTO>>(CMSAPIUrlConfig.Member_GetSamePeriod + "?mallId=" + MallID, request);
            return Json(result);
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> Export(GetMedalsRequest request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<GetMedalsRequest, Result>(CMSAPIUrlConfig.Member_Export, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }




        #region 会员权益优惠



        /// <summary>
        /// 活动新增页面
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.MemberPromotion)]
        public ActionResult Member(long id = 0)
        {
            ViewBag.mallID = MallID;
            ViewBag.ID = id;
            ViewBag.IsEdit = true;
            return View("Medal");
        }

        /// <summary>
        /// 活动查看页面
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.MemberPromotion)]
        public ActionResult MemberView(long id = 0)
        {
            ViewBag.mallID = MallID;
            ViewBag.ID = id;
            ViewBag.IsEdit = false;
            return View("Medal");
        }


        /// <summary>
        /// 获取活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MemberPromotion)]
        public JsonResult GetListForMemberAct(GetMedalsRequest request)
        {
            request.MallId = MallID;
            var result = CMSAPIClient._client.Post<GetMedalsRequest, PageResult<List<GetMedalsDto>>>(CMSAPIUrlConfig.Member_GetListForMemberAct, request);
            return Json(result);
        }

        /// <summary>
        /// 活动保存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MemberPromotion)]
        public JsonResult SaveMemebrAct(SaveMedalActivityRequest request)
        {
            request.MallId = MallID;
            var result = CMSAPIClient._client.Post<SaveMedalActivityRequest, Result>(CMSAPIUrlConfig.Member_MemberActSave, request);
            return Json(result);
        }


        /// <summary>
        /// 获取活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MemberPromotion)]
        public JsonResult GetMemberAct(GetInfoRequest request)
        {
            request.MallId = MallID;
            var result = CMSAPIClient._client.Post<GetInfoRequest, Result<MedalDto>>(CMSAPIUrlConfig.Member_MemberActInfo, request);
            return Json(result);
        }

        /// <summary>
        /// 获取卡级
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]

        public JsonResult GetCardLevel(long mallId)
        {
            var result = new Result<CardLevelModel>();
            try
            {
                CardLevelModel cardLevelModel = MallCardService.GetInstance.GetCardLevelByMallID(mallId);

                result.Data = cardLevelModel;
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
                return Json(result);
            }
            return Json(result);
        }

        /// <summary>
        ///活动上下架
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MemberPromotion)]
        public JsonResult OnlineForMemberAct(MemberActOnlineRequest request)
        {
            var result = CMSAPIClient._client.Post<MemberActOnlineRequest, Result>(CMSAPIUrlConfig.Member_OnlineForMemberAct + "?mallId=" + MallID, request);
            return Json(result);
        }

        /// <summary>
        /// 活动删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MemberPromotion)]
        public JsonResult DeleteForMemberAct(MemberActDelRequest request)
        {
            var result = CMSAPIClient._client.Post<MemberActDelRequest, Result>(CMSAPIUrlConfig.Member_DeleteForMemberAct + "?mallId=" + MallID, request);
            return Json(result);
        }


        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MemberPromotion)]
        public async Task<JsonResult> ExportForMemberAct(GetMedalsRequest request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<GetMedalsRequest, Result>(CMSAPIUrlConfig.Member_ExportForMemberAct, request);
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