using Mc.Gift.Entity;
using Mc.Gift.MP.Business;
using Mc.Gift.MP.WebSite.Areas.Gift.Models;
using Mc.Gift.MP.WebSite.Controllers;
using Mc.Gift.MP.WebSite.Filters;
using Mc.Gift.MP.WebSite.Util;
using Mc.Mall.Enum;
using Mc.Park.DiscountCore.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Gift.MP.WebSite.Areas.Gift.Controllers
{
    public class PreferentialController : BaseController
    {
        #region 优惠核心
        /// <summary>
        /// 获取
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PreferentialConfig)]
        public ActionResult index(long mallID)
        {
            return View();
        }
        /// <summary>
        /// 获取首页配置数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>        
        [CheckPermission(PermissionList.PreferentialConfig)]
        public async Task<ActionResult> IndexView(GetRightsSetRequest request)
        {
            var model = new RightsSetParamModel();
            if (request == null)
            {
                model.IsHasData = false;
                model.Mess = "参数错误";
                return View(model);
            }
            var tempRes = await PreferentialBusiness.GetDiscountSet(request.MallID, WebConfig.SiteDomain_MP);
            if (tempRes.Item1)
            {
                model.IsHasData = true;
                model.List = tempRes.Item2;
                model.IsHasEdit =true;
                return View(model);
            }
            else
            {
                model.IsHasData = false;
                model.Mess = tempRes.Item3;
                return View(model);
            }
        }
        #region 设置
        /// <summary>
        /// 设置规则状态
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PreferentialConfig)]
        public async Task<ActionResult> SetDiscountSet(RightsSetParam item)
        {
            try
            {
                if (!CheckMallPermission(item.MallID))
                {
                    return Json(new { success = false, message = "您无权限操作该商场" });
                }
                var DMRItemList = new List<DMRItem>();
                DMRItemList.Add(new DMRItem()
                {
                    OrderRecord = item.OrderRecord,
                    IsOpen = !(item.Status == Status.Normal)
                });
                var discountInfo = await Mc.Park.DiscountCore.Client.ServiceClient.GetInstance.SetDSInfo(new SetDSInfoRequest()
                {
                    MallID = item.MallID,
                    BusiType = 4,
                    DMRItemList = DMRItemList
                });
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
           
        }
        #endregion
        #endregion

        #region 券规则
        /// <summary>
        /// 券优惠核心配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PreferentialConfig)]
        public async Task<ActionResult> CouponDeduction(long mallID)
        {
            var couponModel = await PreferentialBusiness.GetCouponRights(mallID);
            if (couponModel==null) {
                couponModel = new CouponPreferential()
                {
                    MallID=mallID,
                    DiscountName= "券优惠"
                };
            }
            couponModel.DiscountName = "券优惠";
            return View(couponModel);
        }
        /// <summary>
        /// 获取优惠配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.PreferentialConfig)]
        public async Task<JsonResult> EditCouponRightsSet(CouponPreferential couponPreferential)
        {
            if (!CheckMallPermission(couponPreferential.MallID))
            {
                return Json(new { success = false, message = "您无权限操作该商场" });
            }
            if (couponPreferential == null)
            {
                return Json(new { success = false, message = "参数错误" });
            }
            // 不管前端传什么都只有代金券
            couponPreferential.CouponType = 1;

            var res = await PreferentialBusiness.updateCouponRightsSet(couponPreferential, Identity.CMSUser.ID, Identity.CMSUser.Name);

            return Json(new { success = res.Item1, message = res.Item2 });
        }
        #endregion
    }
}