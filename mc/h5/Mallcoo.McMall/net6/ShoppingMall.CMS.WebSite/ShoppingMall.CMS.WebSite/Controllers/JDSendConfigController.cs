using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 京东速配基础信息
    /// </summary>
    public class JDSendConfigController : BaseController
    {
        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.JDSendConfig)]
        public ActionResult Index()
        {
            var api = string.Format(CMSAPIUrlConfig.JDSendConfig_Get, this.MallID,this.ShopID);
            var result = CMSAPIClient._client.Get<Result<JDSendConfig>>(api);
            JDSendConfig config = result.Data;
            if (config == null)
            {
                config = new JDSendConfig()
                {
                    ShopID=this.ShopID,
                    MallID = this.MallID
                };
            }
            return View(config);
        }


        /// <summary>
        /// 添加更新
        /// </summary>
        /// <returns></returns>
        [ValidateInput(false)]
        [CheckPermission(PermissionType.JDSendConfig)]
        public ActionResult AddUpdate(JDSendConfig model)
        {
            try
            {
                var result = CMSAPIClient._client.Post<JDSendConfig, Result>(CMSAPIUrlConfig.JDSendConfig_AddUpdate, model);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    string returnMsg = result.Exception == null ? result.Message.ToString() : result.Exception.ToString();
                    return Json(new { AlertMessage = returnMsg });
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }
    }
}