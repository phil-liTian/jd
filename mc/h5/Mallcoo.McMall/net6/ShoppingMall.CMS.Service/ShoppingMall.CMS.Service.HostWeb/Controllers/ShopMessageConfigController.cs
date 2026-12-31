using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity.ShopMessage;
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
    /// 商户提醒短信配置
    /// </summary>
    public class ShopMessageConfigController : BaseApiController
    {
        /// <summary>
        /// 获取对象
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.ShopMessageConfig)]
        [CheckUltraVires]
        public Result<ShopMessageConfig> Get(long mallId, long shopId)
        {
            return ShopMessageConfigBusiness.GetInstance.GetInfo(mallId, shopId);
        }

        /// <summary>
        /// 保存实体
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ShopMessageConfig)]
        [HttpPost]
        [CheckUltraVires]
        public Result<long> Save(ShopMessageConfig m)
        {
            m.UpdateTime = DateTime.Now;
            m.Updator = CurrentCMSUser.Name;
            m.UpdatorID = CurrentCMSUser.ID;
            if (m.ID == 0)
            {
                m.CreateTime = DateTime.Now;
                m.Creator = CurrentCMSUser.Name;
                m.CreatorID = CurrentCMSUser.ID;
            }
            return ShopMessageConfigBusiness.GetInstance.Save(m);
        }
    }
}
