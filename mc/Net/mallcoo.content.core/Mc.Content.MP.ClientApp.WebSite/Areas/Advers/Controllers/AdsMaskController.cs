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
using PageLocation = Mc.Content.Entity.PageLocation;

namespace Mc.Content.MP.WebSite.Areas.Advers.Controllers
{
    [Area("Advers")]
    public class AdsMaskController : BaseController
    {
        private static SPMallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SPMallConfigRepo>();
            }
        }

        private static AdsMaskRepo adsMaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AdsMaskRepo>();
            }
        }

        #region 页面位置配置
        /// <summary>
        /// 获取页面位置配置列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PageLocationEdit)]
        public ActionResult PageLocationList()
        {
            return View();
        }

        /// <summary>
        /// 获取页面位置配置列表视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PageLocationEdit)]
        public async Task<ActionResult> PageLocationListView(string pageName, Status? status, string jsFunc, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10)
        {
            var tuple = await AdsMaskBusiness.GetListAsync(pageName, status, sortBy, sortDirection, pageIndex, pageSize);

            ViewBag.PageLocationList = tuple.Item1;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");

            //ViewBag.SortBy = string.IsNullOrWhiteSpace(sortBy) ? "Rank" : sortBy;
            //ViewBag.SortDirection = string.IsNullOrWhiteSpace(sortDirection) ? "desc" : sortDirection;

            return View();
        }

        /// <summary>
        /// 页面位置配置编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PageLocationEdit)]
        public ActionResult PageLocationEdit()
        {
            return View();
        }

        /// <summary>
        /// 页面位置配置编辑获取数据
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PageLocationEdit)]
        public async Task<ActionResult> PageLocationGetData(long id)
        {
            var entity = await AdsMaskBusiness.GetAsync(id);
            return JsonResult(new { data = entity });
        }

        /// <summary>
        /// 页面位置配置获取数据列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PageLocationEdit)]
        public async Task<ActionResult> PageLocationGetAllListData()
        {
            var entities = await AdsMaskBusiness.GetAllListAsync();
            return JsonResult(new { data = entities });
        }

        /// <summary>
        /// 页面位置配置保存
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PageLocationEdit)]
        //[ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> PageLocationDoEdit(string formData)
        {
            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<PageLocation>(formData, settings);

                    if (model.ID > 0)//编辑
                    {
                        var pageLocation = await AdsMaskBusiness.GetAsync(model.ID);
                        pageLocation.PageName = model.PageName;
                        pageLocation.Url = model.Url;
                        pageLocation.Rank = model.Rank;

                        await AdsMaskBusiness.UpdateAsync(pageLocation);
                    }
                    else//新增
                    {

                        await AdsMaskBusiness.InsertAsync(model);
                    }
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
        [CheckPermission(PermissionList.PageLocationEdit)]
        public async Task<ActionResult> PageLocationChangeStatus(long id, Mall.Enum.Status status)
        {
            var flag = false;

            try
            {
                flag = await AdsMaskBusiness.ChangeStatus(id, status);
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion

        #region 遮罩广告
        public async Task<string> TestAM(long mallID = 86)
        {
            AdsMask am = null;
            await AdsMaskBusiness.InsertAsync(am = new AdsMask
            {
                MallID = mallID,
                Title = "恭喜获得一张优惠券",
                RefPageID = 1,
                PageName = "首页",
                UserGroup = UserGroupType.LoginUser,
                Trigger = TriggerType.First,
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
        [CheckPermission(PermissionList.AdsMaskList)]
        public async Task<ActionResult> AdvertisementMaskList(long mallID)
        {
            var mallConfig = await mallConfigRepo.GetAsync(mallID);
            ViewBag.IsOpenAdsMask = mallConfig != null ? mallConfig.IsOpenAdsMask : false;
            return View();
        }

        /// <summary>
        /// 获取遮罩广告列表视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.AdsMaskList)]
        public async Task<ActionResult> AdvertisementMaskListView(long mallID, string title, long? refPageId, UserGroupType? userGroup, DateTime? startTime, DateTime? endTime, string jsFunc, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10)
        {
            var tuple = await AdsMaskBusiness.GetAdsMaskListAsync(mallID, title, refPageId, userGroup, startTime, endTime, sortBy, sortDirection, pageIndex, pageSize);

            ViewBag.AdsMaskList = tuple.Item1;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");

            //ViewBag.SortBy = string.IsNullOrWhiteSpace(sortBy) ? "Rank" : sortBy;
            //ViewBag.SortDirection = string.IsNullOrWhiteSpace(sortDirection) ? "desc" : sortDirection;
            return View();
        }

        /// <summary>
        /// 遮罩广告编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.AdsMaskEdit)]
        public async Task<ActionResult> AdvertisementMaskEdit(long mallID, long? id)
        {
            var pageLocations = await AdsMaskBusiness.GetAllListAsync();
            ViewBag.mallID = mallID;
            if (id.HasValue)
            {
                var adsMask = await AdsMaskBusiness.GetAdsMaskAsync(id.Value);
                if (adsMask.DisPlayType == 0) {
                    adsMask.DisPlayType = Enum.Ads.DisplayType.Normal;
                }
                ViewBag.adsMask = adsMask;
            }

            var menberCardList = ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfig(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallID
            });
            if (menberCardList.Code == 1)
            {
                var returnM = menberCardList.Data;
                ViewBag.MenberCardList = returnM;
            }

            var commpageUrl = $"{WebConfig.Site_Commpage}?mallID={mallID}&SceneID={WebConfig.Commpage_SceneID_Mask}&BusiType={WebConfig.Commpage_BusiType}";
            if (id.HasValue)
            {
                commpageUrl += $"&BusinessID={id.Value}";
                var mask = ViewBag.adsMask as AdsMask;
                if (mask != null && mask.DisPlayType == Enum.Ads.DisplayType.High && !string.IsNullOrEmpty(mask.CommpageID))
                {
                    commpageUrl += $"&ID={mask.CommpageID}";
                }
            }

            commpageUrl += $"&v={Util.CommonBLL.GetTimeLong()}";
            ViewBag.CommPageUrl = commpageUrl;
            ViewBag.pageLocations = pageLocations;

            return View();
        }

        /// <summary>
        /// 遮罩广告保存
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.AdsMaskEdit)]
        //[ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> AdvertisementMaskDoEdit(string formData, string sysfunctionData)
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

                    var model = JsonConvert.DeserializeObject<AdsMask>(formData, settings);
                    if (model.ID > 0)//编辑
                    {
                        var entity = await AdsMaskBusiness.GetAdsMaskAsync(model.ID);
                        entity.Title = model.Title;
                        entity.RefPageID = model.RefPageID;
                        entity.PageName = model.PageName;
                        entity.UserGroup = model.UserGroup;
                        entity.Trigger = model.Trigger;
                        entity.StartTime = model.StartTime;
                        entity.EndTime = model.EndTime;
                        entity.Photo = model.Photo;
                        entity.Rank = model.Rank;
                        entity.ScrollPictureList = model.ScrollPictureList;
                        entity.CardID = model.CardID;
                        entity.CardName = model.CardName;
                        entity.DisPlayType = model.DisPlayType;
                        entity.CommpageID = model.CommpageID;
                        //entity.ResDesc = model.ResDesc;
                        entity.UpdatorID = Identity.CMSUser.ID;
                        entity.Updator = Identity.CMSUser.Name;
                        entity.UpdateTime = DateTime.Now;

                        entity.SysfunctionResID = sysfResID;

                        flag = await AdsMaskBusiness.UpdateAsync(entity);
                    }
                    else//新增
                    {
                        model.CreatorID = Identity.CMSUser.ID;
                        model.Creator = Identity.CMSUser.Name;
                        model.SysfunctionResID = sysfResID;
                        flag = await AdsMaskBusiness.InsertAsync(model);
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
                                    await AdsMaskBusiness.SetCommpageID(promotionID: model.ID, commpageID: "");
                                    return Json(new { success = false, isGoToList = true, err = "设置资格型优惠失败:"+result.Message });
                                }
                            }
                            catch(Exception ex)
                            {
                                // 设置优惠核心超时置为失败
                                await AdsMaskBusiness.SetCommpageID(promotionID: model.ID, commpageID: "");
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
        /// 保存系统功能信息
        /// </summary>
        /// <param name="sysfunctionData"></param>
        /// <returns></returns>
        public JsonResult SaveSysfunction(string sysfunctionData)
        {
            var flag = true;
            long sysfResID = 0;
            try
            {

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
            }
            catch (Exception ex)
            {

                return Json(new { success = !flag, err = ex.Message });
            }

            return Json(new { success = true, sysfResID = sysfResID });
        }

        /// <summary>
        /// 同步多图片信息
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> UpdateAdsMaskPhoto()
        {
            var flag = true;

            var AdsMasks = await adsMaskRepo.GetListAsync(t => t.Status != Status.Deleted);
            if (AdsMasks != null && AdsMasks.Count > 0)
            {
                foreach (var item in AdsMasks)
                {
                    if (item.ScrollPictureList == null || item.ScrollPictureList.Count == 0)
                    {
                        item.ScrollPictureList = new List<ScrollPicture>();
                        item.ScrollPictureList.Add(new ScrollPicture()
                        {
                            Picture = item.Photo,
                            Title = item.Title,
                            SysfunctionResID = item.SysfunctionResID,
                            Sort = 1
                        });

                        await adsMaskRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, item);
                    }

                }
            }


            return Json(new { success = flag });
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.AdsMaskEdit)]
        public async Task<ActionResult> AdvertisementMaskChangeStatus(long id, Mall.Enum.Status status)
        {
            var flag = false;

            try
            {
                flag = await AdsMaskBusiness.ChangeAdsMaskStatus(id, status);
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 是否开启遮罩广告
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.AdsMaskEdit)]
        public async Task<ActionResult> IsOpenAdsMask(long mallID, bool isOpenAdsMask)
        {
            try
            {
                await mallConfigRepo.UpdateAsync(mallID, isOpenAdsMask, Identity.CMSUser.ID, Identity.CMSUser.Name);
            }
            catch (Exception ex) { return Json(new { success = false, err = ex.Message }); }

            return Json(new { success = true });
        }
        #endregion
    }
}