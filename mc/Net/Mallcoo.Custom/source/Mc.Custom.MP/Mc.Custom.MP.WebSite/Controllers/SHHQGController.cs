using Mc.Custom.Entity.SHHQG;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Common;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class SHHQGController : BaseController
    {
        // GET: SHHQG
        [CheckPermission(PermissionList.ShhqgVirtualCard)]
        public ActionResult CardList(long mallID = 10008)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        public async Task<ActionResult> CardListDataView(long MallID, string CardNo, string CardCode, string Mobile, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await SHHQGBusiness.GetCardList(MallID, CardNo, Mobile, CardCode, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }

        public async Task<JsonResult> RefreshBalance(long MallID, string CardCode, long UserID)
        {
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = MallID,
                Method = "QueryVirtualCard",
                Args = new List<string> { CardCode }
            })).ConfigureAwait(false);
            if (result.Code == 1)
            {
                var virtualCard = result.Data.ToJsonObject<VirtualCardInfoModel>();
                if (virtualCard != null)
                {
                    SHHQGBusiness.RefreshBalance(MallID, CardCode, UserID, virtualCard.Balance);
                }
                return Json(new { Code = 1, Data = virtualCard });
            }
            return Json(new { Code = 0, Data = new VirtualCardInfoModel() });
        }

        public async Task<ActionResult> ExportCardsDataTable(long MallID, string CardNo, string CardCode, string Mobile, string jsFunc, int pageIndex = 1, int pageSize = 10000)
        {
            #region 直接下载
            try
            {
                var listRet = await SHHQGBusiness.GetCardList(MallID, CardNo, Mobile, CardCode, pageIndex, pageSize);

                using (var stream = new ExportUtil().Export(GetCardDataTable(listRet.Item2)))
                {
                    var fileName = string.Format("储值卡绑卡解绑记录{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }

        public static DataTable GetCardDataTable(List<SHHQGVirtualCards> virtualCards)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("储值卡卡号", typeof(string));
            dt.Columns.Add("初始金额（元）", typeof(string));
            dt.Columns.Add("储值卡金额（元）", typeof(string));
            dt.Columns.Add("到期日期", typeof(string));
            dt.Columns.Add("绑定日志", typeof(string));
            dt.Columns.Add("解绑日志", typeof(string));
            dt.Columns.Add("状态", typeof(string));

            if (virtualCards != null)
            {
                foreach (var cards in virtualCards)
                {
                    DataRow dr = dt.NewRow();
                    dr["会员卡号"] = cards.CardNo;
                    dr["手机号"] = cards.Mobile;
                    dr["储值卡卡号"] = cards.CardCode;
                    dr["初始金额（元）"] = cards.InitialBalance;
                    dr["储值卡金额（元）"] = cards.Balance;
                    dr["到期日期"] = cards.ExpiryDate;
                    dr["绑定日志"] = cards.CreateTime.HasValue ? cards.CreateTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                    dr["解绑日志"] = cards.LastUpdateTime.HasValue ? cards.LastUpdateTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                    dr["状态"] = cards.Status == 0 ? "已绑定" : "已解绑";
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        [CheckPermission(PermissionList.ShhqgVirtualCard)]
        public ActionResult CardLogList(long mallID = 10008, string CardCode = "")
        {
            ViewBag.mallID = mallID;
            ViewBag.cardCode = CardCode;
            return View();
        }

        public async Task<ActionResult> CardLogListDataView(long mallID, string CardCode, string LogType, DateTime? TimeStart, DateTime? TimeEnd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            List<VirtualCardLogsModel> logsModels = new List<VirtualCardLogsModel>();
            List<VirtualCardLogsModel> logsModels2 = new List<VirtualCardLogsModel>();
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = mallID,
                Method = "QueryConsumeLog",
                Args = new List<string> { CardCode, pageIndex.ToString(), pageSize.ToString() }
            })).ConfigureAwait(false);
            var result2 = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = mallID,
                Method = "QueryReturnLog",
                Args = new List<string> { CardCode, pageIndex.ToString(), pageSize.ToString() }
            })).ConfigureAwait(false);
            if (result.Code != 1 && result2.Code != 1)
            {
                return View(new List<VirtualCardLogsModel>());
            }
            logsModels = result.Data.ToJsonObject<List<VirtualCardLogsModel>>();
            logsModels2 = result2.Data.ToJsonObject<List<VirtualCardLogsModel>>();
            logsModels2.ForEach(i => { i.LogType = "1"; });
            logsModels.AddRange(logsModels2);
            logsModels.ForEach(f =>
            {
                f.transDateTime = DateTime.Parse(f.transDate + " " + f.transTime);
            });
            if (!string.IsNullOrWhiteSpace(LogType))
            {
                logsModels = logsModels.Where(s => s.LogType == LogType).ToList();
            }
            if (TimeEnd.HasValue && TimeEnd.HasValue)
            {
                logsModels = logsModels.Where(s => s.transDateTime >= TimeStart && s.transDateTime <= TimeEnd.Value.AddDays(1).AddMinutes(-1)).ToList();
            }
            var pager = new Pager(pageIndex, pageSize, logsModels.Count).GetJumperForAjax(pageIndex, pageSize, logsModels.Count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(logsModels);
        }

        public async Task<ActionResult> ExportCardLogsDataTable(long mallID, string CardCode, string LogType, DateTime? TimeStart, DateTime? TimeEnd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            List<VirtualCardLogsModel> logsModels = new List<VirtualCardLogsModel>();
            List<VirtualCardLogsModel> logsModels2 = new List<VirtualCardLogsModel>();
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = mallID,
                Method = "QueryConsumeLog",
                Args = new List<string> { CardCode, pageIndex.ToString(), pageSize.ToString() }
            })).ConfigureAwait(false);
            var result2 = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = mallID,
                Method = "QueryReturnLog",
                Args = new List<string> { CardCode, pageIndex.ToString(), pageSize.ToString() }
            })).ConfigureAwait(false);
            if (result.Code != 1 && result2.Code != 1)
            {
                return View(new List<VirtualCardLogsModel>());
            }
            logsModels = Newtonsoft.Json.JsonConvert.DeserializeObject<List<VirtualCardLogsModel>>(result.Data);
            logsModels2 = Newtonsoft.Json.JsonConvert.DeserializeObject<List<VirtualCardLogsModel>>(result2.Data);
            logsModels2.ForEach(i => { i.LogType = "1"; });
            logsModels.AddRange(logsModels2);
            logsModels.ForEach(f =>
            {
                f.transDateTime = DateTime.Parse(f.transDate + " " + f.transTime);
            });
            if (!string.IsNullOrWhiteSpace(LogType))
            {
                logsModels = logsModels.Where(s => s.LogType == LogType).ToList();
            }
            if (TimeEnd.HasValue && TimeEnd.HasValue)
            {
                logsModels = logsModels.Where(s => s.transDateTime >= TimeStart.Value && s.transDateTime <= TimeEnd.Value.AddDays(1).AddMonths(-1)).ToList();
            }
            using (var stream = new ExportUtil().Export(GetCardLogsDataTable(logsModels)))
            {
                var fileName = string.Format("储值卡日志记录{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }

        public static DataTable GetCardLogsDataTable(List<VirtualCardLogsModel> virtualCardLogs)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("储值卡卡号", typeof(string));
            dt.Columns.Add("交易金额（元）", typeof(string));
            dt.Columns.Add("交易流水号", typeof(string));
            dt.Columns.Add("交易时间", typeof(string));
            dt.Columns.Add("批次号", typeof(string));
            dt.Columns.Add("凭证号", typeof(string));
            dt.Columns.Add("终端号", typeof(string));
            dt.Columns.Add("商户号", typeof(string));
            dt.Columns.Add("商户名称", typeof(string));
            dt.Columns.Add("日志类型", typeof(string));

            if (virtualCardLogs != null)
            {
                foreach (var logs in virtualCardLogs)
                {
                    DataRow dr = dt.NewRow();
                    dr["储值卡卡号"] = logs.cardCode;
                    dr["交易金额（元）"] = logs.amount;
                    dr["交易流水号"] = logs.transNumCenter;
                    dr["交易时间"] = logs.transDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["批次号"] = logs.batchNo;
                    dr["凭证号"] = logs.transNoPos;
                    dr["终端号"] = logs.terminalCode;
                    dr["商户号"] = logs.merchantCode;
                    dr["商户名称"] = logs.cName;
                    dr["日志类型"] = logs.LogType == "0" ? "消费" : "退货";
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }
    }
}