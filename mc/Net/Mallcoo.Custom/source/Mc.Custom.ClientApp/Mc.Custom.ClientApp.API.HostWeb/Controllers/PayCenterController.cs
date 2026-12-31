using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.PayCenter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 支付相关
    /// </summary>
    public class PayCenterController : BaseApiController
    {
        #region MQ消息订阅

        /// <summary>
        /// 消息订阅 - 商圈积分通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.MQ.MQNoResultResponse> MQOfflineConsumeNotify(MQOfflineConsumeNotifyRequest request)
        {
            return await PayCenterService.MQOfflineConsumeNotify(request);
        }
        #endregion
    }
}
