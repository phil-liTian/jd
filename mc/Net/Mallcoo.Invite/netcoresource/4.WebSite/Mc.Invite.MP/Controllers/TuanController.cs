using Mc.Invite.MP.WebSite.Controllers;
using Mc.Invite.MP.WebSite.Util;
using Mc.Mall.Enum;
using Mc.Tuan.API.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Invite.MP.Controllers
{
    public class SubGoodsLimitActivityResultModel: GoodsLimitActivityResultModel
    {
        public string txtType
        {
            get { return Type.Description(); }
        }
    }
    public class TuanController : BaseController
    {
        // GET: Tuan
        public ActionResult Index()
        {
            return View();
        }
        public async Task<ActionResult> ListView(long mallId, string name,  string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var data = await Tuan.Service.Client.APIClient.GetInstance.GetGoodsLimitChanceActivityList(new Tuan.API.ContractModel.GetGoodsLimitActivityListRequest()
            {
                MallID = mallId,
                Name = name,
                pageIndex = pageIndex,
                paging = true,
                pageSize = pageSize
            });
            if (data == null || data.Code != 1 || data.Data == null || data.Data.ActivityList == null || data.Data.ActivityList.Count <= 0)
            {
                return View(new List<SubGoodsLimitActivityResultModel>());
            }
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)data.Data.Count, jsFunc + "({0})");
            ViewBag.pager = pager;

            return View(data.Data.ActivityList.Select(x => new SubGoodsLimitActivityResultModel()
            {
                CreateTime = x.CreateTime,
                Type = x.Type,
                GoodsNumber = x.GoodsNumber,
                ID = x.ID,
                MallId = x.MallId,
                Name = x.Name,
                TagName = x.TagName,
            }));
        }
    }
}