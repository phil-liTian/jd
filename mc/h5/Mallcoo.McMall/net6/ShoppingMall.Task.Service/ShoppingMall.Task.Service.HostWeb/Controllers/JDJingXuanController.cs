using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService.ChengQuan;
using ShoppingMall.Task.OrderService.ThirdPartyOrder.Service;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    [Route("JDJingXuan")]
    public class JDJingXuanController : BaseController
    {
        /// <summary>
        /// 订单结果查询
        /// </summary>
        /// <returns></returns>
        [HttpPost("handel/oredr/query")]
        public async Task<JobResponse<string>> HandelOrderQuery()
        {
            return await JDJingXuanOrderCreateService.GetInstance.HandelOrderQuery();
        }
    }
}
