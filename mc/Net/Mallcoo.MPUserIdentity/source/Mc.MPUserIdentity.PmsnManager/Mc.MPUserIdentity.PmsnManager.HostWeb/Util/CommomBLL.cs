using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using System.Xml;
using System.Xml.Linq;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Util
{
    public class CommomBLL
    {
        #region 获取平台用户类型
        /// <summary>
        /// 获取平台用户类型
        /// </summary>
        /// <returns></returns>
        public static string GetMPTypeName(long? mallID, long? shopID)
        {
            string name = string.Empty;
            //商场
            if (mallID.HasValue && mallID > 0)
            {
                name = "商场平台";
            }
            //商户
            else if (shopID.HasValue && shopID > 0)
            {
                name = "商家平台";
            }
            //猫酷
            else
            {
                name = "运营平台";
            }

            return name;
        }
        #endregion

        #region 根据状态值得到样式【-1、0、1】
        /// <summary>
        /// 根据状态值得到样式【-1、0、1】
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public static string GetStatusCss(int status)
        {
            string css = "";

            switch (status)
            {
                case 0:
                    css = "label-warning";
                    break;
                case 1:
                    css = "label-success";
                    break;
                case -1:
                    css = "label-danger";
                    break;

            }

            return css;
        }

        /// <summary>
        /// 根据值得到样式【-1(未激活)、0(冻结)、1(删除)】
        /// </summary>
        /// <param name="key"></param>
        /// <param name="isAction">是否激活(1：未激活)</param>
        /// <returns></returns>
        public static string GetBackColor(int key, int? isAction)
        {
            string css = "";
            if (isAction.HasValue && isAction.Value == 1)
            {
                css = "background-color: lightgrey;color:black;";
            }
            else
            {
                switch (key)
                {
                    case 0:
                        css = "background-color: #fcb322;color: white;";
                        break;
                    case 1:
                        css = "background-color: #3cc051;color: white;";
                        break;
                    case -1:
                        css = "background-color: lightgrey;color:black;";
                        break;

                }
            }
            return css;
        }
        #endregion

        #region CMS用户添加付费类型
        public readonly static Dictionary<CMSUserPayType, string> CMSUserPayTypeDict = new Dictionary<CMSUserPayType, string>()
        {
            {CMSUserPayType.UnPay,"未支付"},
            {CMSUserPayType.Pay,"已支付"},
            {CMSUserPayType.Free,"免费"},

        };
        #endregion

        #region CMS用户类型

        /// <summary>
        /// CMS用户类型
        /// </summary>
        public static readonly Dictionary<CMSUserType, string> CMSUserTypeDict = new Dictionary<CMSUserType, string>()
        {
            {Enum.CMSUserType.InnerUser, "内部用户"},
            {Enum.CMSUserType.OperatingUser, "运营用户"},
            {Enum.CMSUserType.MallUser, "单商场用户"},
            {Enum.CMSUserType.GroupMallUser, "多商场用户"},
            {Enum.CMSUserType.ShopUser, "单商家用户"},
            {Enum.CMSUserType.GroupShopUser, "连锁商家用户"},
            {Enum.CMSUserType.SupplierUser, "供应商用户"},
            {Enum.CMSUserType.MallGroupUser, "集团商场用户"}
        };

        #endregion

        #region 获取用户类型(Desc)
        /// <summary>
        /// 获取用户类型(用于显示)
        /// </summary>
        /// <param name="cmsUsertype"></param>
        /// <returns></returns>
        public static string GetUserType(CMSUserType cmsUsertype)
        {
            string str = "";
            switch (cmsUsertype)
            {
                case CMSUserType.GroupMallUser:
                    str = "多商场用户";
                    break;
                case CMSUserType.GroupShopUser:
                    str = "连锁商户用户";
                    break;
                case CMSUserType.InnerUser:
                    str = "内部用户";
                    break;
                case CMSUserType.MallUser:
                    str = "单商场用户";
                    break;
                case CMSUserType.OperatingUser:
                    str = "运营用户";
                    break;
                case CMSUserType.ShopUser:
                    str = "单商家用户";
                    break;
                case CMSUserType.SupplierUser:
                    str = "供应商用户";
                    break;
                case CMSUserType.MallGroupUser:
                    str = "集团商场用户";
                    break;
            }
            return str;
        }

        /// <summary>
        /// 当前用户可查询的用户类型
        /// </summary>
        /// <param name="cmsUsertype"></param>
        /// <returns></returns>
        public static List<Enum.CMSUserType> GetUserTypeList(CMSUserType cmsUsertype)
        {
            var dictList = new List<Enum.CMSUserType>();
            switch (cmsUsertype)
            {
                case CMSUserType.InnerUser:
                    dictList.Add(CMSUserType.InnerUser);
                    dictList.Add(CMSUserType.OperatingUser);
                    dictList.Add(CMSUserType.GroupMallUser);
                    dictList.Add(CMSUserType.MallUser);
                    dictList.Add(CMSUserType.GroupShopUser);
                    dictList.Add(CMSUserType.ShopUser);
                    dictList.Add(CMSUserType.MallGroupUser);
                    break;
                case CMSUserType.OperatingUser:
                    dictList.Add(CMSUserType.OperatingUser);
                    dictList.Add(CMSUserType.GroupMallUser);
                    dictList.Add(CMSUserType.MallUser);
                    dictList.Add(CMSUserType.GroupShopUser);
                    dictList.Add(CMSUserType.ShopUser);
                    dictList.Add(CMSUserType.MallGroupUser);
                    break;
                case CMSUserType.GroupMallUser:
                    dictList.Add(CMSUserType.GroupMallUser);
                    dictList.Add(CMSUserType.MallUser);
                    dictList.Add(CMSUserType.GroupShopUser);
                    dictList.Add(CMSUserType.ShopUser);
                    break;
                case CMSUserType.MallUser:
                    dictList.Add(CMSUserType.MallUser);
                    dictList.Add(CMSUserType.GroupShopUser);
                    dictList.Add(CMSUserType.ShopUser);
                    break;
                case CMSUserType.GroupShopUser:
                    dictList.Add(CMSUserType.GroupShopUser);
                    dictList.Add(CMSUserType.ShopUser);
                    break;
                case CMSUserType.ShopUser:
                    dictList.Add(CMSUserType.ShopUser);
                    break;
                case CMSUserType.MallGroupUser:
                    dictList.Add(CMSUserType.MallGroupUser);
                    dictList.Add(CMSUserType.MallUser);
                    dictList.Add(CMSUserType.GroupShopUser);
                    dictList.Add(CMSUserType.ShopUser);
                    break;
                default:
                    dictList.Add(CMSUserType.SupplierUser);
                    break;
            }
            return dictList;
        }

        public static List<Enum.CMSUserType> GetUserTypeList1(CMSUserType cmsUsertype)
        {
            var dictList = new List<Enum.CMSUserType>();
            switch (cmsUsertype)
            {
                case CMSUserType.InnerUser:
                    dictList.Add(CMSUserType.InnerUser);
                    dictList.Add(CMSUserType.OperatingUser);
                    dictList.Add(CMSUserType.MallGroupUser);
                    dictList.Add(CMSUserType.GroupMallUser);
                    dictList.Add(CMSUserType.MallUser);
                    dictList.Add(CMSUserType.GroupShopUser);
                    dictList.Add(CMSUserType.ShopUser);
                    break;
                case CMSUserType.OperatingUser:
                    dictList.Add(CMSUserType.OperatingUser);
                    dictList.Add(CMSUserType.MallGroupUser);
                    dictList.Add(CMSUserType.GroupMallUser);
                    dictList.Add(CMSUserType.MallUser);
                    dictList.Add(CMSUserType.GroupShopUser);
                    dictList.Add(CMSUserType.ShopUser);
                    break;
                case CMSUserType.MallGroupUser:
                    dictList.Add(CMSUserType.MallGroupUser);
                    dictList.Add(CMSUserType.MallUser);
                    dictList.Add(CMSUserType.GroupShopUser);
                    dictList.Add(CMSUserType.ShopUser);
                    break;
                case CMSUserType.GroupMallUser:
                    dictList.Add(CMSUserType.GroupMallUser);
                    dictList.Add(CMSUserType.MallUser);
                    dictList.Add(CMSUserType.GroupShopUser);
                    dictList.Add(CMSUserType.ShopUser);
                    break;
                case CMSUserType.MallUser:
                    dictList.Add(CMSUserType.MallUser);
                    dictList.Add(CMSUserType.GroupShopUser);
                    dictList.Add(CMSUserType.ShopUser);
                    break;
                case CMSUserType.GroupShopUser:
                    dictList.Add(CMSUserType.GroupShopUser);
                    dictList.Add(CMSUserType.ShopUser);
                    break;
                case CMSUserType.ShopUser:
                    dictList.Add(CMSUserType.ShopUser);
                    break;
                default:
                    dictList.Add(CMSUserType.SupplierUser);
                    break;
            }
            return dictList;
        }

        #endregion

        #region 获取用户类型字典
        /// <summary>
        /// 获取用户类型字典
        /// </summary>
        /// <param name="cmsUsertype"></param>
        /// <returns></returns>
        public static Dictionary<CMSUserType, string> GetCMSUserType(CMSUserType cmsUsertype, bool isSuppAdmin = false)
        {
            var dict = new Dictionary<CMSUserType, string>();
            if (isSuppAdmin && cmsUsertype == CMSUserType.InnerUser)
            {
                dict = CMSUserTypeDict;
            }
            else
            {
                switch (cmsUsertype)
                {
                    case CMSUserType.InnerUser:
                        dict.Add(CMSUserType.InnerUser, CMSUserTypeDict[CMSUserType.InnerUser]);
                        dict.Add(CMSUserType.OperatingUser, CMSUserTypeDict[CMSUserType.OperatingUser]);
                        break;
                    case CMSUserType.OperatingUser:
                        dict.Add(CMSUserType.MallGroupUser, CMSUserTypeDict[CMSUserType.MallGroupUser]);
                        dict.Add(CMSUserType.GroupMallUser, CMSUserTypeDict[CMSUserType.GroupMallUser]);
                        dict.Add(CMSUserType.MallUser, CMSUserTypeDict[CMSUserType.MallUser]);
                        dict.Add(CMSUserType.GroupShopUser, CMSUserTypeDict[CMSUserType.GroupShopUser]);
                        dict.Add(CMSUserType.ShopUser, CMSUserTypeDict[CMSUserType.ShopUser]);
                        break;
                    case CMSUserType.MallGroupUser:
                        dict.Add(CMSUserType.MallGroupUser, CMSUserTypeDict[CMSUserType.MallGroupUser]);
                        dict.Add(CMSUserType.MallUser, CMSUserTypeDict[CMSUserType.MallUser]);
                        dict.Add(CMSUserType.GroupShopUser, CMSUserTypeDict[CMSUserType.GroupShopUser]);
                        dict.Add(CMSUserType.ShopUser, CMSUserTypeDict[CMSUserType.ShopUser]);
                        break;
                    case CMSUserType.GroupMallUser:
                        dict.Add(CMSUserType.GroupMallUser, CMSUserTypeDict[CMSUserType.GroupMallUser]);
                        dict.Add(CMSUserType.MallUser, CMSUserTypeDict[CMSUserType.MallUser]);
                        dict.Add(CMSUserType.GroupShopUser, CMSUserTypeDict[CMSUserType.GroupShopUser]);
                        dict.Add(CMSUserType.ShopUser, CMSUserTypeDict[CMSUserType.ShopUser]);
                        break;
                    case CMSUserType.MallUser:
                        dict.Add(CMSUserType.MallUser, CMSUserTypeDict[CMSUserType.MallUser]);
                        dict.Add(CMSUserType.GroupShopUser, CMSUserTypeDict[CMSUserType.GroupShopUser]);
                        dict.Add(CMSUserType.ShopUser, CMSUserTypeDict[CMSUserType.ShopUser]);
                        break;
                    case CMSUserType.GroupShopUser:
                        dict.Add(CMSUserType.GroupShopUser, CMSUserTypeDict[CMSUserType.GroupShopUser]);
                        dict.Add(CMSUserType.ShopUser, CMSUserTypeDict[CMSUserType.ShopUser]);
                        break;
                    case CMSUserType.ShopUser:
                        dict.Add(CMSUserType.ShopUser, CMSUserTypeDict[CMSUserType.ShopUser]);
                        break;
                    default:
                        break;
                }
            }
            return dict;
        }
        #endregion 

        #region md5加密（8, 16）
        /// <summary>
        /// md5加密（8, 16）
        /// </summary>
        /// <param name="s">需要加密的字符串</param>
        /// <returns></returns>
        public static string StrToMd5(string s)
        {
            string tt = FormsAuthentication.HashPasswordForStoringInConfigFile(s, "MD5");
            if (tt == "" || tt.Length < 30)
            {
                return string.Empty;
            }
            else
            {
                return tt.Substring(8, 16);
            }
        }
        /// <summary>
        /// MD5密码截取
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static string GetPassword(string s)
        {
            if (string.IsNullOrWhiteSpace(s) || s.Length < 30)
            {
                return string.Empty;
            }
            else
            {
                return s.Substring(8, 16).ToUpper();
            }

        }
        #endregion 

        #region Menu XML 操作
        /// <summary>
        /// 获取Menu XML元素
        /// </summary>
        /// <returns></returns>
        public static IEnumerable<XElement> GetMenuXElement(long? mallID, long? shopID)
        {
            string menu = "";
            IEnumerable<XElement> elements = null;

            menu = AppDomain.CurrentDomain.BaseDirectory + "SysMenu\\MPMenu.xml";
            elements = XElement.Load(menu).Elements("leftMenu").ElementAt(0).Elements();

            return elements;
        }


        /// <summary>
        /// 判断菜单是否有权限
        /// </summary>
        /// <param name="PDic"></param>
        /// <param name="plist"></param>
        /// <returns></returns>
        public static bool CheckHasPermissionV2(XElement element, Dictionary<string, PermissionsModel> PDic)
        {
            string key = "";
            long siteID = 0;
            if (element.Attribute("permissionName") == null && element.Attribute("siteID") != null)
            {
                key = "_" + element.Attribute("siteID").Value;
                siteID = Convert.ToInt32(element.Attribute("siteID").Value);
            }
            else if (element.Attribute("permissionName") != null && element.Attribute("siteID") == null)
            {
                key = element.Attribute("permissionName").Value + "_";
            }
            else if (element.Attribute("permissionName") != null && element.Attribute("siteID") != null)
            {
                key = element.Attribute("permissionName").Value + "_" + element.Attribute("siteID").Value;
                siteID = Convert.ToInt32(element.Attribute("siteID").Value);
            }

            bool flag = element.Attribute("permissionName") == null || element.Attribute("permissionName").Value == "" || (PDic.ContainsKey(key) && PDic[key].SiteID == siteID);

            if (!flag && element.HasElements)
            {
                foreach (var item in element.Elements())
                {
                    if (CheckHasPermissionV2(item, PDic))
                    {
                        flag = true;
                        break;
                    }
                }
            }

            return flag;
        }

        /// <summary>
        /// 判断菜单是否有权限
        /// </summary>
        /// <param name="element"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public static bool CheckHasPermission(XElement element, List<string> permissionNames)
        {
            bool flag = element.Attribute("permissionName") != null && (element.Attribute("permissionName").Value == "" || permissionNames.Contains(element.Attribute("permissionName").Value));

            if (!flag && element.HasElements)
            {
                foreach (var item in element.Elements())
                {
                    if (CheckHasPermission(item, permissionNames))
                    {
                        flag = true;
                        break;
                    }
                }
            }

            return flag;
        }

        /// <summary>
        /// 获取用户权限
        /// </summary>
        /// <returns></returns>
        public static List<string> GetPNameList()
        {
            var permissionList = AuthAPIClient.GetInstance.GetUserPermission(siteID: 1);
            var permissionNames = new List<string>();
            if (permissionList != null && permissionList.Count > 0)
            {
                permissionNames = permissionList.Select(o => o.Name).ToList();
            }
            return permissionNames;
        }

        /// <summary>
        /// 根据用户类型/角色/权限判断XML节点
        /// </summary>
        /// <param name="pname"></param>
        /// <param name="cmsUserType"></param>
        /// <param name="elements"></param>
        /// <returns></returns>
        public static IEnumerable<XElement> GetXElement(List<string> pname, IEnumerable<XElement> elements, string nodeName, CMSUserSModel user)
        {
            bool isInnerSuperUser = false;
            isInnerSuperUser = user.IdentityType == CMSUserType.InnerUser && AuthAPIClient.GetInstance.IsSuperModelAdmin(user.ID, rid: 1); //user.IsSupperAdmin; //

            var xElement = (from v in elements
                            where v.Name == nodeName &&
                            (isInnerSuperUser || CheckHasPermission(v, pname))
                            select v);

            return xElement;
        }

        /// <summary>
        /// 根据用户类型/角色/权限判断XML节点
        /// </summary>
        /// <param name="PDic"></param>
        /// <param name="cmsUserType"></param>
        /// <param name="elements"></param>
        /// <returns></returns>
        public static IEnumerable<XElement> GetXElementV2(Dictionary<string, PermissionsModel> PDic, IEnumerable<XElement> elements, string nodeName, CMSUserSModel user)
        {
            bool isInnerSuperUser = false;
            isInnerSuperUser = user.IdentityType == CMSUserType.InnerUser && AuthAPIClient.GetInstance.IsSuperModelAdmin(user.ID, rid: 1);//user.IsSupperAdmin;//

            var xElement = (from v in elements
                            where v.Name == nodeName &&
                            (isInnerSuperUser || CheckHasPermissionV2(v, PDic))
                            select v);

            return xElement;
        }

        /// <summary>
        /// 判断菜单是否选中
        /// </summary>
        /// <param name="element"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public static bool CheckChooseMenu(XElement element, string url)
        {
            bool flag = false;
            string xmlUrl = string.Empty;

            //flag = element.Attribute("url") != null && element.Attribute("url").Value.StartsWith(url, StringComparison.OrdinalIgnoreCase);
            //判断传入的URL是否为完整的http url地址
            if (Regex.IsMatch(url, @"((http|ftp|https)://)(([a-zA-Z0-9\._-]+\.[a-zA-Z]{2,6})|([0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}))(:[0-9]{1,4})*(/[a-zA-Z0-9\&%_\./-~-]*)?"))
            {
                Uri uri = new Uri(url);
                url = uri.LocalPath;
            }

            //处理同一路由不同页面的问题
            if (element.Attribute("url") != null)
            {
                xmlUrl = element.Attribute("url").Value;

                if (url.Contains("?__its="))
                {
                    string[] strArr = url.Split('?');

                    flag = xmlUrl.StartsWith(strArr[0], StringComparison.OrdinalIgnoreCase) && xmlUrl.Contains(strArr[1]);
                }
                else
                {
                    flag = xmlUrl.StartsWith(url, StringComparison.OrdinalIgnoreCase);
                }
            }


            if (!flag && element.HasElements)
            {
                foreach (var item in element.Elements())
                {
                    if (CheckChooseMenu(item, url))
                    {
                        flag = true;
                        break;
                    }
                }
            }

            return flag;
        }


        /// <summary>
        /// 控制菜单是否显示
        /// </summary>
        /// <param name="mallIds">排除（如：^42,44|排除商场42，44）|包含（如：42,44|包含商场42，44）</param>
        /// <param name="currMallID">当前mallID</param>
        /// <returns></returns>
        public static bool MenuIsDisplay(string mallIds, string currMallID)
        {
            if (mallIds.StartsWith("^"))
            {
                mallIds = mallIds.Replace("^", "");
                string[] menuBoxAuth = mallIds.Split(',');
                if (menuBoxAuth.ToList().Contains(currMallID))
                {
                    return true;
                }
            }
            else
            {
                string[] menuBoxAuth = mallIds.Split(',');
                if (!menuBoxAuth.ToList().Contains(currMallID))
                {
                    return true;
                }
            }
            return false;
        }


        /// <summary>
        /// 替换URL中的shopID/mallID
        /// </summary>
        /// <param name="url"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="i"></param>
        /// <param name="j"></param>
        /// <param name="k"></param>
        /// <returns></returns>
        public static string ReplaceUrl(string url, object mallID, object shopID, int? i = null, int? j = null, int? k = null)
        {
            if (mallID != null)
            {
                url = url.Replace("{mallID}", mallID.ToString());
            }

            if (shopID != null)
            {
                url = url.Replace("{shopID}", shopID.ToString());
            }

            return url;
        }

        #endregion

        #region 杨江军于20160108增加用于统一菜单部分的代码

        #region 获取需要跨域的HOST集合

        /// <summary>
        /// 获取需要跨域的HOST集合
        /// </summary>
        public static XmlNodeList GetCrossDomainHosts()
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(System.Web.HttpContext.Current.Server.MapPath("~/App_Data/Host.xml")); //加载xml  
            return xmlDoc.SelectNodes("Hosts/Host"); //xml节点的路径
        }

        #endregion

        #region 判断是否内部用户 && 超级管理员（拥有所有权限）

        /// <summary>
        /// 判断是否内部用户 && 超级管理员（拥有所有权限）
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public static bool IsInnerSuperUser(CMSUserSModel user)
        {
            bool isInnerSuperUser = false;
            isInnerSuperUser = user.IdentityType == CMSUserType.InnerUser && user.RoleIDList.Contains(1);//  AuthAPIClient.GetInstance.IsSuperModelAdmin(userid: ;user.ID, rid: 1);//内部用户 && 超级管理员（拥有所有权限）user.IsSupperAdmin;//
            return isInnerSuperUser;
        }

        #endregion

        #region 获取Menu XML元素

        /// <summary>
        /// 获取Menu XML元素
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商家ID</param>
        /// <param name="appID">AppID：1:项目版运营层 2：项目版商场层 3：项目版商家层 4：标准版运营层 5：标准版商场层</param>
        /// <param name="siteID">站点ID 1：项目版CMS 2：标准版CMS 3：抽奖后台(v3) 4: POS盒子后台 5: CRM后台 6：卡券系统</param>
        /// <returns></returns>
        public static IEnumerable<XElement> GetMenuXElementLevel1(long mallID, long shopID, int appID, int siteID)
        {
            string menu = string.Empty;
            IEnumerable<XElement> elements = null;

            switch (appID)
            {
                case 1: // 项目运营
                    if (siteID == 4) // POS后台
                    {
                        menu = AppDomain.CurrentDomain.BaseDirectory + "SysMenu\\PP\\PosBoxOperatingMenu.xml";
                    }
                    break;
                case 2:
                    if (siteID == 3) // 项目商城
                    {
                        menu = AppDomain.CurrentDomain.BaseDirectory + "SysMenu\\PP\\LotteryMallMenu.xml";
                    }
                    else if (siteID == 4) // POS 后台
                    {
                        menu = AppDomain.CurrentDomain.BaseDirectory + "SysMenu\\PP\\PosBoxMallMenu.xml";
                    }
                    else if (siteID == 2) // 标准CMS
                    {
                        menu = AppDomain.CurrentDomain.BaseDirectory + "SysMenu\\PP\\QrMallMenu.xml";
                    }
                    break;
                case 3:  // 项目商家
                    if (siteID == 3) // 抽奖后台
                    {
                        menu = AppDomain.CurrentDomain.BaseDirectory + "SysMenu\\PP\\LotteryShopMenu.xml";
                    }
                    break;
                case 4: // 标准运营
                    menu = AppDomain.CurrentDomain.BaseDirectory + "SysMenu\\MP\\OperatingMenu.xml";
                    break;
                case 5:  // 标准商场
                    menu = AppDomain.CurrentDomain.BaseDirectory + "SysMenu\\MP\\MallMenu.xml";
                    break;
            }

            if (!string.IsNullOrEmpty(menu))
            {
                elements = XElement.Load(menu).Elements("leftMenu").ElementAt(0).Elements();
            }

            return elements;
        }

        #endregion
        #region 获取Menu XML元素V2

        /// <summary>
        /// 获取Menu XML元素
        /// </summary>
        /// <param name="appID">AppID：1:项目版运营层 2：项目版商场层 3：项目版商家层 4：标准版运营层 5：标准版商场层</param>
        /// <param name="siteID">站点ID 1：项目版CMS 2：标准版CMS 3：抽奖后台(v3) 4: POS盒子后台 5: CRM后台 6：卡券系统</param>
        /// <returns></returns>
        public static IEnumerable<XElement> GetMenuXElementLevel2(int appID, int siteID)
        {
            string menu = string.Empty;
            IEnumerable<XElement> elements = null;

            switch (appID)
            {
                case 1: // 项目运营
                    if (siteID == 4) // POS后台
                    {
                        menu = AppDomain.CurrentDomain.BaseDirectory + "SysMenu\\PP\\PosBoxOperatingMenu.xml";
                    }
                    break;
                case 2:
                    if (siteID == 3) // 项目商城
                    {
                        menu = AppDomain.CurrentDomain.BaseDirectory + "SysMenu\\PP\\LotteryMallMenu.xml";
                    }
                    else if (siteID == 4) // POS 后台
                    {
                        menu = AppDomain.CurrentDomain.BaseDirectory + "SysMenu\\PP\\PosBoxMallMenu.xml";
                    }
                    else if (siteID == 2) // 标准CMS
                    {
                        menu = AppDomain.CurrentDomain.BaseDirectory + "SysMenu\\PP\\QrMallMenu.xml";
                    }
                    break;
                case 3:  // 项目商家
                    if (siteID == 3) // 抽奖后台
                    {
                        menu = AppDomain.CurrentDomain.BaseDirectory + "SysMenu\\PP\\LotteryShopMenu.xml";
                    }
                    break;
                case 4: // 标准运营
                    menu = AppDomain.CurrentDomain.BaseDirectory + "SysMenu\\MP\\OperatingMenu.xml";
                    break;
                case 5:  // 标准商场
                    menu = AppDomain.CurrentDomain.BaseDirectory + "SysMenu\\MP\\MallMenu.xml";
                    break;
            }

            if (!string.IsNullOrEmpty(menu))
            {
                elements = XElement.Load(string.Empty).Elements("leftMenu").ElementAt(0).Elements();
            }

            return elements;
        }

        #endregion

        #region 判断菜单的商户业态

        /// <summary>
        /// 判断菜单的商户业态
        /// </summary>
        /// <param name="element"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public static void CheckShopType(XElement element, string shopType)
        {
            bool flag = element.Attribute("shopType") == null ||
                    (element.Attribute("shopType") != null && element.Attribute("shopType").Value == shopType);

            if (!flag)
                element.Remove();
            else if (element.HasElements)
            {
                var list = element.Elements().ToList();
                foreach (var item in list)
                {
                    CheckShopType(item, shopType);
                }
            }
        }

        #endregion

        #region 根据用户类型/角色/权限判断XML节点，仅查找需要显示的

        /// <summary>
        /// 根据用户类型/角色/权限判断XML节点，仅查找需要显示的
        /// </summary>
        /// <param name="PDic"></param>
        /// <param name="cmsUserType"></param>
        /// <param name="elements"></param>
        /// <param name="isInnerSuperUser">内部用户 && 超级管理员（拥有所有权限）</param>
        /// <returns></returns>
        public static IEnumerable<XElement> GetXElementDisplay(Dictionary<string, PermissionsModel> PDic, IEnumerable<XElement> elements, string nodeName, bool isInnerSuperUser)
        {
            var xElement = (from v in elements
                            where v.Name == nodeName && (v.Attribute("isDisPlay") == null || v.Attribute("isDisPlay") != null && v.Attribute("isDisPlay").Value == "1") &&
                            (isInnerSuperUser || CheckHasPermissionV2(v, PDic))
                            select v);

            return xElement;
        }

        #endregion

        #endregion


        internal static void Goto500Error()
        {
            HttpContext.Current.Response.Redirect(WebConfig.SiteDomain_Mp + "/error.html");
            HttpContext.Current.Response.End();
        }

        /// <summary>
        /// 删除cookie中的会话
        /// </summary>
        /// <param name="context"></param>
        public static void RemoveSessionInCookie(HttpContextBase context)
        {

            var cookie = context.Response.Cookies[Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.SessionCookieName];
            if (cookie != null)
            {
 
                cookie.Expires = DateTime.Now.AddDays(-100);
                cookie.Domain = string.Format("mp{0}.mallcoo.cn",WebConfig.EnvironmentStr);
                context.Response.Cookies.Set(cookie);
            }
        }

        /// <summary>
        /// 字符串指定位置替换成*
        /// </summary>
        /// <param name="value"></param>
        /// <param name="startLen"></param>
        /// <param name="endLen"></param>
        /// <param name="specialChar"></param>
        /// <returns></returns>
        public static string ReplaceWithSpecialChars(string value, int startLen = 4, int endLen = 4, char specialChar = '*', bool isReplace = true)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(value) || !isReplace)
                {
                    return value;
                }
                int lenth = value.Length - startLen - endLen;
                if (lenth <= 0)
                {
                    return value;
                }
                string replaceStr = value.Substring(startLen, lenth);
                string specialStr = string.Empty;
                for (int i = 0; i < replaceStr.Length; i++)
                {
                    specialStr += specialChar;
                }
                value = value.Substring(0, startLen) + specialStr + value.Substring(startLen + lenth, endLen);
            }
            catch (Exception)
            {
                throw;
            }
            return value;
        }
    }
}