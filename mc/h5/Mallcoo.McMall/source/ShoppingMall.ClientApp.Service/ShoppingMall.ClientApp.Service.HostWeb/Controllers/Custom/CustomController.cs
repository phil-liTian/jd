using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using ShoppingMall.ClientApp.Service.HostWeb.Core;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 定制相关接口
    /// </summary>
    public class CustomController : BaseApiController
    {

        /// <summary>
        /// 判断用户是否加入企微  m 1|已加入  9461|未加入 
        /// d 表示企业微信号配置ID,当m=9461时，前端调用组件传入
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ResponseModel<long>> CheckCorpCustomer(CheckCorpCustomerRequest request) {
            return await CustomService.GetInstance.CheckCorpCustomer(request.MallID, UID);
        }
    }
}
