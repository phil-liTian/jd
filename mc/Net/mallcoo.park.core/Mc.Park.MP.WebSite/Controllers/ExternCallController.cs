using Mc.MPUserIdentity.Enum;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.MP.WebSite.Filters;
using Mc.Park.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.MP.WebSite.Controllers
{
    public class ExternCallController : BaseController
    {
        private static ParkExternCallRepo parkExternCallRepo = RepositoryContainer.Resolve<ParkExternCallRepo>();
        /// <summary>
        /// 停车场外部调用日志列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ExternCall)]
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        ///  停车场外部调用日志列表
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="jsFunc"></param>
        /// <param name="keyword"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(ParkPermission.ExternCall)]
        public async Task<ActionResult> ListView(DateTime? startTime, DateTime? endTime, string jsFunc, string method = "", string keyword = "", int pageIndex = 1, int pageSize = 10)
        {
            var parkExternCallList = await parkExternCallRepo.GetList(Identity.MallID, startTime: startTime, endTime: endTime, method: method, keyword: keyword, pageIndex: pageIndex, pageSize: pageSize);
            var count = await parkExternCallRepo.GetCount(Identity.MallID, startTime: startTime, endTime: endTime, method: method, keyword: keyword);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.ParkExternCallList = parkExternCallList;
            ViewBag.pager = pager;

            return View();
        }
    }
}