using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.MP.Models.AccountConfig;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Service;
using Mc.PayCenter.Service.PayAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.MP.Controllers
{
    public class RouteRuleController : BaseController
    {
        private AppAccountService _appService = AppAccountService.Instance;
        private RouteConfigService _service = GlobalAppContext.ServiceProvider.GetRequiredService<RouteConfigService>();
        // GET: RouteRule
        public ActionResult List()
        {
            return View();
        }

        public async Task<ActionResult> Add()
        {
            var appList = await _appService.GetAll();
            ViewBag.AppList = appList;
            var rule=new AccountRouteRule();
            return View(rule);
        }
        /// <summary>
        /// 数据
        /// </summary>
        /// <param name="jsFunc">方法</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据多少</param>
        /// <returns></returns>
        public async Task<ActionResult> ListView( string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var tupleItem = await _service.GetPage(pageIndex, pageSize);
            var list = tupleItem.Item1;
            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> Add(RouteAddModel model)
        {
            try
            {
                var app = model.App.Split('\'');
                int appid;
                if (app.Length != 2 || !int.TryParse(app[0], out appid))
                    return Json(new { Code = 0, Message = "请选择应用类型" });
                //参数的ID替换掉_字符并全部转为小写
                var dic = model.Paramers.ToDictionary(item => item.Id.ToLower(), item => item.Name);
                var user = Identity.CMSUser;
                var route = new AccountRouteRule
                {
                    RuleName = model.Name,
                    AppId = appid,
                    AppName = app[1],
                    CreateTime = DateTime.Now,
                    CreateUserId = user.ID,
                    Creator = user.NickName,
                    ID = model.Id,
                    Paramers = dic,
                    UpdateTime = DateTime.Now,
                    UpdateUserId = user.ID,
                    UpdatorName = user.NickName,
                };
                await _service.AddRoute(route);
                return Json(new { Code = 1, Message = "ok" });
            }
            catch (Exception ex)
            {
                return Json(new { Code =0, Message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult> Remove(long id)
        {
            try
            {
                await _service.Remove(id);
                return Json(new {Code=1,Message="ok"});
            }
            catch (Exception ex)
            {
                return Json(new { Code = 0, Message = ex.Message });
            }
        }
    }
}