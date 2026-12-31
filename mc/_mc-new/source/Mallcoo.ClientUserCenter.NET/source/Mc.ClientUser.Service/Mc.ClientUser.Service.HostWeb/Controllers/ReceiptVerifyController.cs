using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.TaskService.ReceiptVerifyTask;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class ReceiptVerifyController : BaseApiController
    {
        /// <summary>
        /// 提交众包审核单
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AddReceiptVerifyRecord(AddReceiptVerifyRecordRequest request)
        {
            return await ReceiptVerifyService.AddReceiptVerifyRecord(request);
        }
    }
}
