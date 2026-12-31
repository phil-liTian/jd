using Mc.Mall.Entity;
using Mc.Mall.MP.Business;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Filters;
using Mc.MPUserIdentity.Enum;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class AppSettingController : BaseController
    {

        private static MallRepo mallRepo = new MallRepo();
        private static ProjectConfigRepo projectConfigRepo = new ProjectConfigRepo();
        private static AppInfoRepo appInfoRepo = new AppInfoRepo();
        /// <summary>
        /// App配置
        /// </summary>
        /// <returns>App配置</returns>
        [CheckPermission(PermissionList.AppSettingList)]
        public async Task<ActionResult> AppSettingList()
        {
            ViewBag.mallList = await MallBusiness.GetMallList();
            return this.View();
        }
        /// <summary>
        /// App配置详细列表
        /// </summary>
        /// <param name="appName">App名称</param>
        /// <param name="jsFunc">js函数</param>
        /// <param name="pageIndex">索引页</param>
        /// <param name="pageSize">页尺码</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.AppSettingList)]
        public async Task<ActionResult> AppSettingListView(string appName, long? mallID, string jsFunc, int pageIndex = 1, int pageSize = 20)
        {
            // App配置列表
            var appList = await projectConfigRepo.GetProjectConfigList(appName: appName, pageIndex: pageIndex - 1, pageSize: pageSize, mallID: mallID);
            long count = appList != null ? appList.Count() : 0;
            // 商场列表
            ViewBag.mallDic = (await MallBusiness.GetMallList()).ToDictionary(p => p.ID);
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            // Modal
            return this.View(appList.ToList());
        }
        /// <summary>
        /// App配置编辑
        /// </summary>
        /// <param name="appId">app ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.AppSettingEdit)]
        public async Task<ActionResult> AppSettingEdit(long? appId)
        {
            // 新增、编辑状态标志
            ViewBag.IsAdd = !appId.HasValue;
            // 根据id获取集团商场配置对象
            ViewBag.appSetObj = projectConfigRepo.GetAsync(t => t.ID == appId);
            // 商场列表
            ViewBag.mallList = await MallBusiness.GetMallList();
            return this.View();
        }
        /// <summary>
        /// App配置信息保存
        /// </summary>
        /// <param name="data">序列化表单</param>
        /// <param name="isAdd">新增、编辑标志</param>
        /// <param name="idLst">商场ID</param>
        /// <param name="appId">App Id</param>
        /// <returns></returns>
        public async Task<JsonResult> SaveAppObj(string data, bool isAdd, string appId, bool isHadAppInfoId = false)
        {
            var appObj = JsonConvert.DeserializeObject<Mc.Mall.Entity.ProjectConfig>(data, settings);
            long _appId;
            if (appObj == null || !long.TryParse(appId, out _appId))
            {
                return this.JsonResult(new { success = false, err = "参数错误" });
            }
            // 使用json格式返回处理结果
            bool res = true;
            //bool res = ProjectConfigBLL.Save(appObj, isAdd, _appId, ref msg);
            string msg = await ProjectConfigBusiness.Save(appObj, isAdd, _appId);
            if (!string.IsNullOrEmpty(msg))
            {
                res = false;
            }
            long appInfoId = 0;
            if (isHadAppInfoId == true)
            {
                appInfoId = (int)await AutoIncrementedBusiness.GetIncValue("AppInfo", "ID", 1);
            }
            return this.JsonResult(new { err = msg, result = res, appInfoId = appInfoId });
        }

        /// <summary>
        /// AppInfo配置
        /// </summary>
        /// <returns>AppInfo配置</returns>
        [CheckPermission(PermissionList.AppInfoList)]
        public ActionResult AppInfoList(int? appId)
        {
            //AppSetting的标识ID
            if (appId.HasValue)
            {
                ViewBag.AppSettingID = appId;
            }
            else
            {
                ViewBag.AppSettingID = null;
            }

            return this.View();
        }
        /// <summary>
        /// App配置详细列表
        /// </summary>
        /// <param name="appName">App名称</param>
        /// <param name="jsFunc">js函数</param>
        /// <param name="pageIndex">索引页</param>
        /// <param name="pageSize">页尺码</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.AppInfoList)]
        public async Task<ActionResult> AppInfoListView(int? appInfoId, int? appSettingID, string jsFunc, int pageIndex = 1, int pageSize = 20)
        {
            // App配置列表
            var appList = await appInfoRepo.GetAppInfoList(appInfoId: appInfoId, appSettingID: appSettingID, pageIndex: pageIndex - 1, pageSize: pageSize);
            long count = appList != null ? appList.Count() : 0;
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            // Modal
            return this.View(appList.ToList());
        }
        /// <summary>
        /// App配置编辑
        /// </summary>
        /// <param name="appId">app ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.AppInfoEdit)]
        public async Task<ActionResult> AppInfoEdit(int? appId)
        {
            // 新增、编辑状态标志
            ViewBag.IsAdd = !appId.HasValue;
            // 根据id获取app
            ViewBag.appSetObj = await appInfoRepo.GetAsync(t => t.AppID == appId);
            ViewBag.appInfoIDlst = await projectConfigRepo.GetListAsync(filterExp: null, includeFieldExp: t => new { t.ID });
            return this.View();
        }

        /// <summary>
        /// AppInfo配置信息保存
        /// </summary>
        /// <param name="data">序列化表单</param>
        /// <param name="isAdd">新增、编辑标志</param>
        /// <param name="idLst">商场ID</param>
        /// <param name="appId">App Id</param>
        /// <returns></returns>
        public async Task<JsonResult> SaveAppInfoObj(string data, bool isAdd, string appId)
        {
            var appObj = JsonConvert.DeserializeObject<AppInfo>(data, settings);
            int _appId;
            if (appObj == null || !int.TryParse(appId, out _appId))
            {
                return this.JsonResult(new { success = false, err = "参数错误" });
            }
            // 使用json格式返回处理结果

            appObj.Product_Ver = 1;//标准版
            bool res = true;
            string msg = await AppInfoBusiness.Save(appObj, isAdd, _appId);
            if (!string.IsNullOrEmpty(msg))
            {
                res = false;
            }
            return this.JsonResult(new { err = msg, result = res });
        }
    }
}