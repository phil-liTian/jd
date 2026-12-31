using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class MQService
    {
        Lazy<IMS.ToBMarketingNotifyService> ToBMarketingNotifyService = new Lazy<IMS.ToBMarketingNotifyService>();
        /// <summary>
        /// IMS 任务规则触达
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.MQ.MQNoResultResponse> MQMarketingTask(MQMarketingTaskRequest request)
        {
            switch (request.MallType)
            {
                case "MemberQuest":
                    return await MemberQuestService.QuestClear(request.Data);
                case "CYDYC":
                    return await MarketingTaskService.MQSaveRecord(request.Data);
            }

            return new Service.ContractModel.MQ.MQNoResultResponse() { };
        }

        /// <summary>
        /// IMS 自动化规则引擎触达通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.MQ.MQNoResultResponse> MQMarketingRule(MQMarketingRuleActiveRequest request)
        {
            switch (request.MallType)
            {
                case "CYDYC":
                    return await MarketingTaskService.MQSaveRecord(request.Data);
                case "IMSChangeMallcardLevel":
                    return await MemberCardService.MQIMSMarketingRuleChangeMallcardLevel(request.Data);
                case "XHJ":
                    return await XHJService.MQIMSAddMemberTag(request.Data);
                case "ToBMarketingNotify":
                    return await ToBMarketingNotifyService.Value.MQMarketingRule(request);
                case "XTD":
                    return await XTDService.MQMarketingRule(request);
            }

            return new Service.ContractModel.MQ.MQNoResultResponse() { };
        }

    }
}
