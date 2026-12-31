using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Business;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Mc.Mall.Cache;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Converters;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Mc.Mall.Entity.PageBuild;
using Mc.Mall.MP.Repository.PageBuild;
using Mc.Mall.MP.Business.PageBuild;
using Mc.Mall.Enum.PageBuild;
using MallCoo.Framework.MongoDB;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class PicksController : BaseController
    {
        #region 仓储      
        private PromotionRepo promotionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PromotionRepo>();
            }
        }

        /// <summary>
        /// 页面配色草稿
        /// </summary>
        private PageThemeDraftRepo pageThemeDraftRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PageThemeDraftRepo>();
            }
        }

        /// <summary>
        /// 页面配色
        /// </summary>
        private PageThemeRepo pageThemeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PageThemeRepo>();
            }
        }

        private PageThemeLogRepo pageThemeLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PageThemeLogRepo>();
            }
        }

        private IconRepo iconRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IconRepo>();
            }
        }


        private ShopQueueConfigRepo shopQueueConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopQueueConfigRepo>();
            }
        }

        private ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }

        #endregion

        #region 优惠\活动数据列表

        /// <summary>
        /// 优惠活动数据列表
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.FocusPhotos, PermissionList.DailyPicksManage)]
        [HttpPost]
        public async Task<ActionResult> ActivityListView(long mallID, int type, string keyword, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            long count = 0;
            var user = Identity.CMSUser;
            var viewName = string.Empty;
            string sf = "_id";
            string sd = "desc";
            switch (type)
            {
                case (int)ActivityType.Activity:
                    var actType1 = PromotionUsedForType.Activity;
                    viewName = "PromotionListView";
                    ViewBag.usedForType = actType1;
                    ViewBag.PromotionList = await promotionRepo.GetList(actType1, mallID, Enum.Status.Normal, keyword, sf, sd, pageIndex, pageSize);
                    count = await promotionRepo.GetCount(actType1, mallID, Enum.Status.Normal, keyword);
                    break;
                case (int)ActivityType.Promotion:
                    var actType2 = PromotionUsedForType.Promotion;
                    viewName = "PromotionListView";
                    ViewBag.usedForType = actType2;
                    ViewBag.PromotionList = await promotionRepo.GetList(actType2, mallID, Enum.Status.Normal, keyword, sf, sd, pageIndex, pageSize);
                    count = await promotionRepo.GetCount(actType2, mallID, Enum.Status.Normal, keyword);
                    break;
                case (int)ActivityType.MallGroupon: 
                    viewName = "TuanListView";
                    try
                    {
                        var CategoryResult = await Mc.Tuan.Service.Client.APIClient.GetInstance.GetCategorysAsync(new Mc.Tuan.API.ContractModel.TuanList.GetCategoryList() { MallID = mallID });
                        if (CategoryResult.Code == 1)
                        {
                            ViewBag.CategoryList = CategoryResult.Data;
                        }
                        var TuanResult = await Mc.Tuan.Service.Client.APIClient.GetInstance.GetListAsync(new Tuan.API.ContractModel.TuanList.GetTuanList { MallID = mallID, pageIndex = pageIndex, pageSize = pageSize, TuanName = keyword });
                        if (TuanResult.Code == 1)
                        {
                            ViewBag.TuanList = TuanResult.Data.Tuans;
                            count = TuanResult.Data.Count;
                        }
                    }
                    catch{}
                    break;
                case (int)ActivityType.Shop://商户
                    viewName = "ShopListView";
                    ViewBag.ShopList = await shopRepo.GetList(mallID, null, null, (int)Enum.Status.Normal, null, "", null,null,"", keyword, pageIndex: pageIndex, pageSize: pageSize);
                    count = await shopRepo.GetCount(mallID, null, null, (int)Enum.Status.Normal, null, "", null,null,"", keyword);
                    break;
                case (int)ActivityType.ResShop:
                    viewName = "ShopQueueListView";
                    var ShopQueueList = await shopQueueConfigRepo.GetList(mallID, keyword, Enum.Status.Normal,pageIndex, pageSize);
                    count = await shopQueueConfigRepo.GetCount(mallID, keyword, Enum.Status.Normal);
                    if (ShopQueueList!=null && ShopQueueList.Count>0)
                    {
                        var sidlist=ShopQueueList.Select(x => x.ShopID).ToList();
                        if (sidlist!=null && sidlist.Count>0)
                        {
                            ViewBag.SidList=await shopRepo.GetListAsync(x => sidlist.Contains(x.ID));
                        }
                    }
                    ViewBag.ShopQueueList = ShopQueueList;
                    break;
                case (int)ActivityType.Movie:
                    viewName = "ShopMovieListView";
                    ViewBag.ShopList = await shopRepo.GetList(mallID, (int)ShopType.Cinema, null, (int)Enum.Status.Normal, null, "",null,null,"", keyword, pageIndex: pageIndex, pageSize: pageSize);
                    count = await shopRepo.GetCount(mallID, (int)ShopType.Cinema, null, (int)Enum.Status.Normal, null, "", null,null,"", keyword);
                    break;
            }

            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.pager = pager;
            sf = string.IsNullOrEmpty(sf) ? "_id" : sf;
            sd = string.IsNullOrEmpty(sd) ? "desc" : sd;
            ViewBag.SortFiled = sf;
            ViewBag.SortDirection = sd;

            if (!string.IsNullOrEmpty(viewName))
            {
                return View(viewName);
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region 页面配色（全站）
        /// <summary>
        /// 页面配色（全站）
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PageTheme)]
        public async Task<ActionResult> PageThemeEdit()
        {
            ViewBag.IsOperatingUser = (Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.OperatingUser || Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser);

            //获取草稿
            ViewBag.Model = await pageThemeDraftRepo.GetAsync(t => t.MallID == Identity.MallID);

            //当前生效配色
            var activeTheme = await pageThemeRepo.GetAsync(t => t.MallID == Identity.MallID);
            if (activeTheme == null)
            {
                activeTheme = new PageTheme()
                {
                    MallID = Identity.MallID,
                    ThemeCode = "1"
                };
            }
            ViewBag.activeTheme = activeTheme;

            return View();
        }

        /// <summary>
        /// 使用默认配色
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.PageThemeEdit)]
        public async Task<JsonResult> PageThemeDoEditDefault(long mallID)
        {
            var flag = false;
            var err = "";
            if (mallID <= 0)
            {
                return Json(new { success = flag, err = "无效的商场ID" });
            }

            try
            {
                var model = new PageThemeDraft();
                //默认皮肤1
                model.ThemeCode = "1";

                model.MallID = mallID;
                model.CreateTime = DateTime.Now;
                model.CreatorID = Identity.CMSUser.ID;
                model.Creator = Identity.CMSUser.Name;

                model.UpdateTime = model.CreateTime;
                model.UpdatorID = Identity.CMSUser.ID;
                model.Updator = Identity.CMSUser.Name;

                await pageThemeDraftRepo.InsertAsync(model);
                flag = true;

                return Json(new { success = flag, err = err });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
        }

        /// <summary>
        /// 修改配色
        /// </summary>
        /// <param name="isPublish">是否发布:0不发布，1发布</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.PageThemeEdit)]
        public async Task<JsonResult> PageThemeDoEdit(string postData,int isPublish,string remark)
        {
            var flag = false;
            var err = "";

            try
            {
                var now = DateTime.Now;
                var model = Newtonsoft.Json.JsonConvert.DeserializeObject<PageThemeDraft>(postData);
                if (model.MallID<=0)
                {
                    return Json(new { success = flag, err = "参数有误，无效的mallID！" });
                }
                if (string.IsNullOrWhiteSpace(model.ThemeCode))
                {
                    return Json(new { success = flag, err = "操作失败，未选择皮肤！" });
                }
                if (isPublish != 0 && isPublish != 1)
                {
                    return Json(new { success = flag, err = "参数有误！" });
                }

                #region 保存到草稿
                if (model.ID > 0)
                {//编辑
                    var orginModel = await pageThemeDraftRepo.GetAsync(t => t.ID == model.ID && t.MallID == model.MallID);
                    if (orginModel == null)
                    {
                        return Json(new { success = flag, err = "操作失败，找不到配色！" });
                    }
                    var oldomcc = orginModel.ToBsonDocument();

                    //不修改的部分
                    model.MallID = orginModel.MallID;
                    model.Status = orginModel.Status;//此处的修改不变更状态
                    model.CreateTime = orginModel.CreateTime;
                    model.CreatorID = orginModel.CreatorID;
                    model.Creator = orginModel.Creator;

                    //update
                    model.PublishState = isPublish;
                    model.UpdateTime = now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;                    

                    await pageThemeDraftRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
                }
                else
                {//新增
                    model.PublishState = isPublish;
                    model.CreateTime = now;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.Creator = Identity.CMSUser.Name;

                    model.UpdateTime = model.CreateTime;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;

                    await pageThemeDraftRepo.InsertAsync(model);
                }
                #endregion

                #region 发布
                if (model.PublishState == 1)
                {
                    await PublishPageTheme(model, remark);
                }
                #endregion
                flag = true;


                return Json(new { success = flag, err = err });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
        }
        
        private async Task PublishPageTheme(PageThemeDraft model,string remark)
        {
            var now = DateTime.Now;
            #region 保存到发布
            var pubModel = await pageThemeRepo.GetAsync(t => t.MallID == model.MallID);
            if (pubModel == null)
            {//新增
                pubModel = new PageTheme();
                pubModel.MallID = model.MallID;
                pubModel.PublishState = 1;
                pubModel.ThemeCode = model.ThemeCode;

                pubModel.CreateTime = now;
                pubModel.CreatorID = Identity.CMSUser.ID;
                pubModel.Creator = Identity.CMSUser.Name;

                pubModel.UpdateTime = now;
                pubModel.UpdatorID = Identity.CMSUser.ID;
                pubModel.Updator = Identity.CMSUser.Name;

                await pageThemeRepo.InsertAsync(pubModel);
            }
            else
            {//修改
                var oldomcc_pub = pubModel.ToBsonDocument();

                pubModel.PublishState = 1;
                pubModel.ThemeCode = model.ThemeCode;

                pubModel.UpdateTime = now;
                pubModel.UpdatorID = Identity.CMSUser.ID;
                pubModel.Updator = Identity.CMSUser.Name;

                await pageThemeRepo.UpdateAsync(t => t.ID == pubModel.ID, pubModel, oldomcc_pub);
            }

            #endregion

            #region 页面配色修改历史
            await AddPageThemeLog(pubModel, remark);
            #endregion

            //同时保存到Cache
            var cacheET = new CacheEntity.PageTheme_CE()
            {
                MallID = model.MallID,
                ThemeCode = model.ThemeCode
            };
            PageThemeCache.Instance.Set(cacheET);
            //同时更新到旧的redis中
            PageThemeOldCache.Instance.Set(cacheET);
        }

        /// <summary>
        /// 增加页面配色修改历史
        /// </summary>
        /// <param name="model"></param>
        /// <param name="remark"></param>
        private async Task AddPageThemeLog(PageTheme model,string remark)
        {
            var pageThemeLog = new PageThemeLog();
            pageThemeLog.MallID = model.MallID;
            pageThemeLog.ThemeCode = model.ThemeCode;
            pageThemeLog.Remark = remark;
            pageThemeLog.PublishState = model.PublishState;

            pageThemeLog.CreateTime = model.CreateTime;
            pageThemeLog.CreatorID = model.CreatorID;
            pageThemeLog.Creator = model.Creator;

            pageThemeLog.UpdateTime = model.UpdateTime;
            pageThemeLog.UpdatorID = model.UpdatorID;
            pageThemeLog.Updator = model.Updator;

            await pageThemeLogRepo.InsertAsync(pageThemeLog);
        }


        /// <summary>
        /// 发布配色
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.PageThemeEdit)]
        public async Task<JsonResult> PageThemePublish(long ID, string remark)
        {
            var flag = false;
            var err = "";
            if (ID <= 0)
            {
                return Json(new { success = flag, err = "无效的ID" });
            }

            try
            {
                var model = new PageTheme();
                var orginModel = await pageThemeRepo.GetAsync(t => t.ID == ID);
                if (orginModel == null)
                {
                    return Json(new { success = flag, err = "找不到配色" });
                }
                var oldomcc = orginModel.ToBsonDocument();

                //不修改的部分
                model.ID = orginModel.ID;
                model.MallID = orginModel.MallID;
                model.Status = orginModel.Status;//此处的修改不变更状态
                model.CreateTime = orginModel.CreateTime;
                model.CreatorID = orginModel.CreatorID;
                model.Creator = orginModel.Creator;
                model.ThemeCode = orginModel.ThemeCode;
                model.ThemeCssURL = orginModel.ThemeCssURL;

                //update
                model.PublishState = 1;
                model.UpdateTime = DateTime.Now;
                model.UpdatorID = Identity.CMSUser.ID;
                model.Updator = Identity.CMSUser.Name;

                await pageThemeRepo.UpdateAsync(t => t.ID == ID, model, oldomcc);
                flag = true;

                #region 页面配色修改历史
                await AddPageThemeLog(model, remark);
                #endregion

                return Json(new { success = flag, err = err });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
        }


        /// <summary>
        /// 页面配色历史
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PageTheme)]
        public ActionResult PageThemeLogList()
        {
            ViewBag.mallID = Identity.MallID;
            return View();
        }

        /// <summary>
        /// 页面配色历史
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PageTheme)]
        public async Task<ActionResult> PageThemeLogListView(long mallID, string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            long count = 0;
            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;

            ViewBag.List = await pageThemeLogRepo.GetListAsync(t => t.MallID == mallID && t.PublishState==1, sortExp: s => s.UpdateTime, sortType: SortType.Descending, limit: limit, skip: skip);
            count = await pageThemeLogRepo.CountAsync(t => t.MallID == mallID && t.PublishState == 1);
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            return View();
        }
        #endregion

        #region 图片管理
        #region 图标库
        public ActionResult IconList()
        {
            return View();
        }
        public async Task<ActionResult> IconListView(long mallID)
        {
            ViewBag.IconList = await iconRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
            return View();
        }

        public ActionResult IconUpload()
        {
            return View();
        }
        #endregion

        #endregion

    }


}

