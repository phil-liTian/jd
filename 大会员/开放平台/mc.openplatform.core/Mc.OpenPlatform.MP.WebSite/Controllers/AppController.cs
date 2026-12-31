using Mc.OpenPlatform.MP.ContractModel.DTO.Basic;
using Mc.OpenPlatform.MP.Service.Basic;
using Mc.OpenPlatform.MP.Service.Shared;
using Mc.OpenPlatform.MP.WebSite.Core;
using Mc.OpenPlatform.MP.WebSite.Filters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.OpenPlatform.MP.WebSite.Controllers
{
    /// <summary>
    /// 应用管理控制器
    /// </summary>
    public class AppController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 应用服务
        /// </summary>
        private static AppService webappService = new AppService();

        /// <summary>
        /// 标准版公共查询服务
        /// </summary>
        private static SPService spService = new SPService();

        /// <summary>
        /// 应用类型
        /// </summary>
        private static AppTypeService appTypeSer = new AppTypeService();

        /// <summary>
        /// 开发者
        /// </summary>
        private static DeveloperService devSer = new DeveloperService();


        #endregion

        /// <summary>
        /// 应用列表
        /// </summary>
        /// <param name="DevID">开发者ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.op_AppList)]
        public async Task<ActionResult> Index(long DevID = 0)
        {
            var param = new GetAppPageList_MPParam();
            param.DevID = DevID;
            param.PageIndex = 1;
            param.PageSize = 10;
            param.State = null;
            param.OrgType = null;
            var result = await webappService.GetAppPageList_MP(param);
            result.Page = new Pager().GetJumperForAjax(param.PageIndex, param.PageSize, result.Count, "Index.PageSelect({0})");
            ViewBag.PageData = JsonConvert.SerializeObject(result);
            ViewBag.DevID = DevID;
            //查询所有开发者
            ViewBag.DevList = await devSer.GetDevelopAllList(devId: DevID);
            ViewBag.MallGroupList = await spService.GetMallGroupAll();
            ViewBag.MallList = await spService.GetMallAll();
            return View();
        }

        /// <summary>
        /// 修改应用
        /// </summary>
        /// <param name="DevID">开发者ID</param>
        /// <param name="APPID">应用ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.op_EditApp, PermissionList.op_AddApp)]
        public async Task<ActionResult> Edit(long DevID, int OrgType, string APPID = null)
        {
            ViewBag.OrgType = OrgType;
            if (!string.IsNullOrWhiteSpace(APPID))
            {
                ViewBag.Title = "修改应用信息";
                var result = await webappService.GetAppByAPPID(new GetAppByAPPIDParam() { APPID = APPID });
                ViewBag.Data = result.Data;
                ViewBag.OrgType = OrgType;
            }
            else
            {
                ViewBag.Title = "新增应用";
                ViewBag.Data = new GetAppByAPPIDModel() { IsPerpetual = true };
            }
            var appTypeResult = await appTypeSer.GetListByDevId_Async(devId: DevID);
            ViewBag.TypeListData = appTypeResult.Data;
            var mallListResponse = await spService.GetMallAll();
            if (mallListResponse.Code == Code.MPCode.Success && mallListResponse.Data != null)
            {
                ViewBag.MallList = mallListResponse.Data;
            }
            var mallGroupListResponse = await spService.GetMallGroupAll();
            if (mallGroupListResponse.Code == Code.MPCode.Success && mallGroupListResponse.Data != null)
            {
                ViewBag.MallGroupList = mallGroupListResponse.Data;
            }
            ViewBag.DevID = DevID;
            ViewBag.APPID = APPID;
            return View();
        }
    }
}