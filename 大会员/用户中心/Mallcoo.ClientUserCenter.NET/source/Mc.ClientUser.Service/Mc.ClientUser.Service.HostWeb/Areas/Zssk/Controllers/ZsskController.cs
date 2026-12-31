using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.HostWeb.Controllers;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Areas.Alipay.Controllers
{
    public class ZsskController : BaseApiController
    {
        /// <summary>
        /// 为pass创建统一userId接口
        /// 仅发布saas，由pass调用来获取统一userid
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CreateUserForPassResponse> CreateUserForPass(CreateUserForPassRequest request)
        {
            var res= await ZsskService.CreateUserForPass(request);

            return res;
        }

        /// <summary>
        /// 用户或会员信息同步接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> MemberCardSync(MallCardUpdateTaskRequest request)
        {
            var res = await ZsskService.MemberCardSync(request);

            return res;
        }

    }
}
