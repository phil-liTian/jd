using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 交易分账
    /// </summary>
    public class TradeRebateController : BaseApiController
    {
        #region 查询

        /// <summary>
        /// 通过条件查询公共商品库-商品信息
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.TradeRebateView)]
        [HttpPost]
        [HttpGet]
        [Obsolete]
        public Result<OrderRebateDomain> GetOrderRebateInfo(long orderId)
        {
            return TradeRebateBusiness.GetInstance.GetOrderRebateInfo(orderId);
        }

        #endregion
    }
}
