using Mc.MemberPro.ContractModel.MP.Config;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using Mc.MemberPro.Enum.Member;
using Mc.MemberPro.MP.Repository;
using Mc.MemberPro.MP.Service;
using Mc.MemberPro.MP.WebSite.Core;
using Mc.MemberPro.MP.WebSite.Exceptions;
using Mc.MemberPro.MP.WebSite.Filters;
using Mc.MemberPro.MP.WebSite.Model;
using Mc.Util;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.MemberPro.MP.WebSite.Controllers
{
    public class PpreferentialConfigController : BaseController
    {
        private readonly MPDiscountInfoService mpDiscountInfoService;
        public PpreferentialConfigController(MPDiscountInfoService mPDiscountInfoService)
        {
            this.mpDiscountInfoService = mPDiscountInfoService;
        }

        #region 优惠配置首页
        /// <summary>
        /// 获取
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            return View();
        }

        #region 优惠配置首页
        /// <summary>
        /// 获取首页配置数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>        
        public async Task<ActionResult> IndexView(GetRightsSetRequest request)
        {
            var model = new RightsSetParamModel();
            if (request == null)
            {
                model.IsHasData = false;
                model.Mess = "参数错误";
                ViewBag.model = model;
                return View();
            }
            var tempRes = await mpDiscountInfoService.GetDiscountSet(request.MallID, WebConfig.SiteDomain);
            if (tempRes.Code == 1)
            {
                model.IsHasData = true;
                model.List = tempRes.Data;
                model.IsHasEdit = CheckLoginUtil.IsHasPermission(PermissionList.ConfigRightManage);
                ViewBag.model = model;
                return View();
            }
            else
            {
                model.IsHasData = false;
                model.Mess = $"{tempRes.Code}{tempRes.Message}";
                ViewBag.model = model;
                return View();
            }
        }
        #endregion

        #region 券优惠核心配置
        /// <summary>
        /// 券优惠核心配置
        /// </summary>
        /// <returns></returns>
        public ActionResult CouponDeduction()
        {
            return View();
        }
        #endregion

        #region 获取优惠
        /// <summary>
        /// 获取优惠配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetCouponConfig(long mallID)
        {
            var model = new CouponRightsSet();
            if (mallID > 1)
            {
                var couponModel = await mpDiscountInfoService.GetCouponConfig(mallID);
                if (couponModel != null && couponModel.ID > 0)
                {
                    return Json(new { code = 1, data = couponModel });
                }
                else
                {
                    return Json(new { code = 1, data = model });
                }
            }
            else
            {
                return Json(new { code = 0, mess = "请传入商场ID" });
            }
        }
        #endregion

        #region 设置优惠核心配置规则
        /// <summary>
        /// 券优惠规则
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> EditCouponRightsSet(CouponRightsSetParam request)
        {
            if (request == null)
            {
                return Json(new { code = -1, mess = "参数错误" });
            }
            // 不管前端传什么都只有代金券
            request.CouponType = 1;

            var res = await mpDiscountInfoService.AddCouponRightsSetAsync(request, Identity.CMSUser.ID, Identity.CMSUser.Name);

            return Json(new { code = res.Code, mess = res.Message });
        }
        #endregion

        #region 设置券优惠
        /// <summary>
        /// 设置优惠券配置状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<JsonResult> SetDiscountSet(RightsSetParam request)
        {
            if (request == null)
            {
                return Json(new { code = -1, mess = "参数错误" });
            }
            var setResult = await MPDiscountInfoService.SetDiscountSet(request);
            if (setResult.Code == 1)
            {
                return Json(new { code = 1 });
            }
            else
            {
                return Json(new { code = setResult.Code, mess = setResult.Message });
            }
        }
        #endregion

        #endregion

    }
}