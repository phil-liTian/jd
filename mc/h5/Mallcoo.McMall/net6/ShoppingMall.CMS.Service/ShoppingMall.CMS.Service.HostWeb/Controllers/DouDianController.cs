using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.DouDian;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity.DouDian;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 抖店Controller
    /// </summary>
    public class DouDianController : BaseApiController
    {
        /// <summary>
        /// 保存抖店配置数据
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.DevelopOperate)]
        [HttpPost]
        [CheckUltraVires]
        public Result OrderUpdateExpress(DouDianConfig config)
        {
            return DouDianConfigBusiness.GetInstance.Save(config, this.CurrentCMSUser);
        }
    }
}