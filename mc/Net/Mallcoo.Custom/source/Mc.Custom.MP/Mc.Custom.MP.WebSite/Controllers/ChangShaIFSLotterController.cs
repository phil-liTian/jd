using Mc.Custom.Entity.ChangShaIFS;
using Mc.Custom.Entity.Coupons;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.Business.CSIFS;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class ChangShaIFSLotterController : BaseController<ChangShaIFSCustomBusiness>
    {
        [CheckPermission(PermissionList.ChangshaIFSLotteryCustomManage)]
        // GET: ChangShaIFSLotter
        public async Task<ActionResult> Index(long mallid)
        {
            ViewBag.LotterList = await baseBusiness.LotterList(mallid);
            return View();
        }

        [CheckPermission(PermissionList.ChangshaIFSLotteryCustomManage)]
        public async Task<ActionResult> ListView(long? mallid, string mobile, string Creater, long? LotterId, string menberName, string menberCard, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (!mallid.HasValue)
            {
                mallid = Identity.MallID;
            }
            var data = await baseBusiness.SearchLottery(mallid.Value, mobile, Creater, LotterId, menberName, menberCard, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }

        [CheckPermission(PermissionList.ChangshaIFSLotteryCustomManage)]
        public async Task<ActionResult> download(long? mallid, string mobile, string Creater, long? LotterId, string menberName, string menberCard)
        {
            if (!mallid.HasValue)
            {
                mallid = Identity.MallID;
            }
            var data = await baseBusiness.SearchLotteryList(mallid.Value, mobile, Creater, LotterId, menberName, menberCard, null, null);
            #region 直接下载
            try
            {
                using (var stream = ExportUtil.Export(data.Item1))
                {
                    var fileName = string.Format("长沙IFS后台赠送抽奖机会{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }

        [CheckPermission(PermissionList.ChangshaIFSLotteryCustomManage)]
        public async Task<JsonResult> GetMenberInfo(long mallid, string mobile)
        {
            var result = await baseBusiness.GetMenberInfo(mallid, mobile);
            if (result.Item1 != null)
            {
                return Json(new { success = true, data = result.Item1 });
            }
            else
            {
                return Json(new { success = false, msg = result.Item2 });
            }
        }
        [CheckPermission(PermissionList.ChangshaIFSLotteryCustomManage)]
        public async Task<JsonResult> SaveData(LotteryCustomManage entity)
        {
            var result = await baseBusiness.SaveLotteryCustomDefaultManage(entity);
            return Json(new { success = result.Item1, msg = result.Item2 });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CSIFSBonusRuleList)]
        public ActionResult BonusRuleList(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        [CheckPermission(PermissionList.CSIFSBonusRuleList)]
        public async Task<ActionResult> BonusRuleListView(long mallID, string ruleTitle, string shopName, string jsFunc, int pageindex, int pagesize)
        {
            var listRet = await CSIFSService.GetIFSShopBonusRules(mallID, ruleTitle, shopName, pageindex, pagesize);
            var pager = new Pager().GetJumperForAjax(pageindex, pagesize, (int)listRet.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item1);
        }

        [CheckPermission(PermissionList.CSIFSCreateBonusRule)]
        public ActionResult CreateBonusRule(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        [HttpPost]//ChangShaIFSLotter
        public async Task<JsonResult> CreateBonusRule(IFSShopConsumeBonusRule rule)
        {
            try
            {
                if (rule == null)
                {
                    return Json(new { Code = 0, Meg = "数据异常" });
                }
                var has = await CSIFSService.HasShopBonusRule(rule);
                if (has.Item1)
                {
                    return Json(new { Code = 0, Meg = has.Item2 });
                }
                if (rule.ID == 0)
                {
                    rule.MallName = Identity.MallName;
                    rule.Creator = Identity.CMSUser.Name;
                    rule.CreatorID = Identity.CMSUser.ID;
                    rule.Updator = Identity.CMSUser.Name;
                    rule.UpdatorID = Identity.CMSUser.ID;
                    await CSIFSService.CreateIFSShopBonusRule(rule);
                    return Json(new { Code = 1, Meg = "操作成功" });
                }
                else
                {
                    var consumeBonusRule = await CSIFSService.GetIFSShopBonusRule(rule.ID);
                    if (consumeBonusRule == null)
                    {
                        return Json(new { Code = 0, Meg = "修改的数据不存在" });
                    }
                    consumeBonusRule.UpdateTime = DateTime.Now;
                    consumeBonusRule.Updator = Identity.CMSUser.Name;
                    consumeBonusRule.UpdatorID = Identity.CMSUser.ID;
                    consumeBonusRule.RuleTitle = rule.RuleTitle;
                    consumeBonusRule.AmountThreshold = rule.AmountThreshold;
                    consumeBonusRule.AmountUpperLimit = rule.AmountUpperLimit;
                    consumeBonusRule.BonusMagnification = rule.BonusMagnification;
                    consumeBonusRule.BonusUpperLimit = rule.BonusUpperLimit;
                    consumeBonusRule.StartTime = rule.StartTime;
                    consumeBonusRule.EndTime = rule.EndTime;
                    consumeBonusRule.Frequency = rule.Frequency;
                    consumeBonusRule.Shops = rule.Shops;
                    await CSIFSService.UpdateIFSShopBonusRule(consumeBonusRule);
                    return Json(new { Code = 1, Meg = "操作成功" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Meg = ex.Message });
            }
        }

        [CheckPermission(PermissionList.CSIFSUpdateBonusRule)]
        [HttpPost]
        public async Task<JsonResult> FreezedShopBonusRule(long Id)
        {
            try
            {
                await CSIFSService.FreezedShopBonusRule(Id, Identity.CMSUser.ID, Identity.CMSUser.Name);
                return Json(new { Code = 1, Meg = "操作成功" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Meg = ex.Message });
            }
        }

        [CheckPermission(PermissionList.CSIFSUpdateBonusRule)]
        [HttpPost]
        public async Task<JsonResult> DeleteShopBonusRule(long Id)
        {
            try
            {
                await CSIFSService.DeleteStatusShopBonusRule(Id, Identity.CMSUser.ID, Identity.CMSUser.Name);
                return Json(new { Code = 1, Meg = "操作成功" });

            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Meg = ex.Message });
            }
        }

        [CheckPermission(PermissionList.CSIFSUpdateBonusRule)]
        [HttpPost]
        public async Task<JsonResult> NormalShopBonusRule(long Id)
        {
            try
            {
                var bonusRule = await CSIFSService.GetIFSShopBonusRule(Id);
                if (bonusRule == null)
                {
                    return Json(new { Code = 0, Meg = "修改的数据不存在" });
                }
                var tuple = await CSIFSService.HasShopBonusRule(bonusRule);
                if (tuple.Item1)
                {
                    return Json(new { Code = 0, Meg = tuple.Item2 });
                }
                await CSIFSService.NormalShopBonusRule(Id, Identity.CMSUser.ID, Identity.CMSUser.Name);
                return Json(new { Code = 1, Meg = "操作成功" });

            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Meg = ex.Message });
            }
        }

        [CheckPermission(PermissionList.CSIFSUpdateBonusRule)]
        public async Task<ActionResult> UpdateBonusRule(long mallID, long Id)
        {
            ViewBag.mallID = mallID;
            var rule = await CSIFSService.GetIFSShopBonusRule(Id);
            return View(rule);
        }

        [CheckPermission(PermissionList.CSIFSBonusRecordList)]
        public ActionResult BonusRecordList(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        [CheckPermission(PermissionList.CSIFSBonusRecordList)]
        [HttpPost]
        public async Task<ActionResult> BonusRecordListView(long mallID, string userID, string cardNo, string shopName, string ruleTitle, DateTime? StartTime, DateTime? EndTime, string GiveBonus, bool? Result, string jsFunc, int pageindex, int pagesize)
        {
            var listRet = await CSIFSService.GetIFSUserGiveBonusRecords(mallID, userID, cardNo, shopName, ruleTitle, StartTime, EndTime, GiveBonus, Result, pageindex, pagesize);
            var pager = new Pager().GetJumperForAjax(pageindex, pagesize, (int)listRet.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item1);
        }

        public async Task<ActionResult> Export(long mallID, string userID, string cardNo, string shopName, string ruleTitle, DateTime? StartTime, DateTime? EndTime, string GiveBonus, bool? Result)
        {
            try
            {
                var listRet = await CSIFSService.GetIFSUserGiveBonusRecords(mallID, userID, cardNo, shopName, ruleTitle, StartTime, EndTime, GiveBonus, Result);

                using (var stream = new ExportUtil().Export(GetIFSUserGiveBonusRecordDataTable(listRet.Item1)))
                {
                    var fileName = string.Format("活动积分赠送记录_{0}_{1}.xlsx", DateTime.Now.ToString("yyyyMMddHHmmss"), mallID);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }

        }

        public static DataTable GetIFSUserGiveBonusRecordDataTable(List<IFSUserGiveBonusRecord> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("用户ID", typeof(string));
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("商家名称", typeof(string));
            dt.Columns.Add("消费金额", typeof(string));
            dt.Columns.Add("积分", typeof(string));
            dt.Columns.Add("交易时间", typeof(string));
            dt.Columns.Add("规则名称", typeof(string));
            dt.Columns.Add("赠送积分", typeof(string));
            dt.Columns.Add("赠送时间", typeof(string));
            dt.Columns.Add("赠送结果", typeof(string));

            if (list != null)
            {
                foreach (var exchange in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["用户ID"] = exchange.UserID;
                    dr["会员卡号"] = exchange.CardNo;
                    dr["手机号"] = exchange.Mobile;
                    dr["商家名称"] = exchange.ShopName;
                    dr["消费金额"] = exchange.Amount;
                    dr["积分"] = exchange.Bonus;
                    dr["交易时间"] = exchange.TradeTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["规则名称"] = exchange.RuleTitle;
                    dr["赠送积分"] = exchange.GiveBonus;
                    dr["赠送时间"] = exchange.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["赠送结果"] = exchange.Result + " " + exchange.ErrMsg;
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }
    }
}