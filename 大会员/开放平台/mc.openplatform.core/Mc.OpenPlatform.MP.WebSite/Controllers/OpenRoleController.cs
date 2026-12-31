using Mc.OpenPlatform.MP.Service.Basic;
using Mc.OpenPlatform.MP.WebSite.Core;
using Mc.OpenPlatform.MP.WebSite.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.OpenPlatform.MP.WebSite.Controllers
{
    public class OpenRoleController : BaseController
    {
        /// <summary>
        /// 权限管理服务
        /// </summary>
        private static AuthorityService authService = new AuthorityService();

        /// <summary>
        /// 角色操作
        /// </summary>
        private static OpenRoleService opRoleSer = new OpenRoleService();

        /// <summary>
        /// 角色列表页面
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.op_OpenRoleList)]
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        /// 新增或修改角色信息
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.op_OpenRoleEdit)]
        public async Task<ActionResult> Edit(long id = 0)
        {
            var authResult = await authService.GetAuthorityClassifyAndAuthority();
            if(authResult.Code== Code.MPCode.Success)
            {
                ViewBag.AuthList = authResult.Data;
            }
            if (id > 0)
            {
                ViewBag.Title = "修改角色信息";
                var result = await opRoleSer.GetByID(id: id);
                ViewBag.RoleModel = result.Data;
            }
            else
            {
                ViewBag.Title = "新增角色";
            }

            return View();
        }

        /// <summary>
        /// 查询角色信息
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        public async Task<ActionResult> Query(long id = 0)
        {
            var authResult = await authService.GetAuthorityClassifyAndAuthority();
            if (authResult.Code == Code.MPCode.Success)
            {
                ViewBag.AuthList = authResult.Data;
            }
            
                ViewBag.Title = "查询角色信息";
                var result = await opRoleSer.GetByID(id: id);
                ViewBag.RoleModel = result.Data;
           

            return View();
        }

    }
}