using Mc.Custom.Entity.HT;
using Mc.Custom.Enum.HT;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Enum;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class HTangController : BaseController
    {
        // GET: HTang
        [CheckPermission(PermissionList.HTangRecharge)]
        public ActionResult RechargeList(long mallID = 10008)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        public async Task<ActionResult> RechargeListDataView(long MallID, string CardNo, string OrderNo, string Mobile, double? MoneyStart, double? MoneyEnd, DateTime? TimeStart, DateTime? TimeEnd, HTRechargeStatus? Status, int? PayChannel, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await HTangBusiness.GetPayList(MallID, CardNo, OrderNo, Mobile, MoneyStart, MoneyEnd, TimeStart, TimeEnd, Status, PayChannel, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }

        [HttpPost]
        public async Task<ActionResult> OrderLog(long mallId, string orderNo)
        {
            var order = await HTangBusiness.GetPayOrder(mallId, orderNo);
            var result = JsonConvert.SerializeObject(new { success = true, data = order.Logs }, new JsonSerializerSettings()
            {
                DateFormatString = "yyyy-MM-dd HH:mm:ss"
            });
            return Content(result, "application/json", System.Text.Encoding.UTF8);
        }

        public async Task<JsonResult> UpdatePayStatus(long MallID, string OrderNo, HTRechargeStatus Status)
        {
            var order = await HTangBusiness.UpdatePayOrder(MallID, OrderNo, Status);
            if (order == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
            }

            return JsonResult(new { success = true });
        }

        public async Task<ActionResult> ExportDepositPayRecordData(long MallID, string CardNo, string OrderNo, string Mobile, double? MoneyStart, double? MoneyEnd, DateTime? TimeStart, DateTime? TimeEnd, HTRechargeStatus? Status, int? PayChannel, string jsFunc, int pageIndex = 1, int pageSize = 1000000)
        {
            #region 直接下载
            try
            {
                var listRet = await HTangBusiness.GetPayList(MallID, CardNo, OrderNo, Mobile, MoneyStart, MoneyEnd, TimeStart, TimeEnd, Status, PayChannel, pageIndex, pageSize);

                using (var stream = new ExportUtil().Export(GetExchangePayRecordDataTable(listRet.Item2)))
                {
                    var fileName = string.Format("储值卡充值列表{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }

        public static DataTable GetExchangePayRecordDataTable(List<HTRechargeLogs> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("订单编号", typeof(string));
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("充值时间", typeof(string));
            dt.Columns.Add("支付金额（元）", typeof(string));
            //dt.Columns.Add("储值卡余额（元）", typeof(string));
            //dt.Columns.Add("充值方式", typeof(string));
            dt.Columns.Add("支付单号", typeof(string));
            dt.Columns.Add("支付渠道", typeof(string));
            dt.Columns.Add("状态", typeof(string));

            if (list != null)
            {
                foreach (var account in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["订单编号"] = account.OrderNo;
                    dr["会员卡号"] = account.CardNo;
                    dr["手机号"] = account.Mobile;
                    dr["充值时间"] = account.CreateTime.HasValue ? account.CreateTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                    dr["支付金额（元）"] = account.Amount;
                    //dr["储值卡余额（元）"] = account.Balance;
                    dr["支付单号"] = account.PayOrderID;
                    dr["支付渠道"] = account.PayChannel == PayType.NoSelect ? "" : account.PayChannel.Description();
                    dr["状态"] = account.Status.Description();
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

    }
}