using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class DiscernController : BaseApiController
    {
        /// <summary>
        /// 小票识别接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ReceiptDiscernResponse> ReceiptDiscern(ReceiptDiscernRequest request)
        {
            return await DiscernService.ReceiptDiscern(request);
        }
    }
}
