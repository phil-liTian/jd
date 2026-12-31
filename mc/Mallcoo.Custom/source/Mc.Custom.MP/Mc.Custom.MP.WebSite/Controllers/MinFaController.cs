using Mc.Custom.MP.Business;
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
    /// 民发集团
    /// </summary>
    public class MinFaController : BaseController<MinFaBusiness>
    {
        // GET: MinFa
        public ActionResult MemberSyncRecord()
        {
            return View();
        }

       /// <summary>
       /// 民发
       /// </summary>
       /// <param name="mallid"></param>
       /// <param name="mobile"></param>
       /// <param name="jsFunc"></param>
       /// <param name="pageIndex"></param>
       /// <param name="pageSize"></param>
       /// <returns></returns>
        public async Task<ActionResult> MemberSyncRecordView(long mallid,string mobile, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await baseBusiness.GetMinFaMemberSyncRecordList(mallid, mobile, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item1);
        }
    }
}