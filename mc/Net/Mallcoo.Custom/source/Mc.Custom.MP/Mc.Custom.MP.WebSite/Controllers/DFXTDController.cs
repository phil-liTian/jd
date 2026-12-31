using Mc.Custom.Entity.DFXTD;
using Mc.Custom.Entity.FYZHLS;
using Mc.Custom.MP.Business.FYZHLS;
using Mc.Custom.MP.Repository.CDGHTD;
using Mc.Custom.MP.Repository.DFXTD;
using Mc.Custom.MP.WebSite.Models.Member;
using Mc.Custom.MP.WebSite.Util;
using Mc.MallCardHelper;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// 东方新天地
    /// </summary>
    public class DFXTDController : BaseController
    {
        private static DFXTDShopRepo _DFXTDShopRepo => RepositoryContainer.Resolve<DFXTDShopRepo>();


        public async Task<ActionResult> ShopList(long mallID)
        {
            var shopIDs = await GetShopIDList(mallID);
            if (shopIDs != null && shopIDs.Count > 0)
            {
                ViewBag.UnSelectShop = string.Join(",", shopIDs);
            }
            ViewBag.MallID = mallID;
            return View();
        }


        public async Task<List<string>> GetShopIDList(long mallID)
        {
            var filter = Builders<DFXTDShop>.Filter.Where(e => e.MallID == mallID && !e.IsDel);
            var shopList = await _DFXTDShopRepo.GetListAsync(filter);
            if (shopList != null && shopList.Count > 0)
            {
                var shopIds = shopList.Select(o => o.ShopID).ToList();
                return shopIds;
            }
            return null;
        }
        public async Task<ActionResult> ShopListView(long mallId, string name, string shopNum, string jsFunc, int cardLevel = 0, int pageIndex = 1, int pageSize = 10)
        {
            var filter = DFXTDShopRepo.Filter.Where(d => d.IsDel == false && d.MallID == mallId);

            if (!string.IsNullOrEmpty(name))
                filter = DFXTDShopRepo.Filter.And(filter, DFXTDShopRepo.Filter.Where(d => d.ShopName == name));
            if (!string.IsNullOrEmpty(shopNum))
                filter = DFXTDShopRepo.Filter.And(filter, DFXTDShopRepo.Filter.Where(d => d.ShopID == shopNum));

            var list = await _DFXTDShopRepo.GetListAsync(filter,limit:pageSize,skip:(pageIndex-1)*pageSize,sort: DFXTDShopRepo.Sort.Descending(d=>d.CreateTime));
            var count = await _DFXTDShopRepo.CountAsync(filter);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(list);
        }

        public async Task<JsonResult> SaveShopList(string formData, long mallID)
        {
            if (string.IsNullOrEmpty(formData))
                return Json(new { success = false, message = "请选择商户" });
            var listJson = JsonConvert.DeserializeObject<List<DFXTDShop>>(formData);
            foreach (var item in listJson)
            {
                item.MallID = mallID;
                var shop = await _DFXTDShopRepo.GetAsync(d => d.MallID == mallID && d.IsDel == false && d.ShopID == item.ShopID);
                if (shop == null)
                {
                    item.CreateTime = DateTime.Now;
                    item.CreatorID = Identity.CMSUser.ID;
                    item.Creator = Identity.CMSUser.Name;
                    await _DFXTDShopRepo.InsertAsync(item);
                }
                else
                {
                    var updateFilter = DFXTDShopRepo.Update
                        .Set(d => d.ShopID, item.ShopID)
                        .Set(d => d.ShopName, item.ShopName)
                        .Set(d => d.UpdateTime, DateTime.Now)
                        .Set(d => d.Updator, Identity.CMSUser.Name);
                    var filter = DFXTDShopRepo.Filter.Where(d => d.ID == item.ID && d.IsDel == false);
                    await _DFXTDShopRepo.FindOneAndUpdateAsync(filter: filter, isUpsert: true, update: updateFilter);
                }

            }
            return Json(new { success = true });

        }
        [HttpPost]
        public JsonResult UpdateShop(string confirmImgUrl, long Id, long mallId)
        {
            var updateFilter = DFXTDShopRepo.Update
                .Set(d => d.ImagePath, confirmImgUrl)
                .Set(d => d.UpdateTime, DateTime.Now)
                .Set(d => d.Updator, Identity.CMSUser.Name)
                .Set(d => d.UpdatorID, Identity.CMSUser.ID);
            _DFXTDShopRepo.UpdateOneAsync(d => d.ID == Id, updateFilter);
            return Json(new { success = true });

        }
        [HttpPost]
        public JsonResult Del(long mallID, long id)
        {
            var updateFilter = DFXTDShopRepo.Update
                        .Set(d => d.IsDel, true)
                        .Set(d => d.UpdateTime, DateTime.Now)
                        .Set(d => d.Updator, Identity.CMSUser.Name)
                        .Set(d => d.UpdatorID, Identity.CMSUser.ID);
            _DFXTDShopRepo.UpdateOneAsync(d => d.ID == id, updateFilter);
            return Json(new { success = true });

        }

        public ActionResult SelectShopView(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

    }
}