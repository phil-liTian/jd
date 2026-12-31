using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.TaskService.CRMSyncTask;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    /// <summary>
    /// 第三方CRM同步处理服务
    /// </summary>
    public class CRMSyncController : BaseApiController
    {
        /// <summary>
        /// 查询会员创建状态（第三方CRM异步开卡提示）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMemberStateResponse> GetMemberState(GetMemberStateRequest request)
        {
            var res = await CRMSyncService.GetMemberState(request);
            return res;
        }
        /// <summary>
        /// 重新开卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ReCreateMallcard(ReCreateMallcardRequest request)
        {
            var res = await CRMSyncService.ReCreateMallcard(request);
            return res;
        }
    }
}
