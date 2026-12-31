using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using MongoDB.Driver;
using Mc.Mall.Enum;
using Mc.OPService.ContractModel;
using MongoDB.Bson;
using Mc.Mall.Cache;
using Mc.MessageCenter.Protocol;
using Mc.MessageCenter.Client;
using Mc.Mall.ViewModel;
using Mc.BI.Library.Service;
using Mc.Mall.MP.Business;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using Mc.MessageCenter2.Client.contract;
using Mc.MessageCenter2.Client;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class MallController : BaseController
    {
        #region 自助积分  自助指南,初始化的数据
        public const string BonusGuideConst = @"<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	<span style=""font-family:'Arial Negreta', 'Arial Normal', Arial;font-weight: 700;"">拍照积分指南</span>
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	<br />
	
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	请将收银小票保持平整，点击本商场微信公众号或商场手机APP的【拍照积分】按钮，将小票拍摄完整清晰并上传，即可完成拍照积分。
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	<br />
	
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	您在拍照的时候，至少要拍完整如下红框内的内容，否则将无法积分
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	<br />
	
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	<img src=""//i1.mallcoo.cn//mc/64794fd5-e44f-4a51-8520-56ffb591c091_500x1_3_0_0.png"" alt="""" />
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	<br />
	
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	不能正常积分？
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	<br />
	
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	1.使用拍照积分功能时，请将收银小票保持平整，拍摄时保证小票拍摄完整，消费金额等消费信息清晰可见。
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	<br />
	
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	2.点击本页的【拍照积分】按钮，页面无反应？
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	<br />
	
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	Tips：用微信客户端首页的扫一扫扫描二维码进入自助积分，或者将微信更新至6.2版本以上。
</p>            ";
        #endregion

        /// <summary>
        /// MP后台首页部分商场展示不同首页内容
        /// </summary>
        public static string IndexFSMallIDList = System.Configuration.ConfigurationManager.AppSettings["IndexFSMallIDList"];

        #region 实例化
        private MallQARepo mallQARepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallQARepo>();
            }
        }
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private BzOperateLogRepo bzOperateLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BzOperateLogRepo>();
            }
        }
        private MaintenanceRepo maintenanceRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MaintenanceRepo>();
            }
        }

        private NewsRepo newsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<NewsRepo>();
            }
        }

        private WeixinMpConfigRepo weixinMpConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WeixinMpConfigRepo>();
            }
        }
        private ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        private SPRegionRepo regionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SPRegionRepo>();
            }
        }

        private MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        private ProductModuleRepo productModuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProductModuleRepo>();
            }
        }
        private SharedRepository.MallFloorPlanRepo mallFloorPlanRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SharedRepository.MallFloorPlanRepo>(); ;
            }
        }
        private ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }
        private CommentRepo commentRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CommentRepo>();
            }
        }

        private MallLableRepo mallLableRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallLableRepo>();
            }
        }

        private MallQAFastReplyRepo mallQAFastReplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallQAFastReplyRepo>();
            }
        }
        private MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }

        ExportExcelRepo exportExcelRepo = MongoDB.Repository.RepositoryContainer.Resolve<ExportExcelRepo>();
        //private static MallCardSettingRepo mallCardSettingRepo = RepositoryContainer.Resolve<MallCardSettingRepo>();

        private static ProductPackageRepo productPackageRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProductPackageRepo>();
            }
        }

        /// <summary>
        /// 模板
        /// </summary>
        private static TemplateRepo templateRepo
        {
            get
            {
                return RepositoryContainer.Resolve<TemplateRepo>();
            }
        }

        private InternationalMobileCodeRepo internationalMobileCodeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<InternationalMobileCodeRepo>();
            }
        }

        private MallTagRepo mallTagRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallTagRepo>();
            }
        }
        /// <summary>
        /// BI-IndexSummaryService
        /// </summary>
        private IndexSummaryService indexSummaryService = new IndexSummaryService();

        /// <summary>
        /// 维保信息
        /// </summary>
        private MaintenanceBusiness maintenanceBiz = new MaintenanceBusiness();

        /// <summary>
        /// 待处理事项数据
        /// </summary>
        private TodoViewBusiness todoViewBiz = new TodoViewBusiness();
        #endregion


        #region  商场首页

        /// <summary>
        /// 商场首页V1
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> IndexV2()
        {
            if (Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.ShopUser)
            {
                Response.Redirect(WebConfig.SiteDomain_PMSN + "Home/PermissionError");
            }
            ViewBag.isIndex = true;
            var yesterday = DateTime.Now.Date.AddMonths(-1);

            Mc.Mall.Entity.Mall mall = await mallRepo.GetAsync(Identity.MallID);
            ViewBag.mall = mall;
            ViewBag.isMallUser = Identity.IsMallPlatform;
            ViewBag.isShopUser = Identity.IsShopPlatform;
            string weixinqr = GetWeixin(Identity.MallID);
            if (string.IsNullOrEmpty(weixinqr))
            {
                ViewBag.Weixin = "";
            }
            else
            {
                ViewBag.Weixin = weixinqr;
            }

            ViewBag.WeApp = await GetWeAppAsync(Identity.MallID);


            #region 查询维保信息
            var maintenanceEntity = await maintenanceBiz.GetByMallID(mallId: Identity.MallID);
            if (maintenanceEntity != null && maintenanceEntity.ID > 0)
            {
                #region 有维保信息
                //已放到用户有效性判断
                //if(maintenanceEntity.IsForcedDisuse || maintenanceEntity.Status== MaintenanceStatus.Deactivated ||
                //   maintenanceEntity.Status== MaintenanceStatus.Expired)
                //{
                //    #region 强制停用了、已停用、已过期  则直接跳转到 提示页面
                //    //return RedirectToAction("InformationTips");
                //    return RedirectToAction("MallTips", new { mallId = Identity.MallID });
                //    #endregion
                //}

                ViewBag.MaintenanceEn = maintenanceEntity;

                #endregion
            }
            #endregion

            #region 查询数据统计数据
            if (Identity.MallID > 0)
            {
                var indexSummaryData = await indexSummaryService.GetIndexSummaryData(Identity.MallID);
                ViewBag.IndexSummaryData = indexSummaryData;
            }
            #endregion

            #region 查询常用功能
            ViewBag.CommonFunctions = await templateRepo.GetAsync(x => x.TemplateID == "MP_MallIndex_CommonFunctions1");

            #endregion

            #region 查询待处理事项
            ViewBag.TodoItemList = await todoViewBiz.GetTodoItemByMallID(mallId: Identity.MallID);
            #endregion

            //ViewBag.weixinMpConfig = await GetWXConfig();


            //商场App是否已配置
            bool isAppSetted = false;
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(Identity.MallID));

            //var isExistappinfo = await appInfoRepo.ExistsAsync(t => t.AppSettingID == (int)projectConfig.ID);
            if (projectConfig != null)
            {
                isAppSetted = true;
            }
            ViewBag.isAppSetted = isAppSetted;

            #region 新闻公告
            var newFunctionList = new List<News>();
            //如果待处理事项没有时 下面公告栏展示8条，否则默认3条
            if (ViewBag.TodoItemList.Count <= 0)
            {
                newFunctionList = await newsRepo.GetNoticeList("", null, false, Enum.Status.Normal, 1, 8, true);
            }
            else
            {
                newFunctionList = await newsRepo.GetNoticeList("", null, false, Enum.Status.Normal, 1, 3, true);
            }

            //var announcementnList = await newsRepo.GetList("", 2, false, Enum.Status.Normal, 1, 3);
            List<News> newsList = new List<News>();
            newsList.AddRange(newFunctionList);
            //newsList.AddRange(announcementnList);
            #endregion

            bool flag = false;

            if (!string.IsNullOrEmpty(IndexFSMallIDList))
            {
                var idList = IndexFSMallIDList.Split(',').Select<string, long>(t => Convert.ToInt64(t)).ToList();
                if (idList != null && idList.Any())
                {
                    flag = idList.Contains(Identity.MallID);
                }
            }
            if (flag)
            {

                ViewBag.CommonFunctions = await templateRepo.GetAsync(x => x.TemplateID == "MP_MallIndex_CommonFunctions2");
                return View("IndexFS", newsList);
            }

            return View(newsList);
        }

        /// <summary>
        /// 商场首页V1
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> IndexV1(long mallID)
        {
            var indexSummaryData = await indexSummaryService.GetIndexSummaryData(mallID);

            ViewBag.IndexSummaryData = indexSummaryData;


            return View();
        }

        public async Task<ActionResult> Index()
        {
            return View();
        }

        #endregion 

        #region 商场列表
        /// <summary>
        /// 商场列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallList)]
        public ActionResult List()
        {
            ViewBag.isIndex = true;
            List<string> listCity = ServiceConfig.cityList;
            var url = "http://cms.mp{0}.mallcoo.cn/Mall/List/";
            string c = "";
            switch (WebConfig.EnvironmentType)
            {
                case "0":
                    c = "-t";
                    break;
                case "1":
                    c = "-p";
                    break;
                case "2":
                    c = "";
                    break;
                default:
                    c = "-t";
                    break;
            }
            ViewBag.Url = string.Format(url, c);


            if (listCity == null)
            {
                listCity = mallRepo.GetListCity();
                ServiceConfig.cityList = listCity;
            }

            ViewBag.listCity = listCity;
            return View();
        }

        /// <summary>
        /// 获取商场列表
        /// </summary>
        /// <param name="city"></param>
        /// <param name="status"></param>
        /// <param name="keywords"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallList)]
        public async Task<ActionResult> ListView(string city, int? online, Mc.Mall.Enum.Status? status, int? malltype, string keywords, string jsFunc, int pageIndex = 1, int pageSize = 20)
        {
            List<long> mallIDList = null;
            if (!(Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser) && !CheckLoginUtil.IsSupperAdmin(Identity.CMSUser.ID))
            {
                if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Count > 0)
                {
                    mallIDList = Identity.CMSUser.MallIDList;
                }
                else
                {
                    return View();
                }
            }

            var mallList = await mallRepo.GetList(mallIDList, city, online, status, malltype, keywords, pageIndex, pageSize);

            long count = await mallRepo.GetCount(mallIDList, city, online, status, malltype, keywords);

            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            return View(mallList.ToList());
        }

        ///// <summary>
        ///// 商场列表
        ///// </summary>
        ///// <returns></returns>
        //[CheckPermission(PermissionList.MallList)]
        //public ActionResult ForDevList()
        //{
        //    ViewBag.isIndex = true;
        //    List<string> listCity = ServiceConfig.cityList;
        //    var url = "http://cms.mp{0}.mallcoo.cn/Mall/List/";
        //    string c = "";
        //    switch (WebConfig.EnvironmentType)
        //    {
        //        case "0":
        //            c = "-t";
        //            break;
        //        case "1":
        //            c = "-p";
        //            break;
        //        case "2":
        //            c = "";
        //            break;
        //        default:
        //            c = "-t";
        //            break;
        //    }
        //    ViewBag.Url = string.Format(url, c);


        //    if (listCity == null)
        //    {
        //        listCity = mallRepo.GetListCity();
        //        ServiceConfig.cityList = listCity;
        //    }

        //    ViewBag.listCity = listCity;
        //    return View();
        //}

        ///// <summary>
        ///// 获取商场列表
        ///// </summary>
        ///// <param name="city"></param>
        ///// <param name="status"></param>
        ///// <param name="keywords"></param>
        ///// <returns></returns>
        //[CheckPermission(PermissionList.MallList)]
        //public async Task<ActionResult> ForDevListView(string city, int? online, Mc.Mall.Enum.Status? status, int? malltype, string keywords, string jsFunc, int pageIndex = 1, int pageSize = 20)
        //{
        //    List<long> mallIDList = null;
        //    if (!(Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser) && !CheckLoginUtil.IsSupperAdmin(Identity.CMSUser.ID))
        //    {
        //        if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Count > 0)
        //        {
        //            mallIDList = Identity.CMSUser.MallIDList;
        //        }
        //        else
        //        {
        //            return View();
        //        }
        //    }

        //    var mallList = await mallRepo.GetList(mallIDList, city, online, status, malltype, keywords, pageIndex, pageSize);

        //    long count = await mallRepo.GetCount(mallIDList, city, online, status, malltype, keywords);

        //    ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
        //    return View(mallList.ToList());
        //}

        /// <summary>
        /// 修改商场状态
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallEdit)]
        [IgnoreCheckMall]
        public async Task<JsonResult> UpdateMallStatus(long mid, Mc.Mall.Enum.Status status, string remark)
        {
            var mall = await mallRepo.GetAsync(x => x.ID == mid);
            if (mall == null)
            {
                return JsonResult(new { success = false, err = "参数错误，不存在此商场" });
            }

            #region 增加操作记录
            var log = new BzOperateLog()
            {
                MallID = mall.ID,
                MallName = mall.Name,
                TableType = TableType.Mall,
                BeforeStatus = mall.Status,
                AfterStatus = status,
                CreatorID = Identity.CMSUser.ID,
                Creator = Identity.CMSUser.Name,
                Desc = "商场状态由" + mall.Status.Description() + "变更为" + status.Description(),
                Remark = remark,
            };
            await bzOperateLogRepo.InsertAsync(log);
            #endregion

            var oldomcc = mall.ToBsonDocument();

            mall.Status = status;
            mall.Remark = remark;
            mall.UpdateTime = DateTime.Now;
            mall.Updator = Identity.CMSUser.Name;
            mall.UpdatorID = Identity.CMSUser.ID;

            if (status == Status.Normal)
            {
                mall.Loss = 1;
            }
            else if (status == Status.Freezed)
            {
                mall.Loss = 2;
            }
            await mallRepo.UpdateAsync(x => x.ID == mid, mall, oldomcc);

            //同步维保里的商场状态
            await maintenanceRepo.ModifyMaintenanceMallStatus(mid, status, Identity.CMSUser.ID, Identity.CMSUser.Name);
            #region java接口更新数据
            try
            {
                var updateMallRequest = new Mallcoo.PMS.Contract.Request.UpdateMallRequest
                {
                    MallID = mall.ID,
                    Status = (int)status,
                    Update = Identity.CMSUser.Name,
                    UpdateID = Identity.CMSUser.ID
                };
                var r = Mallcoo.PMS.Client.APIClient.GetInstance.UpdateMall(updateMallRequest);
            }
            catch { }

            #endregion

            return JsonResult(new { success = true, err = "" });
        }

        /// <summary>
        /// 修改商场上线状态
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallEdit)]
        public async Task<JsonResult> UpdateMallOnline(long mid)
        {
            var mall = await mallRepo.GetAsync(x => x.ID == mid);
            if (mall == null)
            {
                return JsonResult(new { success = false, err = "参数错误，不存在此商场" });
            }
            var oldomcc = mall.ToBsonDocument();

            mall.IsOnline = true;
            mall.UpdateTime = DateTime.Now;
            mall.Updator = Identity.CMSUser.Name;
            mall.UpdatorID = Identity.CMSUser.ID;

            await mallRepo.UpdateAsync(x => x.ID == mid, mall, oldomcc);

            #region java接口更新数据
            try
            {
                var updateMallRequest = new Mallcoo.PMS.Contract.Request.UpdateMallRequest
                {
                    MallID = mall.ID,
                    OnlineStatus = mall.IsOnline ? 1 : 0,
                    Update = Identity.CMSUser.Name,
                    UpdateID = Identity.CMSUser.ID
                };
                var r = Mallcoo.PMS.Client.APIClient.GetInstance.UpdateMall(updateMallRequest);
            }
            catch { }


            #endregion

            return JsonResult(new { success = true, err = "" });
        }

        /// <summary>
        /// 修改商场类型
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallEdit)]
        public async Task<JsonResult> UpdateMallType(long mid, int type)
        {
            var mall = await mallRepo.GetAsync(x => x.ID == mid);
            if (mall == null)
            {
                return JsonResult(new { success = false, err = "参数错误，不存在此商场" });
            }
            var oldomcc = mall.ToBsonDocument();
            mall.MallType = type;
            mall.UpdateTime = DateTime.Now;
            mall.Updator = Identity.CMSUser.Name;
            mall.UpdatorID = Identity.CMSUser.ID;
            await mallRepo.UpdateAsync(x => x.ID == mid, mall, oldomcc);

            if (type == 1)
            {
                #region 增加维保记录
                var findMaintenanceEn = await maintenanceBiz.GetByMallID(mallId: mid);
                if (findMaintenanceEn == null)
                {
                    var maintenanceEn = new Maintenance();
                    maintenanceEn.Address = mall.Address;
                    maintenanceEn.City = mall.City;
                    maintenanceEn.Creater = Identity.CMSUser.Name;
                    maintenanceEn.CreaterID = Identity.CMSUser.ID;
                    maintenanceEn.CreateTime = DateTime.Now;
                    maintenanceEn.ExecuteTime = 0;
                    maintenanceEn.IsEmergencyDelay = false;
                    maintenanceEn.IsForcedDisuse = false;
                    maintenanceEn.MallID = mid;
                    maintenanceEn.MallName = mall.Name;
                    maintenanceEn.AreaID = mall.SignAreaID.HasValue ? mall.SignAreaID.Value : 0;
                    maintenanceEn.Status = MaintenanceStatus.None;
                    maintenanceEn.MallStatus = Status.Normal;
                    maintenanceEn.MallType = mall.MallType;
                    await maintenanceBiz.MaintenanceAdd(maintenanceEn);
                }
                #endregion
            }
            else if (type == 2)
            {
                //切换成测试环境 删除维保数据
                //await maintenanceRepo.DeleteOneAsync(t => t.MallID == mid);
            }

            //同步维保里的商场状态
            //await maintenanceRepo.ModifyMaintenanceMallType(mid, type, Identity.CMSUser.ID, Identity.CMSUser.Name);

            return JsonResult(new { success = true, err = "" });
        }

        /// <summary>
        /// 导出商场列表(按条件导出)
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallList)]
        public async Task ExportMallListByCondition(string city, int? online, Mc.Mall.Enum.Status? status, int? malltype, string keywords)
        {
            List<long> mallIDList = null;
            if (!(Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser) && !CheckLoginUtil.IsSupperAdmin(Identity.CMSUser.ID))
            {
                if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Count > 0)
                {
                    mallIDList = Identity.CMSUser.MallIDList;
                }
                else
                {
                    Response.Write("<script>alert('没有可以导出的数据')</script>");
                    Response.End();
                }
            }

            int pageIndex = 1;
            int pageSize = 999999;
            var list = await mallRepo.GetList(mallIDList, city, online, status, malltype, keywords, pageIndex, pageSize);

            if (list != null && list.Count() > 0)
            {
                var title = "商场列表";
                //导出Excel文件
                string fileName = string.Format("{0}({1}).xls", title, DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                System.Data.DataTable dt = GetPromotionSignDataTable(list);
                //ExcelUtil.ExportDownload(dt, fileName);
                NpoiHelper.RenderToBrowser(dt, System.Web.HttpContext.Current, fileName);
            }
            else
            {
                Response.Write("<script>alert('没有可以导出的数据')</script>");
                Response.End();
            }

        }

        private System.Data.DataTable GetPromotionSignDataTable(List<Mc.Mall.Entity.Mall> list)
        {
            var table = new System.Data.DataTable();
            table.Columns.Add("ID", typeof(string));
            table.Columns.Add("商场名称", typeof(string));
            //table.Columns.Add("英文名称", typeof(string));
            table.Columns.Add("城市", typeof(string));
            //table.Columns.Add("地址", typeof(string));
            //table.Columns.Add("联系电话", typeof(string));
            table.Columns.Add("创建人", typeof(string));
            table.Columns.Add("创建时间", typeof(string));
            table.Columns.Add("上线状态", typeof(string));
            table.Columns.Add("商场类型", typeof(string));
            table.Columns.Add("状态", typeof(string));
            table.Columns.Add("状态变更备注", typeof(string));

            foreach (var model in list)
            {
                System.Data.DataRow row = table.NewRow();
                row["ID"] = model.ID;
                row["商场名称"] = model.Name;
                //row["英文名称"] = model.ENName;
                row["城市"] = model.City;
                //row["地址"] = model.Address;
                //row["联系电话"] = model.Telphone;
                row["创建人"] = "【" + model.CreatorID + "】" + model.Creator;
                row["创建时间"] = model.CreateTime;
                row["上线状态"] = model.IsOnline ? "已上线" : "待上线";
                row["商场类型"] = model.MallType == 1 ? "正式" : "测试";
                string st = "";
                switch (model.Status)
                {
                    case Mc.Mall.Enum.Status.Normal:
                        st = "正常";
                        break;
                    case Mc.Mall.Enum.Status.Freezed:
                        st = "冻结";
                        break;
                    case Mc.Mall.Enum.Status.Deleted:
                        st = "删除";
                        break;
                    default:
                        break;
                }
                row["状态"] = st;
                row["状态变更备注"] = model.Remark;
                table.Rows.Add(row);
            }
            return table;
        }
        #endregion

        #region 基础配置
        /// <summary>
        /// 基础配置
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallEdit)]
        [IgnoreCheckMall]
        public async Task<ActionResult> BasicSetting(long? mid, long? mallID)
        {
            if (mid.HasValue)
            {
                ViewBag.Mall = await mallRepo.GetAsync(mid.Value);
            }
            if (mallID.HasValue)
            {
                var mallEntity = await mallRepo.GetAsync(mallID.Value);

                if (mallEntity != null && mallEntity.ProvinceID < 1 && !string.IsNullOrEmpty(mallEntity.District))
                {
                    #region 老版本数据 通过ID查询 2020-04-15 更改为存储ID 

                    //第一步通过最后一级的名称 查询对应ID
                    var regionEn = await regionRepo.GetByName(name: mallEntity.District);
                    if (regionEn != null)
                    {
                        mallEntity.DistrictID = regionEn.ID;
                        mallEntity.CityID = regionEn.ParentID;
                        var result = await Mc.Mall.Client.APIClient.GetInstance.GetRegionListBySubsetID(new Service.ContractModel.RegionRequest() { ID = regionEn.ID });
                        if (result.Code == 1 && result.Data != null && result.Data.Count > 0)
                        {
                            // 找到市的数据
                            var findCityEn = result.Data.Find(x => x.ID == regionEn.ParentID);
                            if (findCityEn != null)
                            {
                                mallEntity.ProvinceID = findCityEn.ParentID;
                            }
                        }
                    }
                    #endregion
                }

                ViewBag.Mall = mallEntity;
                var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == mallID.Value);
                ViewBag.MallConfig = mallconfig;

                //卡券配置
                try
                {
                    var responseCC = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponConfigAsync(new Coupon.API.ContractModel.DTO.V1.GetCouponConfigParam() { mallID = mallID.Value });
                    //var responseCC = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCouponConfig(mallID.Value);
                    if (responseCC.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        ViewBag.CouponConfig = responseCC.Data;
                    }
                }
                catch { }
                //会员卡配置
                var mallcardsetting = await mallCardSettingRepo.GetAsync(x => x.MallID == mallID.Value);
                ViewBag.MallCardSetting = mallcardsetting;

            }
            ViewBag.ProvinceList = await regionRepo.GetListAsync(x => x.Depth == 1 && x.Status == 1, null, u => u.Depth, SortType.Ascending);
            return View();
        }

        /// <summary>
        /// 商场基础配置保存
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallEdit)]
        [HttpPost]
        [ValidateInput(false)]
        public async Task<JsonResult> BasicSettingEdit(string formdata, string formotherdata, string Desc, string useragreementcontent, string userAgreementDiyDesc)
        {
            var mall = JsonConvert.DeserializeObject<Mc.Mall.Entity.Mall>(formdata, settings);
            if (mall == null)
            {
                return JsonResult(new { success = false, err = "参数错误" });
            }

            var omall = await mallRepo.GetAsync(mall.ID);
            if (omall == null)
            {
                return JsonResult(new { success = false, err = "参数错误" });
            }

            //Mall
            var oldomcc = mall.ToBsonDocument();
            omall.Desc = Desc;
            omall.Name = mall.Name;
            omall.ENName = mall.ENName;

            omall.ProvinceID = mall.ProvinceID;
            omall.Province = mall.Province;
            omall.CityID = mall.CityID;
            omall.DistrictID = mall.DistrictID;


            omall.City = mall.City;
            omall.District = mall.District;
            omall.Address = mall.Address;
            omall.Location = mall.Location;
            omall.MapTopLeftLoc = mall.MapTopLeftLoc;
            omall.MapBottomRightLoc = mall.MapBottomRightLoc;
            omall.Logo = mall.Logo;
            omall.Photo = mall.Photo;
            omall.Telphone = mall.Telphone;
            omall.UpdateTime = DateTime.Now;
            omall.Updator = Identity.CMSUser.Name;
            omall.UpdatorID = Identity.CMSUser.ID;
            await mallRepo.UpdateAsync(x => x.ID == omall.ID, omall, oldomcc);

            #region java接口更新数据
            try
            {
                var city = await regionRepo.GetAsync(x => x.ID == mall.CityID);
                var updateMallRequest = new Mallcoo.PMS.Contract.Request.UpdateMallRequest
                {
                    MallID = mall.ID,
                    Address = mall.Address,
                    City = mall.City,
                    CityID = mall.CityID,
                    District = mall.District,
                    DistrictID = mall.DistrictID,
                    EnName = mall.ENName,
                    Latitude = mall.Location.latitude,
                    Longitude = mall.Location.longitude,
                    MallName = mall.Name,
                    Province = mall.Province,
                    ProvinceID = mall.ProvinceID,
                    CityLevel = city.CityLevel,
                    Update = Identity.CMSUser.Name,
                    UpdateID = Identity.CMSUser.ID
                };
                var r = Mallcoo.PMS.Client.APIClient.GetInstance.UpdateMall(updateMallRequest);
            }
            catch { }

            #endregion

            //CouponConfig
            var ccModel = JsonConvert.DeserializeObject<Mc.Coupon.API.ContractModel.DTO.V1.CouponConfigModel>(formotherdata, settings);
            var operatingCouponConfigRequest = Mc.Util.ModelConverter.ConvertObject<Mc.Coupon.API.ContractModel.DTO.V1.CouponConfigModel, Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.OperatingCouponConfigParam>(ccModel);
            operatingCouponConfigRequest.MallID = ccModel.MallID;
            operatingCouponConfigRequest.TypeList = ccModel.TypeList;
            await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.OperatingCouponConfigAsync(operatingCouponConfigRequest);

            //MallConfig
            var mallconfigdata = JsonConvert.DeserializeObject<Mc.Mall.Entity.MallConfig>(formotherdata, settings);
            var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == mallconfigdata.MallID);
            if (mallconfig != null)
            {
                var oldmconfig = mallconfig.ToBsonDocument();

                mallconfig.Contract = mallconfigdata.Contract;
                mallconfig.Remark = mallconfigdata.Remark;
                mallconfig.HasPasswordForVerify = ccModel.IsPwdForVerify;
                mallconfig.PasswordForVerify = ccModel.Password;
                mallconfig.IsCheckPhoneForLogin = mallconfigdata.IsCheckPhoneForLogin;
                mallconfig.IsComment = mallconfigdata.IsComment;
                mallconfig.IsAllowChangeMobile = mallconfigdata.IsAllowChangeMobile;
                mallconfig.IsRegVerifiCode = mallconfigdata.IsRegVerifiCode;
                await mallConfigRepo.UpdateAsync(x => x.MallID == mallconfigdata.MallID, mallconfig, oldmconfig);
            }
            else
            {
                MallConfig mc = new MallConfig();
                mc.MallID = mallconfigdata.MallID;
                mc.Contract = mallconfigdata.Contract;
                mc.Remark = mallconfigdata.Remark;
                mc.HasPasswordForVerify = ccModel.IsPwdForVerify;
                mc.PasswordForVerify = ccModel.Password;
                mc.IsCheckPhoneForLogin = mallconfigdata.IsCheckPhoneForLogin;
                mc.IsComment = mallconfigdata.IsComment;
                mc.IsAllowChangeMobile = mallconfigdata.IsAllowChangeMobile;
                mc.IsRegVerifiCode = mallconfigdata.IsRegVerifiCode;
                await mallConfigRepo.InsertAsync(mc);
            }
            try
            {
                await Mc.Common.Cache.CommonCache.Instance.SetAsync(mallconfigdata.MallID, Common.Cache.CommonCache.CommonCacheEnum.IsRegVerifiCode, mallconfigdata.IsRegVerifiCode.ToString());
            }
            catch { }

            //MallCardSetting
            var mallcardsettingdata = JsonConvert.DeserializeObject<Mc.ClientUser.Entity.MallCardSetting>(formotherdata, settings);
            var mallcardsetting = await mallCardSettingRepo.GetAsync(x => x.MallID == mallcardsettingdata.MallID);
            if (mallcardsetting != null)
            {
                var oldmallcardsetting = mallcardsetting.ToBsonDocument();
                mallcardsetting.HaveAppPassword = mallcardsettingdata.HaveAppPassword;
                mallcardsetting.RegisterSuccessTip = mallcardsettingdata.RegisterSuccessTip;
                mallcardsetting.OpenSuccsessTip = mallcardsettingdata.OpenSuccsessTip;
                mallcardsetting.CardUseDesc = mallcardsettingdata.CardUseDesc;
                mallcardsetting.IsDefaultUserAgreementContent = mallcardsettingdata.IsDefaultUserAgreementContent;
                mallcardsetting.UserAgreementContent = useragreementcontent;
                mallcardsetting.UserAgreementVersion = mallcardsettingdata.UserAgreementVersion;
                mallcardsetting.UserAgreementDiyDesc = userAgreementDiyDesc;
                mallcardsetting.UseRegDesc = mallcardsettingdata.UseRegDesc;
                mallcardsetting.IsUserAccountLogout = mallcardsettingdata.IsUserAccountLogout;
                mallcardsetting.UpdateTime = DateTime.Now;
                mallcardsetting.Updator = Identity.CMSUser.Name;
                mallcardsetting.UpdatorID = Identity.CMSUser.ID;
                await mallCardSettingRepo.UpdateAsync(x => x.MallID == mallcardsettingdata.MallID, mallcardsetting, oldmallcardsetting);
            }
            else
            {
                Mc.ClientUser.Entity.MallCardSetting mcs = new ClientUser.Entity.MallCardSetting();
                mcs.MallID = mallcardsettingdata.MallID;
                mcs.HaveAppPassword = mallcardsettingdata.HaveAppPassword;
                mcs.RegisterSuccessTip = mallcardsettingdata.RegisterSuccessTip;
                mcs.OpenSuccsessTip = mallcardsettingdata.OpenSuccsessTip;
                mcs.CardUseDesc = mallcardsettingdata.CardUseDesc;
                mcs.IsDefaultUserAgreementContent = mallcardsettingdata.IsDefaultUserAgreementContent;
                mcs.UserAgreementContent = useragreementcontent;
                mcs.UserAgreementVersion = mallcardsettingdata.UserAgreementVersion;
                mcs.UserAgreementDiyDesc = userAgreementDiyDesc;
                mcs.UseRegDesc = mallcardsettingdata.UseRegDesc;
                mcs.IsUserAccountLogout = mallcardsettingdata.IsUserAccountLogout;
                mcs.UpdateTime = DateTime.Now;
                mcs.Updator = Identity.CMSUser.Name;
                mcs.UpdatorID = Identity.CMSUser.ID;
                await mallCardSettingRepo.InsertAsync(mcs);
            }
            //将城市数据清空
            ServiceConfig.cityList = null;

            #region 修改维保基础数据信息
            try
            {
                await maintenanceBiz.ModifyByMallID(mallID: mall.ID, name: mall.Name, city: mall.City, address: mall.Address);
            }
            catch
            {

            }
            #endregion

            return JsonResult(new { success = true, err = "" });
        }
        #endregion

        #region 高级配置
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallConfig,PermissionList.MallConfigView)]
        public async Task<ActionResult> MallConfig(long? mallID)
        {
            if (mallID.HasValue)
            {
                var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == mallID.Value);
                if (mallconfig != null && string.IsNullOrEmpty(mallconfig.ProductPackageCode))
                {
                    mallconfig.ProductPackageCode = "mallcooStandard";
                }
                ViewBag.MallConfig = mallconfig;
                ViewBag.mid = mallID.Value;

                var mallcardsetting = await mallCardSettingRepo.GetAsync(x => x.MallID == mallID.Value);
                ViewBag.MallCardSetting = mallcardsetting;

            }
            var productmodulelist = await productModuleRepo.GetListAsync();
            ViewBag.productmodulelist = productmodulelist;
            var productPackageList = await productPackageRepo.GetListAsync();
            ViewBag.productPackageList = productPackageList;
            return View();
        }

        [CheckPermission(PermissionList.MallConfig)]
        [HttpPost]
        [ValidateInput(false)]
        public async Task<JsonResult> PostMallConfig(string productModuleCodeList, string formDataCard, bool isChangeAccount, bool IsUseBlockMap, string crmSnsTypeList, string thirdMap, string liteAppPluginVersion, string liteAppPluginAppID, string liteAppPluginUrl, long productPackageID, string productPackageCode, bool isInternationalMobileNumber, string mobileCodeList, List<int> aliPaySnsTypeList, FaceBaseVendorType faceBaseVendorType, List<int> oauthlogin)
        {
            try
            {
                var mallcardsettingdata = JsonConvert.DeserializeObject<Mc.ClientUser.Entity.MallCardSetting>(formDataCard, settings);
                if (mallcardsettingdata.CRMType == 2 || mallcardsettingdata.CRMType == 4 || mallcardsettingdata.CRMType == 5)
                {
                    mallcardsettingdata.IsThirdCRM = true;
                }
                else
                {
                    mallcardsettingdata.IsThirdCRM = false;
                }
                var mallcardsetting = await mallCardSettingRepo.GetAsync(x => x.MallID == mallcardsettingdata.MallID);
                if (mallcardsetting != null)
                {
                    var oldmallcardsetting = mallcardsetting.ToBsonDocument();
                    mallcardsetting.IsThirdCRM = mallcardsettingdata.IsThirdCRM;
                    mallcardsetting.IsOpenCard = mallcardsettingdata.IsOpenCard;
                    mallcardsetting.IsBingMallCard = mallcardsettingdata.IsBingMallCard;
                    mallcardsetting.IsChangeMallCard = mallcardsettingdata.IsChangeMallCard;
                    mallcardsetting.IsRegisterOpenCard = mallcardsettingdata.IsRegisterOpenCard;
                    mallcardsetting.IsWXOpenCard = mallcardsettingdata.IsWXOpenCard;
                    mallcardsetting.IsWXCreatUser = mallcardsettingdata.IsWXCreatUser;
                    mallcardsetting.BindSearchType = mallcardsettingdata.BindSearchType;
                    mallcardsetting.CRMType = mallcardsettingdata.CRMType;
                    mallcardsetting.UpdateTime = DateTime.Now;
                    mallcardsetting.Updator = Identity.CMSUser.Name;
                    mallcardsetting.UpdatorID = Identity.CMSUser.ID;

                    await mallCardSettingRepo.UpdateAsync(x => x.MallID == mallcardsettingdata.MallID, mallcardsetting, oldmallcardsetting);
                }
                else
                {
                    Mc.ClientUser.Entity.MallCardSetting mcs = new ClientUser.Entity.MallCardSetting();
                    mcs.MallID = mallcardsettingdata.MallID;
                    mcs.IsThirdCRM = mallcardsettingdata.IsThirdCRM;
                    mcs.CRMType = mallcardsettingdata.CRMType;
                    mcs.IsOpenCard = mallcardsettingdata.IsOpenCard;
                    mcs.IsBingMallCard = mallcardsettingdata.IsBingMallCard;
                    mcs.IsChangeMallCard = mallcardsettingdata.IsChangeMallCard;
                    mcs.IsRegisterOpenCard = mallcardsettingdata.IsRegisterOpenCard;
                    mcs.IsWXCreatUser = mallcardsettingdata.IsWXCreatUser;
                    mcs.IsWXOpenCard = mallcardsettingdata.IsWXOpenCard;
                    mcs.BindSearchType = mallcardsettingdata.BindSearchType;
                    mcs.UpdateTime = DateTime.Now;
                    mcs.Updator = Identity.CMSUser.Name;
                    mcs.UpdatorID = Identity.CMSUser.ID;
                    await mallCardSettingRepo.InsertAsync(mcs);
                }

                //缓存配置到cache
                var cache = new CacheEntity.UserCenterConfig_CE()
                {
                    MallID = mallcardsettingdata.MallID,
                    IsBingMallCard = mallcardsettingdata.IsBingMallCard,
                    IsChangeMallCard = mallcardsettingdata.IsChangeMallCard,
                    IsOpenCard = mallcardsettingdata.IsOpenCard,
                    IsRegisterOpenCard = mallcardsettingdata.IsRegisterOpenCard,
                    IsThirdCRM = mallcardsettingdata.IsThirdCRM,
                    CRMType = mallcardsettingdata.CRMType,
                    IsWXCreatUser = mallcardsettingdata.IsWXCreatUser,
                    IsWXOpenCard = mallcardsettingdata.IsWXOpenCard,
                    BindSearchType = (int)mallcardsettingdata.BindSearchType
                };
                await Mc.ClientUser.Cache.UserCenterConfigCache.Instance.SetUserCenterConfig(cache);

                await Mc.Common.Cache.CommonCache.Instance.SetAsync(mallcardsettingdata.MallID, Common.Cache.CommonCache.CommonCacheEnum.GetProductPackage, productPackageCode);

                //var cacheET = new CacheEntity.MallCardSetting_CE()
                //{
                //    MallID = mallcardsettingdata.MallID,
                //    IsWXCreatUser = mallcardsettingdata.IsWXCreatUser
                //};
                //MallCardSettingCache.Instance.Set(cacheET);

                var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == mallcardsettingdata.MallID);
                bool IsAliPay = false;
                if (mallconfig != null)
                {
                    var oldomcc = mallconfig.ToBsonDocument();
                    if (!string.IsNullOrEmpty(productModuleCodeList))
                    {
                        string temp1 = productModuleCodeList.Substring(1, productModuleCodeList.Length - 2).Replace("\"", "");
                        var codelist = temp1.Split(',').ToList();
                        var productmodulelist = await productModuleRepo.GetListAsync();

                        List<ProductModule> pmlist = new List<ProductModule>();
                        pmlist.AddRange(productmodulelist.Where(x => codelist.Contains(x.ModuleCode) && x.ModuleCode != "ThirdMap").ToList());
                        if (codelist.Contains("ThirdMap") && mallconfig.ProductModuleList != null && mallconfig.ProductModuleList.Where(t => t.ModuleCode == "ThirdMap").Count() > 0)
                        {
                            var thirdMapObj = mallconfig.ProductModuleList.FirstOrDefault(t => t.ModuleCode == "ThirdMap");
                            thirdMapObj.ModelUrl = thirdMap;
                            pmlist.Add(thirdMapObj);
                        }
                        else if (codelist.Contains("ThirdMap"))
                        {
                            var thirdMapObj = productmodulelist.Where(x => x.ModuleCode == "ThirdMap").FirstOrDefault();
                            thirdMapObj.ModelUrl = thirdMap;
                            pmlist.Add(thirdMapObj);
                        }
                        if (codelist.Contains("BaseNavigate2.0"))
                        {
                            var thirdMapObj = productmodulelist.Where(x => x.ModuleCode == "BaseNavigate2.0").FirstOrDefault();
                            thirdMapObj.ModelUrl = thirdMap;
                            thirdMapObj.LiteAppPluginVersion = liteAppPluginVersion;
                            thirdMapObj.LiteAppPluginAppID = liteAppPluginAppID;
                            thirdMapObj.LiteAppPluginUrl = liteAppPluginUrl;
                            pmlist.Add(thirdMapObj);
                        }
                        mallconfig.ProductModuleList = pmlist;
                    }
                    else
                    {
                        mallconfig.ProductModuleList = null;
                    }
                    mallconfig.IsChangeAccount = isChangeAccount;
                    mallconfig.IsUseBlockMap = IsUseBlockMap;
                    mallconfig.ProductPackageID = productPackageID;
                    mallconfig.ProductPackageCode = productPackageCode;
                    if (!string.IsNullOrEmpty(crmSnsTypeList) && crmSnsTypeList != "[]")
                    {
                        string temp = crmSnsTypeList.Substring(1, crmSnsTypeList.Length - 2).Replace("\"", "");
                        var tempList = temp.Split(',').ToList();
                        var snsTypeList = tempList.Select<string, SNSType>(x => (SNSType)System.Enum.Parse(typeof(SNSType), x)).ToList();
                        mallconfig.CRMSNSTypeList = snsTypeList;
                    }
                    else
                    {
                        mallconfig.CRMSNSTypeList = null;
                    }

                    mallconfig.AliPaySNSTypeList = aliPaySnsTypeList;

                    if (mallconfig.CRMSNSTypeList != null && mallconfig.CRMSNSTypeList.Count > 0)
                    {
                        var aliPayValue = mallconfig.CRMSNSTypeList.FirstOrDefault(t => t == SNSType.AliPay);
                        IsAliPay = aliPayValue == SNSType.AliPay ? true : false;
                    }

                    mallconfig.IsInternationalMobileNumber = isInternationalMobileNumber;
                    if (!string.IsNullOrEmpty(mobileCodeList) && mobileCodeList != "[]")
                    {
                        string temp = mobileCodeList.Substring(1, mobileCodeList.Length - 2).Replace("\"", "");
                        var tempList = temp.Split(',').ToList();
                        var mobileCodeIDList = tempList.Select<string, long>(x => Convert.ToInt64(x)).ToList();
                        mallconfig.InternationalMobileIDList = mobileCodeIDList;


                    }
                    else
                    {
                        mallconfig.InternationalMobileIDList = null;
                    }

                    mallconfig.FaceBaseVendorType = faceBaseVendorType;
                    mallconfig.OauthLogin = oauthlogin;
                    await mallConfigRepo.UpdateAsync(x => x.MallID == mallcardsettingdata.MallID, mallconfig, oldomcc);
                }
                else
                {
                    MallConfig mc = new MallConfig();
                    mc.MallID = mallcardsettingdata.MallID;
                    if (!string.IsNullOrEmpty(productModuleCodeList))
                    {
                        string temp1 = productModuleCodeList.Substring(1, productModuleCodeList.Length - 2).Replace("\"", "");
                        var codelist = temp1.Split(',').ToList();
                        var productmodulelist = await productModuleRepo.GetListAsync();
                        List<ProductModule> pmlist = new List<ProductModule>();
                        pmlist.AddRange(productmodulelist.Where(x => codelist.Contains(x.ModuleCode) && x.ModuleCode != "ThirdMap").ToList());
                        if (codelist.Contains("ThirdMap"))
                        {
                            var thirdMapObj = productmodulelist.Where(x => x.ModuleCode == "ThirdMap").FirstOrDefault();
                            thirdMapObj.ModelUrl = thirdMap;
                            pmlist.Add(thirdMapObj);
                        }
                        if (codelist.Contains("BaseNavigate2.0"))
                        {
                            var thirdMapObj = productmodulelist.Where(x => x.ModuleCode == "BaseNavigate2.0").FirstOrDefault();
                            thirdMapObj.ModelUrl = thirdMap;
                            thirdMapObj.LiteAppPluginVersion = liteAppPluginVersion;
                            thirdMapObj.LiteAppPluginAppID = liteAppPluginAppID;
                            thirdMapObj.LiteAppPluginUrl = liteAppPluginUrl;
                            pmlist.Add(thirdMapObj);
                        }
                        //mc.ProductModuleList = productmodulelist.Where(x => codelist.Contains(x.ModuleCode)).ToList();
                        mc.ProductModuleList = pmlist;
                    }

                    if (!string.IsNullOrEmpty(crmSnsTypeList) && crmSnsTypeList != "[]")
                    {
                        string temp = crmSnsTypeList.Substring(1, crmSnsTypeList.Length - 2).Replace("\"", "");
                        var tempList = temp.Split(',').ToList();
                        var snsTypeList = tempList.Select<string, SNSType>(x => (SNSType)System.Enum.Parse(typeof(SNSType), x)).ToList();
                        mc.CRMSNSTypeList = snsTypeList;
                    }

                    if (mc.CRMSNSTypeList != null && mc.CRMSNSTypeList.Count > 0)
                    {
                        var aliPayValue = mc.CRMSNSTypeList.FirstOrDefault(t => t == SNSType.AliPay);
                        IsAliPay = aliPayValue == SNSType.AliPay ? true : false;
                    }

                    mc.IsChangeAccount = isChangeAccount;
                    mc.IsUseBlockMap = IsUseBlockMap;
                    mc.ProductPackageID = productPackageID;
                    mc.ProductPackageCode = productPackageCode;

                    mc.IsInternationalMobileNumber = isInternationalMobileNumber;
                    if (!string.IsNullOrEmpty(mobileCodeList) && mobileCodeList != "[]")
                    {
                        string temp = mobileCodeList.Substring(1, mobileCodeList.Length - 2).Replace("\"", "");
                        var tempList = temp.Split(',').ToList();
                        var mobileCodeIDList = tempList.Select<string, long>(x => Convert.ToInt64(x)).ToList();
                        mc.InternationalMobileIDList = mobileCodeIDList;
                    }
                    mc.FaceBaseVendorType = faceBaseVendorType;
                    mc.OauthLogin = oauthlogin;
                    await mallConfigRepo.InsertAsync(mc);
                }

                if (IsAliPay)
                {
                    var req = new Mc.OPService.ContractModel.Ali.AliRequest()
                    {
                        MallID = mallcardsettingdata.MallID
                    };
                    var res = Mc.OPService.Client.APIClient.GetInstance.TradeInfoSubscribe(req);
                    if (res.Code != Mc.OPService.Code.CodeEnum.Success && res.AliCode != Mc.OPService.Code.AliCodeEnum.TRADE_NOTIFY_EXIST)
                    {
                        return JsonResult(new { success = false, err = res.Message });
                    }

                    if (res.Code == Mc.OPService.Code.CodeEnum.Success && !string.IsNullOrWhiteSpace(res.Data))
                    {
                        ///口碑商圈交易订阅结果
                        await mallConfigRepo.FindOneAndUpdateAsync(t => t.MallID == mallcardsettingdata.MallID, MallConfigRepo.Update.Set(t => t.KouBeiOrderFlowID, res.Data));
                    }
                }
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, err = "发生错误，请重试！" + ex.Message });
            }
            return JsonResult(new { success = true, err = "" });
        }

        [HttpPost]
        public async Task<JsonResult> MobileCodeList(long mallID)
        {
            try
            {
                string myMobileCodes = "";
                if (mallID <= 0)
                {
                    mallID = Identity.MallID;
                }

                List<InternationalMobileCode> list = new List<InternationalMobileCode>();
                list = await internationalMobileCodeRepo.GetListAsync(t => t.ID > 0);
                var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == mallID);
                if (mallconfig != null && mallconfig.InternationalMobileIDList != null && mallconfig.InternationalMobileIDList.Count > 0)
                {
                    mallconfig.InternationalMobileIDList.ForEach(t => myMobileCodes += t.ToString() + ",");
                    if (myMobileCodes.Length > 0)
                    {
                        myMobileCodes = myMobileCodes.Substring(0, myMobileCodes.Length - 1);
                    }

                    //list.RemoveAll(t => mallconfig.MobileCodeIDList.Contains(t.ID));
                }
                if (string.IsNullOrEmpty(myMobileCodes))
                {
                    myMobileCodes = "37";
                }
                return Json(new { success = true, data = list, selData = myMobileCodes });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }
        #endregion

        #region 申请、编辑、审核、查看 部分模块
        /// <summary>
        /// 申请、编辑 部分模块
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<ActionResult> AdvancedConfig(long? mid)
        {
            long? mallID = mid;
            if (mallID.HasValue && mallID.Value > 0)
            {
                var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == mallID.Value);
                ViewBag.MallConfig = mallconfig;
                ViewBag.mid = mallID.Value;

                //卡券配置
                var responseCC = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponConfigAsync(new Coupon.API.ContractModel.DTO.V1.GetCouponConfigParam() { mallID = mallID.Value });
                if (responseCC.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    ViewBag.CouponConfig = responseCC.Data;
                }
                ////卡券配置
                //var responseCC = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCouponConfig(mallID.Value);
                //if (responseCC.Code == CardVoucher.Enum.Code.Success)
                //{
                //    ViewBag.CouponConfig = responseCC.Data;
                //}
                //会员卡配置
                Mc.ClientUser.Service.ContractModel.MallCardSettingGetRequest request = new Mc.ClientUser.Service.ContractModel.MallCardSettingGetRequest()
                {
                    MallID = mallID.Value,
                };
                var response = ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSetting(request);
                if (response.Code == 1)
                {
                    ViewBag.MallCardSetting = response.Data;
                }

            }
            var productmodulelist = await productModuleRepo.GetListAsync();
            ViewBag.productmodulelist = productmodulelist;
            var productPackageList = await productPackageRepo.GetListAsync();
            ViewBag.productPackageList = productPackageList;
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> PostAdvancedConfig(string productModuleCodeList, string formdata, bool issupwebnavi, bool ishavemaproute, long productPackageID, string productPackageCode)
        {
            bool success = true; string err = "";


            var ccModel = JsonConvert.DeserializeObject<Mc.Coupon.API.ContractModel.DTO.V1.CouponConfigModel>(formdata, settings);
            try
            {
                await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.OperatingCouponConfigAsync(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.OperatingCouponConfigParam
                {
                    IsVerifyPhone = ccModel.IsVerifyPhone,
                    IsWXAPN = ccModel.IsWXAPN,
                    IsWXCoupon = false,
                    MallID = ccModel.MallID,
                    TypeList = ccModel.TypeList

                });
            }
            catch (Exception ex)
            {
                success = false;
                err = "卡券接口发生错误，" + ex.ToString();
            }



            //var ccModel = JsonConvert.DeserializeObject<Mc.CardVoucher.ContractModel.CouponConfigModel>(formdata, settings);

            //try
            //{
            //    await Mc.CardVoucher.Service.Client.APIClient.GetInstance.OperatingCouponConfig(ccModel.IsVerifyPhone, ccModel.IsWXAPN, false, ccModel.MallID, ccModel.TypeList);
            //}
            //catch (Exception ex)
            //{
            //    success = false;
            //    err = "卡券接口发生错误，" + ex.ToString();
            //}

            var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == ccModel.MallID);
            if (mallconfig != null)
            {

                var oldomcc = mallconfig.ToBsonDocument();

                if (!string.IsNullOrEmpty(productModuleCodeList))
                {
                    string temp1 = productModuleCodeList.Substring(1, productModuleCodeList.Length - 2).Replace("\"", "");
                    var codelist = temp1.Split(',').ToList();
                    var productmodulelist = await productModuleRepo.GetListAsync();
                    mallconfig.ProductModuleList = productmodulelist.Where(x => codelist.Contains(x.ModuleCode)).ToList();
                }
                else
                {
                    mallconfig.ProductModuleList = null;
                }
                mallconfig.HasPasswordForVerify = ccModel.IsPwdForVerify;
                mallconfig.PasswordForVerify = ccModel.Password;
                mallconfig.IsSupWebNavi = issupwebnavi;
                mallconfig.IsHaveMapRoute = ishavemaproute;
                mallconfig.ProductPackageID = productPackageID;
                mallconfig.ProductPackageCode = productPackageCode;
                await mallConfigRepo.UpdateAsync(x => x.MallID == ccModel.MallID, mallconfig, oldomcc);
            }
            else
            {
                MallConfig mc = new MallConfig();
                mc.MallID = ccModel.MallID;
                if (!string.IsNullOrEmpty(productModuleCodeList))
                {
                    string temp1 = productModuleCodeList.Substring(1, productModuleCodeList.Length - 2).Replace("\"", "");
                    var codelist = temp1.Split(',').ToList();
                    var productmodulelist = await productModuleRepo.GetListAsync();
                    mc.ProductModuleList = productmodulelist.Where(x => codelist.Contains(x.ModuleCode)).ToList();
                }
                mc.HasPasswordForVerify = ccModel.IsPwdForVerify;
                mc.PasswordForVerify = ccModel.Password;
                mc.IsSupWebNavi = issupwebnavi;
                mc.IsHaveMapRoute = ishavemaproute;
                //初始化  自助积分全局配置
                mc.BonusGuide = BonusGuideConst;
                mc.IsUserInfo = false;
                mc.IsScanBonus = true;
                mc.IsPhotoBonus = true;
                mc.GuideCopy = "";
                mc.ProductPackageID = productPackageID;
                mc.ProductPackageCode = productPackageCode;

                await mallConfigRepo.InsertAsync(mc);
            }
            return JsonResult(new { success = success, err = err });
        }

        /// <summary>
        /// 审核、查看 部分模块
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<ActionResult> AuditConfig(long? mid)
        {
            long? mallID = mid;
            if (mallID.HasValue)
            {
                var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == mallID.Value);
                ViewBag.MallConfig = mallconfig;
                ViewBag.mid = mallID.Value;

                //卡券配置
                try
                {
                    var responseCC = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponConfigAsync(new Coupon.API.ContractModel.DTO.V1.GetCouponConfigParam() { mallID = mallID.Value });
                    if (responseCC.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        ViewBag.CouponConfig = responseCC.Data;
                    }
                }
                catch (Exception ex)
                {

                    throw;
                }

                ////卡券配置
                //try
                //{
                //    var responseCC = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCouponConfig(mallID.Value);
                //    if (responseCC.Code == CardVoucher.Enum.Code.Success)
                //    {
                //        ViewBag.CouponConfig = responseCC.Data;
                //    }
                //}
                //catch (Exception ex)
                //{

                //    throw;
                //}
                //会员卡配置
                Mc.ClientUser.Service.ContractModel.MallCardSettingGetRequest request = new Mc.ClientUser.Service.ContractModel.MallCardSettingGetRequest()
                {
                    MallID = mallID.Value,
                };
                var response = ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSetting(request);
                if (response.Code == 1)
                {
                    ViewBag.MallCardSetting = response.Data;
                }

            }
            var productmodulelist = await productModuleRepo.GetListAsync();
            ViewBag.productmodulelist = productmodulelist;
            var productPackageList = await productPackageRepo.GetListAsync();
            ViewBag.productPackageList = productPackageList;
            return View();
        }
        #endregion

        #region 楼层配置（ 废弃）
        ///// <summary>
        ///// 楼层配置
        ///// </summary>
        ///// <returns></returns>
        //[CheckPermission(PermissionList.MallConfig)]
        //public async Task<ActionResult> FloorConfig()
        //{
        //    ViewBag.Mall = await mallRepo.GetAsync(x => x.ID == mallID);
        //    var mallfloorplan = await mallFloorPlanRepo.GetAsync(x => x.MallID == mallID);
        //    ViewBag.MalFloorPlanList = mallfloorplan;
        //    return View();
        //}

        ///// <summary>
        ///// 保存楼层配置
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <param name="floordata"></param>
        ///// <returns></returns>
        //[CheckPermission(PermissionList.MallConfig)]
        //[HttpPost]
        //public async Task<JsonResult> EditFloorList(long mallID, string floordata)
        //{
        //    if (string.IsNullOrEmpty(floordata))
        //    {
        //        return JsonResult(new { success = false, err = "请先添加楼层信息" });
        //    }
        //    var mall = await mallRepo.GetAsync(x => x.ID == mallID);
        //    if (mall == null)
        //    {
        //        return JsonResult(new { success = false, err = "参数错误，不存在此商场" });
        //    }

        //    List<Floor> floorList = JsonConvert.DeserializeObject<List<Floor>>(floordata, settings);
        //    if (floorList == null)
        //    {
        //        return JsonResult(new { success = false, err = "请按正确格式填写楼层信息" });
        //    }

        //    if (floorList.Select(f => f.ID).Distinct().Count() < floorList.Count)
        //    {
        //        return JsonResult(new { success = false, err = "楼层ID不得重复" });
        //    }

        //    if (floorList.Select(f => f.Name).Distinct().Count() < floorList.Count)
        //    {
        //        return JsonResult(new { success = false, err = "楼层名称不得重复" });
        //    }

        //    if (floorList.Max(c => c.ID) - floorList.Min(c => c.ID) != floorList.Count - 1)
        //    {
        //        return JsonResult(new { success = false, err = "楼层ID必须是连续的、从小到大的值" });
        //    }

        //    mall.FloorList = floorList;

        //    await mallRepo.UpdateOneAsync(x => x.ID == mallID, t => t.Set(x => x.FloorList, floorList));
        //    return JsonResult(new { success = true, err = "" });
        //}

        #endregion

        #region 上传楼层平面图 （ 废弃）
        //[CheckPermission(PermissionList.MallConfig)]
        ////[ValidateInput(false)]
        //public async Task<JsonResult> EditFloorPlan(string data)
        //{
        //    GeneralEntity.MallFloorPlan floorPlan = JsonConvert.DeserializeObject<GeneralEntity.MallFloorPlan>(data, settings);
        //    if (floorPlan == null)
        //    {
        //        return JsonResult(new { success = true, err = "参数错误" });
        //    }
        //    floorPlan.UpdatorID = currentUser.ID;
        //    floorPlan.Updator = currentUser.Name;
        //    floorPlan.UpdateTime = DateTime.Now;
        //    floorPlan.SyncStatus = 0;
        //    //floorPlan.OffsetAngle = GetOffsetAngle(floorPlan.SVG);
        //    floorPlan.SVG = FilterSVG(floorPlan.SVG);

        //    if (string.IsNullOrEmpty(floorPlan.ID))
        //    {
        //        await mallFloorPlanRepo.InsertAsync(floorPlan);
        //    }
        //    else
        //    {
        //        if (!string.IsNullOrEmpty(floorPlan.SVG))
        //        {
        //            await mallFloorPlanRepo.UpdateOneAsync(x => x.ID == floorPlan.ID, floorPlan);
        //            //MallFloorPlanBLL.UpdateSVG(floorPlan);

        //        }
        //        //else
        //        //{
        //        //    MallFloorPlanBLL.RemoveFloorPlan(floorPlan._id);
        //        //}
        //    }
        //    return JsonResult(new { success = true, err = "" });
        //}

        ///// <summary>
        ///// 过滤svg的xml代码并获得铺位中心点
        ///// </summary>
        ///// <param name="svg"></param>
        ///// <returns></returns>
        //private string FilterSVG(string svg)
        //{
        //    XElement svgRoot = XElement.Parse(svg, LoadOptions.PreserveWhitespace);
        //    var els = svgRoot.Elements().ToList();

        //    foreach (var g in els)
        //    {
        //        if ((g.Attribute("class") != null &&
        //            g.Attribute("class").Value != "_area_background" &&
        //            g.Attribute("class").Value != "_area_obstacle" &&
        //            g.Attribute("class").Value != "_area_blocked" &&
        //            g.Attribute("cxy") == null &&
        //            g.HasElements))
        //        {

        //            var e = g.Elements().First();

        //            //矩形
        //            if (e.Name.LocalName == "rect" &&
        //                e.Attribute("x") != null &&
        //                e.Attribute("y") != null &&
        //                e.Attribute("width") != null &&
        //                e.Attribute("height") != null)
        //            {
        //                var cx = Convert.ToDouble(e.Attribute("x").Value) + Convert.ToDouble(e.Attribute("width").Value) / 2;
        //                var cy = Convert.ToDouble(e.Attribute("y").Value) + Convert.ToDouble(e.Attribute("height").Value) / 2;

        //                g.SetAttributeValue("cxy", string.Format("{0:N3},{1:N3}", cx, cy));
        //            }
        //            //圆形
        //            else if (e.Name.LocalName == "circle" &&
        //                e.Attribute("cx") != null &&
        //                e.Attribute("cy") != null)
        //            {
        //                g.SetAttributeValue("cxy", string.Format("{0},{1}", e.Attribute("cx").Value, e.Attribute("cy").Value));
        //            }
        //            //椭圆
        //            else if (e.Name.LocalName == "ellipse" &&
        //                e.Attribute("cx") != null &&
        //                e.Attribute("cy") != null)
        //            {
        //                g.SetAttributeValue("cxy", string.Format("{0},{1}", e.Attribute("cx").Value, e.Attribute("cy").Value));
        //            }
        //            //多边形、折线
        //            else if ((e.Name.LocalName == "polygon" || e.Name.LocalName == "polyline") &&
        //                e.Attribute("points") != null)
        //            {
        //                var points = e.Attribute("points").Value.Split(' ').ToList();
        //                if (points.Count > 0)
        //                {
        //                    points.Reverse();
        //                    var pointList = new List<InnerLoc>();

        //                    foreach (var p in points)
        //                    {
        //                        var p1 = p.Split(',');
        //                        if (p1.Count() == 2)
        //                        {
        //                            pointList.Add(new InnerLoc()
        //                            {
        //                                X = Convert.ToDouble(p1[0]),
        //                                Y = Convert.ToDouble(p1[1])
        //                            });
        //                        }
        //                    }

        //                    if (pointList.Count > 0)
        //                    {
        //                        var p0 = pointList[0];
        //                        double totalArea = 0;
        //                        double cx = 0;
        //                        double cy = 0;

        //                        for (int i = 1; i < pointList.Count - 1; i++)
        //                        {
        //                            var p1 = pointList[i];
        //                            var p2 = pointList[i + 1];
        //                            var area = ((p1.X - p0.X) * (p2.Y - p0.Y) - (p2.X - p0.X) * (p1.Y - p0.Y)) / 2;
        //                            totalArea += area;
        //                            cx += (p0.X + p1.X + p2.X) * area;
        //                            cy += (p0.Y + p1.Y + p2.Y) * area;
        //                        }

        //                        cx = cx / 3 / totalArea;
        //                        cy = cy / 3 / totalArea;

        //                        g.SetAttributeValue("cxy", string.Format("{0:N3},{1:N3}", cx, cy));
        //                    }
        //                }
        //            }
        //        }
        //    }

        //    return GetSVGXML(svgRoot);
        //}
        ///// <summary>
        ///// 根据svg XElement获取svghtml
        ///// </summary>
        ///// <param name="svg"></param>
        ///// <returns></returns>
        //private string GetSVGXML(XElement svg)
        //{
        //    return "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<!DOCTYPE svg PUBLIC \"-//W3C//DTD SVG 1.1//EN\" \"http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd\"[]>\r\n" + svg.ToString();
        //}
        #endregion

        #region 上传楼层商户Json数据 （ 废弃）
        ///// <summary>
        ///// 上传楼层商户Json数据
        ///// </summary>
        ///// <param name="data"></param>
        ///// <returns></returns>
        //public async Task<JsonResult> EditFloorShopJson(long mallid, int floorid, string data)
        //{
        //    MallFloorPlan floorPlan = await mallFloorPlanRepo.GetAsync(x => x.MallID == mallid && x.FloorID == floorid);
        //    if (floorPlan == null)
        //    {
        //        return JsonResult(new { success = false, err = "数据错误" });
        //    }
        //    JObject jsonObject = JObject.Parse(data);
        //    if (jsonObject != null)
        //    {
        //        JArray primitives = jsonObject["primitives"] as JArray;
        //        if (primitives != null && primitives.Count > 0)
        //        {
        //            var shopList = new List<FloorShop>();
        //            foreach (var p in primitives)
        //            {
        //                var floorShop = new FloorShop();
        //                floorShop.ID = long.Parse(p["bizId"].ToString());
        //                floorShop.Name = p["name"].ToString();
        //                floorShop.MapAreaID = p["mapAreaId"].ToString();

        //                int length = floorid.ToString().Length < 9 ? 2 : 3;

        //                //ShopBLL.UpdateDoorNo(floorShop.ID, floorShop.MapAreaID.Substring(length));
        //                await shopRepo.UpdateOneAsync(x => x.ID == floorShop.ID, t => t.Set(x => x.DoorNo, floorShop.MapAreaID.Substring(length)));

        //                shopList.Add(floorShop);
        //            }
        //            await mallFloorPlanRepo.UpdateOneAsync(x => x.MallID == mallid, t => t.Set(x => x.FloorID, floorid).Set(x => x.ShopList, shopList)
        //            .Set(x => x.UpdatorID, currentUser.ID).Set(x => x.Updator, currentUser.Name).Set(x => x.UpdateTime, DateTime.Now));
        //        }
        //        return JsonResult(new { success = true, err = "" });
        //    }
        //    else
        //    {
        //        return JsonResult(new { success = false, err = "请先上传json数据" });
        //    }

        //}
        #endregion

        #region 同步商家楼层信息 （ 废弃）
        /// <summary>
        /// 同步商家楼层信息
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        //public async Task<JsonResult> SyncMallFloorConfig(long mallid)
        //{
        //    var flag = false;

        //    // 获取指定商场下面的所有商家列表
        //    var shopList = ShopBLL.GetShopListByMallID(mallid, null);

        //    // 获取指定商场的楼层列表
        //    var mallFloorList = MallBLL.GetFloorList(mallid);

        //    //循环指定商场所有商家列表，比较商家的楼层名字是否与商场楼层名字一致，如不一致，更新商家楼层名字。
        //    foreach (var shop in shopList)
        //    {
        //        bool isSyncd = false;
        //        foreach (var shopFloor in shop.ShopFloorList)
        //        {
        //            string mallFloorName = mallFloorList.Find(e => e.ID == shopFloor.FloorID).Name;
        //            if (shopFloor.FloorName != mallFloorName)
        //            {
        //                shopFloor.FloorName = mallFloorName;
        //                isSyncd = true;
        //            }
        //        }

        //        if (isSyncd)
        //        {
        //            flag = ShopBLL.Update(shop);
        //        }
        //        else
        //        {
        //            flag = true;
        //        }
        //    }

        //    return JsonResult(new { success = flag, err = "" });
        //}
        #endregion

        #region 街区配置
        /// <summary>
        /// 街区配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.BlockConfigList)]
        public async Task<ActionResult> BlockConfig(long mallID)
        {
            ViewBag.Mall = await mallRepo.GetAsync(x => x.ID == mallID);
            return View();
        }

        /// <summary>
        /// 保存街区配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="floordata"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.BlockConfigEdit)]
        [HttpPost]
        public async Task<JsonResult> EditBlockList(long mallID, string blockdata)
        {
            //if (string.IsNullOrEmpty(blockdata))
            //{
            //    return JsonResult(new { success = false, err = "请先添加街区信息" });
            //}

            try
            {
                var mall = await mallRepo.GetAsync(x => x.ID == mallID);
                if (mall == null)
                {
                    return JsonResult(new { success = false, err = "参数错误，不存在此商场" });
                }

                List<Block> newBlockList = new List<Block>();
                if (!string.IsNullOrEmpty(blockdata))
                {
                    List<Block> blockList = JsonConvert.DeserializeObject<List<Block>>(blockdata, settings);
                    if (blockList == null)
                    {
                        return JsonResult(new { success = false, err = "请按正确格式填写街区信息，街区ID必须是整数" });
                    }

                    if (blockList.Select(f => f.ID).Distinct().Count() < blockList.Count)
                    {
                        return JsonResult(new { success = false, err = "街区ID不得重复" });
                    }

                    if (blockList.Select(f => f.Name).Distinct().Count() < blockList.Count)
                    {
                        return JsonResult(new { success = false, err = "街区名称不得重复" });
                    }
                    foreach (var block in blockList)
                    {
                        if (mall.BlockList != null && mall.BlockList.Exists(c => c.ID == block.ID))
                        {
                            block.FloorList = mall.BlockList.Find(c => c.ID == block.ID).FloorList;
                        }
                        newBlockList.Add(block);
                    }
                    mall.BlockList = newBlockList;
                }
                await mallRepo.FindOneAndUpdateAsync(x => x.ID == mallID, t => t.Set(x => x.BlockList, newBlockList).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), mallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                return JsonResult(new { success = true, err = "" });
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, err = "街区ID必须是整数" });
            }
        }
        #endregion

        #region 街区楼层配置
        /// <summary>
        /// 楼层配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.BlockFloorConfigList)]
        public async Task<ActionResult> BlockFloorConfig(long mallID)
        {
            ViewBag.Mall = await mallRepo.GetAsync(x => x.ID == mallID);
            return View();
        }

        /// <summary>
        /// 保存街区楼层配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="floordata"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.BlockFloorConfigEdit)]
        [HttpPost]
        public async Task<JsonResult> EditBlockFloorList(long mallID, int blockID, string floordata)
        {
            try
            {
                //if (string.IsNullOrEmpty(floordata))
                //{
                //    return JsonResult(new { success = false, err = "请先添加楼层信息" });
                //}
                var mall = await mallRepo.GetAsync(x => x.ID == mallID);
                if (mall == null)
                {
                    return JsonResult(new { success = false, err = "参数错误，不存在此商场" });
                }

                var oldomcc = mall.ToBsonDocument();

                if (!string.IsNullOrEmpty(floordata))
                {
                    List<Floor> floorList = JsonConvert.DeserializeObject<List<Floor>>(floordata, settings);
                    if (floorList == null)
                    {
                        return JsonResult(new { success = false, err = "请按正确格式填写楼层信息" });
                    }

                    //if (floorList.Select(f => f.ID).Distinct().Count() < floorList.Count)
                    //{
                    //    return JsonResult(new { success = false, err = "楼层不得重复" });
                    //}

                    if (floorList.Select(f => f.Name).Distinct().Count() < floorList.Count)
                    {
                        return JsonResult(new { success = false, err = "楼层不得重复" });
                    }
                    //if (floorList.Max(c => c.ID) - floorList.Min(c => c.ID) != floorList.Count - 1)
                    //{
                    //    return JsonResult(new { success = false, err = "楼层ID必须是连续的、从小到大的值" });
                    //}
                    var mallBlock = mall.BlockList.Find(c => c.ID == blockID);
                    if (mallBlock != null)
                    {
                        mallBlock.FloorList = floorList;
                        //int minFloorID = 0;
                        //int maxFloorID = 0;
                        ////找到最低楼层和最高楼层
                        //foreach (var block in mall.BlockList)
                        //{
                        //    if (block.FloorList != null)
                        //    {
                        //        if (block.FloorList.OrderBy(c => c.ID).First().ID < minFloorID)
                        //        {
                        //            minFloorID = block.FloorList.OrderBy(c => c.ID).First().ID;
                        //        }
                        //        if (block.FloorList.OrderByDescending(c => c.ID).First().ID > maxFloorID)
                        //        {
                        //            maxFloorID = block.FloorList.OrderByDescending(c => c.ID).First().ID;
                        //        }
                        //    }
                        //}
                        //// 更新mall.FloorList(不存在的添加,已存在保持不变)
                        //if (mall.FloorList != null)
                        //{
                        //    for (int i = minFloorID; i <= maxFloorID; i++)
                        //    {
                        //        var mallFloor = mall.FloorList.Find(c => c.ID == i);
                        //        if (mallFloor == null)
                        //        {

                        //            mall.FloorList.Add(new Floor() { ID = i, Name = (i < 0 ? string.Format("B{0}", Math.Abs(i)) : string.Format("{0}F", i + 1)) });

                        //        }
                        //        else
                        //        {


                        //            mallFloor.Name = i < 0 ? string.Format("B{0}", Math.Abs(i)) : string.Format("{0}F", i + 1);

                        //        }
                        //    }
                        //}
                        //else
                        //{
                        //    mall.FloorList = new List<Floor>();
                        //    for (int i = minFloorID; i <= maxFloorID; i++)
                        //    {
                        //        mall.FloorList.Add(new Floor() { ID = i, Name = (i < 0 ? string.Format("B{0}", Math.Abs(i)) : string.Format("{0}F", i + 1)) });

                        //    }
                        //}

                    }
                }
                else
                {
                    //mall.FloorList = new List<Floor>(); 大坑
                    if (mall.BlockList != null && mall.BlockList.Count > 0)
                    {
                        foreach (var item in mall.BlockList)
                        {
                            item.FloorList = null;
                        }
                    }

                }
                await mallRepo.UpdateAsync(x => x.ID == mallID, mall, oldomcc);
                return JsonResult(new { success = true, err = "" });
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, err = "请按正确格式填写楼层信息" });
            }
        }

        /// <summary>
        /// 保存街区配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="floordata"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetBlockFloor(long mallID, int blockID)
        {
            var mall = await mallRepo.GetAsync(x => x.ID == mallID);
            if (mall == null)
            {
                return JsonResult(new { success = false, err = "参数错误，不存在此商场" });
            }
            if (!mall.BlockList.Exists(c => c.ID == blockID))
            {
                return JsonResult(new { success = false, err = "该商场不存在此街区" });
            }

            var floorList = mall.BlockList.Find(c => c.ID == blockID).FloorList;
            if (floorList != null)
            {
                floorList = floorList.OrderBy(c => c.ID).ToList();
            }
            return JsonResult(new { success = true, r = floorList, err = "" });
        }
        #endregion

        #region 获取铺位/商家/车位位置数据
        /////// <summary>
        /////// 获取铺位/商家/车位位置数据
        /////// </summary>
        /////// <param name="mallID"></param>
        /////// <param name="floorID"></param>
        /////// <returns></returns>
        //[HttpPost]
        //public async Task<JsonResult> GetFloorData(long mallID, int floorID)
        //{
        //    var success = false;
        //    var shopList = new List<GeneralEntity.FloorShop>();
        //    var mapAreaList = new List<GeneralEntity.FloorMapArea>();
        //    var parkingList = new List<GeneralEntity.FloorParking>();
        //    var mallFloorPlan = mallFloorPlanRepo.Get(t => t.MallID == mallID && t.FloorID == floorID);

        //    if (mallFloorPlan != null)
        //    {
        //        success = true;
        //        shopList = mallFloorPlan.ShopList;
        //        mapAreaList = mallFloorPlan.MapAreaList;
        //        parkingList = mallFloorPlan.ParkingList;
        //    }

        //    return Json(new { success = success, shopList = shopList, mapAreaList = mapAreaList, parkingList = parkingList });
        //}

        ///// <summary>
        ///// 获取楼层平面图数据（缩放地图显示）
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <param name="floorID"></param>
        ///// <returns></returns>
        ////[CheckPermission(PermissionList.MallConfig)]
        //public string GetFloorPlan(long mallID, int floorID)
        //{
        //    string content = "请先上传对应的楼层平面图";
        //    var floorPlan = mallFloorPlanRepo.Get(t => t.MallID == mallID && t.FloorID == floorID);

        //    if (floorPlan != null)
        //    {
        //        content = floorPlan.SVG;

        //        XNamespace xmlns = "http://www.w3.org/2000/svg";
        //        XElement svg = XElement.Parse(content, LoadOptions.PreserveWhitespace);
        //        var els = svg.Elements().ToList();
        //        var g = new XElement(xmlns + "g", els);
        //        g.SetAttributeValue("id", "viewport");
        //        g.SetAttributeValue("transform", "translate(200,200)");

        //        var script = new XElement(xmlns + "script");
        //        XNamespace ns = "http://www.w3.org/1999/xlink";
        //        script.SetAttributeValue(ns + "href", "/assets/scripts/mall/SVGPan.js?t=v1");


        //        #region filters

        //        //var defs = new XElement(xmlns + "defs");
        //        //var filter = new XElement(xmlns + "filter");
        //        //filter.SetAttributeValue("id", "shadow");

        //        //var colorMatix = new XElement(xmlns + "feColorMatrix");
        //        //colorMatix.SetAttributeValue("in", "SourceGraphic");
        //        //colorMatix.SetAttributeValue("type", "matrix");
        //        //colorMatix.SetAttributeValue("values", "0 0 0 1 0 0 0 0 1 0 0 0 0 1 0 0 0 0 1 0");
        //        //colorMatix.SetAttributeValue("result", "colorMatix");

        //        //var offset = new XElement(xmlns + "feOffset");
        //        //offset.SetAttributeValue("in", "colorMatix");
        //        //offset.SetAttributeValue("dx", "-1");
        //        //offset.SetAttributeValue("result", "shadow");

        //        //var offset1 = new XElement(xmlns + "feOffset");
        //        //offset1.SetAttributeValue("in", "colorMatix");
        //        //offset1.SetAttributeValue("dx", "1");
        //        //offset1.SetAttributeValue("result", "shadow1");

        //        //var offset2 = new XElement(xmlns + "feOffset");
        //        //offset2.SetAttributeValue("in", "colorMatix");
        //        //offset2.SetAttributeValue("dy", "-1");
        //        //offset2.SetAttributeValue("result", "shadow2");

        //        //var offset3 = new XElement(xmlns + "feOffset");
        //        //offset3.SetAttributeValue("in", "colorMatix");
        //        //offset3.SetAttributeValue("dy", "1");
        //        //offset3.SetAttributeValue("result", "shadow3");

        //        //var merge = new XElement(xmlns + "feMerge");
        //        //var mergeNode = new XElement(xmlns + "feMergeNode");
        //        //mergeNode.SetAttributeValue("in", "shadow");
        //        //var mergeNode1 = new XElement(xmlns + "feMergeNode");
        //        //mergeNode1.SetAttributeValue("in", "shadow1");
        //        //var mergeNode2 = new XElement(xmlns + "feMergeNode");
        //        //mergeNode2.SetAttributeValue("in", "shadow2");
        //        //var mergeNode3 = new XElement(xmlns + "feMergeNode");
        //        //mergeNode3.SetAttributeValue("in", "shadow3");
        //        //var mergeNode4 = new XElement(xmlns + "feMergeNode");
        //        //mergeNode4.SetAttributeValue("in", "SourceGraphic");

        //        //merge.Add(mergeNode, mergeNode1, mergeNode2, mergeNode3, mergeNode4);
        //        //filter.Add(colorMatix, offset, offset1, offset2, offset3, merge);
        //        //defs.Add(filter);

        //        #endregion

        //        svg.AddFirst(g);
        //        svg.AddFirst(script);
        //        //svg.AddFirst(defs);
        //        els.ForEach(x =>
        //        {
        //            x.Remove();
        //        });

        //        content = "<?xml-stylesheet type=\"text/css\" href=\"/assets/css/svg.css\" ?>  \n" + svg.ToString();
        //        Response.ContentType = "application/xml";
        //    }


        //    return content;
        //}
        #endregion

        #region 评论管理

        /// <summary>
        /// 评论管理
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CommentList)]
        public async Task<ActionResult> Comment(long mallID)
        {
            ////权限判断(当前用户是否有权操作该商场or商家)
            //if (!CheckMallOrShopPermission(mallID, shopID))
            //{
            //    Util.CommonBLL.GotoError(1);
            //}
            //else
            //{
            //    //更新查看评论记录的最新一次时间
            //    if (currentUser != null)
            //    {
            //        var cmsUser = Mallcoo.Web.CMS.Auth.BLL.CMSUserBLL.GetValidUserByID(currentUser.ID);
            //        currentUser.OpenCommentListTime = DateTime.Now;
            //        Mallcoo.Web.CMS.Auth.BLL.CMSUserBLL.Update(cmsUser);
            //    }

            //    return View();
            //}
            ViewBag.shopList = await shopRepo.GetShopListAsync(mallID);
            ViewBag.mallID = mallID;
            return View();
        }

        /// <summary>
        /// 评论列表
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CommentList)]
        [HttpPost]
        public async Task<ActionResult> CommentListView(long? mallId, CommentType type, long rid, string jsFunc, int status, DateTime? beginTime, DateTime? endTime, Boolean? isReply, int pageIndex = 1, int pageSize = 10)
        {
            var list = await commentRepo.GetList(mallId, type, rid, null, status, beginTime, endTime, isReply, pageIndex, pageSize);
            long count = await commentRepo.GetCount(mallId, type, rid, null, status, beginTime, endTime, isReply);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.CommentList = list;
            ViewBag.pager = pager;

            return View();
        }

        /// <summary>
        /// 回复-编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CommentEdit)]
        public async Task<ActionResult> CommentReply(string postData,long mallID)
        {
            var flag = false;
            if (!IsCanOperate(mallID))
            {
                return Json(new { success = false, err = "用户无权限" });
            }
            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<Comment>(postData, settings);
                    
                    if (model.ID > 0)
                    {
                        var comment = await commentRepo.GetAsync(x => x.ID == model.ID);
                        if (comment == null)
                        {
                            return Json(new { success = false, err = "找不到评论数据" });
                        }
                        var oldomcc = comment.ToBsonDocument();
                        if (comment.MallID != mallID)
                        {
                            return Json(new { success = false, err = "评论回复与商场不匹配" });
                        }

                        comment.IsReply = true;
                        comment.ReplyContent = model.ReplyContent;
                        comment.ReplyTime = DateTime.Now;
                        comment.ReplyUserID = Identity.CMSUser.ID;
                        comment.ReplyUser = Identity.CMSUser.Name;
                        await commentRepo.UpdateAsync(x => x.ID == model.ID, comment, oldomcc);
                        flag = true;
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 对话列表
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CommentList)]
        [HttpPost]
        public async Task<ActionResult> DialogListView(CommentType type, long rid, long uid)
        {
            var list = await commentRepo.GetList(null, type, rid, uid, 0, null, null, null);
            long count = await commentRepo.GetCount(null, type, rid, uid, 0, null, null, null);

            ViewBag.CommentList = list;

            return View();
        }


        /// <summary>
        /// 评论-批量回复
        /// </summary>
        /// <param name="id"></param>
        /// <param name="replyContent"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CommentEdit)]
        [HttpPost]
        public async Task<ActionResult> BatchReplyComment(string id, string replyContent)
        {
            var flag = false;

            try
            {
                string[] idList = id.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
                if (idList.Count() > 0 && idList != null)
                {
                    foreach (var item in idList)
                    {
                        if (long.Parse(item) > 0)
                        {
                            var comment = await commentRepo.GetAsync(x => x.ID == long.Parse(item));

                            var oldomcc = comment.ToBsonDocument();

                            comment.IsReply = true;
                            comment.ReplyContent = replyContent;
                            comment.ReplyTime = DateTime.Now;
                            comment.ReplyUserID = Identity.CMSUser.ID;
                            comment.ReplyUser = Identity.CMSUser.Name;
                            await commentRepo.UpdateAsync(x => x.ID == long.Parse(item), comment, oldomcc);
                            flag = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 评论-批量删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CommentDelete)]
        [HttpPost]
        public async Task<ActionResult> BatchDeleteComment(string id)
        {
            var flag = false;

            try
            {

                string[] idList = id.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
                if (idList.Count() > 0 && idList != null)
                {
                    foreach (var item in idList)
                    {
                        if (long.Parse(item) > 0)
                        {
                            var comment = await commentRepo.GetAsync(x => x.ID == long.Parse(item));

                            var oldomcc = comment.ToBsonDocument();


                            comment.Status = Mc.Mall.Enum.Status.Deleted;
                            comment.UpdateTime = DateTime.Now;
                            comment.UpdatorID = Identity.CMSUser.ID;
                            comment.Updator = Identity.CMSUser.Name;
                            await commentRepo.UpdateAsync(x => x.ID == long.Parse(item), comment, oldomcc);

                            flag = true;

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 评价-批量显示
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CommentEdit)]
        [HttpPost]
        public async Task<ActionResult> BatchResumedShowsComment(string id)
        {
            var flag = false;

            try
            {

                string[] idList = id.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
                if (idList.Count() > 0 && idList != null)
                {
                    foreach (var item in idList)
                    {
                        if (long.Parse(item) > 0)
                        {
                            var comment = await commentRepo.GetAsync(x => x.ID == long.Parse(item));

                            var oldomcc = comment.ToBsonDocument();


                            comment.Status = Mc.Mall.Enum.Status.Normal;
                            comment.UpdateTime = DateTime.Now;
                            comment.UpdatorID = Identity.CMSUser.ID;
                            comment.Updator = Identity.CMSUser.Name;
                            await commentRepo.UpdateAsync(x => x.ID == long.Parse(item), comment, oldomcc);

                            flag = true;

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 评论-恢复显示
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CommentEdit)]
        [HttpPost]
        public async Task<ActionResult> ResumedShowsComment(long id)
        {
            var flag = false;

            try
            {
                if (id > 0)
                {
                    var comment = await commentRepo.GetAsync(x => x.ID == id);

                    var oldomcc = comment.ToBsonDocument();


                    comment.Status = Mc.Mall.Enum.Status.Normal;
                    comment.UpdateTime = DateTime.Now;
                    comment.UpdatorID = Identity.CMSUser.ID;
                    comment.Updator = Identity.CMSUser.Name;
                    await commentRepo.UpdateAsync(x => x.ID == id, comment, oldomcc);

                    flag = true;

                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 评论-删除
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CommentDelete)]
        [HttpPost]
        public async Task<ActionResult> DeleteComment(long id,long mallID)
        {
            var flag = false;
            if (!IsCanOperate(mallID))
            {
                return Json(new { success = false, err = "用户无权限" });
            }
            try
            {
                if (id > 0)
                {
                    var comment = await commentRepo.GetAsync(x => x.ID == id);

                    var oldomcc = comment.ToBsonDocument();
                    if(comment.MallID != mallID)
                    {
                        return Json(new { success = false, err = "评论与商场不匹配" });
                    }

                    comment.Status = Mc.Mall.Enum.Status.Deleted;
                    comment.UpdateTime = DateTime.Now;
                    comment.UpdatorID = Identity.CMSUser.ID;
                    comment.Updator = Identity.CMSUser.Name;
                    await commentRepo.UpdateAsync(x => x.ID == id, comment, oldomcc);

                    flag = true;

                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        #endregion

        #region 反馈管理
        /// <summary>
        /// 反馈管理
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallQAList)]
        public async Task<ActionResult> MallQAList(long mallID)
        {
            var fastReplyList = await mallQAFastReplyRepo.GetListAsync(t => t.MallID == mallID && t.IsDel == false);

            ViewBag.FastReplyList = fastReplyList;
            ViewBag.MallID = mallID;
            return View();
        }

        /// <summary>
        /// 单个用户反馈详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="userNickName"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallQAList)]
        public async Task<ActionResult> UserMallQAList(long mallID, long uid, string userNickName, long id)
        {
            var data = await mallQARepo.GetAsync(id);
            string strUsrname = "";
            if (!string.IsNullOrEmpty(data.UserName) && !string.IsNullOrEmpty(data.UserMobile))
            {
                strUsrname = data.UserName + "(" + data.UserMobile + ")";
            }
            else if (!string.IsNullOrEmpty(data.UserName))
            {
                strUsrname = data.UserName;
            }
            else if (!string.IsNullOrEmpty(data.UserMobile))
            {
                strUsrname = "(" + data.UserMobile + ")";
            }
            ViewBag.phone = data.UserMobile;

            ViewBag.MallID = mallID;
            ViewBag.UID = uid;
            ViewBag.UserNickName = strUsrname;
            var fastReplyList = await mallQAFastReplyRepo.GetListAsync(t => t.MallID == mallID && t.IsDel == false);

            ViewBag.FastReplyList = fastReplyList;

            return View();
        }

        /// <summary>
        /// 反馈互动列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="nickName"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MallQAList)]
        public async Task<ActionResult> MallQAListView(long? mallID, string userKeyWord, DateTime? beginTime, DateTime? endTime, Boolean? isReply, int status, long labDrop, string jsFunc, int SourceType = 0, int pageIndex = 1, int pageSize = 10)
        {
            var labList = await mallLableRepo.GetListAll(mallID.Value, true);
            var list = await mallQARepo.GetList(mallID, null, userKeyWord, beginTime, endTime, isReply, status, labDrop, SourceType, "", pageIndex, pageSize);
            long count = await mallQARepo.GetCount(mallID, null, userKeyWord, beginTime, endTime, isReply, status, labDrop, SourceType, "");
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.MallQAList = list;
            ViewBag.pager = pager;

            return View(labList);
        }


        /// <summary>
        /// 添加反馈
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="content"></param>
        /// <param name="phonNumber"></param>
        /// <param name="callName"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MallQAEdit)]
        public async Task<ActionResult> AddFeedback(long? mallId, string content, string phonNumber = "", string callName = "")
        {
            if (mallId == null || mallId <= 0)
            {
                mallId = Identity.MallID;
            }
            if (string.IsNullOrEmpty(content))
            {

                return Json(new { code = -1, msg = "内容不能为空" });
            }

            MallQA mallQARequest = new MallQA();
            //获取会员信息
            var reqUser = new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = mallId.Value,
                Mobile = phonNumber
            };
            var resUser = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(reqUser);
            //获取会员卡信息
            ClientUser.Service.ContractModel.MallCardGetRequest reqMallCard = new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = mallId.Value,
                Mobile = phonNumber
            };
            var resMallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(reqMallCard);

            if (resUser.Code == 1 && resUser.Data != null)
            {
                mallQARequest.UID = resUser.Data.ID;
                mallQARequest.UserNickName = resUser.Data.NickName;
                mallQARequest.UserPhoto = resUser.Data.Avatar;
            }
            else
            {
                mallQARequest.UID = 0;
                mallQARequest.UserNickName = "";
                mallQARequest.UserPhoto = "";
            }

            if (resMallCard.Code == 1)
            {
                mallQARequest.UserCardNo = resMallCard.Data.CardNo;
            }
            else
            {
                mallQARequest.UserCardNo = "";
            }

            mallQARequest.UserMobile = phonNumber;
            mallQARequest.MallID = mallId.Value;
            mallQARequest.UserName = callName;
            mallQARequest.Content = content;
            mallQARequest.PhotoList = null;

            mallQARequest.SourceType = 2;
            mallQARequest.CreateTime = DateTime.Now;
            mallQARequest.Status = Status.Normal;
            mallQARequest.IsReply = false;
            mallQARequest.IsRead = true;

            await mallQARepo.InsertAsync(mallQARequest);
            return Json(new { code = 1, msg = "添加成功" });
        }

        /// <summary>
        /// 单个用户反馈互动列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MallQAList)]
        public async Task<ActionResult> UserMallQAListView(long? mallID, long? uid, string jsFunc, string phone = "", int pageIndex = 1, int pageSize = 10)
        {
            uid = uid <= 0 ? null : uid;

            var labList = await mallLableRepo.GetListAll(mallID.Value, true);
            var list = await mallQARepo.GetList(mallID, uid, "", null, null, null, 0, -999, 0, phone, pageIndex, pageSize);
            long count = await mallQARepo.GetCount(mallID, uid, "", null, null, null, 0, -999, 0, phone);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.MallQAList = list;
            ViewBag.pager = pager;
            return View(labList);
        }

        /// <summary>
        /// 添加回复
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MallQAEdit)]
        public async Task<ActionResult> AddMallQAAnswer(string postData)
        {
            var flag = false;

            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<MallQA>(postData, settings);

                    if (model.ID > 0)
                    {
                        var mallQA = await mallQARepo.GetAsync(x => x.ID == model.ID);

                        var oldomcc = mallQA.ToBsonDocument();
                        mallQA.IsRead = false;
                        mallQA.IsReply = true;
                        mallQA.ReContent = model.ReContent;
                        mallQA.RePhotoList = model.RePhotoList;
                        mallQA.ReTime = DateTime.Now;
                        mallQA.ReUserID = Identity.CMSUser.ID;
                        mallQA.ReUserName = Identity.CMSUser.Name;
                        await mallQARepo.UpdateAsync(x => x.ID == model.ID, mallQA, oldomcc);
                        flag = true;

                        //消息推送参数
                        Dictionary<string, string> parameters = new Dictionary<string, string>();
                        parameters.Add("questionTime", string.Format("{0:F}", mallQA.CreateTime));
                        parameters.Add("question", mallQA.Content);
                        parameters.Add("answerTime", string.Format("{0:F}", mallQA.ReTime));
                        parameters.Add("answer", mallQA.ReContent);

                        if (mallQA.UID > 0)
                        {
                            //推送消息1.0
                            TemplateMessageService.Instance.SendAsync(new TemplateMessage()
                            {
                                BusinessModuleId = "feedback",
                                BusinessNodeId = "repeat",
                                MallId = (int)mallQA.MallID,
                                Parameters = parameters,
                                UserId = mallQA.UID
                            });

                            //推送消息2.0
                            MessageService.Instance.SendMessageSync(new SendMessageRequest
                            {
                                Module = "feedback",
                                Event = "repeat",
                                MallId = (int)mallQA.MallID,
                                Parameters = parameters,
                                UserAuth = new UserAuth { UserId = mallQA.UID }
                            });

                        }
                        else if (!string.IsNullOrEmpty(mallQA.UserMobile))
                        {
                            //推送消息1.0，只发短信
                            TemplateMessageService.Instance.SendAsync(new TemplateMessage()
                            {
                                BusinessModuleId = "feedback",
                                BusinessNodeId = "repeat",
                                MallId = (int)mallQA.MallID,
                                Parameters = parameters,
                                Mobile = mallQA.UserMobile
                            });

                            //推送消息2.0
                            MessageService.Instance.SendMessageSync(new SendMessageRequest
                            {
                                Module = "feedback",
                                Event = "repeat",
                                MallId = (int)mallQA.MallID,
                                Parameters = parameters,
                                UserAuth = new UserAuth { Mobile = mallQA.UserMobile }
                            });

                        }
                        else
                        {
                            // 不发
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 删除反馈
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MallQADelete)]
        public async Task<ActionResult> DeleteMallQA(long id)
        {
            var flag = false;

            try
            {
                if (id > 0)
                {
                    var mallQA = await mallQARepo.GetAsync(x => x.ID == id);
                    var oldomcc = mallQA.ToBsonDocument();

                    mallQA.Status = Mc.Mall.Enum.Status.Deleted;
                    mallQA.UpdateTime = DateTime.Now;
                    mallQA.UpdatorID = Identity.CMSUser.ID;
                    mallQA.Updator = Identity.CMSUser.Name;
                    await mallQARepo.UpdateAsync(x => x.ID == id, mallQA, oldomcc);

                    flag = true;

                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 显示反馈
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MallQAEdit)]
        public async Task<ActionResult> ResumedShowsMallQA(long id)
        {
            var flag = false;

            try
            {
                if (id > 0)
                {
                    var mallQA = await mallQARepo.GetAsync(x => x.ID == id);
                    var oldomcc = mallQA.ToBsonDocument();

                    mallQA.Status = Mc.Mall.Enum.Status.Normal;
                    mallQA.UpdateTime = DateTime.Now;
                    mallQA.UpdatorID = Identity.CMSUser.ID;
                    mallQA.Updator = Identity.CMSUser.Name;
                    await mallQARepo.UpdateAsync(x => x.ID == id, mallQA, oldomcc);

                    flag = true;

                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 批量回复反馈
        /// </summary>
        /// <param name="id"></param>
        /// <param name="reContent"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MallQAEdit)]
        public async Task<ActionResult> BatchReplyMallQA(string id, string reContent, string rePhotoList)
        {
            var flag = false;

            try
            {
                string[] idList = id.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
                if (idList.Count() > 0 && idList != null)
                {
                    var rPList = JsonConvert.DeserializeObject<List<MallQA.Photo>>(rePhotoList, settings);
                    foreach (var item in idList)
                    {
                        if (long.Parse(item) > 0)
                        {
                            var mallQA = await mallQARepo.GetAsync(x => x.ID == long.Parse(item));
                            var oldomcc = mallQA.ToBsonDocument();
                            mallQA.IsRead = false;
                            mallQA.IsReply = true;
                            mallQA.ReContent = reContent;
                            mallQA.RePhotoList = rPList;
                            mallQA.ReTime = DateTime.Now;
                            mallQA.ReUserID = Identity.CMSUser.ID;
                            mallQA.ReUserName = Identity.CMSUser.Name;
                            await mallQARepo.UpdateAsync(x => x.ID == long.Parse(item), mallQA, oldomcc);
                            flag = true;

                            //消息推送参数
                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                            parameters.Add("questionTime", string.Format("{0:F}", mallQA.CreateTime));
                            parameters.Add("question", mallQA.Content);
                            parameters.Add("answerTime", string.Format("{0:F}", mallQA.ReTime));
                            parameters.Add("answer", mallQA.ReContent);
                            if (mallQA.UID >= 0)   // && !string.IsNullOrEmpty(mallQA.UserMobile)
                            {
                                //推送消息1.0
                                TemplateMessageService.Instance.SendAsync(new TemplateMessage()
                                {
                                    BusinessModuleId = "feedback",
                                    BusinessNodeId = "repeat",
                                    MallId = (int)mallQA.MallID,
                                    Parameters = parameters,
                                    UserId = mallQA.UID
                                });

                                //推送消息2.0
                                MessageService.Instance.SendMessageSync(new SendMessageRequest
                                {
                                    Module = "feedback",
                                    Event = "repeat",
                                    MallId = (int)mallQA.MallID,
                                    Parameters = parameters,
                                    UserAuth = new UserAuth { UserId = mallQA.UID }
                                });
                            }
                            else if (!string.IsNullOrEmpty(mallQA.UserMobile))
                            {
                                //推送消息1.0,只发短信
                                TemplateMessageService.Instance.SendAsync(new TemplateMessage()
                                {
                                    BusinessModuleId = "feedback",
                                    BusinessNodeId = "repeat",
                                    MallId = (int)mallQA.MallID,
                                    Parameters = parameters,
                                    Mobile = mallQA.UserMobile,
                                });

                                //推送消息2.0
                                MessageService.Instance.SendMessageSync(new SendMessageRequest
                                {
                                    Module = "feedback",
                                    Event = "repeat",
                                    MallId = (int)mallQA.MallID,
                                    Parameters = parameters,
                                    UserAuth = new UserAuth { Mobile = mallQA.UserMobile }
                                });
                            }
                            else
                            {
                                // 不发
                            }



                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 批量显示反馈
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MallQAEdit)]
        public async Task<ActionResult> BatchResumedShowsMallQA(string id)
        {
            var flag = false;

            try
            {

                string[] idList = id.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
                if (idList.Count() > 0 && idList != null)
                {
                    foreach (var item in idList)
                    {
                        if (long.Parse(item) > 0)
                        {
                            var mallQA = await mallQARepo.GetAsync(x => x.ID == long.Parse(item));
                            var oldomcc = mallQA.ToBsonDocument();

                            mallQA.Status = Mc.Mall.Enum.Status.Normal;
                            mallQA.UpdateTime = DateTime.Now;
                            mallQA.UpdatorID = Identity.CMSUser.ID;
                            mallQA.Updator = Identity.CMSUser.Name;
                            await mallQARepo.UpdateAsync(x => x.ID == long.Parse(item), mallQA, oldomcc);

                            flag = true;

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 批量删除反馈
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MallQADelete)]
        public async Task<ActionResult> BatchDeleteMallQA(string id)
        {
            var flag = false;

            try
            {

                string[] idList = id.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
                if (idList.Count() > 0 && idList != null)
                {
                    foreach (var item in idList)
                    {
                        if (long.Parse(item) > 0)
                        {
                            var mallQA = await mallQARepo.GetAsync(x => x.ID == long.Parse(item));
                            var oldomcc = mallQA.ToBsonDocument();

                            mallQA.Status = Mc.Mall.Enum.Status.Deleted;
                            mallQA.UpdateTime = DateTime.Now;
                            mallQA.UpdatorID = Identity.CMSUser.ID;
                            mallQA.Updator = Identity.CMSUser.Name;
                            await mallQARepo.UpdateAsync(x => x.ID == long.Parse(item), mallQA, oldomcc);

                            flag = true;

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        private string FeedbackSourceType(int x)
        {
            switch (x)
            {
                case 1:
                    return "用户端";
                case 2:
                    return "客服台";
                default:
                    return "";
            }

        }


        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userKeyWord"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="isReply"></param>
        /// <param name="status"></param>
        /// <param name="labDrop"></param>
        /// <param name="SourceType"></param>
        /// <returns></returns>
        public async Task<JsonResult> ExportMallQAByCondition(long? mallid, string userKeyWord, DateTime? beginTime, DateTime? endTime, bool? isReply, int status, long labDrop, int SourceType)
        {

            if (!mallid.HasValue)
            {
                mallid = Identity.MallID;
            }
            long count = await mallQARepo.GetCount(mallid, null, userKeyWord, beginTime, endTime, isReply, status, labDrop, SourceType, "");

            if (count > 0)
            {
                SearchMallQAViewModel vm = new SearchMallQAViewModel
                {
                    MallID = mallid.Value,
                    ApplyTimeStart = beginTime.HasValue ? beginTime.Value.ToString() : "",
                    ApplyTimeEnd = endTime.HasValue ? endTime.Value.ToString() : "",
                    IsReply = isReply.HasValue ? isReply.Value.ToString() : "",
                    UserKeyWord = userKeyWord,
                    Status = status
                };

                ExportExcel exportexcel = new ExportExcel();
                exportexcel.UID = Identity.CMSUser.ID;
                exportexcel.MallID = mallid.Value;
                exportexcel.ExportExcelType = ExportExcelType.MallQAList;
                exportexcel.FilterExp = vm.ToJson();
                exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
                exportexcel.ExportInTime = DateTime.Now;
                await exportExcelRepo.InsertAsync(exportexcel);


                try
                {
                    int pagesize = 10000;
                    int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
                    var list = await mallQARepo.GetListExport(mallid.Value, userKeyWord, beginTime, endTime, isReply, status, labDrop, pagesize, null, SourceType);
                    if (list != null && list.Count > 0)
                    {
                        //导出Excel文件
                        var title = "意见反馈列表";
                        DateTime dt = DateTime.Now;
                        string filePath = Server.MapPath("~/Temp/MallQA/" + title + dt.ToString("yyyyMMddHHmmss") + "/");

                        string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                        var labList = await mallLableRepo.GetListAll(mallid.Value, true);
                        Mc.Web.Util.ExcelHelper.ExportExcel(ExcelUtil.GetMallMemberExcelDataTable(list, labList), filePath, fileName);
                        var tempid = list[list.Count - 1].ID;

                        for (int i = 1; i < pagecount; i++)
                        {
                            var _list = await mallQARepo.GetListExport(mallid.Value, userKeyWord, beginTime, endTime, isReply, status, labDrop, pagesize, tempid, SourceType);
                            if (_list != null && _list.Count() > 0)
                            {
                                var _uidlist = list.Select(x => x.ID).ToList();
                                int index = i + 1;
                                string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + index + "].xls";
                                Mc.Web.Util.ExcelHelper.ExportExcel(ExcelUtil.GetMallMemberExcelDataTable(_list, labList), filePath, _fileName);

                                tempid = _list[_list.Count() - 1].ID;
                            }
                            else
                            {
                                break;
                            }
                        }
                        if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
                        {
                            string errStr = "";
                            bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Server.MapPath("~/Temp/MallQA/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                            if (!issure)
                            {
                                var itemDesc = "压缩文件出错";
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                                return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            }
                            //删除临时导出目录
                            if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                            {
                                System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                            }

                            var path = Server.MapPath("~/Temp/MallQA/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                            var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                            var uploadUrl = WebConfig.Site_Upload;
                            var uploadResult = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(uploadUrl, "MallQA", path);
                            if (System.IO.File.Exists(path))
                            {
                                System.IO.File.Delete(path);
                            }
                            if (string.IsNullOrEmpty(uploadResult.Item1))
                            {
                                //修改下载地址以及状态
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
                                return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                            }
                            else
                            {
                                //修改下载地址以及状态
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "文件上传OSS失败"));
                                return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            }


                        }
                        else
                        {
                            var itemDesc = "生成失败，异常原因：【服务器异常】";
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                            return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        }
                    }
                    else
                    {
                        return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }
                }
                catch (Exception ex)
                {
                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                }
            }
            else
            {
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }

        }


        [HttpPost]
        public async Task<JsonResult> GetLabAll(long MallID)
        {

            if (MallID <= 0 || MallID != Identity.MallID)
            {
                return Json(new { success = false, data = "", msg = "参数异常" });
            }
            var list = await mallLableRepo.GetListAll(MallID);
            return Json(new { success = true, data = list });
        }
        [HttpPost]
        [CheckPermission(PermissionList.MallQAEdit)]
        public async Task<JsonResult> LabSaveOperation(string labNam, long mallId, string labRecovery, string delId)
        {
            #region 数据验证
            List<string> labNameList = null;
            List<string> labRecoveryList = null;
            List<string> delIdList = null;
            string msg = "";

            if (mallId <= 0 || mallId != Identity.MallID)
            {
                return JsonError("参数异常");
            }
            if (!string.IsNullOrEmpty(labNam))
            {
                labNameList = new List<string>();
                labNameList = labNam.Split(',').ToList();
            }
            if (!string.IsNullOrEmpty(labRecovery))
            {
                labRecoveryList = new List<string>();
                labRecoveryList = labRecovery.Split(',').ToList();
            }
            if (!string.IsNullOrEmpty(delId))
            {
                delIdList = new List<string>();
                delIdList = delId.Split(',').ToList();
            }

            #endregion

            #region 添加标签
            if (labNameList != null && labNameList.Count > 0)
            {
                foreach (var item in labNameList)
                {
                    var labs = await mallLableRepo.GetByName(item, mallId, true);
                    if (labs.Count() > 0)
                    {
                        return JsonError(@"[" + item + "]标签已经存,请重新填写或者恢复", 400, item);
                    }
                    var model = new MallLable()
                    {
                        CreateTime = DateTime.Now,
                        LableName = item,
                        MallID = mallId,
                        UpdateTime = DateTime.Now,
                        UpdatorID = Identity.CMSUser.ID
                    };
                    await mallLableRepo.InsertAsync(model);
                }
            }
            #endregion

            #region 恢复标签
            if (labRecoveryList != null && labRecoveryList.Count > 0)
            {
                foreach (var item in labRecoveryList)
                {
                    await mallLableRepo.UpdateOneAsync(x => x.ID == Convert.ToInt64(item), t => t.Set(x => x.Status, Status.Normal).Set(x => x.UpdatorID, Identity.CMSUser.ID));
                }
            }

            #endregion

            #region 删除标签
            if (delIdList != null && delIdList.Count > 0)
            {
                foreach (var item in delIdList)
                {
                    await mallLableRepo.UpdateOneAsync(x => x.ID == Convert.ToInt64(item), t => t.Set(x => x.Status, Status.Deleted).Set(x => x.UpdatorID, Identity.CMSUser.ID));
                }
            }
            #endregion

            return JsonSuccess("操作成功");
        }
        /// <summary>
        /// 新增标签的时候判断
        /// </summary>
        /// <param name="labName"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<JsonResult> labIsNull(string labName, long mallId)
        {
            if (string.IsNullOrEmpty(labName) || mallId <= 0 || mallId != Identity.MallID)
            {
                return JsonError("参数异常");
            }
            var labNameList = await mallLableRepo.GetByName(labName, mallId, true);
            if (labNameList.Count() > 0)
            {
                if (labNameList.FirstOrDefault().Status == Status.Deleted)
                {
                    return JsonError(@"您之前创建过" + labName + ",是否恢复?", 401, labNameList.FirstOrDefault());
                }
                if (labNameList.FirstOrDefault().Status == Status.Normal)
                {
                    return JsonError(@"" + labName + "标签已经存,请重新填写", 402, labName);
                }
            }
            return JsonSuccess("操作成功", labName);
        }


        [HttpPost]
        [CheckPermission(PermissionList.MallQAEdit)]
        public async Task<JsonResult> RestoreLab(long labID, long mallId)
        {
            if (labID <= 0 || mallId <= 0 || mallId != Identity.MallID)
            {
                return JsonError("参数异常");
            }
            var model = await mallLableRepo.GetAsync(x => x.ID == labID);
            if (model == null)
            {
                return JsonError("标签不存在了,或已经被物理删除");
            }
            await mallLableRepo.UpdateOneAsync(x => x.ID == labID, t => t.Set(x => x.Status, Status.Normal).Set(x => x.UpdatorID, Identity.CMSUser.ID));

            return JsonSuccess("", model);
        }


        [HttpPost]
        [CheckPermission(PermissionList.MallQAEdit)]
        public async Task<JsonResult> LableDel(long MallId, long Id)
        {
            if (Id <= 0 || MallId <= 0 || MallId != Identity.MallID)
            {
                return Json(new { success = false, data = "", msg = "参数异常" });
            }
            await mallLableRepo.UpdateOneAsync(x => x.ID == Id, t => t.Set(x => x.Status, Status.Deleted).Set(x => x.UpdatorID, Identity.CMSUser.ID));
            return Json(new { success = true, data = "", msg = "" });
        }

        public async Task<JsonResult> GetLableModel(long sid)
        {
            if (sid <= 0)
            {
                return Json(new { success = false, data = "", msg = "参数异常" });
            }
            var model = await mallQARepo.GetAsync(x => x.ID == sid);
            return Json(new { success = true, data = model.LableID, msg = "" });
        }

        /// <summary>
        /// 打标签
        /// </summary>
        /// <param name="MallId"></param>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MallQAEdit)]
        public async Task<JsonResult> Labelled(long MallId, long contentId, List<long> Ids)
        {
            if (MallId <= 0 || contentId <= 0 || MallId != Identity.MallID)
            {
                return JsonError("参数错误");
            }
            var d = await mallQARepo.UpdateOneAsync(x => x.ID == contentId, t => t.Set(x => x.LableID, Ids));

            return JsonSuccess();
        }
        /// <summary>
        /// 批量打标签
        /// </summary>
        /// <param name="MallId"></param>
        /// <param name="Ids"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MallQAEdit)]
        public async Task<JsonResult> Labelleds(long MallId, List<long> contentId, List<long> Ids)
        {
            try
            {
                if (MallId != Identity.MallID)
                {
                    return JsonError("参数错误");
                }
                if (contentId == null) { return JsonError("没有选择操作的数据"); }

                IList<MallQA> listMallQA = await mallQARepo.GetInById(contentId);
                if (listMallQA == null || listMallQA.Count == 0) { return JsonError("数据不存在或者被别人删除了"); }
                foreach (var item in listMallQA)
                {
                    var listLab = item.LableID == null ? Ids : item.LableID.Union(Ids).ToList();
                    await mallQARepo.UpdateOneAsync(x => x.ID == item.ID, t => t.Set(x => x.LableID, listLab));
                }
                return JsonSuccess();
            }
            catch (Exception ex)
            {
                return JsonError("未知异常!");
                throw;
            }
        }


        #region 意见反馈快捷回复
        [CheckPermission(PermissionList.MallQAList)]
        public ActionResult MallQAFastReplyList(long mallID)
        {

            ViewBag.MallID = mallID;
            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionList.MallQAList)]
        public async Task<ActionResult> MallQAFastReplyListView(long? mallID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var list = await mallQAFastReplyRepo.GetList(mallID, pageIndex, pageSize);
            long count = await mallQAFastReplyRepo.GetCount(mallID);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.MallQAFastReplyList = list;
            ViewBag.pager = pager;

            return View();
        }

        /// <summary>
        /// 新增/编辑快捷回复
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MallQAEdit)]
        public async Task<JsonResult> DoEditMallQAFastReply(string postData)
        {
            var flag = false;
            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<MallQAFastReply>(postData, settings);

                    var fReply = await mallQAFastReplyRepo.GetAsync(t => t.MallID == model.MallID && t.Name == model.Name && t.ID != model.ID && t.IsDel == false);
                    if (fReply != null)
                    {
                        return Json(new { success = false, err = "回复名称已存在" });
                    }

                    if (model.ID > 0)
                    {
                        var fastReply = await mallQAFastReplyRepo.GetAsync(t => t.ID == model.ID);
                        if (fastReply != null)
                        {
                            var oldmcc = fastReply.ToBsonDocument();

                            fastReply.Name = model.Name;
                            fastReply.Content = model.Content;
                            fastReply.UpdatorID = Identity.CMSUser.ID;
                            fastReply.Updator = Identity.CMSUser.Name;

                            await mallQAFastReplyRepo.UpdateAsync(t => t.ID == fastReply.ID, fastReply, oldmcc);
                            flag = true;
                        }

                    }
                    else
                    {
                        model.CreatorID = Identity.CMSUser.ID;
                        model.Creator = Identity.CMSUser.Name;

                        await mallQAFastReplyRepo.InsertAsync(model);
                        flag = true;
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 检查快捷回复名称是否重复
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<JsonResult> CheckReplyNameIsExist(long id, long mallId, string name)
        {
            try
            {
                if (!string.IsNullOrEmpty(name))
                {
                    var model = await mallQAFastReplyRepo.GetAsync(t => t.MallID == mallId && t.Name == name && t.ID != id && t.IsDel == false);
                    if (model != null)
                    {
                        return Json(new { success = false, err = "回复名称已存在" });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

            return Json(new { success = true });
        }

        /// <summary>
        /// 逻辑删除快捷回复
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MallQAEdit)]
        public async Task<JsonResult> DoDelMallQAFastReply(long id, long mallId)
        {
            var flag = false;
            try
            {
                if (id > 0)
                {
                    var model = await mallQAFastReplyRepo.GetAsync(t => t.ID == id);
                    if (model != null)
                    {
                        var oldmcc = model.ToBsonDocument();

                        model.IsDel = true;
                        model.UpdatorID = Identity.CMSUser.ID;
                        model.Updator = Identity.CMSUser.Name;

                        await mallQAFastReplyRepo.UpdateAsync(t => t.ID == id, model, oldmcc);

                        flag = true;
                    }

                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion

        #region 意见反馈快捷回复刷数据

        public async Task<JsonResult> InitMallQAFastReplyData(long mallId)
        {
            if (mallId > 0)
            {
                List<MallQAFastReply> list = new List<MallQAFastReply>();

                var dataList = await AddMallQAFastReplyListData(mallId);
                list = list.Union(dataList).ToList<MallQAFastReply>();

                if (list != null && list.Count > 0)
                    await mallQAFastReplyRepo.InsertBatchAsync(list);
            }
            else
            {
                var mallList = await mallRepo.GetListAsync(t => t.Status == Mall.Enum.Status.Normal);
                if (mallList != null && mallList.Count > 0)
                {
                    List<MallQAFastReply> list = new List<MallQAFastReply>();

                    foreach (var item in mallList)
                    {
                        var dataList = await AddMallQAFastReplyListData(item.ID);
                        if (dataList != null && dataList.Count > 0)
                            list = list.Union(dataList).ToList<MallQAFastReply>();

                    }

                    if (list != null && list.Count > 0)
                    {
                        await mallQAFastReplyRepo.InsertBatchAsync(list);
                    }
                }
            }

            return Json(new { success = true });
        }

        private async Task<List<MallQAFastReply>> AddMallQAFastReplyListData(long mallId)
        {
            List<MallQAFastReply> list = new List<MallQAFastReply>();

            MallQAFastReply entity1 = new MallQAFastReply()
            {
                MallID = mallId,
                Name = "稍后联系",
                Content = "您好，稍后我们将联系您，请您保持电话畅通！",
                CreatorID = Identity.CMSUser.ID,
                Creator = Identity.CMSUser.Name,
                UpdatorID = Identity.CMSUser.ID,
                Updator = Identity.CMSUser.Name,
                IsDel = false
            };

            var model1 = await mallQAFastReplyRepo.GetAsync(t => t.MallID == mallId && t.Name == entity1.Name && t.Content == entity1.Content);
            if (model1 == null)
            {
                list.Add(entity1);
            }
            MallQAFastReply entity2 = new MallQAFastReply()
            {
                MallID = mallId,
                Name = "投诉反馈",
                Content = "您好，您反馈的问题已收到，会尽快核实并处理，对于给您造成的困扰，我们深表歉意！",
                CreatorID = Identity.CMSUser.ID,
                Creator = Identity.CMSUser.Name,
                UpdatorID = Identity.CMSUser.ID,
                Updator = Identity.CMSUser.Name,
                IsDel = false
            };

            var model2 = await mallQAFastReplyRepo.GetAsync(t => t.MallID == mallId && t.Name == entity2.Name && t.Content == entity2.Content);
            if (model2 == null)
            {
                list.Add(entity2);
            }

            MallQAFastReply entity3 = new MallQAFastReply()
            {
                MallID = mallId,
                Name = "建议反馈",
                Content = "您好，您的建议已收到，会反馈给相关部门，非常感谢您！",
                CreatorID = Identity.CMSUser.ID,
                Creator = Identity.CMSUser.Name,
                UpdatorID = Identity.CMSUser.ID,
                Updator = Identity.CMSUser.Name,
                IsDel = false
            };
            var model3 = await mallQAFastReplyRepo.GetAsync(t => t.MallID == mallId && t.Name == entity3.Name && t.Content == entity3.Content);
            if (model3 == null)
            {
                list.Add(entity3);
            }
            MallQAFastReply entity4 = new MallQAFastReply()
            {
                MallID = mallId,
                Name = "联系客服",
                Content = "您好，您可以拨打我们的客服电话",
                CreatorID = Identity.CMSUser.ID,
                Creator = Identity.CMSUser.Name,
                UpdatorID = Identity.CMSUser.ID,
                Updator = Identity.CMSUser.Name,
                IsDel = false
            };
            var model4 = await mallQAFastReplyRepo.GetAsync(t => t.MallID == mallId && t.Name == entity4.Name && t.Content == entity4.Content);
            if (model4 == null)
            {
                list.Add(entity4);
            }

            return list;
        }
        #endregion

        #endregion

        #region 提示页面

        /// <summary>
        /// 跳转到提示页面
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [IgnoreCheckMall]
        public async Task<ActionResult> MallTips(long mallID)
        {
            #region 根据商场ID获取维保信息
            var mallType = 0;
            var maintenanceEn = await maintenanceBiz.GetByMallID(mallId: Identity.MallID);
            if (maintenanceEn != null && maintenanceEn.ID > 0)
            {
                if (maintenanceEn.IsForcedDisuse || (maintenanceEn.Status & MaintenanceStatus.Deactivated) == MaintenanceStatus.Deactivated)
                {
                    //已停用
                    mallType = 1;
                }
                else if ((maintenanceEn.Status & MaintenanceStatus.Expired) == MaintenanceStatus.Expired && maintenanceEn.IsEmergencyDelay == false)
                {
                    //已过期，未紧急延期
                    mallType = 2;
                }
                else if ((maintenanceEn.Status & MaintenanceStatus.Expired) == MaintenanceStatus.Expired && maintenanceEn.IsEmergencyDelay == true)
                {
                    //已紧急延期
                    mallType = 3;
                }
                else if (!maintenanceEn.IsNotRelationStartTime && maintenanceEn.StartTime >= DateTime.Now)
                {
                    //维保开始时间未到
                    mallType = 4;
                    ViewBag.StartTime = maintenanceEn.StartTime.ToString("yyyy-MM-dd HH:mm:ss");
                }
                if (mallType != 1 && mallType != 2)
                {
                    if (!((maintenanceEn.Status & MaintenanceStatus.None) == MaintenanceStatus.None) && maintenanceEn.EndTime < DateTime.Now)
                    {
                        if (maintenanceEn.IsEmergencyDelay == true)
                        {
                            mallType = 3;
                        }
                        else
                        {
                            mallType = 2;
                        }

                    }
                }


            }
            #endregion
            ViewBag.MallType = mallType;
            return View();
        }

        #endregion

        private string GetWeixin(long mallID)
        {
            string url = "";
            if (mallID > 0)
            {
                try
                {
                    var req = new MPConfigRequest
                    {
                        MallID = mallID
                    };

                    var res = Mc.OPService.Client.APIClient.GetInstance.GetPerQrCodeForMall(req);

                    if (res != null && res.Code == Mc.OPService.Code.CodeEnum.Success && res.Data != null)
                    {
                        url = res.Data;
                    }
                }
                catch { }
            }
            return url;
        }
        private async Task<WeixinMpConfig> GetWXConfig()
        {
            long mid = long.Parse(string.IsNullOrEmpty(Request["mallID"]) ? "0" : Request["mallID"].ToString().Trim());
            long sid = long.Parse(string.IsNullOrEmpty(Request["shopID"]) ? "0" : Request["shopID"].ToString().Trim());
            WeixinMpConfig weixinMpConfig = null;
            if (sid > 0)
            {
                weixinMpConfig = await weixinMpConfigRepo.GetAsync(t => t.MallID == mid && t.ShopID == sid);
            }
            else
            {
                weixinMpConfig = await weixinMpConfigRepo.GetAsync(t => t.MallID == mid);
            }
            return weixinMpConfig;
        }
        /// <summary>
        /// 获取小程序码
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private async Task<Mallcoo.LiteApp.Service.ContractModel.APIResponse<GetMallWxMiniAppWxaCodeModel>> GetWeAppAsync(long mallID)
        {
            if (mallID > 0)
            {
                try
                {
                    var res = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetMallWxaCodeAsync(new GetMallWxMiniAppWxaCodeRequest()
                    {
                        MallID = mallID,
                        CodeWidth = 280
                    });
                    return res;
                }
                catch { }
            }
            return null;
        }
        /// <summary>
        /// 首页数据统计 刷新时清除缓存
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public JsonResult RefreshIndexSummary(long mallID)
        {
            var result = true;
            try
            {
                IndexSummaryCache.Instance.Remove(mallID);
            }
            catch (Exception e)
            {
                result = false;
            }

            return JsonResult(new { success = result });
        }

        /// <summary>
        /// 查询商场状态变更日志
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallEdit)]
        public async Task<JsonResult> FindStatusLog(long mid)
        {
            var logList = await bzOperateLogRepo.GetListAsync(t => t.MallID == mid, sortExp: (t => t.ID), sortType: SortType.Descending);

            return JsonResult(new { success = true, logList = logList, err = "" });
        }

        ///// <summary>
        ///// 删除商场及维保数据(仅内部人员使用)
        ///// </summary>
        ///// <param name="mid"></param>
        ///// <returns></returns>
        //public async Task<JsonResult> DeleteMall(long mid)
        //{
        //    //删除商场
        //    var res = await MallBusiness.DeleteMall(mid, Identity.CMSUser.ID, Identity.CMSUser.Name);

        //    return JsonResult(new { success = true, err = "" });
        //}

        /// <summary>
        /// 是否有权限查看首页数据
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreCheckMall]
        public JsonResult IsHasPermission(long mallID)
        {
            bool isHasPermission = false;

            bool flag = false;
            if (!string.IsNullOrEmpty(IndexFSMallIDList))
            {
                var idList = IndexFSMallIDList.Split(',').Select<string, long>(t => Convert.ToInt64(t)).ToList();
                if (idList != null && idList.Any())
                {
                    flag = idList.Contains(mallID);
                }
                if (flag)
                {
                    return JsonResult(new { m = 1, isHasPermission = false });
                }
            }

            isHasPermission = Mc.Mall.MP.WebSite.Util.CheckLoginUtil.IsHasPermission(Mc.Mall.MP.WebSite.Util.PermissionList.MallIndexV2);

            return JsonResult(new { m = 1, isHasPermission = isHasPermission });
        }

        #region MallTag
        /// <summary>
        /// 商场商户标签列表
        /// </summary>
        /// <param name="city"></param>
        /// <param name="status"></param>
        /// <param name="keywords"></param>
        /// <returns></returns>
        [IgnoreCheckMall]
        public async Task<ActionResult> MallTagListView(long? mallId, long? groupId, string keyword, int? tagType, int? businessType, bool hasCommon, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var list = await mallTagRepo.GetList(mallId, groupId, keyword, tagType, businessType, hasCommon, pageIndex, pageSize);
            long count = await mallTagRepo.GetCount(mallId, groupId, keyword, tagType, businessType, hasCommon, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }

        /// <summary>
        /// 商场商户标签列表（下拉）
        /// </summary>
        /// <param name="city"></param>
        /// <param name="status"></param>
        /// <param name="keywords"></param>
        /// <returns></returns>
        [IgnoreCheckMall]
        public async Task<JsonResult> MallTagListAll(long? mallId, long? groupId, string keyword, int? tagType, int? businessType, bool hasCommon)
        {
            var list = await mallTagRepo.GetList(mallId, groupId, keyword, tagType, businessType, hasCommon, 1, 99999);

            return JsonResult(new { m = 1, list = list });
        }
        /// <summary>
        /// 保存标签
        /// </summary>
        [IgnoreCheckMall]
        public async Task<JsonResult> SaveMallTag(long? id, string name, long mallId)
        {
            Tuple<int, string> result = await mallTagRepo.Save(id, name, mallId, Identity.CMSUser.ID, Identity.CMSUser.Name);

            return JsonResult(new { m = result.Item1, d = result.Item1 == 1, e = result.Item2 });
        }
        /// <summary>
        /// 删除标签
        /// </summary>
        [IgnoreCheckMall]
        public async Task<JsonResult> DeleteMallTag(long? id)
        {
            var result = await mallTagRepo.Delete(id, Identity.CMSUser.ID, Identity.CMSUser.Name);

            return JsonResult(new { m = 1, d = result });
        }
        #endregion

    }
}