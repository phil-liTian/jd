using Mc.Custom.Entity.Coupons;
using Mc.Custom.Enum.Coupon;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class LYHController : BaseController
    {
        // GET: LYH 
        public ActionResult Index(long mallid)
        {
           
            var timestamp = DateTime.Now.ToSeconds();
            var encryptString = $"{mallid}{timestamp}mallcoo2019";
            var sign= encryptString.MD5EncryptTo32();
           var redirectUrl = $"https://app.h5m3.com/index/signet/tasklist?mallid={mallid}&timestamp={timestamp}&sign={sign}";
            return Redirect(redirectUrl);
        }




        #region 三亚国旅消费返券活动后台配置
        public ActionResult CouponRebateList(long mallID = 10232)
        {
            ViewBag.MallID = mallID;
            return View();
        }
        public async Task<ActionResult> CouponRebateListView(long mallId, string name, long? aID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await CouponBusiness.GetCouponRebateList(mallId, name, aID, pageSize, pageIndex);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item1);
        }
        /// <summary>
        /// 后台管理页 编辑页面
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> CouponRebateEdit(long mallID = 10008, long aID = 0)
        {
            ViewBag.MallID = mallID;
            if (aID > 0)
            {
                var group = await CouponBusiness.GetCouponRebateByID(aID);
                return View(group);

            }
            return View(new Entity.Coupons.HXDCouponRebate());
        }

        [HttpPost]
        public async Task<JsonResult> IsHasOnlineActivity(long mallID, long? id)
        {
            if (await CouponBusiness.IsHasOnlineActivity(mallID, id))
            {
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        [HttpPost]
        [ValidateInput(false)]
        public async Task<JsonResult> SaveCouponRebate(string fromdata)
        {

            if (string.IsNullOrWhiteSpace(fromdata))
            {
                return Json(new { success = false, err = "提交的数据为空" });
            }
            try
            {
                var submitGroup = JsonConvert.DeserializeObject<HXDCouponRebate>(fromdata);
                if (submitGroup.ID > 0)
                {
                    var group = await CouponBusiness.GetCouponRebateByID(submitGroup.ID);
                    if (group != null)
                    {
                        // 更新 分组信息
                        group.UpdateTime = DateTime.Now;
                        group.UpdatorID = Identity.CMSUser.ID;
                        group.Updator = Identity.CMSUser.Name;

                        group.Name = submitGroup.Name;
                        group.BGImage = submitGroup.BGImage;
                        group.PhotoImage = submitGroup.PhotoImage;
                        group.InputColor = submitGroup.InputColor;
                        group.ButtonColor = submitGroup.ButtonColor;
                        group.Description = submitGroup.Description;
                        group.Status = submitGroup.Status;
                        await CouponBusiness.UpdateCouponRebate(group);

                        if (submitGroup.Status == HXDCouponRebateStatus.OnLine)
                        {
                            await CouponBusiness.UpdateCouponRebateOffline(submitGroup.MallID, submitGroup.ID);
                        }

                        return Json(new { success = true });
                    }
                }

                submitGroup.Creator = Identity.CMSUser.Name;
                submitGroup.CreatorID = Identity.CMSUser.ID;
                submitGroup.CreateTime = DateTime.Now;
                submitGroup.UpdateTime = DateTime.Now;

                await CouponBusiness.InsertCouponRebate(submitGroup);
                if (submitGroup.Status == HXDCouponRebateStatus.OnLine)
                {
                    await CouponBusiness.UpdateCouponRebateOffline(submitGroup.MallID, submitGroup.ID);
                }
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