using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ShoppingMall.Open.Business;
using ShoppingMall.OpenService.Repository;
using ShoppingMall.Repository;

namespace ShoppingMall.Open.Service.HostWeb.Controllers
{

    [Route("[controller]/[action]")]
    public class ExpressController : BaseController
    {
        //private ExpressLogRepository rep = new ExpressLogRepository();
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ExpressController(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        ExpressLogRepository rep
        {
            get { return RepositoryContainer.Resolve<ExpressLogRepository>(); }
        }

        //
        // GET: /Expres/
        [HttpPost]
        [HttpGet]
        public IActionResult Index()
        {
            try
            {
                //long orderId = Convert.ToInt64(this.Request.Params.Get("orderId"));
                long orderId = Convert.ToInt64(Request.Query["orderId"]);
                if (orderId <= 0)
                {
                    throw new Exception("订单编号异常不存在");
                }
                //var s = "{\"status\":\"shutdown\",\"billstatus\":\"check\",\"message\":\"\",\"lastResult\":{\"message\":\"ok\",\"nu\":\"200093247451\",\"ischeck\":\"1\",\"condition\":\"F00\",\"com\":\"yuantong\",\"status\":\"200\",\"state\":\"3\",\"data\":[{\"time\":\"2015-04-15 09:09:56\",\"ftime\":\"2015-04-15 09:09:56\",\"context\":\"客户 签收人 : 张 已签收\"},{\"time\":\"2015-04-15 09:03:00\",\"ftime\":\"2015-04-15 09:03:00\",\"context\":\"山东省潍坊市潍城区十笏园分部公司(点击查询电话)派件人 : 邹辉 派件中 派件员电话\"},{\"time\":\"2015-04-14 09:09:16\",\"ftime\":\"2015-04-14 09:09:16\",\"context\":\"山东省潍坊市潍城区十笏园分部公司 失败签收录入 于明鑫\"},{\"time\":\"2015-04-14 09:03:59\",\"ftime\":\"2015-04-14 09:03:59\",\"context\":\"山东省潍坊市潍城区十笏园分部公司(点击查询电话)派件人 : 邹辉 派件中 派件员电话\"},{\"time\":\"2015-04-14 07:15:57\",\"ftime\":\"2015-04-14 07:15:57\",\"context\":\"山东省潍坊市潍城区十笏园分部公司 已收入\"},{\"time\":\"2015-04-14 05:50:25\",\"ftime\":\"2015-04-14 05:50:25\",\"context\":\"山东省潍坊市公司 已发出\"},{\"time\":\"2015-04-14 04:07:09\",\"ftime\":\"2015-04-14 04:07:09\",\"context\":\"潍坊转运中心 已发出\"},{\"time\":\"2015-04-13 21:16:52\",\"ftime\":\"2015-04-13 21:16:52\",\"context\":\"潍坊转运中心 已收入\"},{\"time\":\"2015-04-12 17:33:15\",\"ftime\":\"2015-04-12 17:33:15\",\"context\":\"浙江省金华市义乌市公司 已发出\"},{\"time\":\"2015-04-11 20:59:37\",\"ftime\":\"2015-04-11 20:59:37\",\"context\":\"浙江省金华市义乌市公司 已收入\"},{\"time\":\"2015-04-11 19:32:53\",\"ftime\":\"2015-04-11 19:32:53\",\"context\":\"浙江省金华市义乌市凌云公司 已发出\"},{\"time\":\"2015-04-11 19:30:06\",\"ftime\":\"2015-04-11 19:30:06\",\"context\":\"浙江省金华市义乌市凌云公司 已打包\"},{\"time\":\"2015-04-11 17:58:41\",\"ftime\":\"2015-04-11 17:58:41\",\"context\":\"浙江省金华市义乌市凌云公司(点击查询电话) 已揽收\"}]}}";

                var request = JsonConvert.DeserializeObject<Kuaidi100Request>(Request.Form["param"]);
                Log(request);
                request.OrderId = orderId;
                new ExpressBusiness().ProcessKuaidi100(request);
                return new JsonResult(new Kuaidi100Response()
                {
                    message = "成功",
                    result = true,
                    returnCode = "200"
                });
            }
            catch (Exception ex)
            {
                var model = new Kuaidi100Response()
                {
                    message = ex.Message,
                    result = false,
                    returnCode = "500"
                };
                Log(ex);
                return new JsonResult(model);
            }
        }

        [HttpPost]
        [HttpGet]
        public ActionResult Old()
        {
            try
            {
                //var s = "{\"status\":\"shutdown\",\"billstatus\":\"check\",\"message\":\"\",\"lastResult\":{\"message\":\"ok\",\"nu\":\"200093247451\",\"ischeck\":\"1\",\"condition\":\"F00\",\"com\":\"yuantong\",\"status\":\"200\",\"state\":\"3\",\"data\":[{\"time\":\"2015-04-15 09:09:56\",\"ftime\":\"2015-04-15 09:09:56\",\"context\":\"客户 签收人 : 张 已签收\"},{\"time\":\"2015-04-15 09:03:00\",\"ftime\":\"2015-04-15 09:03:00\",\"context\":\"山东省潍坊市潍城区十笏园分部公司(点击查询电话)派件人 : 邹辉 派件中 派件员电话\"},{\"time\":\"2015-04-14 09:09:16\",\"ftime\":\"2015-04-14 09:09:16\",\"context\":\"山东省潍坊市潍城区十笏园分部公司 失败签收录入 于明鑫\"},{\"time\":\"2015-04-14 09:03:59\",\"ftime\":\"2015-04-14 09:03:59\",\"context\":\"山东省潍坊市潍城区十笏园分部公司(点击查询电话)派件人 : 邹辉 派件中 派件员电话\"},{\"time\":\"2015-04-14 07:15:57\",\"ftime\":\"2015-04-14 07:15:57\",\"context\":\"山东省潍坊市潍城区十笏园分部公司 已收入\"},{\"time\":\"2015-04-14 05:50:25\",\"ftime\":\"2015-04-14 05:50:25\",\"context\":\"山东省潍坊市公司 已发出\"},{\"time\":\"2015-04-14 04:07:09\",\"ftime\":\"2015-04-14 04:07:09\",\"context\":\"潍坊转运中心 已发出\"},{\"time\":\"2015-04-13 21:16:52\",\"ftime\":\"2015-04-13 21:16:52\",\"context\":\"潍坊转运中心 已收入\"},{\"time\":\"2015-04-12 17:33:15\",\"ftime\":\"2015-04-12 17:33:15\",\"context\":\"浙江省金华市义乌市公司 已发出\"},{\"time\":\"2015-04-11 20:59:37\",\"ftime\":\"2015-04-11 20:59:37\",\"context\":\"浙江省金华市义乌市公司 已收入\"},{\"time\":\"2015-04-11 19:32:53\",\"ftime\":\"2015-04-11 19:32:53\",\"context\":\"浙江省金华市义乌市凌云公司 已发出\"},{\"time\":\"2015-04-11 19:30:06\",\"ftime\":\"2015-04-11 19:30:06\",\"context\":\"浙江省金华市义乌市凌云公司 已打包\"},{\"time\":\"2015-04-11 17:58:41\",\"ftime\":\"2015-04-11 17:58:41\",\"context\":\"浙江省金华市义乌市凌云公司(点击查询电话) 已揽收\"}]}}";

                //var request = JsonConvert.DeserializeObject<Kuaidi100Request>(s);
                var request = JsonConvert.DeserializeObject<Kuaidi100Request>(Request.Form["param"]);
                Log(request);
                new ExpressBusiness().ProcessKuaidiOld100(request);
                return new JsonResult(new Kuaidi100Response()
                {
                    message = "成功",
                    result = true,
                    returnCode = "200"
                });
            }
            catch (Exception ex)
            {
                var model = new Kuaidi100Response()
                {
                    message = ex.Message,
                    result = false,
                    returnCode = "500"
                };
                Log(ex);
                return new JsonResult(model);
            }
        }

        private void Log(Kuaidi100Request request)
        {
            try
            {
                rep.Insert(new Entity.Other.ExpressLog()
                {
                    CreateTime = DateTime.Now,
                    Url = Request.GetDisplayUrl(),
                    Content = Request.Form["param"],
                });
            }
            catch (Exception)
            {

            }
        }


        private void Log(Exception ex)
        {
            try
            {
                rep.Insert(new Entity.Other.ExpressLog()
                {
                    CreateTime = DateTime.Now,
                    Url = Request.GetDisplayUrl(),
                    Message = ex.Message,
                    Content = Request.Form["param"],
                });
            }
            catch (Exception ex_insert)
            {

            }
        }

        [HttpPost]
        [HttpGet]
        public ActionResult Test()
        {
            try
            {
                rep.Insert(new Entity.Other.ExpressLog()
                {
                    CreateTime = DateTime.Now,
                    Url = Request.GetDisplayUrl(),
                    Message = "",
                    Content = "Test",
                });
                return Content("OK");
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
            }
        }

        [HttpPost]
        [HttpGet]
        public ActionResult AddOld(string expressno, string expresscode)
        {
            try
            {
                var s = "{\"status\":\"shutdown\",\"billstatus\":\"check\",\"message\":\"\",\"lastResult\":{\"message\":\"ok\",\"nu\":\"" + expressno + "\",\"ischeck\":\"1\",\"condition\":\"F00\",\"com\":\"" + expresscode + "\",\"status\":\"200\",\"state\":\"3\",\"data\":[{\"time\":\"2015-04-15 09:09:56\",\"ftime\":\"2015-04-15 09:09:56\",\"context\":\"客户 签收人 : 张 已签收\"},{\"time\":\"2015-04-15 09:03:00\",\"ftime\":\"2015-04-15 09:03:00\",\"context\":\"山东省潍坊市潍城区十笏园分部公司(点击查询电话)派件人 : 邹辉 派件中 派件员电话\"},{\"time\":\"2015-04-14 09:09:16\",\"ftime\":\"2015-04-14 09:09:16\",\"context\":\"山东省潍坊市潍城区十笏园分部公司 失败签收录入 于明鑫\"},{\"time\":\"2015-04-14 09:03:59\",\"ftime\":\"2015-04-14 09:03:59\",\"context\":\"山东省潍坊市潍城区十笏园分部公司(点击查询电话)派件人 : 邹辉 派件中 派件员电话\"},{\"time\":\"2015-04-14 07:15:57\",\"ftime\":\"2015-04-14 07:15:57\",\"context\":\"山东省潍坊市潍城区十笏园分部公司 已收入\"},{\"time\":\"2015-04-14 05:50:25\",\"ftime\":\"2015-04-14 05:50:25\",\"context\":\"山东省潍坊市公司 已发出\"},{\"time\":\"2015-04-14 04:07:09\",\"ftime\":\"2015-04-14 04:07:09\",\"context\":\"潍坊转运中心 已发出\"},{\"time\":\"2015-04-13 21:16:52\",\"ftime\":\"2015-04-13 21:16:52\",\"context\":\"潍坊转运中心 已收入\"},{\"time\":\"2015-04-12 17:33:15\",\"ftime\":\"2015-04-12 17:33:15\",\"context\":\"浙江省金华市义乌市公司 已发出\"},{\"time\":\"2015-04-11 20:59:37\",\"ftime\":\"2015-04-11 20:59:37\",\"context\":\"浙江省金华市义乌市公司 已收入\"},{\"time\":\"2015-04-11 19:32:53\",\"ftime\":\"2015-04-11 19:32:53\",\"context\":\"浙江省金华市义乌市凌云公司 已发出\"},{\"time\":\"2015-04-11 19:30:06\",\"ftime\":\"2015-04-11 19:30:06\",\"context\":\"浙江省金华市义乌市凌云公司 已打包\"},{\"time\":\"2015-04-11 17:58:41\",\"ftime\":\"2015-04-11 17:58:41\",\"context\":\"浙江省金华市义乌市凌云公司(点击查询电话) 已揽收\"}]}}";
                var request = JsonConvert.DeserializeObject<Kuaidi100Request>(s);
                Log(request);
                new ExpressBusiness().ProcessKuaidiOld100(request);
                return Content("ok");
            }
            catch (Exception ex)
            {
                Log(ex);
                return Content("fail");
            }
        }
    }
}