using Mc.ClientUser.Auth.CacheClient;
using Mc.Mall.ClientApp.WebSite.Util;
using Microsoft.AspNetCore.Mvc;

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

            return Redirect(WebConfig.SiteDomain_Promotion + Request.GetRawUrl().Substring(1));
            //return View();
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
                return Redirect(WebConfig.SiteDomain_Promotion + MallID + "/Promotion/index?t=1&isNew=true");
                //return RedirectToAction("index", new {t=1,isNew=true });
                //return Redirect("index?t=1&_st_type=activity&isNew=true");
            }
            else if (t == 2)
            {
                return Redirect(WebConfig.SiteDomain_Promotion + MallID + "/Promotion/index?t=2&isNew=true");
                //return RedirectToAction("index", new { t = 2, isNew = true });
                //return Redirect("index?t=2&_st_type=promotion&isNew=true");
            }
            else
            {
                return Redirect(WebConfig.SiteDomain_Promotion + MallID + "/Promotion/index?t=1&isNew=true");
                //return RedirectToAction("index", new { t = 1, isNew = true });
                // return Redirect("index?t=1&_st_type=activity&isNew=true");
            }
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns> 
        public ActionResult List()
        {
            return Redirect(WebConfig.SiteDomain_Promotion + Request.GetRawUrl().Substring(1));
            //return View();
        }

        /// <summary>
        /// 优惠详情
        /// </summary>
        /// <param name="t">1：活动；2：优惠</param>
        /// <returns></returns>
        public ActionResult Detail()
        {
            //if(t==1)
            //{
            //    return View("Activity/detail");
            //}
            return Redirect(WebConfig.SiteDomain_Promotion + Request.GetRawUrl().Substring(1));
            //return View();
        }
    }
}