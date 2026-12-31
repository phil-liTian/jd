using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.MP.Business;
using Mc.Mall.MP.WebSite.Util;
using Mc.Mall.ViewModel;
using Mc.Mall.ViewModel.ActivityDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class PpreferentialConfigController : BaseController
    {
        #region 优惠配置首页
        /// <summary>
        /// 获取
        /// </summary>
        /// <returns></returns>
        public ActionResult Index(long mallID)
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
                return View(model);
            }
            var tempRes = await MPDiscountInfoBusiness.GetDiscountSet(request.MallID, WebConfig.SiteDomain_MP);
            if(tempRes.Code == 1)
            {
                model.IsHasData = true;
                model.List = tempRes.Data;
                model.IsHasEdit = CheckLoginUtil.IsHasPermission(PermissionList.ActivityConfigManage);                
                return View(model);
            }
            else
            {
                model.IsHasData = false;
                model.Mess = $"{tempRes.Code}{tempRes.Message}";
                return View(model);
            }
        }
        #endregion

        #region 券优惠核心配置
        /// <summary>
        /// 券优惠核心配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public ActionResult CouponDeduction(long mallID)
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
                var couponModel = await MPDiscountInfoBusiness.GetCouponConfig(mallID);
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
                return Json(new { code = CodeEnum.ParamsError.GetValue(), mess = "参数错误" });
            }
            // 不管前端传什么都只有代金券
            request.CouponType = 1;

            var res = await MPDiscountInfoBusiness.AddCouponRightsSetAsync(request, Identity.CMSUser.ID, Identity.CMSUser.Name);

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
                return Json(new { code = CodeEnum.ParamsError.GetValue(), mess = "参数错误" });
            }
            var setResult = await MPDiscountInfoBusiness.SetDiscountSet(request);
            if(setResult.Code == 1)
            {
                return Json(new { code = 1 });
            }
            else
            {
                return Json(new { code = setResult.Code, mess = setResult.Message });
            }
        }
        #endregion

        #region 设置券优惠配置
       
        #endregion

        #endregion
    }
}