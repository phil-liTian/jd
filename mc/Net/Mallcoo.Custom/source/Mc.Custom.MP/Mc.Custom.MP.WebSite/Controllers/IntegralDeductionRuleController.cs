using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.Entity.BJHJ;
using Mc.Custom.Entity.HGY;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class IntegralDeductionRuleController : BaseController<IntegralDeductionRuleService>
    {
        // GET: IntegralDeductionRule
        public ActionResult Index()
        {
            return View();
        }
        [CheckPermission(Util.PermissionList.IntegralDeductionRule)]
        public ActionResult IntegralDeductionRuleList()
        {
            return View();
        }

        [HttpPost]
        [CheckPermission(Util.PermissionList.IntegralDeductionRule)]
        public async Task<ActionResult> IntegralDeductionRuleListView(long? mallId, int? status, long? ruleId, string ActivityName, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (!mallId.HasValue)
            {
                mallId = Identity.MallID;
            }
            var data = await baseBusiness.IntegralDeductionRuleList(mallId.Value, status, ruleId, ActivityName, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }

        [CheckPermission(Util.PermissionList.IntegralDeductionRule)]
        public async Task<ActionResult> AddOrUpdate(long mallid, long? Id)
        {
            ViewBag.CardTypeList = new List<ComItem>();
            var cardTypeResult = await Mc.ClientUser.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = mallid });
            if (cardTypeResult.Code == 1)
            {
                ViewBag.CardTypeList = cardTypeResult.Data.Select(e => new ComItem
                {
                    ID = e.ID,
                    Name = e.Title
                });
            }

            IntegralDeductionRule entity = null;
            if (Id.HasValue)
            {
                entity = await baseBusiness.IntegralDeductionRuleDetail(Id.Value);
            }
            else
            {
                entity = new IntegralDeductionRule();
            }
            return View(entity);
        }

        [CheckPermission(Util.PermissionList.IntegralDeductionRule)]
        public async Task<ActionResult> RuleUpdate(long mallid, long? Id)
        {
            if (Id.HasValue)
            {
                IntegralDeductionRule entity = await baseBusiness.IntegralDeductionRuleDetail(Id.Value);
                if (entity != null)
                {
                    ViewBag.CardTypeList = new List<ComItem>();
                    var cardTypeResult = await Mc.ClientUser.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = mallid });
                    if (cardTypeResult.Code == 1)
                    {
                        ViewBag.CardTypeList = cardTypeResult.Data.Select(e => new ComItem
                        {
                            ID = e.ID,
                            Name = e.Title
                        });
                    }
                    return View(entity);
                }
            }
            return RedirectToAction("IntegralDeductionRuleList", new { MallID = mallid });
        }

        [CheckPermission(Util.PermissionList.IntegralDeductionRule)]
        public async Task<ActionResult> IntegralDeductionRuleDetail(long mallid, long? Id)
        {

            if (Id.HasValue)
            {
                IntegralDeductionRule entity = await baseBusiness.IntegralDeductionRuleDetail(Id.Value);
                if (entity != null)
                {
                    ViewBag.CardTypeList = new List<ComItem>();
                    var cardTypeResult = await Mc.ClientUser.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = mallid });
                    if (cardTypeResult.Code == 1)
                    {
                        ViewBag.CardTypeList = cardTypeResult.Data.Select(e => new ComItem
                        {
                            ID = e.ID,
                            Name = e.Title
                        });
                    }
                    return View(entity);
                }
            }
            return RedirectToAction("IntegralDeductionRuleList", new { MallID = mallid });
        }

        [HttpPost]
        [CheckPermission(Util.PermissionList.IntegralDeductionRule)]
        public async Task<JsonResult> SaveIntegralDeductionRule(IntegralDeductionRule request)
        {
            var result = await baseBusiness.SaveIntegralDeductionRule(request);
            return Json(new { success = result.Item1, err = result.Item2, dic = result.Item3 });
        }

        [HttpPost]
        [CheckPermission(Util.PermissionList.IntegralDeductionRule)]
        public async Task<JsonResult> UpdateIntegralDeductionRule(IntegralDeductionRule request)
        {
            var result = await baseBusiness.SaveIntegralDeductionRule(request, onlyUpdateShop: true);
            return Json(new { success = result.Item1, err = result.Item2, dic = result.Item3 });
        }


        [HttpPost]
        [CheckPermission(Util.PermissionList.IntegralDeductionRule)]
        public async Task<JsonResult> ChangeStatus(long Id, int status)
        {
            var result = await baseBusiness.ChangeStatus(Id, status);
            return Json(new { success = result.Item1, msg = result.Item2, dic = result.Item3 });
        }

        [HttpPost]
        [CheckPermission(Util.PermissionList.IntegralDeductionRule)]
        public async Task<JsonResult> Delete(long id)
        {
            var result = await baseBusiness.Delete(id);
            return Json(new { success = result.Item1, msg = result.Item2 });
        }

        [CheckPermission(Util.PermissionList.IntegralDeductionRule)]
        public async Task<ActionResult> PointDeductionList(long id, long mallid)
        {
            ViewBag.ruleId = id;
            ViewBag.CardTypeList = new List<ComItem>();
            var cardTypeResult = await Mc.ClientUser.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = mallid });
            if (cardTypeResult.Code == 1)
            {
                ViewBag.CardTypeList = cardTypeResult.Data.Select(e => new ComItem
                {
                    ID = e.ID,
                    Name = e.Title
                });
            }
            return View();
        }

        [HttpPost]
        [CheckPermission(Util.PermissionList.IntegralDeductionRule)]
        public async Task<ActionResult> PointDeductionListView(long mallId, long ruleId, DateTime? begin, DateTime? end, long? CardId, string Mobile, string CardNo, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var rule = await baseBusiness.IntegralDeductionRuleDetail(ruleId);
            if (rule != null)
            {
                ViewBag.RuleName = rule.ActivityName;
            }

            var data = await baseBusiness.SearchPointDeductionList(mallId, ruleId, begin, end, CardId, Mobile, CardNo, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }

        [CheckPermission(Util.PermissionList.IntegralDeductionRule)]
        public async Task<ActionResult> DownLoad(long mallId, long ruleId, DateTime? begin, DateTime? end, long? CardId, string Mobile, string CardNo)
        {
            var tab = await baseBusiness.GetPointDeductionRecordList(mallId, ruleId, begin, end, CardId, Mobile, CardNo);

            #region 直接下载
            try
            {
                using (var stream = ExportUtil.Export(tab))
                {
                    var fileName = string.Format("{1}积分抵扣明细{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"), tab.FirstOrDefault()?.RuleName);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }
    }
}