using Mc.Custom.Entity.Coupons.Comboine;
using Mc.Custom.MP.Business.Coupons;
using Mc.Custom.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class CouponComboineController : BaseController<CouponComboineBusiness>
    {
        /// <summary>
        /// 券组合核销配置列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<ActionResult> CouponComboineConfigList(long? mallId)
        {
            if (!mallId.HasValue)
            {
                mallId = Identity.MallID;
            }
            if (CheckMallPermission(mallId) == false)
            {
                ThrowMallPermissionException();
            }
            return View();
        }

        /// <summary>
        /// 券组合核销配置列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="jsFunc"></param>
        /// <param name="cvrNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> CouponComboineConfigListView(long mallId, string jsFunc, string cvrNo = null, int pageIndex = 1, int pageSize = 10)
        {
            if (CheckMallPermission(mallId) == false)
            {
                ThrowMallPermissionException();
            }

            var res = await baseBusiness.GetConfigPageList(mallId, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(res.Item1);
        }
        /// <summary>
        /// 券组合核销配置编辑
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<ActionResult> CouponComboineConfigEdit(long? mallId, long? id = 0)
        {
            if (CheckMallPermission(mallId) == false)
            {
                ThrowMallPermissionException();
            }
            if (id.HasValue == true)
            {
                var entity = await baseBusiness.GetConfigAsync(mallId.Value, id.Value);
                if (entity != null)
                {
                    return View(entity);
                }
            }
            return View(new Entity.Coupons.Comboine.CouponComboineConfig());
        }
        /// <summary>
        /// 券组合核销配置编辑
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> CouponComboineConfigEdit(Entity.Coupons.Comboine.CouponComboineConfig entity)
        {
            if (entity == null)
            {
                return JsonResult(WebSite.Models.ResponseModel.FailResponse("参数错误"));
            }
            if (CheckMallPermission(entity.MallID) == false)
            {
                ThrowMallPermissionException();
            }
            var flag = await baseBusiness.CheckTimeOverlapConfig(entity);
            if (flag.Item1 == false)
            {
                return JsonResult(WebSite.Models.ResponseModel.FailResponse(flag.Item2));
            }
            //保存
            await baseBusiness.SaveConfig(entity);
            return JsonResult(WebSite.Models.ResponseModel.SuccessResponse);
        }
        /// <summary>
        /// 券组合核销配置编辑
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<ActionResult> CouponComboineConfigChangeStatus(Entity.Coupons.Comboine.CouponComboineConfig entity)
        {
            if (entity != null)
            {
                if (CheckMallPermission(entity.MallID) == false)
                {
                    ThrowMallPermissionException();
                }
                var flag = await baseBusiness.ChangeConfigStatus(entity);
                if (flag.Item1 == true)
                {
                    return JsonResult(Models.ResponseModel.SuccessResponse);
                }
                else
                {
                    return JsonResult(Models.ResponseModel.FailResponse(flag.Item2));
                }
            }
            return JsonResult(Models.ResponseModel.FailResponse("失败"));
        }

        public async Task<ActionResult> CouponComboineConfigDelete(Entity.Coupons.Comboine.CouponComboineConfig entity)
        {
            await baseBusiness.DeleteConfig(entity);
            return JsonResult(Models.ResponseModel.SuccessResponse);
        }

        /// <summary>
        /// 券组合核销配置列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<ActionResult> CouponComboineOrderList(long? mallId,long? configId)
        {
            if (!mallId.HasValue)
            {
                mallId = Identity.MallID;
            }
            if (CheckMallPermission(mallId) == false)
            {
                ThrowMallPermissionException();
            }
            ViewBag.ConfigId = configId;
            return View();
        }

        /// <summary>
        /// 券组合核销配置列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="jsFunc"></param>
        /// <param name="cvrNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> CouponComboineOrderListView(CouponComboineOrder entity, string jsFunc, string cvrNo = null, int pageIndex = 1, int pageSize = 10)
        {
            if (entity == null || CheckMallPermission(entity.MallID) == false)
            {
                ThrowMallPermissionException();
            }

            var res = await baseBusiness.GetOrderPageList(entity, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(res.Item1);
        }

    }
}