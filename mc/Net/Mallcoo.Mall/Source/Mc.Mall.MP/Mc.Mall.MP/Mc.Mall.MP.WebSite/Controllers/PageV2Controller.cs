using Mc.Mall.MP.Business.PageBuildV2;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.Mall.Enum.PageBuild;
using Mc.Mall.MP.WebSite.Models.PageV2;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mallcoo.LiteApp.Code;
using Mc.Mall.Entity;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System.Text.RegularExpressions;
using System.Web.Helpers;
using Mc.Mall.MP.Repository.Content;
using Mc.Mall.Service.ContractModel;
using Mc.Mall.MP.WebSite.Models;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class PageV2Controller : BaseController
    {
        #region 仓储
        /// <summary>
        /// 商场仓储
        /// </summary>
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        /// <summary>
        /// 主页草稿
        /// </summary>
        private IndexPageDraftRepo indexPageDraftRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IndexPageDraftRepo>();
            }
        }

        /// <summary>
        /// 变更日志
        /// </summary>
        private IndexPageLogRepo indexPageLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IndexPageLogRepo>();
            }
        }
        /// <summary>
        /// 模板
        /// </summary>

        private AppTempleteRepo appTempleteRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AppTempleteRepo>();
            }
        }
        /// <summary>
        /// 自定义
        /// </summary>

        private CustomPageItemRepo customPageItemRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CustomPageItemRepo>();
            }
        }
        /// <summary>
        /// 首页菜单
        /// </summary>
        private static IndexMenuDraftRepo indexMenuDraftRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IndexMenuDraftRepo>();
            }
        }

        /// <summary>
        /// 草稿PageJson
        /// </summary>
        private PageJsonDraftRepo pageJsonDraftRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PageJsonDraftRepo>();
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
        private IndexNavigatorDraftRepo indexNavigatorDraftRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IndexNavigatorDraftRepo>();
            }
        }

        private static ArticleCategoryRepo articleCategoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ArticleCategoryRepo>();
            }
        }

        #endregion

        #region 首页Ejs路径

        private readonly string _DotJsonFile = HttpRuntime.AppDomainAppPath + "/JsonV2/PageItemDotPath.json";
        private readonly string _EjsJsonFile = HttpRuntime.AppDomainAppPath + "/JsonV2/PageItemEjsPath.json";

        #endregion

        #region 新版页面管理内容

        #region 进入页面编辑或新增
        /// <summary>
        /// 页面编辑Or新增
        /// </summary>
        /// <param name="ID">页面ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.IndexPage)]
        public async Task<ActionResult> PageEdit(long? ID)
        {
            PageViewHelper.InitV2(_DotJsonFile, _EjsJsonFile);
            var isNewEiditPage = await newEditionPageRepo.GetByMallID(mallID: Identity.MallID);
            if (!isNewEiditPage)
            {
                //跳转到介绍页面
                //return GoPageDescription(mallId: Identity.MallID);

                System.Web.HttpContext.Current.Response.Redirect($"/PageV2/GoPageDescription?mallID={Identity.MallID}&groupID=7");
                System.Web.HttpContext.Current.Response.End();
            }

            IsoDateTimeConverter timeFormat = new IsoDateTimeConverter();
            timeFormat.DateTimeFormat = "yyyy-MM-dd HH:mm:ss";
            var mallID = Identity.MallID;
            var userID = Identity.CMSUser.ID;
            var userName = Identity.CMSUser.Name;
            var mall = await mallRepo.GetAsync(Identity.MallID);

            if(mall == null)
            {
                CommonBLL.GotoError(1, "此商场不存在或已冻结");
            }

            var platForm = PlatForm.WeixinMini;
            var pageType = PageType.None;
           
            ViewBag.platForm = platForm;
            ViewBag.pageType = pageType;
            ViewBag.mallName = mall.Name;
            ViewBag.editAction = "PagesEdit";
            ViewBag.ApplyList = GetAppletList(mallID);

            var pageBuilder = new PageBuilder(mallID, userID, userName, WebConfig.PageJsonSettingsV2);

            //ViewBag.IsCanPublish = "0";// 不能发布
            // 2020-08-25 改为任何情况都能直接发布
            ViewBag.IsCanPublish = "1";// 能发布
            ViewBag.DraftBuoyId = "0";
            long pageDraftID = 0;
            ViewBag.IsShowSavePublishBtn = 0;
            if (ID.HasValue && ID.Value > 0)
            {
                //编辑
                var vPageDraft = await pageBuilder.PreparePageDraft(mallID, ID.Value);
                if (vPageDraft == null)
                {
                    CommonBLL.GotoError(2, "参数有误");
                }
                ViewBag.DraftModel = JsonConvert.SerializeObject(vPageDraft, timeFormat);
                pageDraftID = vPageDraft.Page != null ? vPageDraft.Page.ID : 0;
                if(vPageDraft.Page != null && vPageDraft.Page.Buoy !=null && vPageDraft.Page.Buoy.BuoyMenuItem!=null && vPageDraft.Page.Buoy.BuoyMenuItem.SysfunctionResID > 0)
                {
                    ViewBag.DraftBuoyId = vPageDraft.Page.Buoy.BuoyMenuItem.SysfunctionResID;
                }
                #region 判断 当前页面是否可以被发布

                // 是否显示保存发布按钮
                ViewBag.IsShowSavePublishBtn = vPageDraft.Page != null ? ((vPageDraft.Page.PageType == PageType.ShoppingIndex || vPageDraft.Page.PageType == PageType.Custom) ? 1 : 0) : 0;

                // 查询数据
                var pageDraftEntity = await indexPageDraftRepo.GetPageSettingPage(pageId: ID.Value);
                if (pageDraftEntity != null)
                {
                    //if (pageDraftEntity.PageType != PageType.None && pageDraftEntity.PageApplyPlatformList != null && pageDraftEntity.PageApplyPlatformList.Count > 0)
                    if (pageDraftEntity.PageType != PageType.None)
                    {
                        ViewBag.IsCanPublish = "1";
                    }

                    if (pageDraftEntity.PageType == PageType.Custom)
                    {
                        ViewBag.IsCanPublish = "0";
                    }


                    ViewBag.ApplyList = GetAppletList(mallID, pageType: pageDraftEntity.PageType);
                }

                #endregion
            }
            ViewBag.ID = pageDraftID;

            //模板数据
            var newDataList = PageTemplateDataHelper.GetNewTemplate(mallID);
            var templateDataList = await PageTemplateDataHelper.GetNewPageTemplateDataList(Identity.MallID);

            ViewBag.NewDataListJson = JsonConvert.SerializeObject(newDataList, timeFormat);
            ViewBag.TemplateDataJson = JsonConvert.SerializeObject(templateDataList, timeFormat);

            //row组件模板
            var appTempleteList = await appTempleteRepo.GetListAsync(t => t.Status == Status.Normal && t.MallID == 0, sortExp: s => s.Rank);
            ViewBag.AppTempleteList = appTempleteList;
            ViewBag.AppTempleteListJson = JsonConvert.SerializeObject(appTempleteList, timeFormat);

            //自定义组件源
            var srcCustomList = await customPageItemRepo.GetListAsync(t => t.MallID == mallID && t.PageType != PageType.WxMiniLogin && t.Status == Status.Normal);
            ViewBag.srcCustomList = srcCustomList;

            var checkAdvertiseStatus = CheckProjectAdvertiseStatus(mid: mallID);

            // 查询商场是否可以配置插件渠道广告 0 不可以 1、可以；
            ViewBag.IsCanSettingPlugin = checkAdvertiseStatus ? "1" : "0";


            return View();
        }
        #endregion

        #region 首页列表

        #region 获取首页列表数据 List
        /// <summary>
        /// 获取首页列表数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.IndexPage)]
        public async Task<ActionResult> PageList(long mallID)
        {
            PageViewHelper.InitV2(_DotJsonFile, _EjsJsonFile);
            var isNewEiditPage = await newEditionPageRepo.GetByMallID(mallID: mallID);
            if (!isNewEiditPage)
            {
                //跳转到介绍页面
                //return GoPageDescription(mallId: mallID);

                System.Web.HttpContext.Current.Response.Redirect($"/PageV2/GoPageDescription?mallID={mallID}&groupID=7");
                System.Web.HttpContext.Current.Response.End();

            }
            ViewBag.MallID = mallID;

            ViewBag.ApplyList = GetAppletList(mallID);

            //ViewBag.AppletAppIDList = GetAppletAppIDList(mallID: mallID);

            return View();
        }
        #endregion

        #region 查询列表数据
        /// <summary>
        /// 获取列表数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="platForm">应用平台</param>
        /// <param name="pageType">页面位置</param>
        /// <param name="key">关键字</param>
        /// <param name="jsFunc">方法</param>
        /// <param name="pageIndex"0第几页></param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<ActionResult> PageListView(long mallID, PlatForm? platForm, PageType? pageType, string key, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var isNewEiditPage = await newEditionPageRepo.GetByMallID(mallID: mallID);
            if (!isNewEiditPage)
            {
                //跳转到介绍页面
                //return GoPageDescription(mallId: mallID);

                System.Web.HttpContext.Current.Response.Redirect($"/PageV2/GoPageDescription?mallID={mallID}&groupID=7");
                System.Web.HttpContext.Current.Response.End();
            }

            var tupleItem = await indexPageDraftRepo.GetPageListV2(mallID: mallID, platForm: platForm, pageType: pageType, key: key, pageIndex: pageIndex, pageSize: pageSize);
            long pageCount = tupleItem.Item2;
            if (tupleItem.Item2 > 0)
            {
                ViewBag.PageList = GetIndexPageData(tupleItem.Item1, mallId: mallID);

                // 查询有草稿的记录  可用于展示二维码
                var pageIdList = tupleItem.Item1.Select(o => o.ID).ToList();
                ViewBag.PageJsonDraftList = await pageJsonDraftRepo.GetPageJsonDraftList(mallId: mallID, pageIdList: pageIdList);

            }
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)pageCount, jsFunc + "({0})");
            return View();
        }
        #endregion

        #endregion

        #region 保存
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
        public async Task<JsonResult> PageDoEdit(PageEditModel pageEditModel)
        {
            var flag = false;
            var err = "";
            var mallID = Identity.MallID;
            long buoy_sysid = 0;
            long userID = Identity.CMSUser.ID;
            string userName = Identity.CMSUser.Name;
            pageEditModel.appId = pageEditModel.appId == "undefined" ? "" : pageEditModel.appId;
            #region 获取浮标系统功能
            try
            {
                if (!string.IsNullOrEmpty(pageEditModel.buoysysfun))
                {
                    var buosyModel = JsonConvert.DeserializeObject<Models.PageV2.BuosyModel>(pageEditModel.buoysysfun);
                    if (buosyModel.Success)
                    {
                        UpdateSysfunctionResRequest sysRequest = new UpdateSysfunctionResRequest();
                        List<SysfunctionResModel> updateList = new List<SysfunctionResModel>();
                        var sysfuncModel = JsonConvert.DeserializeObject<SysfunctionResModel>(pageEditModel.buoysysfun, settings);
                        updateList.Add(sysfuncModel);
                        sysRequest.UpdateList = updateList;
                        var sysRes = Mc.Mall.Client.APIClient.GetInstance.UpdateSysfunctionRes(sysRequest);
                        if (sysfuncModel.ID < 1)
                        {
                            if (sysRes.Code == 1)
                            {
                                buoy_sysid = sysRes.Data[0];
                            }
                        }
                        else
                        {
                            if (sysRes.Code == 1)
                            {
                                buoy_sysid = sysRes.Data[0];
                            }
                        }
                    }
                    else
                    {
                        if(pageEditModel.draftBuoyId == 0)
                        {
                            buoy_sysid = 0;
                        }
                        else
                        {
                            buoy_sysid = pageEditModel.draftBuoyId;
                        }
                    }
                }
            }
            catch
            {

            }
            #endregion
            try
            {
                var pageBuilder = new PageBuilder(mallID, userID, userName, WebConfig.PageJsonSettingsV2, pageEditModel.appId);
                VPage vPage = null;

                var tupleFlowItem = pageBuilder.DeclareShopWaterfallFlowCount(strPageItemList: pageEditModel.strPageItemList);
                if(tupleFlowItem.Item1> 1)
                {
                    return Json(new { success = flag, err = "页面仅支持1个瀑布流样式，请检查页面组件" });
                }
                if(!tupleFlowItem.Item2)
                {
                    return Json(new { success = flag, err = "商品组件中存在展示内容为精选商品,但未选择商品分类，请检查商品组件" });
                }

                vPage = await pageBuilder.SaveDraftV2(pageEditModel.pageData, pageEditModel.strPageItemList, pageEditModel.resListData, pageEditModel.rowResListData, pageEditModel.bottomResListData, pageEditModel.userInfoResListData, htmlList: null,page_id: pageEditModel.page_Id, buoy_sysid: buoy_sysid);
                if(vPage.Page.PageType== PageType.ShoppingIndex )
                {
                    var isFindNavigator = vPage.Page.PageItemList.Exists(x => x.PageAsse == PageAsse.Navigator);
                    if (isFindNavigator)
                    {
                        return Json(new { success = false, err = "电商首页不能包含头部导航组件" });
                    }
                }
                if (vPage.Page.PageType != PageType.VipMember && vPage.Page.PageType != PageType.None)
                {
                    var isFindVipMember = vPage.Page.PageItemList.Exists(x => x.PageAsse == PageAsse.VipMember);
                    if (isFindVipMember)
                    {
                        return Json(new { success = false, err = "付费会员会员卡只能在付费会员中使用" });
                    }
                    var isFindVipMemberBottomMenu = vPage.Page.PageItemList.Exists(x => x.PageAsse == PageAsse.VipMemberBottomMenu);
                    if(isFindVipMemberBottomMenu)
                    {
                        return Json(new { success = false, err = "付费会员底栏只能在付费会员中使用" });
                    }
                }
                
                    flag = true;

                return Json(new { success = flag, err = err, data = vPage.Page.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
        }
        #endregion

        #region 获取页面设置的数据
        /// <summary>
        /// 获取页面设置的数据
        /// </summary>
        /// <param name="pageId"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetPageSettingResult(long pageId)
        {
            #region 参数与通过参数查询数据返回判断
            if (pageId < 1)
            {
                return Json(new { success = false, mess = "参数错误" });
            }
            var pageEntity = await indexPageDraftRepo.GetPageSettingPage(pageId: pageId);
            if (pageEntity == null)
            {
                return Json(new { success = false, mess = "查询页面不存在" });
            }
            if (pageEntity.Status != Status.Normal)
            {
                return Json(new { success = false, mess = "查询页面状态异常" });
            }
            #endregion

            var isNewEiditPage = await newEditionPageRepo.GetByMallID(mallID: pageEntity.MallID);
            if (!isNewEiditPage)
            {
                //跳转到介绍页面
                //return GoPageDescription(mallId: mallID);
                return Json(new { success = false, mess = "请升级页面管理后再进入" });
            }

            #region 获取可绑定的列表
            //var list = GetAppletList(mallID: pageEntity.MallID);
            #endregion

            #region 根据查询结果拼接返回参数
            var result = new PageSettingModel();
            result.PageID = pageEntity.ID;
            result.PageName = pageEntity.PageSettingName;
            result.PageDesc = pageEntity.PageDesc;
            result.PageType = (int)pageEntity.PageType;
            result.ApplyKeyList = new List<string>();
            if (pageEntity.PageApplyPlatformList != null && pageEntity.PageApplyPlatformList.Count > 0)
            {
                foreach (var item in pageEntity.PageApplyPlatformList)
                {
                    result.ApplyKeyList.Add($"{(int)item.PlatForm}|{item.AppID}");
                }
            }

            #endregion

            return Json(new { success = true, data = result });

        }
        #endregion

        #region 保存页面设置数据
        /// <summary>
        /// 保存页面设置数据
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> PageSettingSave(PageSettingParam param)
        {
            var isNewEiditPage = await newEditionPageRepo.GetByMallID(mallID: Identity.MallID);
            if (!isNewEiditPage)
            {
                //跳转到介绍页面
                //return GoPageDescription(mallId: mallID);
                return Json(new { success = false, mess = "请升级页面管理后再进入" });
            }

            var applyToPlantList = new List<PageApplyPlatform>();
            #region 参数判断
            if (param.PageID < 1 || string.IsNullOrEmpty(param.PageName))
            {
                return Json(new { success = false, mess = "参数错误" });
            }
            #endregion

            #region 如果选择了自定义或请选择则不需要绑定到应用

            if (param.PageType == PageType.None || param.PageType == PageType.Custom)
            {
                param.BindingApplication = new List<string>();
            }
            #endregion

            #region 通过绑定应用数据拆分数据
            if (param.BindingApplication != null && param.BindingApplication.Count > 0)
            {
                foreach (var item in param.BindingApplication)
                {
                    var itemArr = item.Split('|');
                    if (itemArr.Length == 2)
                    {
                        int platForm = 0;
                        if (Int32.TryParse(itemArr[0], out platForm))
                        {
                            applyToPlantList.Add(new PageApplyPlatform()
                            {
                                AppID = itemArr[1],
                                GUID = Mc.Util.GUDIHelper.GetBy32(),
                                OperateTime = DateTime.Now,
                                Operator = Identity.CMSUser.Name,
                                OperatorID = Identity.CMSUser.ID,
                                PageStatus = 0,
                                PageType = param.PageType,
                                PlatForm = (PlatForm)platForm
                            });
                        }
                    }
                }
            }
            #endregion

            #region 再有绑定应用时 需判断此页面是否可以绑定到此应用中
            //if (1 == 2) //暂时注释
            //{
            var pageEntity = await indexPageDraftRepo.GetIndexPageEntity(pageId: param.PageID, mallID: param.MallID);
            if (applyToPlantList != null && applyToPlantList.Count > 0)
            {
                #region 组件数据
                // 个人中心独有
                int[] userMenberPageAsses = new int[] { 101, 102, 103, 108 };
                // 小程序独有
                int[] appletPageAsses = new int[] { 15, 16, 17, 19, 20, 21, 108, 109, 110 };

                // 个人中心只能有
                int[] personOwnerApgeAsses = new int[] { 2, 5, 9, 12, 13, 14, 101, 102, 103 };
                #endregion

                #region 查询之前配置的绑定的应用
                //var pageEntity = await indexPageDraftRepo.GetIndexPageEntity(pageId: param.PageID, mallID: param.MallID);

                #endregion

               /* var isHasNotWXMiniItem = applyToPlantList.Exists(x => x.PlatForm != PlatForm.WeixinMini);
                if (isHasNotWXMiniItem)
                {
                    var isHasWeChatAd = pageEntity.PageItemList.Exists(x => x.PageAsse == PageAsse.WechatAd);
                    if (isHasWeChatAd)
                    {
                        return Json(new { success = false, mess = "微信广告只能在微信小程序中使用" });
                    }
                }*/
                #region 如果选中的发布页面是首页 绑定应用存在H5时 需判断页面中是否有个人中心或者小程序组件
                if (param.PageType == PageType.IndexPage)
                {
                    // 绑定关系中 有H5或者口碑H5 那么页面中不能存在个人中心或者小程序组件
                    if (applyToPlantList.Find(x => x.PlatForm == PlatForm.Ali || x.PlatForm == PlatForm.WeiXin) != null)
                    {
                        #region 不能出现 小程序特有与个人中心特有组件
                        if (pageEntity.PageItemList != null)
                        {
                            var isFindEn = pageEntity.PageItemList.Find(x => userMenberPageAsses.ToList().Contains((int)x.PageAsse));
                            if (isFindEn != null)
                            {
                                return Json(new { success = false, mess = "H5首页中包含了个人中心特有组件信息" });
                            }
                            isFindEn = pageEntity.PageItemList.Find(x => appletPageAsses.ToList().Contains((int)x.PageAsse));
                            if (isFindEn != null)
                            {
                                return Json(new { success = false, mess = "H5首页中包含了小程序特有组件信息" });
                            }
                        }
                        #endregion
                    }
                }
                else if (param.PageType == PageType.UCPage)
                {
                    if (applyToPlantList.Find(x => x.PlatForm == PlatForm.Ali || x.PlatForm == PlatForm.WeiXin) != null)
                    {
                        #region 只能出现个人中心组件

                        if (pageEntity.PageItemList != null)
                        {
                            var isExists = pageEntity.PageItemList.Exists(x => !personOwnerApgeAsses.ToList().Contains((int)x.PageAsse));
                            if (isExists)
                            {
                                return Json(new { success = false, mess = "H5与口碑H5的个人中心不能包含其他类型组件" });
                            }
                        }

                        #endregion

                        #region 个人中心不能有固低菜单
                        if (pageEntity.BottomMenu != null)
                        {
                            return Json(new { success = false, mess = "H5与口碑H5的个人中心不能包含固底菜单" });
                        }
                        #endregion

                    }
                    var isFindNavigator = pageEntity.PageItemList.Exists(x => x.PageAsse == PageAsse.Navigator);
                    if (isFindNavigator)
                    {
                        return Json(new { success = false, mess = "个人中心不能包含头部导航组件" });
                    }
                }

                #endregion

                #region 如果是H5的首页时 不能出现个人中心的功能模块样式 ，如果是H5个人中心则不能出现首页的样式
                if (applyToPlantList != null && applyToPlantList.Count > 0 && applyToPlantList.Find(x => x.PlatForm == PlatForm.Ali || x.PlatForm == PlatForm.WeiXin) != null)
                {
                    if (pageEntity.PageItemList != null)
                    {
                        int[] userCenterArr = new int[] { 101, 102, 103 };
                        int[] indexPageArr = new int[] { 3, 4, 5 };

                        var findList = pageEntity.PageItemList.FindAll(x => x.PageAsse == PageAsse.Menu);
                        if (findList != null && findList.Count > 0)
                        {
                            var menuIdList = findList.Select(o => o.PageAsseID).ToList();
                            var menuList = await indexMenuDraftRepo.GetMenuList(mallId: param.MallID, menuIdList: menuIdList);
                            if (menuList != null && menuList.Count > 0)
                            {
                                foreach (var pageAsseItem in menuList)
                                {
                                    if (param.PageType == PageType.IndexPage)
                                    {
                                        if (pageAsseItem.IndexMenuStyle.HasValue && userCenterArr.Contains((int)pageAsseItem.IndexMenuStyle))
                                        {
                                            return Json(new { success = false, mess = "H5首页不能包含列表导航" });
                                        }
                                    }
                                    else if (param.PageType == PageType.UCPage)
                                    {
                                        if (pageAsseItem.IndexMenuStyle.HasValue && indexPageArr.Contains((int)pageAsseItem.IndexMenuStyle))
                                        {
                                            return Json(new { success = false, mess = "H5个人中心不能包图文导航" });
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                #endregion

            }
            if(param.PageType == PageType.ShoppingIndex)
            {
                var isFindNavigator = pageEntity.PageItemList.Exists(x => x.PageAsse == PageAsse.Navigator);
                if (isFindNavigator)
                {
                    return Json(new { success = false, mess = "电商不能包含头部导航组件" });
                }
            }
            //}
            #endregion

            #region 保存数据

            var isSuccess = await indexPageDraftRepo.ModifyPageSetting(pageId: param.PageID, pageName: param.PageName, pageDesc: param.PageDesc, pageType: param.PageType,
                                                                       pageApplyList: applyToPlantList, userName: Identity.CMSUser.Name, userId: Identity.CMSUser.ID);
            return Json(new { success = isSuccess, mess = isSuccess ? "" : "未找到对应的页面信息" });

            #endregion
        }

        #endregion

        #region 配置页面删除
        /// <summary>
        /// 配置页面删除
        /// </summary>
        /// <param name="pageId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.IndexPage)]
        public async Task<JsonResult> PageDoDelete(long pageId, long mallId)
        {
            var isNewEiditPage = await newEditionPageRepo.GetByMallID(mallID: mallId);
            if (!isNewEiditPage)
            {
                //跳转到介绍页面
                //return GoPageDescription(mallId: mallID);
                return Json(new { success = false, mess = "请升级页面管理后再进入" });
            }

            var flag = false;
            long userID = Identity.CMSUser.ID;
            string userName = Identity.CMSUser.Name;

            try
            {
                if (pageId > 0)
                {
                    flag = await indexPageDraftRepo.PageDoDelete(pageId, mallId, userID, userName);

                    #region 页面删除后草稿的PageJson数据也删除
                    try
                    {
                        if (flag)
                            await pageJsonDraftRepo.ModifyPageJsonStatus(mallID: mallId, pageId: pageId, userName: userName, userID: userID);
                    }
                    catch { }
                    #endregion

                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion

        #region 发布配置
        /// <summary>
        /// 直接发布已有配置
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.IndexPage)]
        public async Task<JsonResult> PageDoPublish(PublishParam param)
        {
            var isNewEiditPage = await newEditionPageRepo.GetByMallID(mallID: Identity.MallID);
            if (!isNewEiditPage)
            {
                //跳转到介绍页面
                //return GoPageDescription(mallId: mallID);
                return Json(new { success = false, mess = "请升级页面管理后再进入" });
            }

            var userID = Identity.CMSUser.ID;
            var userName = Identity.CMSUser.Name;

            #region 发布前判断参数是否正确

            if (param.PageID < 1 || param.MallID < 1 || string.IsNullOrEmpty(param.HtmlListData))
            {
                return Json(new { success = false, mess = "参数错误" });
            }


            #endregion

            #region 获取现有发布的数据与平台
            var pageEntity = await indexPageDraftRepo.GetIndexPageEntity(pageId: param.PageID, mallID: param.MallID);
            //if (pageEntity == null || pageEntity.PageApplyPlatformList == null || pageEntity.PageApplyPlatformList.Count < 1)
            if (pageEntity == null)
            {
                return Json(new { success = false, mess = "配置页面未找到" });
            }

            if (pageEntity.PageType != PageType.None && param.PageType != PageType.VipMember &&  pageEntity.PageType != PageType.VipMember)
            {
                var isFindVipMember = pageEntity.PageItemList.Exists(x => x.PageAsse == PageAsse.VipMember);
                if (isFindVipMember)
                {
                    return Json(new { success = false, mess = "付费会员会员卡只能在付费会员中使用" });
                }
                var isFindVipMemberBottomMenu = pageEntity.PageItemList.Exists(x => x.PageAsse == PageAsse.VipMemberBottomMenu);
                if (isFindVipMemberBottomMenu)
                {
                    return Json(new { success = false, mess = "付费会员底栏只能在付费会员中使用" });
                }
            }

            #region 页面位置未设置的情况下更改页面位置 ModifyPageTypeByID
            if (pageEntity.PageType == PageType.None && (param.PageType == PageType.IndexPage || param.PageType == PageType.UCPage || param.PageType == PageType.ShoppingIndex || param.PageType == PageType.VipMember || param.PageType == PageType.MemberEquity))
            {
                bool isModifySuccess = await indexPageDraftRepo.ModifyPageTypeByID(pageId: param.PageID, pageType: param.PageType);
                if (isModifySuccess)
                {
                    pageEntity.PageType = param.PageType;
                }
            }
            #endregion

            if (pageEntity.PageType != PageType.ShoppingIndex && pageEntity.PageType != PageType.VipMember && pageEntity.PageType != PageType.MemberEquity && (param.PublishApplication == null || param.PublishApplication.Count < 1))
            {
                return Json(new { success = false, mess = "请选择需要发布的应用" });
            }

            if (pageEntity.PageType != PageType.IndexPage && pageEntity.PageType != PageType.UCPage && pageEntity.PageType != PageType.ShoppingIndex && pageEntity.PageType != PageType.VipMember && pageEntity.PageType != PageType.MemberEquity)
            {
                return Json(new { success = false, mess = "请更改页面位置后再发布" });
            }
            #endregion

            

            var applyToPlantList = new List<PageApplyPlatform>();

            #region 通过发布绑定应用数据拆分数据
            if (param.PublishApplication != null && param.PublishApplication.Count > 0)
            {
                foreach (var item in param.PublishApplication)
                {
                    var itemArr = item.Split('|');
                    if (itemArr.Length == 2)
                    {
                        int platForm = 0;
                        if (Int32.TryParse(itemArr[0], out platForm))
                        {
                            applyToPlantList.Add(new PageApplyPlatform()
                            {
                                AppID = itemArr[1],
                                GUID = Mc.Util.GUDIHelper.GetBy32(),
                                OperateTime = DateTime.Now,
                                Operator = Identity.CMSUser.Name,
                                OperatorID = Identity.CMSUser.ID,
                                PageStatus = 0,
                                PageType = pageEntity.PageType,
                                PlatForm = (PlatForm)platForm
                            });
                        }
                    }
                }
            }
            #endregion

            #region 
            if (pageEntity.PageType != PageType.ShoppingIndex && pageEntity.PageType != PageType.VipMember && pageEntity.PageType != PageType.MemberEquity && (applyToPlantList == null || applyToPlantList.Count < 1))
            {
                return Json(new { success = false, mess = "请选择需要发布的应用" });
            }
            #endregion

            #region 发布的应用组件是否能正常使用

            #region 再有绑定应用时 需判断此页面是否可以绑定到此应用中
            //if (1 == 2) // 暂时注释
            //{
            if (applyToPlantList != null && applyToPlantList.Count > 0)
            {
                #region 组件数据
                // 个人中心可以又
                int[] userMenberPageAsses = new int[] { 101, 102, 103, 108 };
                // 小程序可以有
                int[] appletPageAsses = new int[] { 15, 16, 17, 19, 20, 21, 108,109,110 };

                // 个人中心只能有
                int[] personOwnerApgeAsses = new int[] { 2, 9, 12, 13, 14, 101, 102, 103,119 };
                #endregion

               /* var isHasNotWXMiniItem = applyToPlantList.Exists(x => x.PlatForm != PlatForm.WeixinMini);
                if (isHasNotWXMiniItem)
                {
                    var isHasWeChatAd = pageEntity.PageItemList.Exists(x => x.PageAsse == PageAsse.WechatAd);
                    if (isHasWeChatAd)
                    {
                        return Json(new { success = false, mess = "微信广告只能在微信小程序中使用" });
                    }
                }*/

                #region 如果选中的发布页面是首页 绑定应用存在H5时 需判断页面中是否有个人中心或者小程序组件
                if (pageEntity.PageType == PageType.IndexPage)
                {
                    // 绑定关系中 有H5或者口碑H5 那么页面中不能存在个人中心或者小程序组件
                    if (applyToPlantList.Find(x => x.PlatForm == PlatForm.Ali || x.PlatForm == PlatForm.WeiXin) != null)
                    {
                        #region 不能出现 小程序特有与个人中心特有组件
                        if (pageEntity.PageItemList != null)
                        {
                            var isFindEn = pageEntity.PageItemList.Find(x => userMenberPageAsses.ToList().Contains((int)x.PageAsse));
                            if (isFindEn != null)
                            {
                                return Json(new { success = false, mess = "H5首页中包含了个人中心特有组件信息" });
                            }
                            isFindEn = pageEntity.PageItemList.Find(x => appletPageAsses.ToList().Contains((int)x.PageAsse));
                            if (isFindEn != null)
                            {
                                return Json(new { success = false, mess = "H5首页中包含了小程序特有组件信息" });
                            }
                        }
                        #endregion
                    }
                }
                else if (pageEntity.PageType == PageType.UCPage)
                {
                    if (applyToPlantList.Find(x => x.PlatForm == PlatForm.Ali || x.PlatForm == PlatForm.WeiXin) != null)
                    {
                        #region 只能出现个人中心组件

                        if (pageEntity.PageItemList != null)
                        {
                            var isExists = pageEntity.PageItemList.Exists(x => !personOwnerApgeAsses.ToList().Contains((int)x.PageAsse));
                            if (isExists)
                            {
                                return Json(new { success = false, mess = "H5与口碑H5的个人中心不能包含其他类型组件" });
                            }
                        }

                        #endregion

                        #region 个人中心不能有固低菜单
                        if (pageEntity.BottomMenu != null)
                        {
                            return Json(new { success = false, mess = "H5与口碑H5的个人中心不能包含固底菜单" });
                        }
                        #endregion
                    }

                    var isFindNavigator = pageEntity.PageItemList.Exists(x => x.PageAsse == PageAsse.Navigator);
                    if (isFindNavigator)
                    {
                        return Json(new { success = false, mess = "个人中心不能包含头部导航组件" });
                    }
                }

                #endregion

                #region 如果是H5的首页时 不能出现个人中心的功能模块样式 ，如果是H5个人中心则不能出现首页的样式
                if (applyToPlantList != null && applyToPlantList.Count > 0 && applyToPlantList.Find(x => x.PlatForm == PlatForm.Ali || x.PlatForm == PlatForm.WeiXin) != null)
                {
                    if (pageEntity.PageItemList != null)
                    {
                        int[] userCenterArr = new int[] { 101, 102, 103 };
                        int[] indexPageArr = new int[] { 3, 4, 5 };

                        var findList = pageEntity.PageItemList.FindAll(x => x.PageAsse == PageAsse.Menu);
                        if (findList != null && findList.Count > 0)
                        {
                            var menuIdList = findList.Select(o => o.PageAsseID).ToList();
                            var menuList = await indexMenuDraftRepo.GetMenuList(mallId: param.MallID, menuIdList: menuIdList);
                            if (menuList != null && menuList.Count > 0)
                            {
                                foreach (var pageAsseItem in menuList)
                                {
                                    if (pageEntity.PageType == PageType.IndexPage)
                                    {
                                        if (pageAsseItem.IndexMenuStyle.HasValue && userCenterArr.Contains((int)pageAsseItem.IndexMenuStyle))
                                        {
                                            return Json(new { success = false, mess = "H5首页不能包含列表导航" });
                                        }
                                    }
                                    else if (pageEntity.PageType == PageType.UCPage)
                                    {
                                        if (pageAsseItem.IndexMenuStyle.HasValue && indexPageArr.Contains((int)pageAsseItem.IndexMenuStyle))
                                        {
                                            return Json(new { success = false, mess = "H5个人中心不能包图文导航" });
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                #endregion

            }
            //}
            #endregion

            #region 如果是个人中心里面选择了默认小程序则直接提示
            if (pageEntity.PageType == PageType.UCPage)
            {
                var findDefaultApplet = applyToPlantList.Find(x => x.PlatForm == PlatForm.WeixinMini && string.IsNullOrEmpty(x.AppID));
                if (findDefaultApplet != null)
                {
                    return Json(new { success = false, mess = "个人中心不能包含小程序(默认)" });
                }
            }
            if(pageEntity.PageType == PageType.ShoppingIndex)
            {
                var isFindNavigator = pageEntity.PageItemList.Exists(x => x.PageAsse == PageAsse.Navigator);
                if (isFindNavigator)
                {
                    return Json(new { success = false, mess = "电商不能包含头部导航组件" });
                }
            }
            #endregion

            #endregion

            #region 一次性发布到多个应用 

            #region 把此条页面记录改为已发布
            await indexPageDraftRepo.ModifyApplicationConfig(mallID: param.MallID, pageID: param.PageID, pageApplicationList: applyToPlantList, isModifyPublishStatus: 1);
            #endregion

            #region 循环删除和此次发布一致的已发布的关联数据
            if (pageEntity.PageType != PageType.ShoppingIndex && pageEntity.PageType != PageType.VipMember)
            {
                foreach (var item in applyToPlantList)
                {
                    #region 查询页面为已发布的且绑定的应用包含当前数据的
                    var indexPageList = await indexPageDraftRepo.GetPublishIndexPage(mallId: param.MallID, pageID: param.PageID, platForm: item.PlatForm, pageType: item.PageType, appId: item.AppID);
                    if (indexPageList != null && indexPageList.Count > 0)
                    {
                        //找到后删除此配置 已发布的配置相同的 正常来说indexPageList 最多只会存在一条
                        foreach (var childItem in indexPageList)
                        {
                            if (childItem.PageApplyPlatformList != null && childItem.PageApplyPlatformList.Count > 0)
                            {
                                // 待删除的
                                var delApplyEn = childItem.PageApplyPlatformList.Find(x => x.PageType == item.PageType && x.PlatForm == item.PlatForm && x.AppID == item.AppID);
                                if (delApplyEn != null)
                                {
                                    childItem.PageApplyPlatformList.Remove(delApplyEn);
                                    childItem.PageApplyPlatformList = childItem.PageApplyPlatformList == null ? new List<PageApplyPlatform>() : childItem.PageApplyPlatformList;
                                    // 是否把当前记录状态更改为未发布
                                    //【0、不对发布状态进行操作；1、把发布状态改为已发布；2、把发布状态改为未发布】
                                    int isModifyPublishStatus = 0;
                                    if (childItem.PageApplyPlatformList.Count < 1)
                                    {
                                        isModifyPublishStatus = 2;
                                    }
                                    await indexPageDraftRepo.ModifyApplicationConfig(mallID: param.MallID, pageID: childItem.ID,
                                        pageApplicationList: childItem.PageApplyPlatformList, isModifyPublishStatus: isModifyPublishStatus);
                                }
                            }
                        }
                    }
                    #endregion
                }
            }
            else if(pageEntity.PageType == PageType.VipMember)
            {
                #region 发布付费会员
                var indexPageList = await indexPageDraftRepo.GetPublishVipCardIndexPage(mallId: param.MallID, pageID: param.PageID);
                if (indexPageList != null && indexPageList.Count > 0)
                {
                    foreach(var item in indexPageList)
                    {
                        await indexPageDraftRepo.ModifyVipCardConfig(mallID: param.MallID, pageID: item.ID);
                    }
                }
                #endregion
            }
            else
            {
                #region 发布电商
                var indexPageList = await indexPageDraftRepo.GetPublishShoppingIndexPage(mallId: param.MallID, pageID: param.PageID);
                if(indexPageList!=null && indexPageList.Count>0)
                {
                    // 把发布状态改为未发布
                    foreach(var childItem in indexPageList)
                    {
                        await indexPageDraftRepo.ModifyShoppingMallConfig(mallID: param.MallID, pageID: childItem.ID,publishState:2);
                    }
                }
                #endregion
            }
            #endregion



            #endregion

            #region 发布配置

            #region 一个页面一次性发布到多个应用 循环发布
            if (pageEntity.PageType != PageType.ShoppingIndex && pageEntity.PageType != PageType.VipMember && pageEntity.PageType != PageType.MemberEquity)
            {
                var htmlList = DeserializeHtmlList(param.HtmlListData, true);
                foreach (var item in applyToPlantList)
                {
                    var pageBuilder = new PageBuilder(param.MallID, userID, userName, WebConfig.PageJsonSettingsV2, item.AppID);
                    await pageBuilder.PublishV2(param.MallID, param.PageID, htmlList, "", item.PageType, item.PlatForm, pageEntity.PageSettingName, true, "",isPublish:true);
                }
            }
            else
            {
                if (pageEntity.PageType == PageType.VipMember)
                {
                    var htmlList = DeserializeHtmlList(param.HtmlListData, true);
                    var pageBuilder = new PageBuilder(param.MallID, userID, userName, WebConfig.PageJsonSettingsV2, "");
                    await pageBuilder.PublishV2(param.MallID, param.PageID, htmlList, "", PageType.VipMember, PlatForm.None, pageEntity.PageSettingName, true, "", isPublish: true);
                }else if (pageEntity.PageType == PageType.MemberEquity)
                {
                    var htmlList = DeserializeHtmlList(param.HtmlListData, true);
                    var pageBuilder = new PageBuilder(param.MallID, userID, userName, WebConfig.PageJsonSettingsV2, "");
                    await pageBuilder.PublishV2(param.MallID, param.PageID, htmlList, "", PageType.MemberEquity, PlatForm.None, pageEntity.PageSettingName, true, "", isPublish: true);
                }
                else
                {
                    var htmlList = DeserializeHtmlList(param.HtmlListData, true);
                    var pageBuilder = new PageBuilder(param.MallID, userID, userName, WebConfig.PageJsonSettingsV2, "");
                    await pageBuilder.PublishV2(param.MallID, param.PageID, htmlList, "", PageType.ShoppingIndex, PlatForm.None, pageEntity.PageSettingName, true, "", isPublish: true);
                }
            }

            #endregion

            #endregion

            return Json(new { success = true, mess = "" });
        }
        #endregion

        #region 获取历史记录
        /// <summary>
        /// 获取历史记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public ActionResult PageLogList(long mallId)
        {
            ViewBag.MallID = mallId;
            return View();
        }

        /// <summary>
        /// 获取历史列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> PageLogListView(long mallId, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var tupleItem = await indexPageLogRepo.GetPageLogList(mallId: mallId, pageIndex: pageIndex, pageSize: pageSize);

            if (tupleItem.Item2 > 0)
            {
                ViewBag.PageList = tupleItem.Item1;
            }
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tupleItem.Item2, jsFunc + "({0})");

            return View();
        }
        #endregion

        #region 配置名称是否已存在
        /// <summary>
        /// 是否已存在配置名称
        /// </summary>
        [CheckPermission(PermissionList.IndexPage)]
        public async Task<JsonResult> ExistsPageSettingNames(long mallID, long pageID, string name)
        {
            var isNewEiditPage = await newEditionPageRepo.GetByMallID(mallID: mallID);
            if (!isNewEiditPage)
            {
                //跳转到介绍页面
                //return GoPageDescription(mallId: mallID);
                return Json(new { success = false, mess = "请升级页面管理后再进入" });
            }

            var isExists = await indexPageDraftRepo.ExistsConfigName(mallID, pageID, name);
            return Json(new { success = true, err = "", data = isExists });
        }
        #endregion

        #region 复制页面数据
        /// <summary>
        /// 复制页面数据
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.IndexPage)]
        public async Task<JsonResult> DoCopy(CopyPageParam param)
        {
            var isNewEiditPage = await newEditionPageRepo.GetByMallID(mallID: Identity.MallID);
            if (!isNewEiditPage)
            {
                //跳转到介绍页面
                //return GoPageDescription(mallId: mallID);
                return Json(new { success = false, mess = "请升级页面管理后再进入" });
            }

            var sMallID = Identity.MallID;
            var userID = Identity.CMSUser.ID;
            var userName = Identity.CMSUser.Name;
            try
            {
                if (param.MallID != sMallID)
                {
                    return Json(new { sucess = false, err = "mallID参数有误" });
                }
                if (param.PageID <= 0)
                {
                    return Json(new { sucess = false, err = "id参数有误" });
                }
                if (string.IsNullOrWhiteSpace(param.SettingName))
                {
                    return Json(new { sucess = false, err = "请填写配置名称" });
                }
                var isExists = await indexPageDraftRepo.ExistsConfigName(param.MallID, 0, param.SettingName);
                if (isExists)
                {
                    return Json(new { sucess = false, err = "配置名称已存在，请修改名称" });
                }
                var pageBuilder = new PageBuilder(param.MallID, userID, userName, WebConfig.PageJsonSettingsV2, "");
                var platForms = new List<PlatForm>();
                platForms.Add(PlatForm.WeixinMini);
                await pageBuilder.NewVersionCopyAndSaveDraft(param.MallID, param.PageID, param.SettingName, platForms, guidList: param.ApplyGUIDList);
                return Json(new { success = true, err = "" });
            }
            catch (Exception ex)
            {
                return Json(new { sucess = false, err = ex.Message });
            }
        }
        #endregion

        #region 获取可绑定的应用列表

        /// <summary>
        /// 获取可绑定的应用列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private List<AppletViewModel> GetAppletList(long mallID, PageType? pageType = null)
        {
            var applyList = new List<AppletViewModel>();
            #region H5首页
            applyList.Add(new AppletViewModel()
            {
                ID = $"{(int)PlatForm.WeiXin}|",
                Name = "H5",
                AppID = "",
                Version = ""
            });
            #endregion
            #region 口碑H5首页
            applyList.Add(new AppletViewModel()
            {
                ID = $"{(int)PlatForm.Ali}|",
                Name = "口碑商圈H5",
                AppID = "",
                Version = ""
            });
            #endregion     
            #region 小程序默认
            if (!pageType.HasValue || pageType.Value != PageType.UCPage)
            {
                // 个人中心不给默认
                applyList.Add(new AppletViewModel()
                {
                    ID = $"{(int)PlatForm.WeixinMini}|",
                    Name = "微信小程序(后台默认绑定)",
                    AppID = "",
                    Version = ""
                });
            }
            #endregion

            #region 抖音小程序
            applyList.Add(new AppletViewModel()
            {
                ID = $"{(int)PlatForm.TiktokMini}|",
                Name = "抖音小程序(默认)",
                AppID = "",
                Version = ""
            });
            #endregion

            #region 是否有云闪付app
            var isHasYunShanFuApp = false;
            #endregion

            #region 微信小程序
            try
            {
                APIResponse<List<WxMiniAppModel>> weAppResult = Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.AcquireWxMiniAppList(new GetWxMiniAppRequest
                {
                    MallID = mallID,
                    LiteAppType=0  //查询所有的
                });
                if (weAppResult.Code == ApiReponseCode.Success && weAppResult.Data != null && weAppResult.Data.Count > 0)
                {
                    foreach (var item in weAppResult.Data)
                    {
                        var appletViewModel = new AppletViewModel()
                        {
                            ID = $"{(int)PlatForm.WeixinMini}|{item.AppID}",
                            Name = $"微信小程序:{item.Name}({item.AppID})",
                            AppID = item.AppID,
                            Version = item.Version
                        };
                        #region 支付宝小程序
                        if (item.LiteAppType==2)
                        {
                            appletViewModel.ID = $"{(int)PlatForm.AliPayMini}|{item.AppID}";
                            appletViewModel.Name = $"支付宝小程序:{item.Name}({item.AppID})";
                        }
                        #endregion
                        if (item.LiteAppType == 3)
                        {
                            isHasYunShanFuApp = true;
                        }
                        else
                        {
                            applyList.Add(appletViewModel);
                        }
                    }
                }
            }
            catch
            {

            }
            #endregion

            if (isHasYunShanFuApp)
            {
                applyList.Add(new AppletViewModel()
                {
                    ID = $"{(int)PlatForm.YunShanFuMini}|",
                    Name = "云闪付小程序(云闪付)",
                    AppID = "",
                    Version = ""
                });
            }
            //applyList.Add(new AppletViewModel()
            //{
            //    ID = $"{(int)PlatForm.YunShanFuMini}|",
            //    Name = "云闪付小程序(云闪付)",
            //    AppID = "",
            //    Version = ""
            //});

            //#region 支付宝小程序
            //applyList.Add(new AppletViewModel()
            //{
            //    ID = $"{(int)PlatForm.AliPayMini}|AlipayAppID",
            //    Name = $"支付宝小程序:支付宝(AlipayAppID)",
            //    AppID = "AlipayAppID",
            //    Version = "1.0.0"
            //});
            //#endregion

            return applyList;
        }

        #endregion

        #region 获取需要发布的配置信息

        /// <summary>
        /// 用于直接发布时生成htmlcode
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="pageGuid"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.IndexPage)]
        public async Task<JsonResult> GetPageDraftData(long mallID, long ID)
        {
            var isNewEiditPage = await newEditionPageRepo.GetByMallID(mallID: mallID);
            if (!isNewEiditPage)
            {
                //跳转到介绍页面
                //return GoPageDescription(mallId: mallID);
                return Json(new { success = false, mess = "请升级页面管理后再进入" });
            }

            var flag = false;
            var err = "";
            IsoDateTimeConverter timeFormat = new IsoDateTimeConverter();
            timeFormat.DateTimeFormat = "yyyy-MM-dd HH:mm:ss";
            //var mallID = Identity.MallID;
            var userID = Identity.CMSUser.ID;
            var userName = Identity.CMSUser.Name;

            var pageBuilder = new PageBuilder(mallID, userID, userName, WebConfig.PageJsonSettingsV2);
            //
            var vPage = await pageBuilder.PreparePageDraftV2(mallID, ID);
            var vPageData = JsonConvert.SerializeObject(vPage, timeFormat);
            return Json(new { success = flag, err = err, data = vPageData });
        }

        #endregion

        #region 拼接数据

        #region  首页列表展示 应用到数据转换

        private List<PageIndexDraftModel> GetIndexPageData(List<IndexPageDraft> pageList,long mallId)
        {
            var list = GetAppletList(mallID: mallId);
            var returnList = new List<PageIndexDraftModel>();
            PageIndexDraftModel pageIndexDraftModel;
            foreach (var item in pageList)
            {
                pageIndexDraftModel = new PageIndexDraftModel();
                pageIndexDraftModel.CreateTime = item.CreateTime;
                pageIndexDraftModel.Creator = item.Creator;
                pageIndexDraftModel.ID = item.ID;
                pageIndexDraftModel.IsActive = item.IsActive;
                pageIndexDraftModel.MallID = item.MallID;
                pageIndexDraftModel.PageSettingName = item.PageSettingName;
                pageIndexDraftModel.PageType = item.PageType;
                pageIndexDraftModel.PlatForm = item.PlatForm;
                pageIndexDraftModel.PageDesc = item.PageDesc;
                pageIndexDraftModel.PublishState = item.PublishState;
                pageIndexDraftModel.UpdateTime = item.UpdateTime;
                pageIndexDraftModel.Updator = item.Updator;
                pageIndexDraftModel.Verson = item.Verson;
                pageIndexDraftModel.IsContainsH5 = 0;
                pageIndexDraftModel.PageApplyPlatformList = item.PageApplyPlatformList;
                var findEn = item.PageApplyPlatformList.Find(x => (x.PlatForm == PlatForm.Ali || x.PlatForm == PlatForm.WeiXin) 
                                                                  && (x.PageType == PageType.IndexPage || 
                                                                  (x.PageType == PageType.UCPage && string.IsNullOrEmpty(x.AppID))));
                if(findEn!=null)
                {
                    pageIndexDraftModel.IsContainsH5 = 1;
                }
                //pageIndexDraftModel.IsContaintH5=item.PageApplyPlatformList!=null && 
                var tupleItem = GetApplyToStr(item.PageApplyPlatformList,list:list);
                pageIndexDraftModel.ApplyTo_Publish = tupleItem.Item1;
                pageIndexDraftModel.ApplyTo_NotPublish = tupleItem.Item2;
                returnList.Add(pageIndexDraftModel);
            }
            return returnList;
        }
        #endregion

        #region 应用到文字转换
        /// <summary>
        /// 应用到文字转换
        /// </summary>
        /// <param name="pageApplyPlatforms">应用到列表数据【Item1、已发布数据；Item2、未发布数据】</param>
        /// <returns></returns>
        private Tuple<List<string>, List<string>> GetApplyToStr(List<PageApplyPlatform> pageApplyPlatforms, List<AppletViewModel> list)
        {
            var pulish_str =new List<string>();
            var notPublish_str = new List<string>();
            pageApplyPlatforms = pageApplyPlatforms != null ? pageApplyPlatforms.FindAll(x => x.PageStatus != 2) : new List<PageApplyPlatform>();
            if (pageApplyPlatforms != null && pageApplyPlatforms.Count > 0)
            {
                foreach (var item in pageApplyPlatforms)
                {
                    if (item.PageType == PageType.IndexPage || item.PageType == PageType.UCPage)
                    {
                        if (item.PageStatus == 1)
                        {
                            #region 已发布
                            pulish_str = SplicingFont(oldFontStr: pulish_str, platForm: item.PlatForm, pageType: item.PageType, appId: item.AppID, list: list);
                            #endregion
                        }
                        else
                        {
                            #region 未发布
                            notPublish_str = SplicingFont(oldFontStr: notPublish_str, platForm: item.PlatForm, pageType: item.PageType, appId: item.AppID, list: list);
                            #endregion
                        }
                    }
                }
            }
            return new Tuple<List<string>, List<string>>(pulish_str, notPublish_str);
        }

        #endregion

        #region 拼接文字
        /// <summary>
        /// 拼接文字
        /// </summary>
        /// <param name="oldFontStr">之前的描述</param>
        /// <param name="platForm">平台</param>
        /// <param name="pageType">页面类型</param>
        /// <param name="appId">appID</param>
        /// <param name="list">可选择的应用列表</param>
        /// <returns></returns>
        private List<string> SplicingFont(List<string> oldFontStr, PlatForm platForm, PageType pageType, string appId, List<AppletViewModel> list)
        {
            var returnStr = oldFontStr;
            switch (platForm)
            {
                case PlatForm.Ali:
                    //returnStr = string.IsNullOrEmpty(returnStr) ? "口碑商圈H5" : (returnStr + ",口碑商圈H5");
                    returnStr.Add("口碑商圈H5");

                    break;
                case PlatForm.WeixinMini:
                    if (string.IsNullOrEmpty(appId))
                        //returnStr = string.IsNullOrEmpty(returnStr) ? "微信小程序(后台默认绑定)" : (returnStr + ",微信小程序(后台默认绑定)");
                        returnStr.Add("微信小程序(后台默认绑定)");
                    else
                    {
                        if (list != null && list.Count > 0)
                        {
                            var findEn= list.Find(x => x.AppID.ToLower() == appId.ToLower());
                            if (findEn != null)
                                //returnStr = string.IsNullOrEmpty(returnStr) ? $"{findEn.Name}" : (returnStr + $",{findEn.Name}");
                                returnStr.Add($"{findEn.Name}");
                            else
                                //returnStr = string.IsNullOrEmpty(returnStr) ? $"微信小程序({appId})" : (returnStr + $",微信小程序({ appId})");
                                returnStr.Add($"微信小程序({appId})");
                        }
                        else
                        {
                            //returnStr = string.IsNullOrEmpty(returnStr) ? $"微信小程序({appId})" : (returnStr + $",微信小程序({ appId})");
                            returnStr.Add($"微信小程序({appId})");
                        }
                    }
                    break;
                case PlatForm.AliPayMini:
                    if (list != null && list.Count > 0)
                    {
                        var findEn = list.Find(x => x.AppID.ToLower() == appId.ToLower());
                        if (findEn != null)
                            returnStr.Add($"{findEn.Name}");
                        else
                            returnStr.Add($"支付宝小程序({appId})");
                    }
                    else
                    {
                        returnStr.Add($"支付宝小程序({appId})");
                    }
                    break;
                case PlatForm.YunShanFuMini:
                    returnStr.Add("云闪付小程序(云闪付)");
                    break;
                case PlatForm.TiktokMini:
                    returnStr.Add("抖音小程序(默认)");
                    break;
                default:
                    //returnStr = string.IsNullOrEmpty(returnStr) ? "H5" : (returnStr + ",H5");
                    returnStr.Add("H5");
                    break;
            }
            return returnStr;
        }
        #endregion

        #endregion

        #region 转换Html数据
        /// <summary>
        /// 转换Html数据
        /// </summary>
        /// <param name="htmlListData"></param>
        /// <param name="isTopDecode"></param>
        /// <returns></returns>
        private static List<string> DeserializeHtmlList(string htmlListData, bool isTopDecode = false)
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
        #endregion

        #region 获取内容管理分类
        /// <summary>
        /// 获取内容管理分类
        /// </summary>
        /// <param name="parentId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.IndexPage)]
        public async Task<JsonResult> GetContentCategory(long mallID, long parentId = 0)
        {
            var data = await articleCategoryRepo.GetListAsyncV2(mallID, 1, parentId, false);
            if (parentId == 0 && data != null && data.Count > 0)
            {
                var info = data.FirstOrDefault();
                data = await articleCategoryRepo.GetListAsyncV2(mallID, 1, info.ID, false);
            }
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region  获取商场集团下所有商场
        /// <summary>
        /// 获取商场所属集团下所有有效商场
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="id">配置ID</param>
        /// <returns></returns>
        public async Task<ViewResult> MallShow(long mallID, long id,List<long> mallIdList = null)
        {
            // 城市分组后的列表数据
            var canSelMallListModel = new List<Models.CanSelMallListModel>();
            if (mallIdList != null)
            {
                if(mallIdList.Count == 1 && mallIdList[0] == 0)
                {
                    mallIdList = new List<long>();
                }
            }
            // 选择的商场ID集合
            var selectedMallIDList = new List<long>();
            // 可选择的商场列表
            List<Entity.Mall> malllist = new List<Entity.Mall>();

            #region 查询已选择的商场 侧边栏 且样式选择4 时
            // 查询首页模板配置信息
            var model = await indexPageDraftRepo.GetIndexPageDraftByIDV2(id: id, mallID: mallID);
            // 是侧边栏时 进行下一步
            if (model != null && model.PageItemList != null && model.PageItemList.Count > 0)
            {
                // 查询侧边栏信息 头部导航只能有一个  
                var findNavigatorItem = model.PageItemList.Find(x => x.PageAsse == PageAsse.Navigator);
                if (findNavigatorItem != null)
                {
                    // 通过导航ID查询导航栏信息数据
                    var navigatorItem = await indexNavigatorDraftRepo.GetNavigatorDraftByIDV2(id: findNavigatorItem.PageAsseID);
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

            #region 合并
            if(mallIdList == null || mallIdList.Count < 1)
            {
                selectedMallIDList = new List<long>();
            }
            else
            {
                selectedMallIDList = mallIdList;
            }
            #endregion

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

        #region 获取商场小程序AppID下拉列表
        /// <summary>
        /// 获取商场小程序AppID下拉列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public List<AppletViewModel> GetAppletAppIDList(long mallID)
        {
            var applyList = new List<AppletViewModel>();
            try
            {
                APIResponse<List<WxMiniAppModel>> weAppResult = Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.AcquireWxMiniAppList(new GetWxMiniAppRequest
                {
                    MallID = mallID
                });
                if (weAppResult.Code == ApiReponseCode.Success && weAppResult.Data != null && weAppResult.Data.Count > 0)
                {
                    foreach (var item in weAppResult.Data)
                    {
                        // 暂不支持支付宝小程序，查询出来如果为支付宝小程序则先去掉
                        if (item.LiteAppType == 2) { continue; }
                        applyList.Add(new AppletViewModel()
                        {
                            ID = $"{item.AppID}",
                            Name = $"微信小程序:{item.Name}({item.AppID})",
                            AppID = item.AppID,
                            Version = item.Version
                        });
                    }
                }
            }
            catch
            {

            }
            return applyList;
        }
        #endregion

        #region 查询页面下绑定的AppID列表数据
        /// <summary>
        /// 查询页面下绑定的AppID列表数据
        /// </summary>
        /// <param name="pageID">页面ID</param>
        /// <returns></returns>
        public async Task<JsonResult> GetAppletAppIDListByPageID(long pageID)
        {
            var pageDraftEntity = await indexPageDraftRepo.GetPageSettingPage(pageId: pageID);
            if(pageDraftEntity!=null)
            {
                // 获取商场下所有的APPID
                var appIDList = GetAppletAppIDList(mallID: pageDraftEntity.MallID);
                if (appIDList != null && appIDList.Count > 0)
                {
                    if (pageDraftEntity.PageType == PageType.Custom)
                    {
                        return Json(new { success=true, data = appIDList });
                    }
                    else
                    {
                        if (pageDraftEntity.PageApplyPlatformList != null && pageDraftEntity.PageApplyPlatformList.Count > 0)
                        {
                            var bindAppIDList = pageDraftEntity.PageApplyPlatformList.Select(o => o.AppID).ToList();
                            var findAppIDList = appIDList.FindAll(x => bindAppIDList.Contains(x.AppID));
                            if (findAppIDList != null && findAppIDList.Count > 0)
                            {
                                return Json(new { success = true, data = findAppIDList });
                            }
                        }
                    }
                }
            }
            return Json(new {success=false});
        }

        #endregion

        #endregion

        #region 新版页面管理若还没升级进入此页面则跳转到升级页面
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

        public async Task<JsonResult> UpGrade(long? mallId)
        {
            if(!mallId.HasValue ||  mallId.Value < 10000)
            {
                return Json(new { success = false, mess = "商场ID不存在" });
            }

            #region 插入升级商场

            var tupleExists = await newEditionPageRepo.ModifyUpGrade(mallID: mallId.Value);
            if(!tupleExists.Item1)
            {
                return Json(new { success = false, mess = tupleExists.Item2 });
            }

            #endregion

            var refreshPageList = await indexPageDraftRepo.GetNeedRefreshPageList(mallID: Identity.MallID);
            if(refreshPageList!=null && refreshPageList.Count>0)
            {
                ////// 个人中心沿用之前都是放在微信中
                List<PageApplyPlatform> pageApplyList;
                foreach (var item in refreshPageList)
                {
                    if (item.MallID == Identity.MallID)
                    {
                        pageApplyList = new List<PageApplyPlatform>();
                        var isHasAppID = false;
                        if (!string.IsNullOrEmpty(item.AppId))
                        {
                            isHasAppID = true;
                        }
                        pageApplyList.Add(new PageApplyPlatform()
                        {
                            AppID = string.IsNullOrEmpty(item.AppId) ? "" : item.AppId,
                            GUID = Mc.Util.GUDIHelper.GetBy32(),
                            OperatorID = item.UpdatorID,
                            OperateTime = item.UpdateTime,
                            Operator = item.Updator,
                            PageStatus = 0,
                            PageType = item.PageType,
                            PlatForm = isHasAppID ? Enum.PlatForm.WeixinMini : item.PlatForm
                        }); ;
                        await indexPageDraftRepo.ModifyRefreshPageIndex(pageId: item.ID, pageApplyPlatList: pageApplyList);
                    }
                }
                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = true,mess="没有可更改的数据,请联系管理员" });
            }

        }

        #endregion

        #region 通过商场获取商场的精选商品聚合分类信息
        /// <summary>
        /// 通过商场获取商场的精选商品聚合分类信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public JsonResult GetShoppingMallClassify(long mallID)
        {
            var classifyList = new List<ShoppingMallClassifyModel>();
            try
            {
                var shoppingMallResult = ShoppingMall.Service.Client.APIClient.GetInstance.GetProductChosenCategory(mallId: mallID);
                if(shoppingMallResult.Code==1 && shoppingMallResult.Data!=null)
                {
                    foreach(var item in shoppingMallResult.Data)
                    {
                        classifyList.Add(new ShoppingMallClassifyModel()
                        {
                            ID = item.ID.ToString(),
                            Name = item.Name
                        }) ;
                    }
                    return Json(new { code = true, data = classifyList });
                }
                return Json(new { code = false, data = classifyList });
            }
            catch
            {
                return Json(new {code=false, data = classifyList });
            }
        }
        #endregion

        #region 获取团购分类列表
        public async Task<JsonResult> GetTuanClassify(long mallID)
        {
            var classifyList = new List<TuanClassifyModel>();
            try
            {
                var tuanCategoryResult = await Mc.Tuan.Service.Client.APIClient.GetInstance.GetCategorysAsync(new Mc.Tuan.API.ContractModel.TuanList.GetCategoryList() { MallID = mallID });

                //var shoppingMallResult = ShoppingMall.Service.Client.APIClient.GetInstance.GetProductChosenCategory(mallId: mallID);
                if (tuanCategoryResult.Code == 1 && tuanCategoryResult.Data != null)
                {
                    foreach (var item in tuanCategoryResult.Data)
                    {
                        classifyList.Add(new TuanClassifyModel()
                        {
                            ID = item.Id.ToString(),
                            Name = item.Name
                        });
                    }
                    return Json(new { code = true, data = classifyList });
                }
                return Json(new { code = false, data = classifyList });
            }
            catch
            {
                return Json(new { code = false, data = classifyList });
            }
        }

        #endregion

        #region 通过商场获取精选分类下的分类信息
        /// <summary>
        /// 通过商场获取精选分类下的分类信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public JsonResult GetShoppingMallCategorys(long mallID)
        {
            var classifyList = new List<ShoppingMallClassifyModel>();
            try
            {
                var shoppingMallResult = ShoppingMall.Service.Client.APIClient.GetInstance.GetCategoryChosen(mallId: mallID);
                if (shoppingMallResult.Code == 1 && shoppingMallResult.Data != null)
                {
                    foreach (var item in shoppingMallResult.Data)
                    {
                        //categoryList.Add(new SysfuncCategoryVM() { ID = t.ID.ToString(), Name = t.Name, Level = 1, ParentID = "" });
                        classifyList.Add(new ShoppingMallClassifyModel()
                        {
                            ID = item.ID.ToString(),
                            Name = item.Name
                        });
                    }
                    return Json(new { code = true, data = classifyList });
                }
                return Json(new { code = false, data = classifyList });
            }
            catch
            {
                return Json(new { code = false, data = classifyList });
            }
        }

        #endregion

        #region  页面管理整体刷数据到2.5版本

        [CheckPermission(PermissionList.IndexPageTYUpGrade)]
        public async Task<ActionResult> RefreshPage()
        {
            var mallList = await mallRepo.GetNormalMall();
            if(mallList!=null && mallList.Count > 0)
            {
                foreach(var mallItem in mallList)
                {
                    var tupleExists = await newEditionPageRepo.ModifyUpGrade(mallID: mallItem.ID);
                    if(tupleExists.Item1)
                    {
                        var refreshPageList = await indexPageDraftRepo.GetNeedRefreshPageList(mallID: mallItem.ID);
                        if (refreshPageList != null && refreshPageList.Count > 0)
                        {
                            List<PageApplyPlatform> pageApplyList;
                            foreach (var item in refreshPageList)
                            {
                                if (item.MallID == mallItem.ID)
                                {
                                    pageApplyList = new List<PageApplyPlatform>();
                                    var isHasAppID = false;
                                    if (!string.IsNullOrEmpty(item.AppId))
                                    {
                                        isHasAppID = true;
                                    }
                                    pageApplyList.Add(new PageApplyPlatform()
                                    {
                                        AppID = string.IsNullOrEmpty(item.AppId) ? "" : item.AppId,
                                        GUID = Mc.Util.GUDIHelper.GetBy32(),
                                        OperatorID = item.UpdatorID,
                                        OperateTime = item.UpdateTime,
                                        Operator = item.Updator,
                                        PageStatus = 0,
                                        PageType = item.PageType,
                                        PlatForm = isHasAppID ? Enum.PlatForm.WeixinMini : item.PlatForm
                                    }); ;
                                    await indexPageDraftRepo.ModifyRefreshPageIndex(pageId: item.ID, pageApplyPlatList: pageApplyList);
                                }
                            }
                        }
                    }
                }
            }
            return View();
        }
        #endregion


        #region 查询customv3  判断项目是否开启广告投放
        private bool CheckProjectAdvertiseStatus(long mid)
        {
            string url = WebConfig.Customv3_Service + "advertise/checkProjectAdvertiseStatus";
            var request = new Models.CheckProjectAdvertiseStatusRequest(mid);
            try
            {
                var res = HttpClientUtil.Post<Customv3Result<Customerv3Data>>(url, JsonConvert.SerializeObject(request));
                if(res.m == 1 && res.d != null && res.d.bizCode == 1)
                {
                    return res.d.data;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }

        }
        #endregion

    }
}