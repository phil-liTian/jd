using Mc.Custom.MP.Business.zhuoyue;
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
    public class zhuoyueGroupController : BaseController<zhuoyueGroupBusiness>
    {
        // GET: zhuoyueGroup
        public ActionResult Index()
        {
            return View();
        }

        [CheckPermission(Util.PermissionList.ZhuoyueCoupon)]
        public ActionResult BatchCouponIndex()
        {
            return View();
        }

        [CheckPermission(Util.PermissionList.ZhuoyueCoupon)]
        public async Task<ActionResult> ZhuoyueCouponListView(long mallid, string CouponNo, int? status,  string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var data = await baseBusiness.SearchZhuoYueCoupon(mallid, CouponNo, status, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }

        [CheckPermission(Util.PermissionList.ZhuoyueCoupon)]
        public ActionResult SearchZhuoYueCouponLogIndex()
        {
            return View();
        }

        [CheckPermission(Util.PermissionList.ZhuoyueCoupon)]
        public async Task<ActionResult> SearchZhuoYueCouponLog(long mallid, string VoucherID, string VoucherCode, string ReceiptNo,  string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var data = await baseBusiness.SearchZhuoYueCouponLog(mallid, VoucherID, VoucherCode, ReceiptNo, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }

        [CheckPermission(Util.PermissionList.ZhuoyueCoupon)]
        public async Task<ActionResult> ZhuoyueCoupondownload(long mallid, string CouponNo, int? status,int count)
        {
            #region 直接下载
            try
            {
                var tab = await baseBusiness.downloadZhuoYueCoupon(mallid, CouponNo, status, count);
                using (var stream = ExportUtil.Export(tab.Item1))
                {
                    var fileName = string.Format("{1}{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"),(!status.HasValue||status.Value==2)?"券列表":"未使用券列表");
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }
        [HttpPost]
        [CheckPermission(Util.PermissionList.ZhuoyueCoupon)]
        public async Task<JsonResult> CreateZhuoYueCoupon(long mallid, int count)
        {
            var data= await baseBusiness.CreateZhuoYueCoupon(mallid, count); 
            return Json(new { IsSuccess = data.Item1, err = data.Item2 });
        }

        [CheckPermission(Util.PermissionList.ZhuoyueCoupon)]
        public async Task<JsonResult> unLock()
        {
            var data = await baseBusiness.unLock();
            return Json(new { IsSuccess = data.Item1, err = string.IsNullOrEmpty(data.Item2) ? "解锁成功": data.Item2 });
        }
    }
}