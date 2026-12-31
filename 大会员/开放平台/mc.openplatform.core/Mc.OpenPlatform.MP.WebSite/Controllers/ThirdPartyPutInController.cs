using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Mc.OpenPlatform.MP.ContractModel.DTO.Basic;
using Mc.OpenPlatform.MP.Service.Basic;
using Mc.OpenPlatform.MP.ContractModel;
using Mc.OpenPlatform.MP.WebSite.Filters;
using Mc.OpenPlatform.MP.WebSite.Core;

namespace Mc.OpenPlatform.MP.WebSite.Controllers
{
    /// <summary>
    /// 第三方开发投放管理-商场层
    /// </summary>
    public class ThirdPartyPutInController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 应用服务
        /// </summary>
        private static AppService webappService = new AppService();

        private static DeveloperService developService = new DeveloperService();

        #endregion

        #region 第三方开发投放管理界面

        /// <summary>
        /// 第三方开发投放管理界面
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.op_ThirdPartyPutInList)]
        public ActionResult Index()
        {
            ViewBag.Title = "第三方投放";//页面title
            return View();
        }

        #endregion

        #region 第三方开发者投放编辑(本处没有新增，只有编辑，为商场的应用编辑投放)

        /// <summary>
        /// 第三方开发者投放编辑(本处没有新增，只有编辑，为商场的应用编辑投放)
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.op_ThirdPartyPutInEdit)]
        public async Task<ActionResult> Edit(string AppId, long MallID, long DevId = 0L)
        {
            if (string.IsNullOrEmpty(AppId))//传入参数不对，跳转错误页面
            {
                return RedirectToAction("Index", "Error");
            }

            ViewBag.Title = "修改应用信息";
            var result = await webappService.GetAppByAPPID(new GetAppByAPPIDParam() { APPID = AppId });
            if (result.Data.MallID == MallID)//目前调用以前的接口，过滤本商场
            {
                ViewBag.Data = result.Data;
            }
            return View();
        }

        #endregion
    }
}