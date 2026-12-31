using Mc.Tuan.MP.Business;
using Microsoft.AspNetCore.Mvc;
using System.Configuration;

namespace Mc.Tuan.MP.WebSite.Controllers
{
    public class TestBrushController : Controller
    {
        // GET: TestBrush
        public ActionResult Index()
        {
            return View();
        }



        //刷商场推送时间
        [HttpGet]
        public async Task<JsonResult> SetMallPushMins()
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                var resultCount = await TuanBusiness.SetMallPushMins();

                return Json(resultCount);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        //刷团购方图
        [HttpGet]
        public async Task<JsonResult> SetImageShowType()
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                var resultCount = await TuanBusiness.SetImageShowType();

                return Json(resultCount);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }


        /// <summary>
        /// 刷团购是否支持分享
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> SetTuanShareData(int index)
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                var resultCount = await TuanBusiness.SetTuanShareData(index);

                return Json(resultCount);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }
    }
}