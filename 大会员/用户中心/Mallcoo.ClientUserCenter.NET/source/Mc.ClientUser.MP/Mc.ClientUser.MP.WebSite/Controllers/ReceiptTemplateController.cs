using Mallcoo.PMS.Client;
using Mc.ClientUser.Entity.Receipt;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Util;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class ReceiptTemplateController : BaseController
    {
        private ShopReceiptTemplateRepo shopReceiptTemplateRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopReceiptTemplateRepo>();
            }
        }

        /// <summary>
        /// 小票模板管理列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ReceiptTemplateList)]
        public ActionResult List(long? mallID)
        {
            if (!mallID.HasValue)
            {
                mallID = Identity.MallID;
            }
            ViewBag.mallID = mallID;
            return View();
        }

        /// <summary>
        /// 小票模板管理列表数据
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ReceiptTemplateList)]
        public async Task<ActionResult> ListView(long mallID, string shopName, string jsFunc, int pageIndex = 1, int pageSize = 20)
        {
            var list = await shopReceiptTemplateRepo.GetListByConditionAsync(mallID, shopName, pageIndex, pageSize);
            var count = await shopReceiptTemplateRepo.GetCountByConditionAsync(mallID, shopName);
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.list = list;
            ViewBag.pager = pager;
            ViewBag.MallID = mallID;

            return View();
        }

        /// <summary>
        /// 店铺搜索（名称模糊；纯数字入参优先按商户ID精确匹配，未命中回退名称模糊）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ShopSearch(long mallID, string name)
        {
            var keyword = (name ?? "").Trim();
            var shopIDStr = long.TryParse(keyword, out var shopID) ? keyword : null;
            var shopList = await shopRepo.GetShopListByCondition(mallID, shopIDStr, null, keyword);
            var dataList = new List<object>();
            if (shopList != null && shopList.Count > 0)
            {
                foreach (var shop in shopList)
                {
                    dataList.Add(new
                    {
                        ID = shop.ID,
                        Name = shop.Name,
                        ShopCode = shop.ShopCode,
                        Logo = shop.Logo ?? ""
                    });
                }
            }
            return Json(new { total = dataList.Count, shops = dataList });
        }

        /// <summary>
        /// 小票模板保存
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.ReceiptTemplateList)]
        public async Task<JsonResult> Save(string postData)
        {
            try
            {
                var model = JsonConvert.DeserializeObject<ShopReceiptTemplate>(postData, settings);
                if (model == null || model.MallID <= 0 || model.ShopID <= 0)
                {
                    return Json(new { success = false, err = "参数错误" });
                }
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                {
                    return Json(new { success = false, err = "没有权限" });
                }
                if (string.IsNullOrEmpty(model.InnerTemplatePhoto) || string.IsNullOrEmpty(model.CustomerTemplatePhoto))
                {
                    return Json(new { success = false, err = "对内模板图片和对客模板图片必填" });
                }
                // 落库对齐 CsTicketPhoto：带 sp_mall/ 文件夹前缀，不含 i1 域名
                model.InnerTemplatePhoto = NormalizeSpMallPath(model.InnerTemplatePhoto);
                model.CustomerTemplatePhoto = NormalizeSpMallPath(model.CustomerTemplatePhoto);

                if (model.ID > 0)
                {
                    var entity = await shopReceiptTemplateRepo.GetAsync(x => x.ID == model.ID && x.MallID == model.MallID);
                    if (entity == null)
                    {
                        return Json(new { success = false, err = "参数错误，不存在该数据" });
                    }
                    var oldentity = entity.ToBsonDocument();
                    entity.ShopName = model.ShopName;
                    entity.ShopCode = model.ShopCode;
                    entity.IsMallReceipt = model.IsMallReceipt;
                    entity.InnerTemplatePhoto = model.InnerTemplatePhoto;
                    entity.InnerRemark = model.InnerRemark;
                    entity.CustomerTemplatePhoto = model.CustomerTemplatePhoto;
                    entity.CustomerRemark = model.CustomerRemark;
                    entity.Updator = Identity.CMSUser.Name;
                    entity.UpdatorID = Identity.CMSUser.ID;
                    entity.UpdateTime = DateTime.Now;
                    await shopReceiptTemplateRepo.UpdateAsync(t => t.ID == entity.ID, entity, oldentity);
                }
                else
                {
                    //一店一配置判重
                    var exist = await shopReceiptTemplateRepo.GetAsync(x => x.MallID == model.MallID && x.ShopID == model.ShopID && x.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                    if (exist != null)
                    {
                        return Json(new { success = false, err = "该店铺模板已存在" });
                    }
                    model.Creator = Identity.CMSUser.Name;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    model.UpdatorID = Identity.CMSUser.ID;
                    await shopReceiptTemplateRepo.InsertAsync(model);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
            return Json(new { success = true });
        }

        /// <summary>
        /// 小票模板删除
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.ReceiptTemplateList)]
        public async Task<JsonResult> Delete(long id, long mallID)
        {
            try
            {
                var entity = await shopReceiptTemplateRepo.GetAsync(x => x.ID == id && x.MallID == mallID && x.Status == Status.Normal);
                if (entity == null)
                {
                    return Json(new { success = false, err = "参数错误，不存在该数据" });
                }
                var oldentity = entity.ToBsonDocument();
                entity.Status = Status.Deleted;
                entity.Updator = Identity.CMSUser.Name;
                entity.UpdatorID = Identity.CMSUser.ID;
                entity.UpdateTime = DateTime.Now;
                await shopReceiptTemplateRepo.UpdateAsync(t => t.ID == entity.ID, entity, oldentity);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
            return Json(new { success = true });
        }

        /// <summary>
        /// 获取图片
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <param name="photo"></param>
        /// <param name="photoWidth"></param>
        /// <param name="photoHeight"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ReceiptTemplateList)]
        public async Task<ActionResult> GetImage(long mallID, long id, string photo, double photoWidth, double photoHeight)
        {
            if (mallID <= 0 || string.IsNullOrEmpty(photo))
            {
                return null;
            }
            photo = NormalizeSpMallPath(photo);
            var imageUrl = ImageUtility.GetPhotoByUrl(photo, photoWidth, photoHeight);
            var imageStram = await ImageTools.GetImageStream(imageUrl);
            return new FileStreamResult(imageStram, "image/jpeg");
        }

        /// <summary>
        /// 模板图落库对齐 CsTicketPhoto：带 sp_mall/，不含域名
        /// </summary>
        private static string NormalizeSpMallPath(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return path;
            }
            path = path.Trim();
            if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return path;
            }
            if (path.StartsWith("sp_mall/", StringComparison.OrdinalIgnoreCase))
            {
                return path;
            }
            return WebConfig.img_folder + "/" + path.TrimStart('/');
        }
    }
}
