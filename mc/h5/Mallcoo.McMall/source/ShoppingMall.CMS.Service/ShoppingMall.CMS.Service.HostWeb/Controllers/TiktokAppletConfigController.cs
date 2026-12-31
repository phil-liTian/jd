using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 抖音配置
    /// </summary>
    public class TiktokAppletConfigController : BaseApiController
    {
        /// <summary>
        /// 保存配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        [HttpPost]
        public Result SaveConfig(TiktokAppletConfig config)
        {
            return TiktokAppletConfigBusiness.GetInstance.SaveConfig(config, CurrentCMSUser);
        }

        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpGet]
        public Result<TiktokAppletConfig> GetOne(long mallId)
        {
            return TiktokAppletConfigBusiness.GetInstance.GetOne(mallId);
        }
    }
}
