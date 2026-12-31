using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// IMS
    /// </summary>
    public class IMSController : BaseApiController
    {
        Lazy<MQService> mqService = new Lazy<MQService>();
        /// <summary>
        /// IMS任务规则触达通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MQNoResultResponse> MQMarketingTask(MQMarketingTaskRequest request)
        {
            return await mqService.Value.MQMarketingTask(request);
        }

        /// <summary>
        /// IMS自动化规则引擎触达通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MQNoResultResponse> MQMarketingRuleActive(MQMarketingRuleActiveRequest request)
        {
            return await mqService.Value.MQMarketingRule(request);
        }
    }
}
