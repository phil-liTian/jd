using Mc.Custom.Entity.BFC;
using Mc.Custom.MP.Business;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class BCCustomMenberRightsController : BaseController<BFCCustombusiness>
    {
        // GET: BCCustomMenberRights
        public ActionResult Index()
        {
            return View();
        }

        public async Task<ActionResult> ListView(long mallid, string title,DateTime? begin,DateTime? end, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var data = await baseBusiness.GetList(mallid, title, begin, end, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(list);
        }
        public async Task<ActionResult> AddOrUpdae(long? MenberReghtId)
        {
            BFCCustomMemberRights result=null;
            if (MenberReghtId.HasValue)
            {
                result= await baseBusiness.Get(MenberReghtId.Value);
            }
            if (result == null)
            {
                result = new BFCCustomMemberRights();
            }

            var ZhiFuBaoMenberLive = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                ConfigKey = "ZhiFuBaoMenberLevel",
                MallID = 10000
            });
            ViewBag.ZhiFuBaoMenberLive = Newtonsoft.Json.JsonConvert.DeserializeObject<List<KeyValue<string, string>>>(ZhiFuBaoMenberLive.Data.ConfigValue);
            return View(result);
        }
        public async Task<JsonResult> Save(BFCCustomMemberRights entity)
        {
            var result = await baseBusiness.Save(entity);
            return Json(new { success= result.Item1, err=result.Item2 });
        }
        public async Task<JsonResult> changeStatus(long id,int status)
        {
            var result = await baseBusiness.changeStatus(id, status);
            return Json(new { success = result.Item1, err = result.Item2 });
        }

        public async Task<ActionResult> ReceiveDetail(long? MenberReghtId, long mallID)
        {
            var ZhiFuBaoMenberLive = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                ConfigKey = "ZhiFuBaoMenberLevel",
                MallID = 10000
            });
            ViewBag.ZhiFuBaoMenberLive = Newtonsoft.Json.JsonConvert.DeserializeObject<List<KeyValue<string, string>>>(ZhiFuBaoMenberLive.Data.ConfigValue);
            ViewBag.MenberReghtId = MenberReghtId;
            ViewBag.RightsList = (await baseBusiness.GetList(mallID, "", null, null, 1, int.MaxValue)).Item1.Select(x => new KeyValue<string, long>() { Key = x.Title, Value = x.ID });
            return View();
        }
        public async Task<ActionResult> ReceiveListView(long mallid, string CardNo, long? BFCCustomMemberRightId, string ZhiFuBaoLevel, string userName, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var data = await baseBusiness.ReceiveDetail(mallid, CardNo, BFCCustomMemberRightId, ZhiFuBaoLevel, userName, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(list);
        }
    }
}