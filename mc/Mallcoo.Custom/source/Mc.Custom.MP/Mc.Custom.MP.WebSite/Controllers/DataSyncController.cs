using Mc.Custom.Enum.DataSync;
using Mc.Custom.MP.Business.DataSync;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class DataSyncController : BaseController<DataSyncService>
    {
        // GET: DataSync
        public ActionResult ProjectData()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> ProjectDataView(long? mallID, long? privateMid, string projectCode, string projectName, DataSyncStatus? offlineSyncStatus, DataSyncStatus? onlineSyncStatus, string jsFunc, int pageIndex, int pageSize)
        {
            var tuple = await baseBusiness.GetProjectDataSyncLogs(mallID, privateMid, projectCode, projectName, offlineSyncStatus, onlineSyncStatus, pageIndex, pageSize);
            var list = tuple.Item1;
            var count = (int)tuple.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(list);
        }

        public ActionResult CommercialData()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> CommercialDataView(long? mallID, string commercialName, string commercialCode, string commercialLevel, DataSyncStatus? offlineSyncStatus, DataSyncStatus? onlineSyncStatus, string jsFunc, int pageIndex, int pageSize)
        {
            var tuple = await baseBusiness.GetCommercialDataSyncLogs(mallID, commercialName, commercialCode, commercialLevel, offlineSyncStatus, onlineSyncStatus, pageIndex, pageSize);
            var list = tuple.Item1;
            var count = (int)tuple.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(list);
        }

        public ActionResult ShopData()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> ShopDataView(long? mallID, string shopName, string shopCode, string commercialName, string commercialCode, string commercialID, string parentCommercialName, string parentCommercialCode, string parentOnlineCommercialID, DataSyncStatus? offlineSyncStatus, DataSyncStatus? onlineSyncStatus, string jsFunc, int pageIndex, int pageSize)
        {
            var tuple = await baseBusiness.GetShopDataSyncLog(mallID, shopName, shopCode, commercialName, commercialCode, commercialID, parentCommercialName, parentCommercialCode, parentOnlineCommercialID, offlineSyncStatus, onlineSyncStatus, pageIndex, pageSize);
            var list = tuple.Item1;
            var count = (int)tuple.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(list);
        }

        public ActionResult GradeChangeDataSync(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> GradeChangeDataSyncView(long mallID, string mobile, string memberId, string beforeGradeID, string afterGradeID, string beforeGradeName, string afterGradeName, DateTime? startTime, DateTime? endTime, DataSyncStatus? syncStatus, string jsFunc, int pageIndex, int pageSize)
        {
            var tuple = await baseBusiness.GetGradeChangeDataSyncLogs(mallID, mobile, memberId, beforeGradeID, afterGradeID, beforeGradeName, afterGradeName, startTime, endTime, syncStatus, pageIndex, pageSize);
            var list = tuple.Item1;
            var count = (int)tuple.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(list);
        }
    }
}