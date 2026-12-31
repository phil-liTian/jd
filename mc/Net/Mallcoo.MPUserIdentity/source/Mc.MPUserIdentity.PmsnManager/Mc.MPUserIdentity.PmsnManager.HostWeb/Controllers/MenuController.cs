using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Filters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Controllers
{
    public class MenuController : BaseController
    {
        private MenuBiz menuBiz = new MenuBiz();
        private MenuDictBiz menuDictBiz = new MenuDictBiz();
        private SiteBiz siteBiz = new SiteBiz();


        [CheckPermission(PermissionList.CMSUserList)]
        public ActionResult Edit(long? id)
        {
            if (currentUser.IdentityType != CMSUserType.InnerUser)
            {
                return Redirect(string.Format("/Other/IndexError"));
            }
            var menu = new Menu();
            if (id.HasValue && id.Value > 0)
            {
                menu = menuBiz.GetMenu(id.Value);
                
            }

            var appIDSiteIDList = menuDictBiz.GetMenuDictList();           
            ViewBag.appIDList = appIDSiteIDList.FindAll(x => x.MenuDictDesc == "AppID");// menuDictBiz.GetMenuDictList("AppID").ToList();
            ViewBag.siteIDList = siteBiz.GetSiteListAll();// menuDictBiz.GetMenuDictList("SiteID").ToList();
            return View(menu);
        }

        /// <summary>
        /// 查询菜单
        /// </summary>
        /// <returns></returns>
        //[CheckPermission(PermissionList.RoleList)]
        [CheckPermission(PermissionList.CMSUserList)]
        public ActionResult List()
        {
            if (currentUser.IdentityType != CMSUserType.InnerUser)
            {
                return Redirect(string.Format("/Other/IndexError"));
            }
            return View();
        }

        /// <summary>
        /// 菜单数据
        /// </summary>
        /// <param name="keyword">关键字</param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.RoleList)]
        [CheckPermission(PermissionList.CMSUserList)]
        public ActionResult ListView(string keyword, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            long count = 0;
            List<Menu> roleList = new List<Menu>();

            roleList = menuBiz.GetAllMenuList(out count, keyword: keyword, ifPadding: false, pageIndex: pageIndex, pageSize: pageSize);

            ViewBag.list = roleList;
            return View();
        }

        [CheckPermission(PermissionList.CMSUserList)]
        public JsonResult DelMenu(long roleid)
        {
            bool success = false;
            var err = "";

            success = menuBiz.DelMenu(roleid);

            return Json(new { success = success, err = err });
        }

        /// <summary>
        /// 菜单编辑保存
        /// </summary>
        /// <param name="postData">传输参数</param>
        /// <returns>结果</returns>
        //[CheckPermission(PermissionList.MenuEdit)]
        [CheckPermission(PermissionList.CMSUserList)]
        [ValidateInput(false)]
        public JsonResult PostEdit(string postData)
        {
            bool success = false;
            string err = string.Empty;
          
            try
            {
                dynamic o = JsonConvert.DeserializeObject(postData, settings);
                int appidlistcount = 0;
                int appid = 0;
                int.TryParse(o["AppListCount"].ToString(), out appidlistcount);
                int.TryParse(o["AppID"].ToString(), out appid);

                if (appid == 0)
                {
                    var typeID = appidlistcount + 1;                  
                    menuDictBiz.MenuDictAdd(new MenuDict()
                    {
                        TypeID = typeID,
                        TypeValue = o["AppID"].ToString(),
                        MenuDictDesc = "AppID",
                        CreateTime = DateTime.Now,
                        UpdateTime = DateTime.Now,
                        Updator = currentUser.Name,
                        UpdatorID = currentUser.ID

                    });
                    o["AppID"] = typeID;
                    postData = JsonConvert.SerializeObject(o, settings);
                }

                
                var menu = JsonConvert.DeserializeObject<Menu>(postData, settings);

                if (menu.ID < 1)//新增
                {
                    if (menuBiz.IsMenuExists(menu.AppID,menu.SiteID))
                    {
                        err = "菜单配置已存在";
                    }
                    else
                    {
                        menu.UpdatorID = currentUser.ID;
                        menu.Updator = currentUser.Name;
                        success = menuBiz.MenuAdd(menu);
                    }
                   
                   
                   
                }
                else//编辑
                {
                    var omenu = menuBiz.GetMenu(menu.ID);

                    if (omenu == null)
                    {
                        err = "参数错误，不存在该数据";
                    }
                    else
                    {
                        omenu.AppID = menu.AppID;
                        omenu.SiteID = menu.SiteID;
                        omenu.MenuName = menu.MenuName;
                        omenu.MenuXML = menu.MenuXML;
                        omenu.UpdatorID = currentUser.ID;
                        omenu.Updator = currentUser.Name;
                        omenu.UpdateTime = DateTime.Now;
                        success = menuBiz.MenuUpdate(omenu);
                    }
                   
                   
                   
                }
            }
            catch (Exception ex)
            {
                err = ex.Message;
            }

            return Json(new { success = success, err = err });
        }
    }
}