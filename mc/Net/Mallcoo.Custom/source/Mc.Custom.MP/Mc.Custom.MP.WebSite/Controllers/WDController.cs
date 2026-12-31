using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.Util;
using Senparc.Weixin.MP.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class WDController : BaseController<WDService>
    {
        // GET: WD
        [CheckPermission(Util.PermissionList.WDShopMenber)]
        public async Task<ActionResult> ShopMember(long mallid)
        {
            var shopListRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopListAsync(new Mall.Service.ContractModel.GetShopListRequest
            {
                MallID = mallid,
                Count = int.MaxValue,
                IsGetPromtion = false,
            });
            if (shopListRes.Code == 1 && shopListRes.Data != null)
            {
                ViewBag.shopList = shopListRes.Data.Select(x => new KeyValue<long, string>() { Key = x.ShopID, Value = x.ShopName }).ToList();
            }
            return View();
        }
        [CheckPermission(Util.PermissionList.WDShopMenber)]
        public async Task<ActionResult> ShopMenberList(long MallID, string ShopName, string CardNo, string Mobile, string jsFunc, long ShopId = 0, int pageIndex = 1, int pageSize = 10)
        {
            var data = await baseBusiness.ShopMenberList(MallID, ShopId, ShopName, Mobile, CardNo, pageIndex, pageSize);
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(data.Item1);
        }

        /// <summary>
        /// 保存协议
        /// </summary>
        /// <param name="Mallid"></param>
        /// <param name="title"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.WDShopMenber)]
        public async Task<JsonResult> SaveAgreement(long Mallid, string title, string content)
        {
            try
            {
                content = Server.UrlDecode(content);
                var isOk = await baseBusiness.SaveAgreement(Mallid, title, content);
                return Json(new { Success = isOk });
            }
            catch (Exception ex)
            {

                return Json(new { Success = false, Message = ex.Message });
            }
        }

        [CheckPermission(Util.PermissionList.WDShopMenber)]
        public async Task<ActionResult> EditAgreement(long mallid)
        {
            ViewBag.Agreement = await baseBusiness.GetAgreement(mallid);
            return View();

        }
    }
}