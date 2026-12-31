using Mc.Custom.Entity.ZhongDaGuoJi;
using Mc.Custom.MP.Business.ZhongDaGuoJi;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class ZhongDaGuoJiController : BaseController<ZhongDaGuoJiBusiness>
    {
        // GET: ZhongDaGuoJi
        [CheckPermission(PermissionList.ZDGJCouponExchange)]
        public ActionResult CouponExchange(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        public async Task<ActionResult> CouponExchangeView(long mallID, string Mobile, string CardNo, DateTime? ExchangeTimeStart, DateTime? ExchangeTimeEnd, string ExchangeResult, string jsFunc, int pageindex, int pagesize)
        {
            var listRet = await ZhongDaGuoJiBusiness.GetZDGJCouponExchangeist(mallID, Mobile, CardNo, ExchangeTimeStart, ExchangeTimeEnd, ExchangeResult, pageindex, pagesize);
            var pager = new Pager().GetJumperForAjax(pageindex, pagesize, (int)listRet.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item1);
        }

        public async Task<ActionResult> Export(long mallID, string Mobile, string CardNo, string RefID, double? Bonus, DateTime? ExchangeTimeStart, DateTime? ExchangeTimeEnd, string ExchangeResult)
        {
            try
            {
                var listRet = await ZhongDaGuoJiBusiness.GetZDGJCouponExchangeist(mallID, Mobile, CardNo, ExchangeTimeStart, ExchangeTimeEnd, ExchangeResult);

                using (var stream = new ExportUtil().Export(GetouponExchangeDataTable(listRet.Item1)))
                {
                    var fileName = string.Format("券兑换记录{0}.xlsx", DateTime.Now.ToString("yyyyMMddHHmmss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }

        }

        public static DataTable GetouponExchangeDataTable(List<ZDGJCouponExchange> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("第三方编号", typeof(string));
            dt.Columns.Add("消耗积分", typeof(string));
            dt.Columns.Add("兑换时间", typeof(string));
            dt.Columns.Add("兑换结果", typeof(string));
            dt.Columns.Add("异常信息", typeof(string));

            if (list != null)
            {
                foreach (var exchange in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["手机号"] = exchange.Mobile;
                    dr["会员卡号"] = exchange.CardNo;
                    dr["第三方编号"] = exchange.RefID;
                    dr["消耗积分"] = exchange.Bonus.ToString();
                    dr["兑换时间"] = exchange.ExchangeTime.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["兑换结果"] = exchange.ExchangeResult ? "成功" : "失败";
                    dr["异常信息"] = exchange.ExchangeResult;
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        [CheckPermission(PermissionList.ZDGJCouponExchangeRule)]
        public async Task<ActionResult> CouponExchangeRule(long mallID)
        {
            ViewBag.mallID = mallID;
            var couponExchangeRule = await ZhongDaGuoJiBusiness.GetCouponExchangeRuleByMallID(mallID);
            return View(couponExchangeRule);
        }

        [HttpPost]
        public async Task<JsonResult> AddCouponExchangeRule(ZDGJCouponExchangeRule rule)
        {
            try
            {
                if (rule == null)
                {
                    return Json(new { Code = 0, Meg = "数据异常" });
                }
                if (rule.ID == 0)
                {
                    rule.MallName = Identity.MallName;
                    rule.Creator = Identity.CMSUser.Name;
                    rule.CreatorID = Identity.CMSUser.ID;
                    rule.Updator = Identity.CMSUser.Name;
                    rule.UpdatorID = Identity.CMSUser.ID;
                    await ZhongDaGuoJiBusiness.AddCouponExchangeRule(rule);
                    return Json(new { Code = 1, Meg = "操作成功" });
                }
                else
                {
                    var couponExchangeRule = await ZhongDaGuoJiBusiness.GetCouponExchangeRuleByID(rule.ID);
                    if (couponExchangeRule == null)
                    {
                        return Json(new { Code = 0, Meg = "修改的数据不存在" });
                    }
                    couponExchangeRule.UpdateTime = DateTime.Now;
                    couponExchangeRule.ExchangeRule = rule.ExchangeRule;
                    couponExchangeRule.ExchangeUpperLimit = rule.ExchangeUpperLimit;
                    couponExchangeRule.Updator = Identity.CMSUser.Name;
                    couponExchangeRule.UpdatorID = Identity.CMSUser.ID;
                    await ZhongDaGuoJiBusiness.UpdateCouponExchangeRule(couponExchangeRule);
                    return Json(new { Code = 1, Meg = "操作成功" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Meg = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> DelCouponExchangeRule(ZDGJCouponExchangeRule exchangeRule)
        {
            try
            {
                var couponExchangeRule = await ZhongDaGuoJiBusiness.GetCouponExchangeRuleByID(exchangeRule.ID);
                if (couponExchangeRule == null)
                {
                    return Json(new { Code = 0, Meg = "修改的数据不存在" });
                }
                await ZhongDaGuoJiBusiness.DelCouponExchangeRule(couponExchangeRule);
                return Json(new { Code = 1, Meg = "操作成功" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Meg = ex.Message });
            }
        }
    }
}