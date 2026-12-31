using Mc.Gift.Entity;
using Mc.Gift.MP.Business;
using Mc.Gift.MP.WebSite.Controllers;
using Mc.Gift.MP.WebSite.Filters;
using Mc.Gift.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Gift.MP.WebSite.Areas.Gift.Controllers
{
    public class FocusPhotoController : BaseController
    {
        #region 推荐位列表
        /// <summary>
        /// 推荐位列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.FocusPhotoList)]
        public ActionResult List(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        /// <summary>
        /// Partial页
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<PartialViewResult> ListView(long mallID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var list = FocusPhotoBusiness.GetFocusPhotoList(mallID, pageIndex, pageSize);
            var count = FocusPhotoBusiness.GetFocusPhotoListCount(mallID);
            await Task.WhenAll(list, count);

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count.Result, jsFunc + "({0})");
            ViewBag.MallID = mallID;
            return PartialView(list.Result);
        }
        #endregion

        #region 删除推荐位
        /// <summary>
        /// 删除推荐位
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.FocusPhotoDelete)]
        public async Task<JsonResult> Remove(long ID)
        {
            await FocusPhotoBusiness.RemoveFocusPhoto(ID);
            return Json(new { success = true });
        }
        #endregion

        /// <summary>
        /// 推荐位新增/编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.FocusPhotoEdit)]
        public async Task<ViewResult> Edit(long mallID, long? ID)
        {
            if(ID.HasValue)
            {
               var model = await FocusPhotoBusiness.GetFocusPhotoByID(ID.Value);
                return View(model);
            }
            
            return View(new FocusPhoto {MallID = mallID });
        }

        /// <summary>
        /// 保存操作
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        public async Task<JsonResult> SaveFocusPhoto(string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            try
            {
                var model = JsonConvert.DeserializeObject<FocusPhoto>(postData);
                if (!CheckMallPermission(model.MallID))
                {
                    return Json(new { success = false, message = "您无权限操作该商场" });
                }
                if (model.ID > 0)// 编辑
                {
                    var focusPhoto = await FocusPhotoBusiness.GetFocusPhotoByID(model.ID);
                    focusPhoto.Photo = model.Photo;
                    focusPhoto.Url = model.Url;
                    focusPhoto.Rank = model.Rank;
                    focusPhoto.UpdatorID = Identity.CMSUser.ID;
                    focusPhoto.Updator = Identity.CMSUser.Name;
                    focusPhoto.UpdateTime = DateTime.Now;
                    await FocusPhotoBusiness.Update(focusPhoto);
                }
                else
                {
                    var remainCount = await FocusPhotoBusiness.GetFocusPhotoListCount(model.MallID);
                    if(remainCount>=5)
                    {
                        return Json(new { success = false, message = "超出5个推荐位限制" });
                    }
                    model.Creator = Identity.CMSUser.Name;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.CreateTime = DateTime.Now;
                    model.Status = Mall.Enum.Status.Normal;
                    await FocusPhotoBusiness.Add(model);
                }
                return Json(new { success = true, aid = model.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public async Task<JsonResult> UpdateRank(long MallID,long id,int rank)
        {
            if (!CheckMallPermission(MallID))
            {
                return Json(new { success = false, message = "您无权限操作该商场" });
            }
            await FocusPhotoBusiness.UpdateRank(id,rank);
            return Json(new { success = true });
        }
    }
}