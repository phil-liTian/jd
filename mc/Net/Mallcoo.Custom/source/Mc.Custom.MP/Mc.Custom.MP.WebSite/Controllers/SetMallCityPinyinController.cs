using Mc.Custom.Entity.XC;
using Mc.Custom.MP.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class SetMallCityPinyinController : BaseController<SetMallCityPinyinBusiness>
    {
        // GET: SetMallCityPinyin
        public async Task<ActionResult> Index()
        {
            ViewBag.Groups = await baseBusiness.LoadMallsAndGroup();
            return View();
        }
        public async Task<ActionResult> Load(long? groupId, long? Loadmallid)
        {
            var result = await baseBusiness.Load(groupId, Loadmallid);
            return Json(new { success = result.Item1, msg = result.Item2 });
        }

        public async Task<ActionResult> ListView(long? groupId, long? Searchmallid, string MallName,int status,string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var data = await baseBusiness.LoadGroupMall(groupId, Searchmallid, MallName, status, pageIndex,pageSize);
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(data.Item1);
        }

        public async Task<JsonResult> SaveList(List<CustomMallPinYin> list)
        {
            var result = await baseBusiness.SaveBatch(list);
            return Json(new { success = result.Item1, msg = result.Item2 });
        }
        public async Task<JsonResult> BatchChangeStatus(List<long> Ids, int status)
        {
            var result = await baseBusiness.BatchChangeStatus(Ids, status);
            return Json(new { success = result.Item1, msg = result.Item2 });
        }
    }
}