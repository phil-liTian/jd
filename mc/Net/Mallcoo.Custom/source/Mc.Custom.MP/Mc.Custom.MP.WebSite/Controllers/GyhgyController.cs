using Mc.Custom.Entity.YDYun;
using Mc.Custom.Enum;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class GyhgyController : BaseController
    {
        #region 会员权益管理
        /// <summary>
        /// 会员权益
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.GyhgyPrizes)]
        public async Task<ActionResult> PrizesList(long mallid = 10069)
        {
            ViewBag.MallID = mallid;
            var photoList = await FocusPhotoBusiness.GetList(mallid, Module.YDYun);
            return View(photoList);
        }

        /// <summary>
        /// 会员权益
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="fid"></param>
        /// <returns></returns>
        public async Task<ActionResult> EditPrize(long mallid, long? fid)
        {
            var photo = new FocusPhoto() { MallID = mallid };
            if (fid.HasValue && fid.Value > 0)
            {
                photo = await FocusPhotoBusiness.GetFoucsPhotoById(fid.Value);
            }
            return View(photo);
        }

        public async Task<JsonResult> SavePrize(string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
            {
                return Json(new { success = false, message = "提交的数据为空" });
            }

            try
            {
                var model = JsonConvert.DeserializeObject<FocusPhoto>(postData);
                if (!CheckMallPermission(model.MallID))
                {
                    return Json(new { success = false, message = "您无权限操作该商场" });
                }
                var photo = await FocusPhotoBusiness.GetList(model.MallID, Module.YDYun);
                if (photo.Any())
                {
                    return Json(new { success = false, message = "只可添加一条" });
                }
                if (model.ID > 0)// 编辑
                {
                    var focusPhoto = await FocusPhotoBusiness.GetFoucsPhotoById(model.ID);
                    focusPhoto.Photo = model.Photo;
                    focusPhoto.Url = model.Url;
                    focusPhoto.Title = model.Title;
                    focusPhoto.Remark = model.Remark;
                    focusPhoto.Rank = model.Rank;
                    focusPhoto.UpdatorID = Identity.CMSUser.ID;
                    focusPhoto.Updator = Identity.CMSUser.Name;
                    focusPhoto.UpdateTime = DateTime.Now;
                    focusPhoto.FuncCode = model.FuncCode;
                    focusPhoto.FuncName = model.FuncName;

                    await FocusPhotoBusiness.Update(focusPhoto);
                }
                else
                {
                    model.Creator = Identity.CMSUser.Name;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.CreateTime = DateTime.Now;
                    model.Status = Mall.Enum.Status.Normal;
                    await FocusPhotoBusiness.Insert(model);
                }
                return Json(new { success = true, aid = model.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public async Task<JsonResult> UpdatePrizeStatus(long id, int status)
        {
            var photo = await FocusPhotoBusiness.GetFoucsPhotoById(id);
            if (photo == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
            }
            photo.UpdatorID = Identity.CMSUser.ID;
            photo.Updator = Identity.CMSUser.Name;
            photo.UpdateTime = DateTime.Now;
            if (status == 1)
            {
                photo.Status = Mall.Enum.Status.Normal;
            }
            else if (status == 0)
            {
                photo.Status = Mall.Enum.Status.Freezed;
            }
            else if (status == -1)
            {
                photo.IsDel = true;
            }
            await FocusPhotoBusiness.UpdateFocusPhotoStatus(photo);
            return JsonResult(new { success = true });
        }

        #endregion    
    }
}