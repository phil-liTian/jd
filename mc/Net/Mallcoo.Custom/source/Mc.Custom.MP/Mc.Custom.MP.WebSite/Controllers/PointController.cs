using Mc.Custom.Entity.Point;
using Mc.Custom.MP.Business;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// 自助积分相关定制后台页面
    /// </summary>
    public class PointController : BaseController
    {
        /// <summary>
        /// 恒隆自助积分 后台管理页
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> HLSetting(long mallid = 10008)
        {
            ViewBag.MallID = mallid;
            var group = await PointBusiness.GetHLSetting(mallid);
            if (group == null)
            {
                group = new HLPointSetting();
            }
            return View(group);
        }

        #region 报存 修改 恒隆积分设置
        [HttpPost]
        [ValidateInput(false)]
        //[CheckPermission(PermissionList.CustomBirthdayGiftCouponAddGroupSave)]
        public async Task<JsonResult> SaveHLPointSetting(string fromdata)
        {

            if (string.IsNullOrWhiteSpace(fromdata))
            {
                return Json(new { success = false, err = "提交的数据为空" });
            }

            try
            {
                var submitGroup = JsonConvert.DeserializeObject<HLPointSetting>(fromdata);

                var group = await PointBusiness.GetHLSetting(submitGroup.MallID);
                if (group != null)
                {
                    // 更新 分组信息
                    group.UpdateTime = DateTime.Now;
                    group.UpdatorID = Identity.CMSUser.ID;
                    group.Updator = Identity.CMSUser.Name;

                    group.Title = submitGroup.Title;
                    group.HomeIcon = submitGroup.HomeIcon;
                    group.IsPhotoPoint = submitGroup.IsPhotoPoint;
                    group.IsScanPoint = submitGroup.IsScanPoint;
                    group.PhotoIcon = submitGroup.PhotoIcon;
                    group.PhotoContent = submitGroup.PhotoContent;
                    group.ScanIcon = submitGroup.ScanIcon;
                    group.ScanContent = submitGroup.ScanContent;
                    await PointBusiness.UpdateHLSetting(group);

                    return Json(new { success = true });
                }
                if (submitGroup.ID > 0)
                {
                  
                }

                submitGroup.Creator = Identity.CMSUser.Name;
                submitGroup.CreatorID = Identity.CMSUser.ID;
                submitGroup.CreateTime = DateTime.Now;

                await PointBusiness.InsertHLSetting(submitGroup);

                return Json(new { success = true, groupID = submitGroup.ID });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }
        #endregion


    }
}