using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Linq;
using ShoppingMall.Web.Util.Cache;
using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Enum;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Core;

namespace ShoppingMall.CMS.WebSite.Util
{
    /// <summary>
    ///  
    /// </summary>
    public class CommonBLL
    {
        /// <summary>
        /// 获取Menu XML元素
        /// </summary>
        /// <returns></returns>
        public static IEnumerable<XElement> GetMenuXElement(long? groupID, long? mallID, long? shopID, int isPcl = 0)
        {
            string cacheKey = "";

            if (groupID > 0)
            {
                cacheKey = "SysMenu" + Path.AltDirectorySeparatorChar + "GroupMenu.xml";
            }
            else if (isPcl == 1)
            {
                cacheKey = "SysMenu" + Path.AltDirectorySeparatorChar + "PCLMenu.xml";
            }
            //商户
            else if (shopID.HasValue && shopID > 0)
            {
                cacheKey = "SysMenu" + Path.AltDirectorySeparatorChar + "ShopMenu.xml";
            }
            //商场
            else if (mallID.HasValue && mallID > 0)
            {
                cacheKey = "SysMenu" + Path.AltDirectorySeparatorChar + "MallMenu.xml";
            }
            else
            {
                cacheKey = "SysMenu" + Path.AltDirectorySeparatorChar + "NoneMenu.xml";
            }
            var cache = System.Runtime.Caching.MemoryCache.Default;
            var elements = cache.Get(cacheKey) as IEnumerable<XElement>;
            if (elements == null)
            {
                var menu = AppDomain.CurrentDomain.BaseDirectory + cacheKey;
                elements = XElement.Load(menu).Elements("leftMenu").ElementAt(0).Elements();
                cache.AddOrGetExisting(cacheKey, elements);
            }
            return elements;
        }

        /// <summary>
        /// 根据用户类型/角色/权限判断XML节点
        /// </summary>
        /// <param name="permissionNames"></param>
        /// <param name="elements"></param>
        /// <param name="nodeName"></param>
        /// <param name="cmsUserModel"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public static IEnumerable<XElement> GetXElement(List<string> permissionNames, IEnumerable<XElement> elements, string nodeName, CMSUserSModel cmsUserModel, long groupID, long mallID, long shopID)
        {
            bool isInnerSuperUser = false;
            isInnerSuperUser = cmsUserModel.IdentityType == CMSUserType.InnerUser && CheckLoginUtil.IsSupperAdmin(cmsUserModel.ID, rid: 1); // && CMSUserBLL.IsSuperAdmin(user, rid: 1);//内部用户 && 超级管理员（拥有所有权限）

            //if (isInnerSuperUser == false)
            //{
            //    //单商场用户
            //    if (mallID > 0 && cmsUserModel.IdentityType == CMSUserType.MallUser && cmsUserModel.MallIDList.Contains(mallID))
            //    {
            //        isInnerSuperUser = true;
            //    }
            //}
            ////单商户用户
            //if (isInnerSuperUser == false && shopID > 0 && cmsUserModel.IdentityType == CMSUserType.ShopUser && cmsUserModel.ShopIDList.Contains(shopID))
            //{
            //    isInnerSuperUser = true;
            //}

            var xElement = (from v in elements
                            where v.Name == nodeName &&
                            (isInnerSuperUser || CheckHasPermission(v, permissionNames, mallID, shopID))
                            select v);

            return xElement;
        }


        #region 判断菜单是否有权限
        /// <summary>
        /// 判断菜单是否有权限
        /// </summary>
        /// <param name="element"></param>
        /// <param name="permissionNames"></param>
        /// <returns></returns>
        public static bool CheckHasPermission(XElement element, List<string> permissionNames, long mallID, long shopID)
        {
            bool flag = element.Attribute("permissionName") != null && (element.Attribute("permissionName").Value == "" || permissionNames.Contains(element.Attribute("permissionName").Value));

            if (!flag && element.HasElements)
            {
                foreach (var item in element.Elements())
                {
                    if (CheckHasPermission(item, permissionNames, mallID, shopID))
                    {
                        flag = true;
                        break;
                    }
                }
            }
            if (flag && element.Attribute("title") != null && element.Attribute("title").Value == "物流渠道管理")
            {
                flag = CheckWxMiniExpressConfigPermission(mallID, shopID);
            }
            if (flag && element.Attribute("title") != null && element.Attribute("title").Value == "待审核商品列表")
            {
                flag = CheckApproveProductPermission(mallID);
            }

            return flag;
        }

        /// <summary>
        /// 校验微信物流助手权限
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private static bool CheckWxMiniExpressConfigPermission(long mallID, long shopID)
        {
            try
            {
                var result = CMSAPIClient._client.Post<object, Result>(CMSAPIUrlConfig.WxMiniExpressConfig_CheckPermission + $"?mallId={mallID}&shopId={shopID}", new object());
                return result.Code == CodeEnum.Success;
            }
            catch (Exception)
            {

                return false;
            }
        }

        /// <summary>
        /// 校验是否开始商品审核开关
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private static bool CheckApproveProductPermission(long mallID)
        {
            try
            {
                var api = string.Format(CMSAPIUrlConfig.MallConfig_GetMallConfig, mallID);
                var result = CMSAPIClient._client.Get<Result<MallConfigVm>>(api);
                var config = result.Data?.mallConfig ?? new Entity.MallConfig();
                return config.IsProductChangeOnSale ?? false;
            }
            catch (Exception)
            {

                return false;
            }
        }
        #endregion

        #region 判断菜单是否选中
        /// <summary>
        /// 判断菜单是否选中
        /// </summary>
        /// <param name="element"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public static bool CheckChooseMenu(XElement element, string url)
        {
            if (string.IsNullOrWhiteSpace(url) || element == null)
            {
                return false;
            }
            bool flag = element.Attribute("url") != null && element.Attribute("url").Value.StartsWith(url, StringComparison.OrdinalIgnoreCase);
            if (flag)
            {
                flag = element.Attribute("url").Value.Split('?')[0].EndsWith(url, StringComparison.OrdinalIgnoreCase);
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
        #endregion

        #region 控制菜单是否显示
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

        #endregion

        #region 替换URL中的shopID/mallID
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
        public static string ReplaceUrl(string url, object groupID, object mallID, object shopID, int? i = null, int? j = null, int? k = null)
        {
            if (groupID != null)
            {
                url = url.Replace("{groupID}", groupID.ToString());
            }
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

        /// <summary>
        /// 将post提交的数据中的on替换为true
        /// </summary>
        /// <param name="postData">提交数据</param>
        /// <returns></returns>
        public static string ReplaceOnValueToTrue(string postData)
        {
            if (!string.IsNullOrEmpty(postData))
            {
                return postData.Replace(":\"on\"", ":\"true\"");
            }
            return string.Empty;
        }


    }
}