using Mc.ClientUser.Service.ContractModel;
using Mc.Consume.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class PosController : BaseApiController
    {
        /// <summary>
        /// 获取拍照积分记录（开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetPosTicketListResponseForOpen> GetPocTicketListForOpen(GetPosTicketListRequestForOpen request)
        {
            var res = await Mc.Consume.Service.PosService.GetPocTicketListForOpen(request);
            return res;
        }
    }
}
