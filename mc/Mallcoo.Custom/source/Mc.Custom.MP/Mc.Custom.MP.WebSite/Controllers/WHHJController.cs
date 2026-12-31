using Mc.Custom.Entity.DFXTD;
using Mc.Custom.Entity.FYZHLS;
using Mc.Custom.Entity.WHHJ;
using Mc.Custom.MP.Business.FYZHLS;
using Mc.Custom.MP.Repository.CDGHTD;
using Mc.Custom.MP.Repository.DFXTD;
using Mc.Custom.MP.Repository.WHHJ;
using Mc.Custom.MP.WebSite.Filters;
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
    /// 武汉荟聚
    /// </summary>
    public class WHHJController : BaseController
    {
        private static WHHJShopRepo _WHHJShopRepo => RepositoryContainer.Resolve<WHHJShopRepo>();


        [CheckPermission(PermissionList.WHHJShopPhotos)]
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


        public async Task<List<long>> GetShopIDList(long mallID)
        {
            var filter = Builders<WHHJShop>.Filter.Where(e => e.MallID == mallID && !e.IsDel);
            var shopList = await _WHHJShopRepo.GetListAsync(filter);
            if (shopList != null && shopList.Count > 0)
            {
                var shopIds = shopList.Select(o => o.ShopID).ToList();
                return shopIds;
            }
            return null;
        }
        [CheckPermission(PermissionList.WHHJShopPhotos)]
        public async Task<ActionResult> ShopListView(long mallId, string name, string jsFunc, int cardLevel = 0, int pageIndex = 1, int pageSize = 10)
        {
            var filter = WHHJShopRepo.Filter.Where(d => d.IsDel == false && d.MallID == mallId);
            if (!string.IsNullOrEmpty(name))
                filter = WHHJShopRepo.Filter.And(filter, WHHJShopRepo.Filter.Where(d => d.ShopName.Contains(name)));
            var list = await _WHHJShopRepo.GetListAsync(filter, limit: pageSize, skip: (pageIndex - 1) * pageSize, sort: WHHJShopRepo.Sort.Descending(d => d.CreateTime));
            var count = await _WHHJShopRepo.CountAsync(filter);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(list);
        }

        public async Task<JsonResult> SaveShopList(string formData, long mallID)
        {
            if (string.IsNullOrEmpty(formData))
                return Json(new { success = false, message = "请选择商户" });
            var listJson = JsonConvert.DeserializeObject<List<WHHJShop>>(formData);
            foreach (var item in listJson)
            {
                item.MallID = mallID;
                var shop = await _WHHJShopRepo.GetAsync(d => d.MallID == mallID && d.IsDel == false && d.ShopID == item.ShopID);
                if (shop == null)
                {
                    item.CreateTime = DateTime.Now;
                    item.CreatorID = Identity.CMSUser.ID;
                    item.Creator = Identity.CMSUser.Name;
                    await _WHHJShopRepo.InsertAsync(item);
                }
                else
                {
                    var updateFilter = WHHJShopRepo.Update
                        .Set(d => d.ShopID, item.ShopID)
                        .Set(d => d.ShopName, item.ShopName)
                        .Set(d => d.UpdateTime, DateTime.Now)
                        .Set(d => d.Updator, Identity.CMSUser.Name);
                    var filter = WHHJShopRepo.Filter.Where(d => d.ID == item.ID && d.IsDel == false);
                    await _WHHJShopRepo.FindOneAndUpdateAsync(filter: filter, isUpsert: true, update: updateFilter);
                }

            }
            return Json(new { success = true });

        }
        [HttpPost]
        public JsonResult UpdateShop(string confirmImgUrl, long Id, long mallId)
        {
            var updateFilter = WHHJShopRepo.Update
                .Set(d => d.ImagePath, confirmImgUrl)
                .Set(d => d.UpdateTime, DateTime.Now)
                .Set(d => d.Updator, Identity.CMSUser.Name)
                .Set(d => d.UpdatorID, Identity.CMSUser.ID);
            _WHHJShopRepo.UpdateOneAsync(d => d.ID == Id, updateFilter);
            return Json(new { success = true });

        }
        [HttpPost]
        public JsonResult Del(long mallID, long id)
        {
            var updateFilter = WHHJShopRepo.Update
                        .Set(d => d.IsDel, true)
                        .Set(d => d.UpdateTime, DateTime.Now)
                        .Set(d => d.Updator, Identity.CMSUser.Name)
                        .Set(d => d.UpdatorID, Identity.CMSUser.ID);
            _WHHJShopRepo.UpdateOneAsync(d => d.ID == id, updateFilter);
            return Json(new { success = true });

        }

        public async Task<ActionResult> ItemEdit(long mallId, long id)
        {
            var entity = await _WHHJShopRepo.GetAsync(d => d.ID == id && d.MallID == mallId);
            return View(entity);

        }
        public async Task<JsonResult> savegoods(WHHJShop shop)
        {
            var updateFilter = WHHJShopRepo.Update
                .Set(d => d.Goods, shop.Goods)
                .Set(d => d.IsPopular, shop.IsPopular)
                .Set(d => d.Rank, shop.Rank)
                .Set(d => d.UpdateTime, DateTime.Now)
                .Set(d => d.Updator, Identity.CMSUser.Name)
                .Set(d => d.UpdatorID, Identity.CMSUser.ID);
            await _WHHJShopRepo.UpdateOneAsync(d => d.ID == shop.ID, updateFilter);
            return Json(new { success = true });
        }

        public ActionResult SelectShopView(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

    }
}