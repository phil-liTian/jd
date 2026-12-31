using Mc.Gift.MP.WebSite.Controllers;
using Mc.Gift.MP.WebSite.Filters;
using Mc.Gift.MP.WebSite.Util;
using Mc.Gift.Entity;
using Mc.Gift.MP.Business;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Gift.MP.WebSite.Areas.Gift.Controllers
{
    public class GiftCategoryController : BaseController
    {
        /// <summary>
        /// 获取礼品分类列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.GiftCateogryList)]
        public ActionResult List(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        /// <summary>
        /// 礼品分类查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<PartialViewResult> ListView(long mallID, string keyword, DateTime? StartTime, DateTime? EndTime, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (EndTime.HasValue)
            {
                EndTime = EndTime.Value.AddDays(1);
            }
            var list = GiftCategoryBusiness.GetGiftCategoryList(mallID, StartTime, EndTime, keyword, pageIndex, pageSize);
            var count = GiftCategoryBusiness.GetGiftCategoryListCount(mallID, StartTime, EndTime, keyword);
            await Task.WhenAll(list, count);

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count.Result, jsFunc + "({0})");
            ViewBag.MallID = mallID;
            return PartialView(list.Result);
        }

        /// <summary>
        /// 礼品分类编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="categoryID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.GiftCateogryEdit)]
        public async Task<ActionResult> Edit(long mallID, long? categoryID)
        {
            // 是否需要配置分类图片
            var giftConfig = await MallGiftConfigBusiness.GetMallGiftConfig(mallID);

            ViewBag.IsNeedPhoto = giftConfig == null ? true : giftConfig.IsGiftTypeHavePhoto;
            if (categoryID.HasValue)
            {
                var category = await GiftCategoryBusiness.GetGiftCategoryDetail(categoryID.Value);
                return View(category);
            }
            return View(new GiftCategory { ID = 0, MallID = mallID, Status = Mall.Enum.Status.Normal, Sort = 0 });
        }

        /// <summary>
        /// 礼品编辑保存
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        [CheckPermission(PermissionList.GiftCateogryEdit)]
        public async Task<JsonResult> SaveCategory(string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });

            try
            {
                var model = JsonConvert.DeserializeObject<GiftCategory>(postData);
                if (!CheckMallPermission(model.MallID))
                {
                    return Json(new { success = false, message = "您无权限操作该商场" });
                }

                if (model.ID > 0)
                {
                    var category = await GiftCategoryBusiness.GetGiftCategoryDetail(model.ID);
                    if (category != null)
                    {
                        category.Name = model.Name;
                        category.Photo = model.Photo;
                        category.Sort = model.Sort;
                        category.Desc = model.Desc;
                        category.NoShowInList = model.NoShowInList;
                        category.UpdatorID = Identity.CMSUser.ID;
                        category.Updator = Identity.CMSUser.Name;
                        category.UpdateTime = DateTime.Now;
                        await GiftCategoryBusiness.EditGiftCategory(category);
                    }
                }
                else
                {
                    model.Creator = Identity.CMSUser.Name;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.CreateTime = DateTime.Now;
                    model.Status = Mall.Enum.Status.Normal;
                    await GiftCategoryBusiness.Add(model);
                }
                return Json(new { success = true, aid = model.ID ,data=new { 
                   ID= model.ID,
                   Name=model.Name
                }
            });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        /// 礼品分类冻结
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        public async Task<JsonResult> ForzenCategory(long categoryId, Mall.Enum.Status status)
        {
            await GiftCategoryBusiness.UpdateStatus(categoryId, status);
            return Json(new { success = true });
        }

        /// <summary>
        /// 更新权重
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="id"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        public async Task<JsonResult> UpdateRank(long MallID,long id,int sort)
        {
            if (!CheckMallPermission(MallID))
            {
                return Json(new { success = false, message = "您无权限操作该商场" });
            }
            var category=await GiftCategoryBusiness.UpdateSort(id, MallID, sort);
            if (category==null) {
                return Json(new { success = false, message = "操作失败" });
            }
            return Json(new { success = true });
        }
    }
}