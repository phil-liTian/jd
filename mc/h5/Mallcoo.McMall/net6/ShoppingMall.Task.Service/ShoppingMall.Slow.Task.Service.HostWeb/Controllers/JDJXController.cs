using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService.ThirdPartyOrder.Service;

namespace ShoppingMall.Slow.Task.Service.HostWeb.Controllers
{
    [Route("JDJX")]
    public class JDJXController : BaseController
    {
        /// <summary>
        /// 订单状态查询任务
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("QueryJob")]
        public async Task<JobResponse<string>> QueryJob(int limit = 5)
        {
            return await JDJingXuanOrderCreateService.GetInstance.QueryJob(limit);
        }
    }

}
