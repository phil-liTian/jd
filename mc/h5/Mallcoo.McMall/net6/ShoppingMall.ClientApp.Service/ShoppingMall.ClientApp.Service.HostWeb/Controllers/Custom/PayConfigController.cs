using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 线下汇款配置
    /// </summary>
    [Route("[controller]/[action]")]
    public class PayConfigController : BaseApiController
    {

        /// <summary>
        /// 获取下线打款页数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel<PayConfigModel> GetInfo(PayConfigRequest request)
        {
            return CustomService.GetInstance.GetPayConfig(request,UID);
        }

        /// <summary>
        /// 确认已完成转账
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel ConfirmPay(PayConfigRequest request) {
            return CustomService.GetInstance.ConfirmRemit(request,UID);
        }

    }
}
