using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService.ChengQuan;
using ShoppingMall.Task.OrderService.Fulu;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    [Route("ChengQuan")]
    public class ChengQuanController : BaseController
    {

        /// <summary>
        /// 订单结果通知
        /// </summary>
        /// <returns></returns>
        [HttpPost("handel/oredr/notify")]
        public async Task<JobResponse<string>> HandelOrderNotify()
        {
            return await ChengQuanService.GetInstance.HandelOrderNotify();
        }
    }
}
