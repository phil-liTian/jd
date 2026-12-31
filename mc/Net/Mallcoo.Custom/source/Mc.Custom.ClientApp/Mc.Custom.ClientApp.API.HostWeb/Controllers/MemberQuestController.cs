using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.MemberQuest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 会员任务
    /// </summary>
    public class MemberQuestController : BaseApiController
    {
        [HttpPost]
        [CheckUserToken]
        public async Task<MemberQuestListResponse> GetQuestList(MemberQuestListRequest request)
        {
            request.UID = UID;
            return await MemberQuestService.GetQuestList(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<MemberQuestListResponse> GetQuestListV3(MemberQuestListRequest request)
        {
            request.UID = UID;
            return await MemberQuestService.GetQuestListV3(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<MemberQuestRewardListResponse> GetRewardList(MemberQuestRewardListRequest request)
        {
            request.UID = UID;
            return await MemberQuestService.GetRewardList(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<MemberQuestReceiveClearRewardResponse> ReceiveQuestClearReward(MemberQuestReceiveClearRewardRequest request)
        {
            request.UID = UID;
            return await MemberQuestService.ReceiveClearReward(request);
        }

        /// <summary>
        /// IMS会员任务的定时处理服务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel> ClearHistoryDataJob(Service.ContractModel.BaseRequest request)
        {
            await MemberQuestService.ClearHistoryDataJob();
            return new Service.ContractModel.ResponseModel() { Code = 1 };
        }
    }
}
