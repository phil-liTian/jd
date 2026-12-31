using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService.PointsCash;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 积分抵现
    /// </summary>
    [Route("PointsCash")]
    public class PointsCashController : BaseController
    {
        
        /// <summary>
        /// 积分抵现预算退还任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("budget/return")]
        public JobResponse<string> ReturnBudget()
        {
            return PointsCashService.GetInstance.ReturnBudget();
        }
    }
}
