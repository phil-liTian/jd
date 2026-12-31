using Mc.Custom.Entity.Logs;
using Mc.Custom.MP.Business.Logs;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.MallCardHelper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class LogsController : BaseController
    {
        #region 扫码积分
        [CheckPermission(PermissionList.QRBonusErrorLog)]
        public async Task<ActionResult> QRBonus()
        {
            return View();
        }
        [CheckPermission(PermissionList.QRBonusErrorLog)]
        public async Task<ActionResult> QRBonusListView(long mallId, string jsFunc, int? code, string money, string shopCode, bool codeNotEqual = false, int pageIndex = 1, int pageSize = 10)
        {
            var tuple = await QRBonusErrorLogBusiness.GetListAsync(mallId, code, money, shopCode, codeNotEqual, pageIndex, pageSize);
            if (tuple != null)
            {
                var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");

                ViewBag.DataList = tuple.Item1;
                ViewBag.pager = pager;
            }
            return View();
        }
        #endregion
    }
}