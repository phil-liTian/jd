using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.Service.Custom;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 分销相关
    /// </summary>
    [Route("[controller]/[action]")]
    public class CustomDistributionController : BaseApiController
    {

        /// <summary>
        /// 分销用户绑定-分销分享码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> CustomerBind(CustomerBindRequest request)
        {
            return await CustomDistributionService.GetInstance.CustomerBind(request, UID);
        }

        /// <summary>
        /// 分销用户绑定-电商用户分享码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel CustomerBindByUserCode(CustomerBindRequest request)
        {
            return CustomDistributionService.GetInstance.CustomerBindByUserCode(request, UID);
        }


        /// <summary>
        /// 员工代下单 校验用户身份
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> CheckStaffIdentity(CheckStaffIdentityRequest request) {
            return await CustomDistributionService.GetInstance.CheckStaffIdentity(request, UID);
        }
    }
}
