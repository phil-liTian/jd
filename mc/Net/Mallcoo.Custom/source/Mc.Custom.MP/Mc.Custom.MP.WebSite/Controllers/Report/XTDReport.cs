using Mc.Custom.BIAPIClient.ContractModel;
using Mc.Custom.Code;
using Mc.Custom.Entity.CustomReport;
using Mc.Custom.Entity.MallStatistics;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.Business.CustomReport;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Models.Report;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Service.ContractModel;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public partial class ReportController : BaseController
    {

        protected override async Task<IEnumerable<MallInfoSimpleModel>> GetGroupMallList(long groupId, bool isFilterIdentity = true, IEnumerable<long> mallIds = null)
        {
#if DEBUG
            var result = new List<MallInfoSimpleModel>()
            {
                new MallInfoSimpleModel(){ MallID = 10743,MallName = "虹桥天地"},
                new MallInfoSimpleModel(){ MallID = 10764,MallName = "上海新天地"},
                new MallInfoSimpleModel(){ MallID = 10775,MallName = "瑞虹天地"},
            };
            if (mallIds != null)
            {
                return result.Where(o => mallIds.Contains(o.MallID));
            }
            return result;
#endif
            return await base.GetGroupMallList(groupId, isFilterIdentity);
        }

        [CheckPermission(PermissionList.XTDPointClearStatistics)]
        public async Task<ActionResult> XTDPointClearStatistics()
        {
            var mallList = await GetGroupMallList(736);
            ViewBag.MallList = mallList;
            return View();
        }
        [CheckPermission(PermissionList.XTDPointClearStatistics)]
        private async Task<List<NewWorldBonusStat>> XTDPointClearStatisticsReport(string time, int type, string mallIds)
        {
            if (string.IsNullOrWhiteSpace(time))
            {
                time = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
            }
            var mallList = await GetGroupMallList(736, mallIds: mallIds.ConvertToList<long>());
            var mallNames = mallList.Select(o => o.MallName);
            return await XTDReportBusiness.GetList(mallNames, time, type);
        }
        #region 存量积分统计（半月度）

        [CheckPermission(PermissionList.XTDPointClearStatistics)]
        public async Task<ActionResult> XTDPointClearStatisticsAExport(string time, string mallIds)
        {

            try
            {
                if (string.IsNullOrWhiteSpace(time))
                {
                    var now = DateTime.Now;
                    if (now.Day < 16)
                    {
                        now = now.AddMonths(-1);
                    }
                    time = now.ToString("yyyy-MM-15");
                }

                var datas = await XTDPointClearStatisticsReport(time, 1, mallIds);

                var reportDatas = JsonConvert.DeserializeObject<List<XTDPointClearStatisticsA>>(JsonConvert.SerializeObject(datas));

                using (var memoryStream = ExportUtil.Export3(reportDatas))
                {
                    var fileName = string.Format("存量积分统计（半月度） {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    code = "error",
                    message = "无数据",
                    ex = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
        [CheckPermission(PermissionList.XTDPointClearStatistics)]
        public async Task<ActionResult> XTDPointClearStatisticsADetail(string time, string mallIds)
        {
            if (string.IsNullOrWhiteSpace(time))
            {
                var now = DateTime.Now;
                if (now.Day < 16)
                {
                    now = now.AddMonths(-1);
                }
                time = now.ToString("yyyy-MM-15");
            }
            var datas = await XTDPointClearStatisticsReport(time, 1, mallIds);
            var reportDatas = JsonConvert.DeserializeObject<List<XTDPointClearStatisticsA>>(JsonConvert.SerializeObject(datas));
            return View(reportDatas);
        }

        #endregion

        #region 剩余待清零积分统计（半月度）

        [CheckPermission(PermissionList.XTDPointClearStatistics)]
        public async Task<ActionResult> XTDPointClearStatisticsBExport(string time, string mallIds)
        {

            try
            {
                if (string.IsNullOrWhiteSpace(time))
                {
                    var now = DateTime.Now;
                    if (now.Day < 16)
                    {
                        now = now.AddMonths(-1);
                    }
                    time = now.ToString("yyyy-MM-15");
                }

                var datas = await XTDPointClearStatisticsReport(time, 2, mallIds);

                var reportDatas = JsonConvert.DeserializeObject<List<XTDPointClearStatisticsB>>(JsonConvert.SerializeObject(datas));

                using (var memoryStream = ExportUtil.Export3(reportDatas))
                {
                    var fileName = string.Format("剩余待清零积分统计（半月度） {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    code = "error",
                    message = "无数据",
                    ex = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
        [CheckPermission(PermissionList.XTDPointClearStatistics)]
        public async Task<ActionResult> XTDPointClearStatisticsBDetail(string time, string mallIds)
        {
            if (string.IsNullOrWhiteSpace(time))
            {
                var now = DateTime.Now;
                if (now.Day < 16)
                {
                    now = now.AddMonths(-1);
                }
                time = now.ToString("yyyy-MM-15");
            }

            var datas = await XTDPointClearStatisticsReport(time, 2, mallIds);
            var reportDatas = JsonConvert.DeserializeObject<List<XTDPointClearStatisticsB>>(JsonConvert.SerializeObject(datas));
            return View(reportDatas);
        }
        #endregion

        #region 卡级情况现状统计（日度）

        [CheckPermission(PermissionList.XTDPointClearStatistics)]
        public async Task<ActionResult> XTDPointClearStatisticsCExport(string time, string mallIds)
        {
#if DEBUG
            time = "2020-10-14";
#endif
            try
            {
                var datas = await XTDPointClearStatisticsReport(time, 3, mallIds);

                var reportDatas = JsonConvert.DeserializeObject<List<XTDPointClearStatisticsC>>(JsonConvert.SerializeObject(datas));

                using (var memoryStream = ExportUtil.Export3(reportDatas))
                {
                    var fileName = string.Format("卡级情况现状统计（日度） {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    code = "error",
                    message = "无数据",
                    ex = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
        [CheckPermission(PermissionList.XTDPointClearStatistics)]
        public async Task<ActionResult> XTDPointClearStatisticsCDetail(string time, string mallIds)
        {
            var datas = await XTDPointClearStatisticsReport(time, 3, mallIds);
            var reportDatas = JsonConvert.DeserializeObject<List<XTDPointClearStatisticsC>>(JsonConvert.SerializeObject(datas));
            return View(reportDatas);
        }

        #endregion
    }
}