using ArxOne.MrAdvice.Advice;
using Mc.Custom.Entity.Shop;
using Mc.Custom.Enum.LD;
using Mc.Custom.Enum.Shop;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.Business.Shop;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Newtonsoft.Json;
using NPOI.HSSF.Record.Chart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class ShopController : BaseController
    {
        /// <summary>
        /// 商户选择器
        /// </summary>
        /// <returns></returns>
        public ActionResult Select()
        {
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> List(long mallId)
        {
            if (!CheckMallPermission(mallId))
            {
                CommonBLL.GotoError();
            }
            var shopsRes = await ShopBusiness.GetListAsync(mallId);
            if (shopsRes.Code == 1)
            {
                var shopList = shopsRes.Data.Select(o => new { MallID = o.MallID, ShopID = o.ShopID, ShopName = o.ShopName, Logo = o.Logo });
                return Json(new Models.ResponseModel<IEnumerable<object>>() { Data = shopList });
            }
            return Json(shopsRes);
        }
        /// <summary>
        /// 按会员等级配置折扣
        /// </summary>
        /// <returns></returns>
        public ActionResult DiscountByMallCardTypeList(long mallId)
        {
            if (!CheckMallPermission(mallId))
            {
                CommonBLL.GotoError();
            }
            return View();
        }
        /// <summary>
        /// 按会员等级配置折扣
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> DiscountByMallCardTypeListView(long mallId, long? ruleId, string ruleName, ShopDiscountConfigStatus? status, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (!CheckMallPermission(mallId))
            {
                CommonBLL.GotoError();
            }
            var tuple = await ShopDiscountBusiness.GetListAsync(mallId, ruleId, ruleName, status, pageIndex, pageSize);
            ViewBag.Pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item1, jsFunc + "({0})");
            return View(tuple.Item2);
        }

        /// <summary>
        /// 按会员等级配置折扣
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> DiscountByMallCardTypeEdit(long mallId, long? ruleId)
        {
            if (!CheckMallPermission(mallId))
            {
                CommonBLL.GotoError();
            }
            var shopsRes = await ShopBusiness.GetListAsync(mallId);
            if (shopsRes.Code == 1)
            {
                var shopList = shopsRes.Data.Select(o => new { MallID = o.MallID, ShopID = o.ShopID, ShopName = o.ShopName, Logo = o.Logo }).ToList();
                ViewBag.ShopList = JsonConvert.SerializeObject(shopList);
            }
            var mallcardTypes = await MallCardBusiness.GetMallCardTypes(mallId);
            if (mallcardTypes != null)
            {
                var mallcardTypeList = mallcardTypes.Select(o => new { MallCardTypeID = o.ID, MallCardTitle = o.Title }).ToList();
                ViewBag.MallCardTypes = JsonConvert.SerializeObject(mallcardTypeList);
            }


            if (ruleId.HasValue && ruleId.Value > 0)
            {
                var entity = await ShopDiscountBusiness.GetAsync(mallId, ruleId.Value);
                if (entity != null)
                {
                    var mallcardDiscount = entity.MallCardTypeDiscountList.Select(o => new { MallCardTypeID = o.MallCardTypeID, Discount = o.Discount }).ToList();
                    ViewBag.MallCardDiscount = JsonConvert.SerializeObject(mallcardDiscount);
                    ViewBag.SelectShopIds = JsonConvert.SerializeObject(entity.ShopIDs);
                }
                return View(entity);
            }
            return View();
        }

        /// <summary>
        /// 按会员等级配置折扣
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> DiscountByMallCardTypeEdit(ShopDiscountConfig entity)
        {
            if (!CheckMallPermission(entity.MallID))
            {
                CommonBLL.GotoError();
            }
            var conflicts = await ShopDiscountBusiness.ConflictCheck(entity);
            if (conflicts != null && conflicts.Count > 0)
            {
                return Json(new Models.ResponseModel<object>() { Code = 2, Data = conflicts.Select(o => new { MallCardTypeID = o.Key, ShopIDs = o.Value }) });
            }
            entity.Creator = Identity.CMSUser.Name;
            entity.CreatorID = Identity.CMSUser.ID;
            await ShopDiscountBusiness.Save(entity);
            return Json(new Models.ResponseModel());
        }
        /// <summary>
        /// 修改状态 -  冻结/解冻
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> DiscountByMallCardTypeChangeStatus(long mallId, long id, ShopDiscountConfigStatus status)
        {
            if (!CheckMallPermission(mallId))
            {
                CommonBLL.GotoError();
            }
            var config = await ShopDiscountBusiness.GetAsync(mallId, id);
            if (config == null)
            {
                return Json(new Models.ResponseModel() { Code = 0 });
            }
            if (status == ShopDiscountConfigStatus.Active)
            {
                var conflicts = await ShopDiscountBusiness.ConflictCheck(config);
                if (conflicts != null && conflicts.Count > 0)
                {
                    return Json(new Models.ResponseModel<object>() { Code = 2, Data = conflicts.Select(o => new { MallCardTypeID = o.Key, ShopIDs = o.Value }) });
                }
            }
            config.Updator = Identity.CMSUser.Name;
            config.UpdatorID = Identity.CMSUser.ID;
            config.Status = status;
            await ShopDiscountBusiness.ChangeStatusAsync(config);
            return Json(new Models.ResponseModel() { Code = 1 });
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> DiscountByMallCardTypeDelete(long mallId, long id)
        {
            if (!CheckMallPermission(mallId))
            {
                CommonBLL.GotoError();
            }
            var config = await ShopDiscountBusiness.GetAsync(mallId, id);
            if (config == null || config.Status == ShopDiscountConfigStatus.Active)
            {
                return Json(new Models.ResponseModel() { Code = 0 });
            }
            config.Updator = Identity.CMSUser.Name;
            config.UpdatorID = Identity.CMSUser.ID;
            await ShopDiscountBusiness.Delete(config);
            return Json(new Models.ResponseModel() { Code = 1 });
        }

        /// <summary>
        /// 商户同步记录
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ShopSyncList)]
        public ActionResult SyncList(long mallid = 11245)
        {
            return View();
        }

        /// <summary>
        /// partial页面
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="status"></param>
        /// <param name="keyword"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> SyncListView(long mallId, string keyword, DateTime? startTime, DateTime? endTime, int? status, SyncType? syncType,
            string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await CrmDataSyncLogBusiness.GetSyncLogList(mallId, keyword, startTime, endTime, status, pageIndex, pageSize, syncType);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }

        /// <summary>
        /// 重新同步操作
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ReSyncData(long mallid = 0)
        {
            await Mc.Custom.Client.APIClient.GetInstance.ShopDataSyncJob(new ClientApp.Service.ContractModel.BaseMallIdRequest
            {
                Mallid = mallid
            });
            return JsonResult(new { success = true });
        }
        
    }
}