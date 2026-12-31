using Mc.Custom.Entity.XYTGH;
using Mc.Custom.Enum.XYTGH;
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
    public class XYTGHController : BaseController<XYTGHBusiness>
    {
        // GET: XYTGH
        public ActionResult XiaoJuRightList()
        {
            return View();
        }
        /// <summary>
        /// 获取权益列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="CarNo"></param>
        /// <param name="UseStatus"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> XiaoJuRightListView(long mallid, string CarNo, UseStatus? UseStatus, string jsFunc ,int pageIndex=1, int pageSize=10) {

            var listRet = await baseBusiness.GetXiaoJuRightList(mallid, CarNo, UseStatus, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item1);
        }
        /// <summary>
        /// 更新权益配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task<ActionResult> UpdateRightConfig(XiaoJuRightConfig config) {
            var result = await baseBusiness.UpdateRightConfig(config);
            return Json(new { success = result.Item1, err = result.Item2 });
        }
        /// <summary>
        /// 获取权益配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task<ActionResult> GetRightConfig(long mallid)
        {
            var result = await baseBusiness.GetRightConfig(mallid);
            return Json(new { success = true, data = result });
        }
    }
}