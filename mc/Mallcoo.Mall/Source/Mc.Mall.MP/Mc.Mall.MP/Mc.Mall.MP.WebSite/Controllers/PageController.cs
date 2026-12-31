using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mc.Mall.Entity;
using Mc.Mall.Entity.PageBuild;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using Mc.Mall.MP.Business.PageBuild;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.Repository.Content;
using Mc.Mall.MP.Repository.PageBuild;
using Mc.Mall.MP.Repository.Picks;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using MongoDB.Bson;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Row = Mc.Mall.Entity.PageBuild.Row;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class PageController : BaseController
    {
        #region 仓储
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private IndexPageDraftRepo indexPageDraftRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IndexPageDraftRepo>();
            }
        }

        private IndexNavigatorDraftRepo indexNavigatorDraftRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IndexNavigatorDraftRepo>();
            }
        }

        private IndexPageLogRepo indexPageLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IndexPageLogRepo>();
            }
        }

        private AppTempleteRepo appTempleteRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AppTempleteRepo>();
            }
        }

        private CustomPageItemRepo customPageItemRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CustomPageItemRepo>();
            }
        }

        private static IndexPageRepo indexPageRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IndexPageRepo>();
            }
        }
        private static Repository.PageBuild.PageJsonRepo pageFinalJsonRepo
        {
            get
            {
                return RepositoryContainer.Resolve<Repository.PageBuild.PageJsonRepo>();
            }
        }

        private static Repository.PageBuild.RowRepo rowRepo
        {
            get
            {
                return RepositoryContainer.Resolve<Repository.PageBuild.RowRepo>();
            }
        }

        private static Repository.PageBuild.RowDraftRepo rowDraftRepo
        {
            get
            {
                return RepositoryContainer.Resolve<Repository.PageBuild.RowDraftRepo>();
            }
        }

        private static FocusPhotosRepo focusPhotosRepo
        {
            get
            {
                return RepositoryContainer.Resolve<FocusPhotosRepo>();
            }
        }

        private static FocusPhotosDraftRepo focusPhotosDraftRepo
        {
            get
            {
                return RepositoryContainer.Resolve<FocusPhotosDraftRepo>();
            }
        }

        private static ArticleCategoryRepo articleCategoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ArticleCategoryRepo>();
            }
        }

        private static PageMallRepo pageMallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PageMallRepo>();
            }
        }

        private static PageJsonRepo pageJsonRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PageJsonRepo>();
            }
        }

        /// <summary>
        /// 判断页面管理版本
        /// </summary>
        private PageNewEditionMallRepo newEditionPageRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PageNewEditionMallRepo>();
            }
        }
        #endregion

        private readonly string _DotJsonFile = HttpRuntime.AppDomainAppPath + "/Json/PageItemDotPath.json";
        private readonly string _EjsJsonFile = HttpRuntime.AppDomainAppPath + "/Json/PageItemEjsPath.json";

        private void ValidPageEdit(Entity.Mall mall, PlatForm platForm, PageType pageType)
        {
            var err = "";
            if (mall == null)
            {
                err = "此商场不存在或已冻结";
            }
            if (platForm == 0)
            {
                err = "参数有误！(platForm)";
            }
            if (pageType == 0)
            {
                err = "参数有误！(pageType)";
            }

            if (!string.IsNullOrWhiteSpace(err))
            {
                CommonBLL.GotoError(1, err);
            }
        }
        public static List<string> DeserializeHtmlList(string htmlListData, bool isTopDecode = false)
        {
            if (string.IsNullOrEmpty(htmlListData))
            {
                return new List<string>();
            }
            if (isTopDecode)
            {
                htmlListData = HttpUtility.UrlDecode(htmlListData);
            }

            var list = JsonConvert.DeserializeObject<List<string>>(htmlListData);
            if (list == null)
            {
                return new List<string>();
            }

            for (var i = 0; i < list.Count; i++)
            {
                if (!string.IsNullOrEmpty(list[i]))
                {
                    list[i] = HttpUtility.UrlDecode(list[i]);
                }
            }
            return list;
        }


        [CheckPermission(PermissionList.IndexPage)]
        public async Task<ActionResult> PageEdit(long? ID, PlatForm platForm, PageType pageType)
        {
            PageViewHelper.Init(_DotJsonFile, _EjsJsonFile);
            if (!(platForm == PlatForm.WeixinMini && pageType== PageType.WxMiniLogin))
            {
                var isNewEiditPage = await newEditionPageRepo.GetByMallID(mallID: Identity.MallID);
                if (isNewEiditPage)
                {
                    //跳转到介绍页面
                    //return GoPageDescription(mallId: Identity.MallID);

                    System.Web.HttpContext.Current.Response.Redirect($"/PageV2/PageList?mallID={Identity.MallID}&groupID=7");
                    System.Web.HttpContext.Current.Response.End();
                }
            }
            IsoDateTimeConverter timeFormat = new IsoDateTimeConverter();
            timeFormat.DateTimeFormat = "yyyy-MM-dd HH:mm:ss";
            var mallID = Identity.MallID;
            var userID = Identity.CMSUser.ID;
            var userName = Identity.CMSUser.Name;
            var mall = await mallRepo.GetAsync(Identity.MallID);

            //valid
            ValidPageEdit(mall, platForm, pageType);

            ViewBag.platForm = platForm;
            ViewBag.pageType = pageType;
            ViewBag.mallName = mall.Name;
            ViewBag.editAction = GetEditAction(platForm, pageType);

            var pageBuilder = new PageBuilder(mallID, userID, userName, WebConfig.PageJsonSettings);

            //线上数据
            if (!ID.HasValue || ID.Value == 0)
            {
                var vPage = await pageBuilder.PreparePage(mallID, platForm, pageType);

                ViewBag.OnlineModel = JsonConvert.SerializeObject(vPage, timeFormat);
            }
            #region 判断是否需要设置AppID
            ViewBag.isAppIdSetting = false;
            if ((platForm == PlatForm.WeixinMini) || (pageType == PageType.UCPage && platForm == PlatForm.WeiXin))
            {
                var info = await pageMallRepo.GetAsync(o => o.MallID == mallID);
                if (info != null)
                {
                    ViewBag.isAppIdSetting = true;
                }
            }
            #endregion

            //草稿数据
            //列表
            ViewBag.DraftList = await indexPageDraftRepo.GetList(Identity.MallID, platForm, pageType);
            long pageDraftID = 0;
            if (ID.HasValue && ID.Value > 0)
            {//编辑
                var vPageDraft = await pageBuilder.PreparePageDraft(mallID, ID.Value);
                if (vPageDraft == null)
                {
                    CommonBLL.GotoError(2, "参数有误");
                }
                ViewBag.DraftModel = JsonConvert.SerializeObject(vPageDraft, timeFormat);
                pageDraftID = vPageDraft.Page != null ? vPageDraft.Page.ID : 0;
            }
            ViewBag.ID = pageDraftID;

            //模板数据
            var newDataList = PageTemplateDataHelper.GetNewTmplDatas(mallID, platForm, pageType);
            var templateDataList = await PageTemplateDataHelper.GetPageTemplateDataList(Identity.MallID, platForm, null);

            ViewBag.NewDataListJson = JsonConvert.SerializeObject(newDataList, timeFormat);
            ViewBag.TemplateDataJson = JsonConvert.SerializeObject(templateDataList, timeFormat);

            //row组件模板
            var appTempleteList = await appTempleteRepo.GetListAsync(t => t.Status == Status.Normal && t.MallID == 0, sortExp: s => s.Rank);
            ViewBag.AppTempleteList = appTempleteList;
            ViewBag.AppTempleteListJson = JsonConvert.SerializeObject(appTempleteList, timeFormat);

            //自定义组件源
            var srcCustomList = await customPageItemRepo.GetListAsync(t => t.MallID == mallID && (t.UsedForType == 0 || t.UsedForType == (int)pageType) && t.Status == Status.Normal);
            ViewBag.srcCustomList = srcCustomList;

            return View("PageEdit");
        }

        /// <summary>
        /// 保存页面配置
        /// </summary>
        /// <param name="isPublish">是否发布:0不发布，1发布</param>
        /// <param name="isValidate">仅验证不保存</param>
        /// <param name="resListData">系统功能资源列表，列表中的资源对应次序为：导航条(1个)>>侧边栏按钮列表（多个）>>滚屏列表（多个）。不存在则在数组中存为null</param>
        /// <param name="rowResListData">通用行组件的系统功能资源列表</param>
        /// <param name="strPageItemList">提交数据中每个PageItem的PageAsse必须有值</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.IndexPage)]
        [ValidateInput(false)]
        [Raven.AspNet.MvcExtensions.Tracing.NonTracing]
        public async Task<JsonResult> PageDoEdit(string pageData, string strPageItemList, string resListData, string rowResListData, string bottomResListData, string userInfoResListData, string htmlListData, int isPublish, string remark, int isValidate, string appId = "")
        {
            //var isNewEiditPage = await newEditionPageRepo.GetByMallID(mallID: Identity.MallID);
            //if (isNewEiditPage)
            //{
            //    //跳转到介绍页面
            //    //System.Web.HttpContext.Current.Response.Redirect($"/Page/GoPageDescription?mallID={Identity.MallID}&groupID=7");
            //    //System.Web.HttpContext.Current.Response.End();
            //    return Json(new { success=false,err="页面管理已升级请在升级页处理" });
            //}

            var flag = false;
            var err = "";
            var mallID = Identity.MallID;
            long userID = Identity.CMSUser.ID;
            string userName = Identity.CMSUser.Name;
            appId = appId == "undefined" ? "" : appId;
            try
            {
                if (isValidate == 1)
                {//仅验证不保存
                    return Json(new { success = true, err = "" });
                }

                var pageBuilder = new PageBuilder(mallID, userID, userName, WebConfig.PageJsonSettings, appId);
                VPage vPage = null;
                if (isPublish == 1)
                {//保存并发布
                    var htmlList = DeserializeHtmlList(htmlListData);
                    if (!string.IsNullOrWhiteSpace(remark))
                    {
                        remark = remark.Replace("\r\n", "<br>").Replace("\n", "<br>");
                    }
                    vPage = await pageBuilder.SaveAndPublish(pageData, strPageItemList, resListData, rowResListData, bottomResListData, userInfoResListData, htmlList, remark);
                }
                else
                {//保存
                    vPage = await pageBuilder.SaveDraft(pageData, strPageItemList, resListData, rowResListData, bottomResListData, userInfoResListData);
                }
                flag = true;

                return Json(new { success = flag, err = err, data = vPage.Page.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
        }


        /// <summary>
        /// 直接发布已有配置
        /// </summary>
        /// <param name="ID">草稿配置ID</param>
        /// <param name="platForms">同步到其他的平台</param>
        /// <param name="syncName">同步到其他平台的配置名称，如果有同步则同时更新本平台的配置名称</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.IndexPage)]
        public async Task<JsonResult> PageDoPublish(long mallID, long ID, string remark, string htmlListData, List<PlatForm> syncPlatForms, string syncName, bool isTransfer = false, string appId = "")
        {
            //var isNewEiditPage = await newEditionPageRepo.GetByMallID(mallID: Identity.MallID);
            //if (isNewEiditPage)
            //{
            //    return Json(new { success = false, err = "页面管理已升级请在升级页处理" });
            //}

            var flag = false;
            var err = "";
            var userID = Identity.CMSUser.ID;
            var userName = Identity.CMSUser.Name;

            try
            {
                #region valid
                if (ID <= 0)
                {
                    return Json(new { sucess = flag, err = "id参数有误" });
                }

                if (syncPlatForms != null && syncPlatForms.Count > 0)
                {
                    var localModel = await indexPageDraftRepo.GetOne(ID);
                    if (localModel == null)
                    {
                        return Json(new { sucess = flag, err = "此配置不存在" });
                    }
                    if (localModel.MallID != mallID)
                    {
                        return Json(new { sucess = flag, err = "mallID与id参数不一致" });
                    }

                    syncPlatForms.RemoveAll(t => t == localModel.PlatForm);
                    if (syncPlatForms.Count == 0)
                    {
                        return Json(new { sucess = flag, err = "syncPlatForms参数有误" });
                    }

                    var checkPlatForms = new List<PlatForm>();
                    checkPlatForms.Add(localModel.PlatForm);
                    foreach (var t in syncPlatForms)
                    {
                        checkPlatForms.Add(t);
                    }

                    var isExists = await indexPageDraftRepo.ExistsName(mallID, ID, syncName, checkPlatForms, localModel.PageType);
                    if (isExists)
                    {
                        return Json(new { sucess = flag, err = "配置名称已存在，请修改名称" });
                    }
                }
                #endregion

                if (syncPlatForms == null || syncPlatForms.Count == 0)
                {
                    syncName = null;
                }
                var bLog = (isTransfer == false);
                var pageBuilder = new PageBuilder(mallID, userID, userName, WebConfig.PageJsonSettings, appId);
                var htmlList = DeserializeHtmlList(htmlListData, true);
                await pageBuilder.Publish(mallID, ID, htmlList, remark, null, syncName, bLog);

                //同步发布到其他平台
                if (syncPlatForms != null && syncPlatForms.Count > 0 && !string.IsNullOrEmpty(syncName))
                {
                    var tSyncPlatForms = syncPlatForms.Distinct().ToList();

                    //发布到其他平台
                    foreach (var platForm in tSyncPlatForms)
                    {
                        //复制草稿
                        var syncDraft = await pageBuilder.CopyAndSaveDraftExt(mallID, ID, syncName, platForm);
                        if (syncDraft == null || syncDraft.Page == null)
                        {
                            throw new Exception("同步失败,syncDraft为null");
                        }

                        await pageBuilder.Publish(mallID, syncDraft, htmlList, remark, platForm, syncName, bLog);
                    }
                }

                flag = true;

                return Json(new { success = flag, err = err });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.ToString() });
            }
        }

        /// <summary>
        /// 删除页面配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.IndexPage)]
        [HttpPost]
        public async Task<ActionResult> PageDoDelete(long id)
        {
            var isNewEiditPage = await newEditionPageRepo.GetByMallID(mallID: Identity.MallID);
            if (isNewEiditPage)
            {
                //跳转到介绍页面
                //System.Web.HttpContext.Current.Response.Redirect($"/Page/GoPageDescription?mallID={Identity.MallID}&groupID=7");
                //System.Web.HttpContext.Current.Response.End();
                return Json(new { success = false, err = "页面管理已升级请在升级页处理" });
            }
            var flag = false;
            long userID = Identity.CMSUser.ID;
            string userName = Identity.CMSUser.Name;

            try
            {
                if (id > 0)
                {
                    await indexPageDraftRepo.DeleteAsync(id, userID, userName);
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }


        [CheckPermission(PermissionList.IndexPage)]
        public async Task<JsonResult> DoCopy(long mallID, long ID, string settingName, List<PlatForm> platForms, PageType pageType, string appId = "")
        {
            var isNewEiditPage = await newEditionPageRepo.GetByMallID(mallID: Identity.MallID);
            if (isNewEiditPage)
            {
                return Json(new { success = false, err = "页面管理已升级请在升级页处理" });
            }

            var flag = false;
            var sMallID = Identity.MallID;
            var userID = Identity.CMSUser.ID;
            var userName = Identity.CMSUser.Name;

            try
            {
                if (mallID != sMallID)
                {
                    return Json(new { sucess = flag, err = "mallID参数有误" });
                }
                if (ID <= 0)
                {
                    return Json(new { sucess = flag, err = "id参数有误" });
                }
                if (string.IsNullOrWhiteSpace(settingName))
                {
                    return Json(new { sucess = flag, err = "请填写配置名称" });
                }
                if (platForms == null || platForms.Count == 0)
                {
                    return Json(new { sucess = flag, err = "请选择要复制到的平台" });
                }
                var tPlatForms = platForms.Distinct().ToList();
                var isExists = await indexPageDraftRepo.ExistsName(mallID, 0, settingName, platForms, pageType);
                if (isExists)
                {
                    return Json(new { sucess = flag, err = "配置名称已存在，请修改名称" });
                }

                var pageBuilder = new PageBuilder(mallID, userID, userName, WebConfig.PageJsonSettings, appId);
                await pageBuilder.CopyAndSaveDraft(mallID, ID, settingName, tPlatForms);
                flag = true;
            }
            catch (Exception ex)
            {
                return Json(new { sucess = flag, err = ex.Message });
            }
            return Json(new { success = flag });
        }


        private string GetEditAction(PlatForm platForm, PageType pageType)
        {
            var indexPageDict = new Dictionary<PlatForm, string> {
                { PlatForm.WeiXin, "IndexPageEdit" },
                { PlatForm.Ali, "AliIndexPageEdit" },
                { PlatForm.WeixinMini, "WeixinMiniIndexPageEdit" },
            };
            var editAction = "";
            if (pageType == PageType.IndexPage)
            {
                if (indexPageDict.ContainsKey(platForm))
                {
                    editAction = indexPageDict[platForm];
                }
            }
            else if (pageType == PageType.UCPage)
            {
                editAction = "UserCenterSettingEdit";
            }
            else if (pageType == PageType.WxMiniLogin)
            {
                editAction = "WxMiniLoginIndexPageEdit";
            }

            return editAction;
        }

        /// <summary>
        /// 页面草稿列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.IndexPage)]
        public async Task<ActionResult> PageListView(long mallID, PlatForm platForm, PageType pageType, string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 10, bool isAppIdSetting = false)
        {
            ViewBag.platForm = platForm;
            ViewBag.pageType = pageType;
            ViewBag.editAction = GetEditAction(platForm, pageType);

            long count = 0;
            ViewBag.List = await indexPageDraftRepo.GetList(mallID, platForm, pageType, sf, sd, jsFunc, pageIndex, pageSize);
            count = await indexPageDraftRepo.GetCount(mallID, platForm, pageType);
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.isAppIdSetting = isAppIdSetting;
            return View();
        }


        /// <summary>
        /// 配置历史
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.IndexPage)]
        public ActionResult PageLogList(PlatForm platForm, PageType pageType)
        {
            ViewBag.mallID = Identity.MallID;
            ViewBag.platForm = platForm;
            ViewBag.pageType = pageType;
            return View("PageLogList");
        }

        /// <summary>
        /// 配置历史
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.IndexPage)]
        public async Task<ActionResult> PageLogListView(long mallID, PlatForm platForm, PageType pageType, string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            long count = 0;
            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;

            ViewBag.List = await indexPageLogRepo.GetList(mallID, platForm, pageType, sf, sd, jsFunc, pageIndex, pageSize);
            count = await indexPageLogRepo.GetCount(mallID, platForm, pageType);
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            return View();
        }


        /// <summary>
        /// 是否已存在配置名称
        /// </summary>
        [CheckPermission(PermissionList.IndexPage)]
        public async Task<JsonResult> ExistsPageSettingName(long mallID, long ID, string name, PlatForm platForm, PageType pageType)
        {
            var isExists = await indexPageDraftRepo.ExistsName(mallID, ID, name, platForm, pageType);
            return Json(new { success = true, err = "", data = isExists });
        }

        /// <summary>
        /// 是否已存在配置名称
        /// </summary>
        [CheckPermission(PermissionList.IndexPage)]
        public async Task<JsonResult> ExistsPageSettingNames(long mallID, long ID, string name, List<PlatForm> platForms, PageType pageType)
        {
            var isExists = await indexPageDraftRepo.ExistsName(mallID, ID, name, platForms, pageType);
            return Json(new { success = true, err = "", data = isExists });
        }

        /// <summary>
        /// 获取页面默认配置数据
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.IndexPage)]
        public async Task<JsonResult> GetPageDataDefault(long mallID, PlatForm platForm, PageType pageType)
        {
            var flag = false;
            var err = "";
            var userID = Identity.CMSUser.ID;
            var userName = Identity.CMSUser.Name;

            try
            {
                var defaultData = await PageTemplateDataHelper.GetPageDataDefault(mallID, platForm, pageType);

                flag = true;
                return Json(new { success = flag, err = err, data = defaultData });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
        }


        /// <summary>
        /// 用于直接发布时生成htmlcode
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.IndexPage)]
        public async Task<JsonResult> GetPageDraftData(long ID, PlatForm platForm)
        {
            var flag = false;
            var err = "";
            IsoDateTimeConverter timeFormat = new IsoDateTimeConverter();
            timeFormat.DateTimeFormat = "yyyy-MM-dd HH:mm:ss";
            var mallID = Identity.MallID;
            var userID = Identity.CMSUser.ID;
            var userName = Identity.CMSUser.Name;

            var pageBuilder = new PageBuilder(mallID, userID, userName, WebConfig.PageJsonSettings);

            var vPage = await pageBuilder.PreparePageDraft(mallID, ID);
            var vPageData = JsonConvert.SerializeObject(vPage, timeFormat);
            return Json(new { success = flag, err = err, data = vPageData });
        }

        #region 首页配置
        [CheckPermission(PermissionList.IndexPage)]
        public Task<ActionResult> IndexPageEdit(long? ID, PlatForm platForm = PlatForm.WeiXin)
        {
            return PageEdit(ID, platForm, PageType.IndexPage);
        }

        [CheckPermission(PermissionList.AliIndexPage)]
        public Task<ActionResult> AliIndexPageEdit(long? ID)
        {
            return PageEdit(ID, PlatForm.Ali, PageType.IndexPage);
        }

        [CheckPermission(PermissionList.IndexPage)]
        public Task<ActionResult> WeixinMiniIndexPageEdit(long? ID)
        {
            return PageEdit(ID, PlatForm.WeixinMini, PageType.IndexPage);
        }
        [CheckPermission(PermissionList.IndexPage)]
        public Task<ActionResult> WxMiniLoginIndexPageEdit(long? ID)
        {
            return PageEdit(ID, PlatForm.WeixinMini, PageType.WxMiniLogin);
        }
        #endregion

        #region 个人中心
        [CheckPermission(PermissionList.UserCenterSetting)]
        public Task<ActionResult> UserCenterSettingEdit(long? ID, PlatForm platForm = PlatForm.WeiXin)
        {
            return PageEdit(ID, platForm, PageType.UCPage);
        }

        [CheckPermission(PermissionList.UserCenterSetting)]
        public ActionResult UcPageLogList(PlatForm platForm, PageType pageType)
        {
            return PageLogList(platForm, pageType);
        }
        #endregion

        #region cache for check
        [CheckPermission(PermissionList.IndexPage)]
        public JsonResult GetPageCache(long mallID, PlatForm t = PlatForm.WeiXin, PageType p = PageType.IndexPage,string appId="")
        {
            if (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                return null;
            }

            try
            {
                var aCache = Cache.IndexPageCache.Instance.Get(mallID, t, p, appId);
                return Json(new { success = true, err = aCache }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [CheckPermission(PermissionList.IndexPage)]
        public JsonResult GetUcPageCache(long mallID)
        {
            return GetPageCache(mallID, PlatForm.WeiXin, PageType.UCPage);
        }

        [CheckPermission(PermissionList.IndexPage)]
        public JsonResult GetPageJsonCache(long mallID, PlatForm t = PlatForm.WeiXin, PageType p = PageType.IndexPage)
        {
            if (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                return null;
            }

            try
            {
                var aCache = Cache.IndexPageJsonCache.Instance.Get(mallID, t, p);
                return Json(new { success = true, err = aCache }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        [CheckPermission(PermissionList.IndexPage)]
        public async Task<JsonResult> InitPageJson(long? mallID)
        {
            if (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                return null;
            }

            var flag = true;
            var logList = new List<string>();

            logList.Add("-----BEGIN-----");
            var platForm = PlatForm.WeiXin;
            var pageType = PageType.IndexPage;
            var ignoreList = await pageFinalJsonRepo.GetListAsync(t => t.Status == Status.Normal && t.PlatForm == platForm && t.PageType == pageType);
            var ignoreMallIDs = ignoreList.Select(t => t.MallID).ToArray();

            var list = await indexPageRepo.GetListAsync(t => t.Status == Status.Normal && t.PlatForm == platForm && t.PageType == pageType && !ignoreMallIDs.Contains(t.MallID), sortExp: s => s.MallID);
            if (mallID.HasValue)
            {
                list = list.Where(t => t.MallID == mallID.Value).ToList();
            }
            logList.Add(string.Format("-----count:{0}-----", list.Count));
            foreach (var page in list)
            {
                logList.Add(string.Format("-----mallID:{0}-----", page.MallID));
                await InitPageJsonOne(page.MallID, platForm, pageType);
            }

            logList.Add("-----END-----");

            return Json(new { success = flag, err = "", data = logList }, JsonRequestBehavior.AllowGet);
        }


        private async Task InitPageJsonOne(long mallID, PlatForm platForm, PageType pageType)
        {
            var userID = Identity.CMSUser.ID;
            var userName = Identity.CMSUser.Name;
            var pageBuilder = new PageBuilder(mallID, userID, userName, WebConfig.PageJsonSettings);
            var vPage = await pageBuilder.PreparePage(mallID, platForm, pageType);

            var publishBuilder = new PublishBuilder();
            await publishBuilder.SavePageJson(vPage, WebConfig.PageJsonSettings, userID, userName);
        }


        #region 获取内容管理分类
        /// <summary>
        /// 获取内容管理分类
        /// </summary>
        /// <param name="parentId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.IndexPage)]
        public async Task<JsonResult> GetContentCategory(long mallID, long parentId = 0)
        {
            var data = await articleCategoryRepo.GetListAsync(mallID, 1, parentId, false);
            if (parentId == 0 && data != null && data.Count > 0)
            {
                var info = data.FirstOrDefault();
                data = await articleCategoryRepo.GetListAsync(mallID, 1, info.ID, false);
            }
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region 添加或者删除PageMall

        public async Task<string> PageMallAdd(long mallId)
        {
            if (Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                var info = await pageMallRepo.GetAsync(o => o.MallID == mallId);
                if (info != null)
                {
                    return "已存在";
                }
                await pageMallRepo.InsertAsync(new Entity.Picks.PageMall
                {
                    MallID = mallId
                });
                return "添加成功";
            }
            return "";
        }

        public async Task<string> PageMallDelete(long mallId) {
            if (Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                var info = await pageMallRepo.GetAsync(o => o.MallID == mallId);
                if (info == null)
                {
                    return "不存在";
                }
                await pageMallRepo.DeleteOneAsync(o=>o.MallID==mallId);
                return "删除成功";
            }
            return "";
        }

        #endregion

        #region 页面管理2.0 刷新老数据
        [CheckPermission(PermissionList.IndexPage)]
        public async Task<JsonResult> InitPageRowOldData(int type = 1, long? mallId = null, bool isMiss = true)
        {
            if (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                return null;
            }
            var mallIds = await GetMallIds(type, mallId);
            string errMsg = string.Empty;
            bool isSuccess = true;
            List<string> logsList = new List<string>();
            logsList.Add("-----Begin-----");
            logsList.Add(string.Format("-----Type:{0}-----", type));
            try
            {
                if (type == 1)
                {
                    var rows = await rowRepo.GetListAsync(o => mallIds.Contains(o.MallID) && !rowTemplatIds.Contains(o.TemplateID) && o.PlatForm == PlatForm.WeixinMini && o.Status != Status.Deleted);
                    if (isMiss)
                    {
                        rows = rows.Where(o => o.UpdateTime < Convert.ToDateTime("2019-10-18 09:00:00")).ToList();
                    }
                    var list = await InitRow(rows);
                    logsList.AddRange(list);
                }
                else
                {
                    var rows = await rowDraftRepo.GetListAsync(o => mallIds.Contains(o.MallID) && !rowTemplatIds.Contains(o.TemplateID) && o.PlatForm == PlatForm.WeixinMini && o.Status != Status.Deleted);
                    if (isMiss)
                    {
                        rows = rows.Where(o => o.UpdateTime < Convert.ToDateTime("2019-10-18 09:00:00")).ToList();
                    }
                    var list = await InitRow(rows);
                    logsList.AddRange(list);
                }
            }
            catch (Exception ex)
            {
                isSuccess = false;
                errMsg = ex.Message;
            }
            logsList.Add("-------End------");
            return Json(new { isSuccess, errMsg, data = logsList }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 修改滚屏组件数据
        /// </summary>
        /// <param name="type">1 主表 2草稿表</param>
        /// <param name="status">0 改成0px  1 改成16px</param>
        /// <param name="mallId">有值表示刷某个商场</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.IndexPage)]
        public async Task<JsonResult> InitRowNewData(int type = 1, int status = 0, long? mallId = null)
        {
            if (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                return null;
            }
            var mallIds = await GetMallIds(type, mallId);
            string errMsg = string.Empty;
            bool isSuccess = true;
            List<string> logsList = new List<string>();
            logsList.Add("-----Begin-----");
            logsList.Add(string.Format("-----Type:{0}-----", type));
            try
            {
                if (type == 1)
                {
                    var rows = await rowRepo.GetListAsync(o => mallIds.Contains(o.MallID) && rowTemplatIds.Contains(o.TemplateID) && o.PlatForm == PlatForm.WeixinMini && o.Status != Status.Deleted);
                    var list = await InitRow(rows, status);
                    logsList.AddRange(list);
                }
                else
                {
                    var rows = await rowDraftRepo.GetListAsync(o => mallIds.Contains(o.MallID) && rowTemplatIds.Contains(o.TemplateID) && o.PlatForm == PlatForm.WeixinMini && o.Status != Status.Deleted);
                    var list = await InitRow(rows, status);
                    logsList.AddRange(list);
                }
            }
            catch (Exception ex)
            {
                isSuccess = false;
                errMsg = ex.Message;
            }
            logsList.Add("-------End------");
            return Json(new { isSuccess, errMsg, data = logsList }, JsonRequestBehavior.AllowGet);
        }
        /// <summary>
        /// 刷滚屏模块表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.IndexPage)]
        public async Task<JsonResult> InitPageFPhotoOldData(int type = 1, long? mallId = null)
        {
            if (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                return null;
            }
            var mallIds = await GetMallIds(type, mallId);
            string errMsg = string.Empty;
            bool isSuccess = true;
            List<string> logsList = new List<string>();
            logsList.Add("-----Begin-----");
            logsList.Add(string.Format("-----Type:{0}-----", type));
            try
            {
                if (type == 1)
                {
                    var rows = await focusPhotosRepo.GetListAsync(o => mallIds.Contains(o.MallID) && o.PlatForm == PlatForm.WeixinMini && o.Status != Status.Deleted);
                    var list = await InitFPhoto(rows);
                    logsList.AddRange(list);
                }
                else
                {
                    var rows = await focusPhotosDraftRepo.GetListAsync(o => mallIds.Contains(o.MallID) && o.PlatForm == PlatForm.WeixinMini && o.Status != Status.Deleted);
                    var list = await InitFPhoto(rows);
                    logsList.AddRange(list);
                }
            }
            catch (Exception ex)
            {
                isSuccess = false;
                errMsg = ex.Message;
            }
            logsList.Add("-------End------");
            return Json(new { isSuccess, errMsg, data = logsList }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 修改图文滚动模板组件数据
        /// </summary>
        /// <param name="type">1 主表 2草稿表</param>
        /// <param name="status">0 改成0px  1 改成16px</param>
        /// <param name="mallId">有值表示刷某个商场</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.IndexPage)]
        public async Task<JsonResult> InitSpecRowData(int type = 1, long? mallId = null)
        {
            if (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                return null;
            }
            var mallIds = await GetMallIds(type, mallId);
            string errMsg = string.Empty;
            bool isSuccess = true;
            List<string> logsList = new List<string>();
            logsList.Add("-----Begin-----");
            logsList.Add(string.Format("-----Type:{0}-----", type));
            try
            {
                if (type == 1)
                {
                    var rows = await rowRepo.GetListAsync(o => mallIds.Contains(o.MallID) && o.PlatForm == PlatForm.WeixinMini && o.TemplateID == 118 && o.Status != Status.Deleted);
                    var list = await InitSpecRow(rows);
                    logsList.AddRange(list);
                }
                else
                {
                    var rows = await rowDraftRepo.GetListAsync(o => mallIds.Contains(o.MallID) && o.PlatForm == PlatForm.WeixinMini && o.TemplateID == 118 && o.Status != Status.Deleted);
                    var list = await InitSpecRow(rows);
                    logsList.AddRange(list);
                }

            }
            catch (Exception ex)
            {
                isSuccess = false;
                errMsg = ex.Message;
            }
            logsList.Add("-------End------");
            return Json(new { isSuccess, errMsg, data = logsList }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 刷页面总配置表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.IndexPage)]
        public async Task<JsonResult> InitPageJsonOldData(long? mallId = null)
        {
            if (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                return null;
            }
            string errMsg = string.Empty;
            bool isSuccess = true;
            List<string> logsList = new List<string>();
            try
            {
                var mallIds = await GetMallIds(3, mallId);

                logsList.Add("-----Begin-----");
                foreach (var item in mallIds)
                {
                    await InitPageJsonOne(item, PlatForm.WeixinMini, PageType.IndexPage);
                    //var indexPages = await indexPageDraftRepo.GetListAsync(o => o.PlatForm == PlatForm.WeixinMini && o.PageType == PageType.IndexPage && o.MallID == item && o.Status != Status.Deleted);
                    //var pageBuilder = new PageBuilder(item, Identity.CMSUser.ID, Identity.CMSUser.Name, WebConfig.PageJsonSettings);
                    //foreach (var it in indexPages)
                    //{
                    logsList.Add(string.Format("-------MallID:{0}-------", item));
                    //     var Page = await pageBuilder.PreparePage(item, it.ID);
                    //    await Page.Save();
                    //}


                }

            }
            catch (Exception ex)
            {
                isSuccess = false;
                errMsg = ex.Message;
            }
            logsList.Add("-------End------");
            return Json(new { isSuccess, errMsg, data = logsList }, JsonRequestBehavior.AllowGet);
        }



        private Entity.PageBuild.Attribute attributeRadius = new Entity.PageBuild.Attribute()
        {
            Name = "sub-border-radius",
            Value = "12px"
        };
        private Entity.PageBuild.Attribute attributeRadiusDefault = new Entity.PageBuild.Attribute()
        {
            Name = "sub-border-radius",
            Value = "0px"
        };
        private Entity.PageBuild.Attribute attributeBorder = new Entity.PageBuild.Attribute()
        {
            Name = "sub-border",
            Value = "1px solid #f2f2f2"
        };
        private Entity.PageBuild.Attribute attributeBorderDefault = new Entity.PageBuild.Attribute()
        {
            Name = "sub-border",
            Value = "0px solid #f2f2f2"
        };
        private Entity.PageBuild.Attribute attributeTwoSilde1 = new Entity.PageBuild.Attribute()
        {
            Name = "padding-left",
            Value = "16px"
        };
        private Entity.PageBuild.Attribute attributeTwoSilde1Default = new Entity.PageBuild.Attribute()
        {
            Name = "padding-left",
            Value = "11px"
        };
        private Entity.PageBuild.Attribute attributeTwoSilde2 = new Entity.PageBuild.Attribute()
        {
            Name = "padding-right",
            Value = "16px"
        };
        private Entity.PageBuild.Attribute attributeTwoSilde2Default = new Entity.PageBuild.Attribute()
        {
            Name = "padding-right",
            Value = "11px"
        };
        private Entity.PageBuild.Attribute attributeBetween = new Entity.PageBuild.Attribute()
        {
            Name = "margin-between",
            Value = "10px"
        };
        private Entity.PageBuild.Attribute attributeBetweenDefault = new Entity.PageBuild.Attribute()
        {
            Name = "margin-between",
            Value = "0px"
        };
        private async Task<List<string>> InitRow<T>(List<T> rows, int status = 0) where T : Row
        {
            List<string> logsList = new List<string>();
            foreach (var item in rows)
            {

                var isUpdate = SetAttributes(item.Attributes, status);
                if (isUpdate)
                {
                    logsList.Add(string.Format("----MallID:{0};ID:{1}", item.MallID, item.ID));
                    var bson = item.ToBsonDocument();
                    if (typeof(T) == typeof(Row))
                    {
                        await rowRepo.UpdateAsync(item, bson, Identity.CMSUser.ID, Identity.CMSUser.Name);
                    }
                    else if (typeof(T) == typeof(RowDraft))
                    {
                        await rowDraftRepo.UpdateAsync(item, bson, Identity.CMSUser.ID, Identity.CMSUser.Name);
                    }
                }

            }
            return logsList;
        }
        private async Task<List<string>> InitRow<T>(List<T> rows) where T : Row
        {
            List<string> logsList = new List<string>();
            foreach (var item in rows)
            {

                var isUpdate = SetAttributes(item.Attributes, item.TemplateID);
                if (isUpdate)
                {
                    logsList.Add(string.Format("----MallID:{0};ID:{1}", item.MallID, item.ID));
                    var bson = item.ToBsonDocument();
                    if (typeof(T) == typeof(Row))
                    {
                        await rowRepo.UpdateAsync(item, bson, Identity.CMSUser.ID, Identity.CMSUser.Name);
                    }
                    else if (typeof(T) == typeof(RowDraft))
                    {
                        await rowDraftRepo.UpdateAsync(item, bson, Identity.CMSUser.ID, Identity.CMSUser.Name);
                    }
                }

            }
            return logsList;
        }

        private async Task<List<string>> InitFPhoto<T>(List<T> rows) where T : FocusPhotos
        {
            List<string> logsList = new List<string>();
            foreach (var item in rows)
            {
                if (item.Attributes == null)
                {
                    item.Attributes = new List<Entity.PageBuild.Attribute>();
                }
                var isUpdate = SetAttributes(item.Attributes);
                if (isUpdate)
                {
                    logsList.Add(string.Format("----MallID:{0};ID:{1}", item.MallID, item.ID));
                    var bson = item.ToBsonDocument();
                    if (typeof(T) == typeof(FocusPhotos))
                    {
                        await focusPhotosRepo.UpdateAsync(item, bson, Identity.CMSUser.ID, Identity.CMSUser.Name);
                    }
                    else if (typeof(T) == typeof(FocusPhotosDraft))
                    {
                        await focusPhotosDraftRepo.UpdateAsync(item, bson, Identity.CMSUser.ID, Identity.CMSUser.Name);
                    }
                }


            }
            return logsList;
        }

        private async Task<List<string>> InitSpecRow<T>(List<T> rows) where T : Row
        {
            List<string> logsList = new List<string>();
            foreach (var item in rows)
            {
                var isUpdate = SetSpecAttributes(item.Attributes);
                if (isUpdate)
                {
                    logsList.Add(string.Format("----MallID:{0};ID:{1}", item.MallID, item.ID));
                    var bson = item.ToBsonDocument();
                    if (typeof(T) == typeof(Row))
                    {
                        await rowRepo.UpdateAsync(item, bson, Identity.CMSUser.ID, Identity.CMSUser.Name);
                    }
                    else if (typeof(T) == typeof(RowDraft))
                    {
                        await rowDraftRepo.UpdateAsync(item, bson, Identity.CMSUser.ID, Identity.CMSUser.Name);
                    }
                }

            }
            return logsList;
        }
        private List<long> noBetween = new List<long> {///没有间隔
            122, 123, 107, 108, 127, 128, 114, 118, 126
        };
        private List<long> noSilde = new List<long> {///没有左右边距
            122, 123,  108,  118
        };
        private List<long> noBorder = new List<long> {///没有描边
            122, 123
        };
        private List<long> noBorderR = new List<long> {///没有圆角
            122, 123
        };

        private List<long> rowTemplatIds = new List<long>///滚动模板
        {
            119,120,121,126

        };

        private bool SetAttributes(List<Entity.PageBuild.Attribute> attributes)
        {
            var isRadius = attributes.FirstOrDefault(o => o.Name == "sub-border-radius") != null;
            var isBorder = attributes.FirstOrDefault(o => o.Name == "sub-border") != null;
            var isTwoSilde = attributes.FirstOrDefault(o => o.Name == "padding-left") != null;
            var isBetween = attributes.FirstOrDefault(o => o.Name == "margin-between") != null;

            if (!isRadius)
            {
                attributes.Add(attributeRadius);
            }
            if (!isTwoSilde)
            {
                attributes.Add(attributeTwoSilde1);
                attributes.Add(attributeTwoSilde2);
            }
            if (!isBorder)
            {
                attributes.Add(attributeBorder);
            }
            if (!isBetween)
            {
                attributes.Add(attributeBetween);
            }
            if (!isBetween || !isBorder || !isTwoSilde || !isRadius)
            {
                return true;
            }
            return false;
        }
        private bool SetAttributes(List<Entity.PageBuild.Attribute> attributes, long templateId)
        {
            var isRadius = attributes.FirstOrDefault(o => o.Name == "sub-border-radius") != null;
            var isBorder = attributes.FirstOrDefault(o => o.Name == "sub-border") != null;
            var isTwoSilde = attributes.FirstOrDefault(o => o.Name == "padding-left") != null;
            var isBetween = attributes.FirstOrDefault(o => o.Name == "margin-between") != null;

            if (!isRadius)
            {
                if (noBorderR.IndexOf(templateId) > -1)
                {
                    attributes.Add(attributeRadiusDefault);
                }
                else
                {
                    attributes.Add(attributeRadius);
                }
            }


            if (!isTwoSilde)
            {
                if (rowTemplatIds.IndexOf(templateId) == -1)
                {
                    if (noSilde.IndexOf(templateId) > -1)
                    {
                        attributes.Add(attributeTwoSilde1Default);
                        attributes.Add(attributeTwoSilde2Default);
                    }
                    else
                    {
                        attributes.Add(attributeTwoSilde1);
                        attributes.Add(attributeTwoSilde2);
                    }
                }
            }

            if (!isBorder)
            {
                if (noBorder.IndexOf(templateId) > -1)
                    attributes.Add(attributeBorderDefault);
                else
                    attributes.Add(attributeBorder);
            }

            if (!isBetween)
            {
                if (noBetween.IndexOf(templateId) > -1)
                    attributes.Add(attributeBetweenDefault);
                else
                    attributes.Add(attributeBetween);
            }

            if (!isBetween || !isBorder || !isTwoSilde || !isRadius)
            {
                return true;
            }
            return false;
        }

        private bool SetAttributes(List<Entity.PageBuild.Attribute> attributes, int status = 0)
        {
            var isTwoSilde = true;
            var info = attributes.FirstOrDefault(o => o.Name == "padding-left");
            if (attributes != null && attributes.Count > 0)
            {
                foreach (var item in attributes)
                {
                    if ((item.Name == "padding-left" || item.Name == "padding-right"))
                    {

                        item.Value = status == 0 ? "0px" : "16px";
                        isTwoSilde = false;
                    }

                }
            }


            if (!isTwoSilde)
            {
                return true;
            }
            return false;
        }


        private bool SetSpecAttributes(List<Entity.PageBuild.Attribute> attributes, long templateId = 118)
        {
            bool isUpdate = false;
            var infoL = attributes.FirstOrDefault(o => o.Name == "padding-left");
            if (infoL == null)
            {
                attributes.Add(attributeTwoSilde1Default);
                attributes.Add(attributeTwoSilde2Default);
                isUpdate = true;
            }
            else
            {
                var infoR = attributes.FirstOrDefault(o => o.Name == "padding-right");
                if (infoL.Value == "0px")
                {
                    infoL.Value = "11px";
                    infoR.Value = "11px";
                    isUpdate = true;
                }
            }
            return isUpdate;
        }


        private async Task<List<long>> GetMallIds(long type = 1, long? mallid = null, PlatForm platForm = PlatForm.WeixinMini)
        {
            if (mallid.HasValue)
            {
                return new List<long> { mallid.Value };
            }
            if (type == 1)
            {
                return (await indexPageRepo.GetListAsync(o => o.PlatForm == platForm)).Select(o => o.MallID).ToList();
            }
            else if (type == 2)
            {
                return (await indexPageDraftRepo.GetListAsync(o => o.PlatForm == platForm)).Select(o => o.MallID).ToList();

            }
            else
            {
                return (await pageFinalJsonRepo.GetListAsync(o => o.PageType == PageType.IndexPage && o.PlatForm == platForm)).Select(o => o.MallID).ToList();
            }

        }
        #endregion

        #region  获取商场集团下所有商场
        /// <summary>
        /// 获取商场所属集团下所有有效商场
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="id">配置ID</param>
        /// <returns></returns>
        public async Task<ViewResult> MallShow(long mallID,long id)
        {
            // 城市分组后的列表数据
            var canSelMallListModel = new List<Models.CanSelMallListModel>();

            // 选择的商场ID集合
            var selectedMallIDList = new List<long>();
            // 可选择的商场列表
            List<Entity.Mall> malllist = new List<Entity.Mall>();

            #region 查询已选择的商场 侧边栏 且样式选择4 时
            // 查询首页模板配置信息
            var model = await indexPageDraftRepo.GetIndexPageDraftByID(id: id, mallID: mallID);
            // 是侧边栏时 进行下一步
            if (model != null && model.PageItemList != null && model.PageItemList.Count > 0)
            {
                // 查询侧边栏信息 头部导航只能有一个  
                var findNavigatorItem = model.PageItemList.Find(x => x.PageAsse == PageAsse.Navigator);
                if (findNavigatorItem != null)
                {
                    // 通过导航ID查询导航栏信息数据
                    var navigatorItem = await indexNavigatorDraftRepo.GetNavigatorDraftByID(id: findNavigatorItem.PageAsseID);
                    if (navigatorItem != null && navigatorItem.HasSideBar && navigatorItem.SideBar == PageSideBar.Style4)
                    {
                        #region 开启了侧边栏 并且侧边栏样式为 样式4

                        #region 获取选择的商场数据
                        if (navigatorItem.MallIDList != null && navigatorItem.MallIDList.Count > 0)
                        {
                            selectedMallIDList = navigatorItem.MallIDList;
                        }
                        #endregion

                        #endregion
                    }
                }
            }

            #region 查询可以选择的商场列表数据 并以城市分组

            #region 查询商场数据
            var mall = await mallRepo.GetAsync(t => t.ID == mallID && t.Status == Enum.Status.Normal);
            if (mall != null)
            {
                #region 根据商场集团Id查询
                malllist = await mallRepo.GetListAsync(t => t.GroupID == mall.GroupID && t.Status == Enum.Status.Normal, includeFieldExp: s => new { s.ID, s.Name, s.City, s.CityID });
                #endregion
            }
            #endregion

            #region 如果商场数据存在
            if (malllist != null && malllist.Count > 0)
            {
                var mallGroupList = malllist.GroupBy(x => x.City).ToList();
                #region 拼接数据展示返回值
                Models.CanSelMallListModel cityMall;
                foreach (IGrouping<string, Entity.Mall> item in mallGroupList)
                {
                    List<Models.MallSimpleViewModel> mallInCityList = new List<Models.MallSimpleViewModel>();
                    Models.MallSimpleViewModel mallSimpleViewModel;
                    cityMall = new Models.CanSelMallListModel();
                    cityMall.City = item.Key;
                    var mallInCityGroupList = item.OrderBy(x => x.ID).ToList();
                    foreach (var mallItem in mallInCityGroupList)
                    {
                        mallSimpleViewModel = new Models.MallSimpleViewModel();
                        mallSimpleViewModel.MallID = mallItem.ID;
                        mallSimpleViewModel.MallName = mallItem.Name;
                        mallInCityList.Add(mallSimpleViewModel);
                    }
                    cityMall.MallList = mallInCityList;
                    canSelMallListModel.Add(cityMall);
                }
                #endregion
            }
            #endregion

            #endregion

            #endregion
            // 可选择商场
            ViewBag.CanSelMallList = canSelMallListModel;
            // 已选择商场
            ViewBag.SelectedMallIdList = selectedMallIDList;
            return View();
        }
        #endregion


        #region 新版页面管理升级后进入此页面
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public ActionResult GoPageDescription(long mallId)
        {
            ViewBag.MallID = mallId;
            return View();
        }

        #endregion

        /// <summary>
        /// 获取微信小程序
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public JsonResult GetAppletConfig(long mallID)
        {
            var list = new List<AppletTempForm>();
            APIResponse<List<WxMiniAppModel>> weAppResult = Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.AcquireWxMiniAppList(new GetWxMiniAppRequest
            {
                MallID = mallID,
                LiteAppType = 1  //查询微信小程序
            });
            if (weAppResult.Code == ApiReponseCode.Success && weAppResult.Data != null && weAppResult.Data.Count > 0)
            {
                foreach(var item in weAppResult.Data)
                {
                    bool isAdd = true;
                    if(list != null && list.Count > 0)
                    {
                        var appletEn = list.Find(x => x.AppletAppId == item.AppID);
                        if(appletEn != null)
                        {
                            isAdd = false;
                        }
                    }
                    if(isAdd)
                    {
                        list.Add(new AppletTempForm()
                        {
                            IsOpenQuickLogin = false,
                            AppletAppId = item.AppID,
                            AppletAppName = item.Name
                        });
                    }
                }
            }
            return Json(new {data = list });
        }


    }

}