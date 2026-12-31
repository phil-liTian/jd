using Mc.Custom.Enum.XC;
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
    /// <summary>
    /// 交易记录
    /// </summary>
    public class TradeRecordController : BaseController
    {
        /// <summary>
        /// 扫码积分记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ScanQrRecord)]
        public ActionResult List(long mallID = 10069)
        {
            ViewBag.mallID = mallID;
            return View();
        }


        public async Task<ActionResult> ListView(long mallID,string CardNo,string Mobile,DateTime? TimeStart, DateTime? TimeEnd, DateTime? CreateStart,
            DateTime? CreateEnd, string TicketNumber,string ShopName,TradeRecordStatus? Status,string TradeNo,
            string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await TradeRecordBusiness.GetRecordList(mallID, CardNo, Mobile,TimeStart,TimeEnd, CreateStart, CreateEnd, TicketNumber,ShopName, pageIndex, pageSize,Status, TradeNo);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }
    }
}