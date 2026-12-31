using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Filters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Controllers
{
    [TracingLog]
    public class PermissionController : BaseController
    {
        PermissionBiz permissionBiz = new PermissionBiz();
        SiteBiz sizeBiz = new SiteBiz();
        /// <summary>
        /// 权限列表
        /// </summary>
        /// <returns>列表</returns>
        [CheckPermission(PermissionList.PermissionList)]
        public ActionResult List()
        {
            //if (currentUser.IdentityType == CMSUserType.GroupShopUser || currentUser.IdentityType == CMSUserType.ShopUser || currentUser.IdentityType == CMSUserType.GroupMallUser || currentUser.IdentityType == CMSUserType.MallUser)
            if(currentUser.IdentityType!= CMSUserType.InnerUser)
            {
                return Redirect(string.Format("/Other/IndexError"));
            }
            //查找站点
            long count=0;
            ViewBag.SiteList = sizeBiz.GetSiteList(out count, name: "", status: Status.Normal, isPagging: false);
            ViewBag.currentUser = currentUser;
            return View();
        }


        [CheckPermission(PermissionList.PermissionList)]
        public ActionResult ListView(int? siteID)
        {
            if (siteID.HasValue && siteID.Value > 0)
            {
                //查找所有权限组
                ViewBag.permissionGroupList = permissionBiz.GetGroupPermission(siteID);
                //查询所有权限点
                ViewBag.permissionList = permissionBiz.GetAllPermissionList(siteID);
            }

            ViewBag.currentUser = currentUser;
            return View();
        }
        
        [CheckPermission(PermissionList.PermissionList)]
        public ActionResult ModalFade(int? siteID)
        {
            if (siteID.HasValue && siteID.Value > 0)
            {
                //查找所有权限组
                ViewBag.permissionGroupList = permissionBiz.GetGroupPermission(siteID);
            }
            return View();
        }

        /// <summary>
        /// 权限新增/编辑提交数据
        /// </summary>
        /// <param name="postData">提交的数据</param>
        /// <returns>结果</returns>
        [CheckPermission(PermissionList.PermissionEdit)]
        public JsonResult PostEdit(string postData)
        {
            bool success = false;
            string err = string.Empty;

            if (currentUser.IdentityType != CMSUserType.InnerUser)
            {
                // return Redirect(string.Format("/Other/IndexError"));
                Json(new { success = false, err = "没有权限编辑" });
            }

            var permission = JsonConvert.DeserializeObject<Permission>(postData, settings);

            try
            {
                if (permission.ID < 1)
                {
                    if (permissionBiz.IsNameExists(permission.Name,permission.SiteID))
                    {
                        err = "权限名称已存在，请更换权限名";
                    }
                    else
                    {
                        success = permissionBiz.PermissionAdd(permission);
                    }
                }
                else
                {
                    var oPermission = permissionBiz.GetPermission(permission.ID);

                    if (oPermission == null)
                    {
                        err = "参数错误，不存在该数据";
                    }
                    else
                    {
                        if (permissionBiz.IsNameExists(permission.Name, permission.SiteID, permission.ID))
                        {
                            err = "权限名称已存在，请更换权限名";
                        }
                        else
                        {
                            oPermission.Desc = permission.Desc;
                            oPermission.Name = permission.Name;
                            oPermission.ParentID = permission.ParentID;
                            oPermission.SiteID = permission.SiteID;

                            success = permissionBiz.PermissionUpdate(oPermission);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                err = ex.Message;
            }

            return Json(new { success = success, err = err });
        }

        /// <summary>
        /// 删除权限
        /// </summary>
        /// <param name="permissionID">权限点ID</param>
        /// <returns>删除成功否</returns>
        [CheckPermission(PermissionList.Permission_Del)]
        public JsonResult DelPermission(long permissionID)
        {
            bool success = false;
            if (currentUser.IdentityType != CMSUserType.InnerUser)
            {
                return Json(new { success = success, err = "没有权限" });
            }
            string err =string.Format("错误，操作失败【操作人:{0}】！",currentUser.Name);
            success = permissionBiz.PermissionDelete(permissionID);
            if (success)
            {
                err = string.Format("操作成功【操作人:{0}】！", currentUser.Name);
            }
            return Json(new { success = success, err = err });
        }

        /// <summary>
        /// 拷贝权限点
        /// </summary>
        /// <param name="id"></param>
        /// <param name="siteID"></param>
        /// <param name="perName"></param>
        /// <param name="isParent"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PermissionCopy)]
        public JsonResult CopyPermission(long id,int siteID,string perName,bool isParent)
        {
            bool success = false;
            string err = "错误，操作失败！";
            //获取copy数据列表
            var copyList = permissionBiz.GetCopyPermissionList(siteID:siteID,perName:perName,isParent:isParent);
            if (copyList.Count > 0)
            {
                foreach(var item in copyList)
                {
                    item.ID = 0;
                    item.SiteID = siteID;
                    item.ParentID = id;
                    permissionBiz.FindUpdateOrInsert(entity: item);
                }
                return Json(new { success = true, err = err });
            }
            else
            {
                return Json(new { success = false, err = "不存在可以拷贝的数据" });
            }


        }

	}
}