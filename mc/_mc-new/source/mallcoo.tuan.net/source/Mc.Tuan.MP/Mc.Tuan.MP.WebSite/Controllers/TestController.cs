using Mc.Tuan.MP.Business;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Tuan.MP.WebSite.Controllers
{
    public class TestController : Controller
    {


        private static readonly string CardName = "银卡";


        // GET: Test
        public ActionResult Index()
        {
            return View();
        }


        //刷团购限购参数数据
        [HttpGet]
        public async Task<JsonResult> SetLimitParams(int index)
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                var resultCount = await TuanBusiness.SetLimitParams(index);

                return Json(resultCount);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);

            }
        }

        /// <summary>
        /// 根据TuanId更改团购购买须知
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> SetTuanReadMeByTuanId(long tuanId)
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                var resultCount = await TuanBusiness.SetTuanReadMeByTuanId(tuanId);

                return Json(resultCount);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);

            }
        }

        /// <summary>
        /// 根据TuanIdList更改团购购买须知
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> SetTuanReadMeByTuanIdList()
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                var resultCount = await TuanBusiness.SetTuanReadMeByTuanIdList();

                return Json(resultCount);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);

            }
        }

        /// <summary>
        /// 刷云闪付退款单
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> SetYunShanFuRefundOrder()
        {

            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                var resultCount = await OrderBusiness.SetYunShanFuRefundOrder();
                return Json(resultCount);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);

            }
        }

        /// <summary>
        /// 刷云闪付退款单
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> SetYunShanFuRefundOrder2()
        {

            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                var resultCount = await OrderBusiness.SetYunShanFuRefundOrder2();
                return Json(resultCount);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);

            }
        }


        /// <summary>
        /// 根据TuanId获取云闪付异常订单
        /// </summary>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> SetYunShanFuRefundOrderByTuanId(long tuanId)
        {

            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                var resultCount = await OrderBusiness.SetYunShanFuRefundOrderByTuanId(tuanId);
                return Json(resultCount);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);

            }
        }
        /// <summary>
        /// 刷单笔限购数
        /// </summary>
        /// <param name="moblie"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> SetBrushSingleMallTuanBuyLimited(string moblie)
        {

            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                var resultCount = await OrderBusiness.BrushSingleMallTuanBuyLimited(moblie, 11742, 197511);
                return Json(resultCount);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);

            }
        }

        /// <summary>
        /// 刷商场用户限购数
        /// </summary>
        /// <returns></returns>
        /// 
        [HttpGet]
        public async Task<JsonResult> SetBrushMallTuanBuyLimited()
        {

            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                var resultCount = await OrderBusiness.BrushMallTuanBuyLimited(11742, 197511);
                return Json(resultCount);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);

            }
        }


        /// <summary>
        /// 刷云闪付退款单
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> SetYunShanFuRefundOrder3()
        {

            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                var resultCount = await OrderBusiness.SetYunShanFuRefundOrder3();
                return Json(resultCount);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);

            }
        }

        /// <summary>
        /// 根据MallId设置会员卡
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> SetMemberCardMeByMallId(long mallId)
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                var resultCount = await TuanBusiness.SetMemberCardMeByMallId(mallId, CardName.Trim());

                return Json(resultCount);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }


        /// <summary>
        /// 根据MallId设置会员卡
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> SetMemberCardMeByMallIdList()
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                var resultCount = await TuanBusiness.SetMemberCardMeByMallIdList(CardName.Trim());
                return Json(resultCount);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }
    }
}