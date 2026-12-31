using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class UserSNSEventController : BaseApiController
    {
        /// <summary>
        /// 添加UserSNSEvent信息
        /// </summary>
        /// <returns></returns>

        [HttpPost]
        public async Task<ResponseModel> AddUserSNSEvent(AddUserSNSEventRequest request)
        {
            return await UserSNSEventService.AddUserSNSEvent(request);
        }
    }
}
