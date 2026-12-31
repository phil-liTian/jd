using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.Code;
using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Areas.API.Models;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Core;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml;
using System.Xml.Linq;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Areas.API.Controllers
{
    public class MenuController : Controller
    {
        private MenuBiz menuBiz = new MenuBiz();
        private SiteBiz siteBiz = new SiteBiz();
        /// <summary>
        /// 菜单所在站点的地址
        /// </summary>
        //private string SiteDomain_Current = WebConfig.SiteDomain;

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            #region 解决跨域问题

            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;
            XmlNodeList NodeList = CommomBLL.GetCrossDomainHosts();

            for (int i = 0; i < NodeList.Count; i++)
            {
                if (request.UrlReferrer != null && !string.IsNullOrWhiteSpace(request.UrlReferrer.Host) && request.UrlReferrer.Host.EndsWith(NodeList[i].InnerText))
                {
                    //response.Headers.Add("Access-Control-Allow-Origin", "http://" + request.UrlReferrer.Host);
                    response.Headers.Add("Access-Control-Allow-Origin", request.Headers["Origin"]);
                    response.Headers.Add("Access-Control-Allow-Credentials", "true");
                    break;
                }
            }

            #endregion
            base.OnActionExecuting(filterContext);
        }

        #region 获取登录后的菜单信息

        /// <summary>
        /// 获取登录后的菜单信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商家ID</param>
        /// <param name="siteID">站点ID 1：项目版CMS 2：标准版CMS 3：抽奖后台(v3) 4: POS盒子后台 5: CRM后台 6：卡券系统</param>
        /// <param name="currentPagesUrl">调用站点当前页面的URL[例：Account/Index]</param>
        /// <param name="appID">AppID：1：项目版运营层 2：项目版商场层 3：项目版商家层 4：标准版运营层 5：标准版商场层</param>
        /// <param name="groupID">组ID 0: 首页 1：推广 2：互动 3：交易 4：配置中心 5：会员</param>
        /// <param name="resetSiteID">重置HOST站点ID</param>
        /// <param name="resetHost">需要重置站点域名</param>
        /// <returns></returns>
        public JsonResult Index(long mallID, long shopID, int siteID, string currentPagesUrl, int appID, int groupID = 0, int resetSiteID = 0, string resetHost = null)
        {
            #region 获取用户信息并判断是否登录

            if (siteID<1 || string.IsNullOrWhiteSpace(currentPagesUrl)|| appID<1)
            {
                return Json(new APIResponseModel() { Code = CodeEnum.ParameterError, Message = CodeEnum.ParameterError.GetDescription() }, JsonRequestBehavior.AllowGet);

            }

            //取得用户信息
            var user = WebSiteAuth.GetLoginUser();
            //判断用户是否登录
            if (user == null || user.ID <= 0)
            {
                return Json(new APIResponseModel() { Code = CodeEnum.UserTokenError, Message = CodeEnum.UserTokenError.GetDescription() }, JsonRequestBehavior.AllowGet);
            }

            #endregion

            #region 获取并判断用户是否具有权限  

            //获取用户权限
            List<PermissionsModel> PList = AuthAPIClient.GetInstance.GetUserPermission();
            MenuModel mm = new MenuModel();
            mm.UserName = string.IsNullOrEmpty(user.NickName) ? user.Name : user.NickName;
            if (PList == null || PList.Count == 0)
            {
                return Json(new APIResponseModel() { Code = CodeEnum.PermissionDenied, Message = CodeEnum.PermissionDenied.GetDescription() }, JsonRequestBehavior.AllowGet);
            }

            #endregion

            #region 加载菜单XML

            //是否为内部用户或超级管理员
            bool isInnerSuperUser =CommomBLL.IsInnerSuperUser(user);
            string url = string.Empty;
            //取得权限名称集合
            //List<string> PNameList = PList.Select(p => p.Name).ToList();
            Dictionary<string, PermissionsModel> PDic = new Dictionary<string, PermissionsModel>();
            PList.ForEach(t => { var key = t.Name + "_" + t.SiteID; if (!PDic.Keys.Contains(key)) { PDic.Add(key, t); } });
           
            //Dictionary<string, PermissionsModel> PDic = PList.ToDictionary(p => (p.Name + "_" + p.SiteID));
            //获取Menu XML元素
            //IEnumerable<XElement> allElements = CommomBLL.GetMenuXElementLevel1(mallID, shopID, appID, siteID);
            IEnumerable<XElement> allElements = null;
            if (WebConfig.MenuSource)
            {
                allElements = CommomBLL.GetMenuXElementLevel1(mallID, shopID, appID, siteID);
            }
            else
            {
                var menu = menuBiz.GetMenu(appID, siteID);
                if (menu == null)
                {

                    return Json(new APIResponseModel() { Code = CodeEnum.MenuXMLError, Message = CodeEnum.MenuXMLError.GetDescription() }, JsonRequestBehavior.AllowGet);

                }
                if ( !string.IsNullOrEmpty(menu.MenuXML))
                {
                    allElements = XElement.Parse(menu.MenuXML).Elements("leftMenu").ElementAt(0).Elements();
                }
            }
           
            //根据用户类型/角色/权限判断XML节点
            IEnumerable<XElement> menuBoxs = CommomBLL.GetXElementV2(PDic, allElements, "menuBox", user);

            //判断XML节点中是否存在元素
            if (menuBoxs == null || menuBoxs.Count() == 0)
            {
                return Json(new APIResponseModel() { Code = CodeEnum.PermissionDenied, Message = CodeEnum.PermissionDenied.GetDescription() }, JsonRequestBehavior.AllowGet);
            }

            #endregion

            #region 生成菜单

            //存储I标签的样式
            var className = "fa fa-th-large";
            //菜单ID
            int _ID = 1;

            mm.PageTempUrl = GetPageTempUrl(appID);
            mm.LeftMenu = new List<Menu>();
            Menu OneMenu = null;
            //循环加载一级菜单
            for (int i = 0; i < menuBoxs.Count(); i++)
            {
                #region 新增一级菜单

                XElement menuBox = menuBoxs.ElementAt(i);

                //判断是否显示该菜单
                if (menuBox.Attribute("mallID") != null)
                {
                    if (CommomBLL.MenuIsDisplay(menuBox.Attribute("mallID").Value, mallID.ToString()))
                    {
                        continue;
                    }
                }

                //目前只有标准版商场平台的菜单有分组的概念
                if (menuBox.Attribute("groupID") != null)
                {
                    if (appID == 5 && Convert.ToInt32(menuBox.Attribute("groupID").Value) != groupID)
                    {
                        continue;
                    }
                }

                OneMenu = new Menu();
                //取得li标签属性
                OneMenu.LIClassName = CommomBLL.CheckChooseMenu(menuBox, currentPagesUrl) ? "active" : "";
                OneMenu.LIStyle = string.Format("display:{0}", (menuBox.Attribute("isDisPlay") != null ? "none" : "block"));
                //取得i标签的Class
                OneMenu.IClassName = menuBox.Attribute("classname") != null ? menuBox.Attribute("classname").Value : className;
                url = (menuBox.Attribute("url") == null) ? "" : GetMenuHost(Convert.ToInt32(menuBox.Attribute("siteID").Value)) + CommomBLL.ReplaceUrl(menuBox.Attribute("url").Value, mallID, shopID);

                //取得A标签的属性
                OneMenu.ALabel.href = url;
                OneMenu.ALabel.text = menuBox.Attribute("title").Value;
                if (menuBox.Attribute("target") != null)
                {
                    OneMenu.ALabel.target = menuBox.Attribute("target").Value;
                }
                OneMenu.ID = _ID++;
                //新增一级菜单
                mm.LeftMenu.Add(OneMenu);
                url = string.Empty;

                #endregion

                #region 二级菜单

                IEnumerable<XElement> navs = null;
                if (menuBox.HasElements)
                {
                    navs = CommomBLL.GetXElementDisplay(PDic, menuBox.Elements(), "menuNav", isInnerSuperUser);
                    //判断是否存在二级菜单
                    if (navs.Count() > 0)
                    {
                        //判断是否显示该菜单
                        if (menuBox.Attribute("mallID") != null)
                        {
                            if (CommomBLL.MenuIsDisplay(menuBox.Attribute("mallID").Value, mallID.ToString()))
                            {
                                continue;
                            }
                        }
                        Menu TowMenu = null;
                        //循环加载二级菜单
                        for (int j = 0; j < navs.Count(); j++)
                        {
                            #region 新增二级菜单

                            var nav = navs.ElementAt(j);

                            //判断是否显示该菜单下的功能页面
                            if (nav.Attribute("mallID") != null)
                            {
                                if (CommomBLL.MenuIsDisplay(nav.Attribute("mallID").Value, mallID.ToString()))
                                {
                                    continue;
                                }
                            }

                            TowMenu = new Menu();
                            //取得li标签属性
                            TowMenu.LIClassName = CommomBLL.CheckChooseMenu(nav, currentPagesUrl) ? "active" : "";
                            TowMenu.LIStyle = string.Format("display:{0}", (nav.Attribute("isDisPlay") != null ? "none" : "block"));
                            //取得i标签的Class
                            TowMenu.IClassName = nav.Attribute("classname") != null ? nav.Attribute("classname").Value : className;
                            TowMenu.Level = OneMenu.ID;
                            TowMenu.ID = _ID++;
                            //取得A标签的属性
                            TowMenu.ALabel.text = nav.Attribute("title").Value;
                            if (nav.Attribute("target") != null)
                            {
                                TowMenu.ALabel.target = nav.Attribute("target").Value;
                            }
                            if (nav.Attribute("isgameurl") != null)
                            {
                                //取得A标签的属性
                                url = WebConfig.SiteDomain;
                            }
                            else if (nav.Attribute("shopMall") != null)
                            {
                                var dsUrl = WebConfig.SiteDomain_CMS_Shopping + nav.Attribute("url").Value;
                                url = (nav.Attribute("url") == null) ? "" : GetMenuHost(Convert.ToInt32(nav.Attribute("siteID").Value)) + CommomBLL.ReplaceUrl(dsUrl, mallID, shopID, i, j);
                            }
                            else
                            {
                                url = (nav.Attribute("url") == null) ? "" : GetMenuHost(Convert.ToInt32(nav.Attribute("siteID").Value)) + CommomBLL.ReplaceUrl(nav.Attribute("url").Value, mallID, shopID, i, j);
                            }

                            // 取得A标签的属性
                            TowMenu.ALabel.href = url;

                            //新增二级菜单
                            mm.LeftMenu.Add(TowMenu);
                            url = string.Empty;

                            #endregion

                            #region 三级菜单

                            //判断是否存在三级菜单
                            if (nav.HasElements)
                            {
                                var subNavs = CommomBLL.GetXElementDisplay(PDic, nav.Elements(), "subMenuNav", isInnerSuperUser);

                                if (subNavs.Count() == 0)
                                {
                                    mm.LeftMenu.RemoveAll(p => p.ID == TowMenu.ID);
                                    _ID--;
                                    continue;
                                }

                                Menu ThreeMenu = null;
                                for (int k = 0; k < subNavs.Count(); k++)
                                {
                                    #region 新增三级菜单

                                    var subnav = subNavs.ElementAt(k);
                                    //判断是否显示该菜单下的功能页面
                                    if (subnav.Attribute("mallID") != null)
                                    {
                                        if (CommomBLL.MenuIsDisplay(subnav.Attribute("mallID").Value, mallID.ToString()))
                                        {
                                            continue;
                                        }
                                    }

                                    ThreeMenu = new Menu();
                                    if (CommomBLL.CheckChooseMenu(subnav, currentPagesUrl))
                                    {
                                        //取得li标签属性(p => p.ID == TowMenu.ID)
                                        ThreeMenu.LIClassName = "active";
                                        mm.LeftMenu.ForEach(delegate (Menu m)
                                            {
                                                if (m.ID == TowMenu.ID)
                                                {
                                                    m.LIClassName = "active";
                                                    m.LIStyle = "display:block";
                                                }
                                            });
                                    }
                                    ThreeMenu.LIStyle = string.Format("display:{0}", (nav.Attribute("isDisPlay") != null ? "none" : "block"));
                                    ThreeMenu.ID = _ID++;
                                    ThreeMenu.Level = TowMenu.ID;
                                    //取得A标签的属性
                                    ThreeMenu.ALabel.text = subnav.Attribute("title").Value;
                                    if (subnav.Attribute("target") != null)
                                    {
                                        ThreeMenu.ALabel.target = subnav.Attribute("target").Value;
                                    }
                                    url = GetMenuHost(Convert.ToInt32(subnav.Attribute("siteID").Value)) + CommomBLL.ReplaceUrl(subnav.Attribute("url").Value, mallID, shopID, i, j, k);
                                    ThreeMenu.ALabel.href = url;
                                    //新增三级菜单
                                    mm.LeftMenu.Add(ThreeMenu);
                                    if (string.IsNullOrEmpty(mm.FirstUrl))
                                    {
                                        mm.FirstUrl = url + "&groupid="+ groupID;
                                    }
                                    #endregion
                                }
                            }

                            #endregion
                        }
                    }
                    else
                    {
                        mm.LeftMenu.RemoveAll(p => p.ID == OneMenu.ID);
                        _ID--;
                    }
                }

                #endregion
            }

            #endregion

            #region 返回数据
         
            if (appID == 5)
            {
                mm.LeftMenu.RemoveAll(p => p.Level == 0);
                mm.LeftMenu.ForEach(delegate (Menu m)
                {
                    m.Level--;
                    m.ID--;
                });
            }

            return Json(new APIResponseModel<MenuModel>() { Code = CodeEnum.Success, Message = CodeEnum.Success.GetDescription(), Data = mm }, JsonRequestBehavior.AllowGet);

            #endregion
        }

        #endregion

        #region 获取菜单的HOST

        /// <summary>
        /// 获取菜单的HOST
        /// </summary>
        /// <param name="siteID">站点ID 1：项目版CMS 2：标准版CMS 3：抽奖后台(v3) 4: POS盒子后台 5: CRM后台 6：卡券系统</param>
        /// <param name="resetSiteID">重置HOST站点ID</param>
        /// <param name="resetHost">需要重置站点域名</param> 
        /// <returns></returns>
        private string GetMenuHost(int siteID, int resetSiteID = 0, string resetHost = null)
        {
            string host = string.Empty;
            if (WebConfig.DomainSource)
            {
                switch (siteID)
                {
                    case 1:
                        host = WebConfig.SiteDomain_CMS_XMB;
                        break;
                    case 2:
                        host = WebConfig.SiteDomain_CMS_BZB;
                        break;
                    case 3:
                        host = WebConfig.SiteDomain_Lottery;
                        break;
                    case 4:
                        host = WebConfig.SiteDomain_PosBox;
                        break;
                    case 5:
                        host = WebConfig.SiteDomain_CRM;
                        break;
                    case 6:
                        host = WebConfig.SiteDomain_Voucher;
                        break;
                    case 7:
                        host = WebConfig.SiteDomain_Park;
                        break;
                    case 9:
                        host = WebConfig.SiteDomain_Movie;
                        break;
                }
            }
            else
            {
                host = siteBiz.GetByID(siteID).DomainName;
            }
          
          
            //判断是否需要重置Host
            if (siteID == resetSiteID && !string.IsNullOrEmpty(resetHost))
            {
                host = resetHost;
            }

            return host;
        }

        #endregion

        #region 获取菜单模板地址

        /// <summary>
        /// 获取菜单模板地址
        /// </summary>
        /// <param name="appID">AppID：1：项目版运营层 2：项目版商场层 3：项目版商家层 4：标准版运营层 5：标准版商场层 </param>
        /// <returns></returns>
        private string GetPageTempUrl(int appID)
        {
            string url = WebConfig.SiteDomain;
            switch (appID)
            {
                case 1:
                    break;
                case 2:
                    url += "PageTemp/PP/MallPlatform.html";
                    break;
                case 3:
                    url += "PageTemp/PP/ShopPlatform.html";
                    break;
                case 4:
                    url += "PageTemp/MP/OperatingPlatform.html";
                    break;
                case 5:
                    url += "PageTemp/MP/MallPlatform";
                    break;
            }
            return url;
        }

        #endregion
    }
}