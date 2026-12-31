using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.BusinessModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ShoppingMall.CMS.Business;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 商户自提预约时间配置
    /// </summary>
    public class ShopPickUpTimeConfigController : BaseApiController
    {

        /// <summary>
        /// 获取自提预约时间配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Result<GetShopPickUpTimeConfigModel> GetConfig(GetShopPickUpTimeConfigRequest request)
        {
            return ShopPickUpTimeConfigBusiness.GetInstance.GetConfig(request);
        }

        /// <summary>
        /// 保存自提预约时间配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Result SaveConfig(SaveShopPickUpTimeConfigRequest request)
        {
            return ShopPickUpTimeConfigBusiness.GetInstance.SaveConfig(request, CurrentCMSUser.ID, CurrentCMSUser.NickName);
        }
    }
}
