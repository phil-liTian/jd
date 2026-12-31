using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 优惠活动
    /// </summary>
    public class PromotionController : BaseController
    {
        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="t"></param>
        /// <returns></returns>
        public ActionResult IndexNew(int t)
        {
            if (t == 1)
            {
                return RedirectToAction("index", new { t = 1, isNew = true });
                //return Redirect("index?t=1&_st_type=activity&isNew=true");
            }
            else if (t == 2)
            {
                return RedirectToAction("index", new { t = 2, isNew = true });
                //return Redirect("index?t=2&_st_type=promotion&isNew=true");
            }
            else
            {
                return RedirectToAction("index", new { t = 1, isNew = true });
                // return Redirect("index?t=1&_st_type=activity&isNew=true");
            }
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        /// 优惠详情
        /// </summary>
        /// <param name="t">1：活动；2：优惠</param>
        /// <returns></returns>
        public ActionResult Detail(string id, string sid)
        {
            long strId = 0;
            if (Int64.TryParse(id, out strId))
            {
                var strpid = Util.AESHelper.Encrypto(id);

                return RedirectToAction("Detail", new { sid = strpid });
            }
            var pid = Util.AESHelper.Decrypto(sid);
            ViewBag.Pid = pid;
            ViewBag.strPid = sid;
            //if(t==1)
            //{
            //    return View("Activity/detail");
            //}
            return View();
        }
        /// <summary>
        /// 领取记录
        /// </summary>
        /// <param name="t">1：活动；2：优惠</param>
        /// <returns></returns>
        public ActionResult PrizeList()
        {
            return View();
        }

    }
}