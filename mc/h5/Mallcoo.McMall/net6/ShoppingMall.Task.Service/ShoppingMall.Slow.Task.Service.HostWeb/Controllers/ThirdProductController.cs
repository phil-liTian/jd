using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService;

namespace ShoppingMall.Slow.Task.Service.HostWeb.Controllers
{
    [Route("Third")]
    public class ThirdProductController : BaseController
    {

        /// <summary>
        /// 昂捷商品同步
        /// </summary>
        /// <returns></returns>
        [HttpPost("RMISSync")]
        public JobResponse<string> RMISSync()
        {
            try
            {
                RMISSyncTaskService.GetInstance.StartJob();
            }
            catch (Exception ex)
            {

                return JobResponse.Bad(ex.Message);
            }
            return JobResponse.Ok("执行成功");
        }
    }
}
