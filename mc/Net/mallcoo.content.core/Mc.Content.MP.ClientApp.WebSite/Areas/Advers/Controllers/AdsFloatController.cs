using Mc.Content.Entity;
using Mc.Content.Enum;
using Mc.Content.MP.Business;
using Mc.Content.MP.Repository;
using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Filters;
using Mc.Content.MP.WebSite.Util;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Content.MP.WebSite.Areas.Advers.Controllers
{
    [Area("Advers")]
    public class AdsFloatController : BaseController
    {
        private static SPMallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SPMallConfigRepo>();
            }
        }



        #region 浮动广告
        public async Task<string> TestAM(long mallID = 86)
        {
            AdsFloat am = null;
            await AdsFloatBusiness.InsertAsync(am = new AdsFloat
            {
                MallID = mallID,
                Title = "恭喜获得一张优惠券",
                RefPageID = 1,
                PageName = "首页",
                UserGroup = UserGroupType.LoginUser,
                Trigger = FloatType.First,
                StartTime = DateTime.Now,
                EndTime = DateTime.Now.AddDays(7),
                Photo = "",
                SysfunctionResID = 1,
                ResDesc = "活动",
                Rank = 100,

            });
            return am.ID.ToString();
        }

        /// <summary>
        /// 获取遮罩广告列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.AdsFloatList)]
        public async Task<ActionResult> AdvertisementFloatList(long mallID)
        {
            var mallConfig = await mallConfigRepo.GetAsync(mallID);
            ViewBag.IsOpenAdsFloat = mallConfig != null ? mallConfig.IsOpenAdsFloat : false;
            return View();
        }

        /// <summary>
        /// 获取遮罩广告列表视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.AdsFloatList)]
        public async Task<ActionResult> AdvertisementFloatListView(long mallID, string title, long? refPageId, UserGroupType? userGroup, DateTime? startTime, DateTime? endTime, string jsFunc, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10)
        {
            var tuple = await AdsFloatBusiness.GetAdsMaskListAsync(mallID, title, refPageId, userGroup, startTime, endTime, sortBy, sortDirection, pageIndex, pageSize);
            ViewBag.AdsFloatList = tuple.Item1; ;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");

            //ViewBag.SortBy = string.IsNullOrWhiteSpace(sortBy) ? "Rank" : sortBy;
            //ViewBag.SortDirection = string.IsNullOrWhiteSpace(sortDirection) ? "desc" : sortDirection;
            return View();
        }

        /// <summary>
        /// 浮动广告编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.AdsFloatEdit)]
        public async Task<ActionResult> AdvertisementFloatEdit(long? id, long mallID)
        {
            var pageLocations = await AdsFloatBusiness.GetAllListAsync();
            if(pageLocations != null && pageLocations.Count > 0)
            {
                var activityIndex = pageLocations.FindIndex(x => x.ID == 5);
                if (activityIndex > -1)
                {
                    pageLocations.RemoveAt(activityIndex);
                }
            }
            ViewBag.mallID = mallID;
            if (id.HasValue)
            {
                var adsFloat = await AdsFloatBusiness.GetAdsFloatAsync(id.Value, mallID);
                if (adsFloat.DisPlayType == 0)
                {
                    adsFloat.DisPlayType = Enum.Ads.DisplayType.Normal;
                }
                ViewBag.adsFloat = adsFloat;
            }
            var commpageUrl = $"{WebConfig.Site_Commpage}?mallID={mallID}&SceneID={WebConfig.Commpage_SceneID_Float}&BusiType={WebConfig.Commpage_BusiType}";
            if (id.HasValue)
            {
                commpageUrl += $"&BusinessID={id.Value}";
                var adsFloat = ViewBag.adsFloat as AdsFloat;
                if (adsFloat != null && adsFloat.DisPlayType == Enum.Ads.DisplayType.High && !string.IsNullOrEmpty(adsFloat.CommpageID))
                {
                    commpageUrl += $"&ID={adsFloat.CommpageID}";
                }
            }
            commpageUrl += $"&v={Util.CommonBLL.GetTimeLong()}";
            ViewBag.CommPageUrl = commpageUrl;

            ViewBag.pageLocations = pageLocations;

            return View();
        }

        /// <summary>
        /// 浮动广告保存
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.AdsFloatEdit)]
        //[ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> AdvertisementFloatDoEdit(string formData, string sysfunctionData)
        {

            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    long sysfResID = 0;
                    if (!string.IsNullOrEmpty(sysfunctionData))
                    {
                        UpdateSysfunctionResRequest sysRequest = new UpdateSysfunctionResRequest();
                        List<SysfunctionResModel> updateList = new List<SysfunctionResModel>();
                        var sysfuncModel = JsonConvert.DeserializeObject<SysfunctionResModel>(sysfunctionData, settings);
                        updateList.Add(sysfuncModel);
                        sysRequest.UpdateList = updateList;

                        var sysRes = Mc.Mall.Client.APIClient.GetInstance.UpdateSysfunctionRes(sysRequest);
                        if (sysRes.Code != 1)
                            return Json(new { success = !flag, err = "跳转连接获取失败" });
                        sysfResID = sysRes.Data[0];
                    }

                    var model = JsonConvert.DeserializeObject<AdsFloat>(formData, settings);
                    if (model.ID > 0)//编辑
                    {
                        var entity = await AdsFloatBusiness.GetAdsMaskAsync(model.ID);
                        entity.Title = model.Title;
                        entity.HasCloseBtn = model.HasCloseBtn;
                        entity.RefPageID = model.RefPageID;
                        entity.PageName = model.PageName;
                        entity.UserGroup = model.UserGroup;
                        entity.Trigger = model.Trigger;
                        entity.StartTime = model.StartTime;
                        entity.EndTime = model.EndTime;
                        entity.Photo = model.Photo;
                        entity.Rank = model.Rank;
                        //entity.ResDesc = model.ResDesc;
                        entity.UpdatorID = Identity.CMSUser.ID;
                        entity.Updator = Identity.CMSUser.Name;
                        entity.UpdateTime = DateTime.Now;
                        entity.SysfunctionResText = model.SysfunctionResText;
                        entity.FixedPosition = model.FixedPosition;
                        entity.SysfunctionResID = sysfResID;
                        entity.Environment = model.Environment ?? "";
                        entity.DisPlayType = model.DisPlayType;
                        entity.CommpageID = model.CommpageID;

                        flag = await AdsFloatBusiness.UpdateAsync(entity);
                    }
                    else//新增
                    {
                        model.CreatorID = Identity.CMSUser.ID;
                        model.Creator = Identity.CMSUser.Name;
                        model.SysfunctionResID = sysfResID;
                        flag = await AdsFloatBusiness.InsertAsync(model);
                    }
                    #region 优惠接入核心资格
                    if (model.DisPlayType == Enum.Ads.DisplayType.High)
                    {
                        #region 如果是优惠 查看是否有优惠核心
                        if (!string.IsNullOrEmpty(model.CommpageID))
                        {
                            var setParam = new Park.DiscountService.ContractModel.DiscountCore.BaseConfigInfoRequest()
                            {
                                MallID = model.MallID,
                                BaseConfigInfoID = model.CommpageID,
                                BusinessID = model.ID.ToString()
                            };
                            try
                            {
                                var result = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountSetInfo(setParam);
                                if (result.Code != 1)
                                {
                                    await AdsFloatBusiness.SetCommpageID(promotionID: model.ID, commpageID: "");
                                    return Json(new { success = false, isGoToList = true, err = "设置资格型优惠失败:"+result.Message });
                                }
                            }
                            catch(Exception ex)
                            {
                                // 设置优惠核心超时置为失败
                                await AdsFloatBusiness.SetCommpageID(promotionID: model.ID, commpageID: "");
                                return Json(new { success = false, isGoToList = true, err = "设置资格型优惠失败:"+ex.Message });
                            }
                        }
                        #endregion
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = !flag,
                    err = ex.Message
                });
            }
            return Json(new { success = flag });
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.AdsFloatDisabled)]
        public async Task<ActionResult> AdvertisementFloatChangeStatus(long id, Mall.Enum.Status status)
        {
            var flag = false;

            try
            {
                flag = await AdsFloatBusiness.ChangeAdsFloatStatus(id, status);
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.AdsFloatDel)]
        public async Task<ActionResult> Del(long id)
        {
            var flag = false;

            try
            {
                flag = await AdsFloatBusiness.Del(id);
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }



        /// <summary>
        /// 是否开启浮动广告
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.AdsFloatEdit)]
        public async Task<ActionResult> IsOpenAdsFloat(long mallID, bool IsOpenAdsFloat)
        {
            try
            {
                await mallConfigRepo.UpdateAsyncFloat(mallID, IsOpenAdsFloat, Identity.CMSUser.ID, Identity.CMSUser.Name);
            }
            catch (Exception ex) { return Json(new { success = false, err = ex.Message }); }

            return Json(new { success = true });
        }
        #endregion

        /// <summary>
        /// 页面位置配置获取数据列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PageLocationEdit)]
        public async Task<ActionResult> PageLocationGetAllListData()
        {
            var entities = await AdsMaskBusiness.GetAllListAsync();
            if (entities != null && entities.Count > 0)
            {// 浮动广告排除活动列表位置配置
                var activityIndex = entities.FindIndex(x => x.ID == 5);
                if (activityIndex > -1)
                {
                    entities.RemoveAt(activityIndex);
                }
            }
            return JsonResult(new { data = entities });
        }
    }
}