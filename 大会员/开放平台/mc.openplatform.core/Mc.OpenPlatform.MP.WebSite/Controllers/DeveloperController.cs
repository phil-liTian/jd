using Mc.OpenPlatform.MP.Service.Basic;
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
    /// 开发者控制器
    /// </summary>
    public class DeveloperController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 开发者服务
        /// </summary>
        private static DeveloperService devService = new DeveloperService();

        #endregion

        /// <summary>
        /// [查询]开发者页面
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.op_DeveloperList)]
        public async Task<ActionResult> Index()
        {
            var param = new ContractModel.DTO.Basic.GetDeveloperInfoPageList_MPParam();
            param.PageIndex = 1;
            param.PageSize = 10;
            var result = await devService.GetDeveloperInfoPageList_MP(param);
            result.Page = new Pager().GetJumperForAjax(param.PageIndex, param.PageSize, result.Count, "Index.PageSelect({0})");
            ViewBag.PageData = JsonConvert.SerializeObject(result);
            return View();
        }

        /// <summary>
        /// [修改/新增]开发者页面
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.op_EditDeveloper, PermissionList.op_AddDeveloper)]
        public ActionResult Edit(long DevID = 0)
        {
            if(DevID > 0)
            {
                ViewBag.Title = "修改开发者信息";
            }
            else
            {
                ViewBag.Title = "新增开发者";
            }

            return View();
        }
    }
}