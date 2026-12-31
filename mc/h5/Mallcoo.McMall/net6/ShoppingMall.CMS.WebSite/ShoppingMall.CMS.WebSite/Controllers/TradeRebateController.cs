using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Config;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.CMS.WebSite.Service;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 交易分账 控制器
    /// </summary>
    public class TradeRebateController : BaseController
    {
        /// <summary>
        /// 获取分账比例数据
        /// </summary>
        /// <param name="shopID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.RebateConfig)]
        [HttpPost]
        public JsonResult GetOrderRebateInfo(long orderID)
        {
            var api = string.Format(CMSAPIUrlConfig.OrderRebate_Get, orderID);
            var result = CMSAPIClient._client.Get<Result<OrderRebateDomain>>(api);

            if (result.Code == CodeEnum.Success)
            {
                return Json(new { model = result.Data });
            }
            else
            {
                return Json(new { msg = "查询失败" });
            }
        }
    }
}