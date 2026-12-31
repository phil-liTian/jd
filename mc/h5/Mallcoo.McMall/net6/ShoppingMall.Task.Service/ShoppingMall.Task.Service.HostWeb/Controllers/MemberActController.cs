using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.OrderService.MemberPromotion;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 会员权益相关
    /// </summary>
    [Route("member")]
    public class MemberActController : BaseController
    {

        /// <summary>
        /// 会员等级折扣预算回退任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("budget/return")]
        public JobResponse<string> BudgetReturn()
        {
            return MemberService.GetInstance.ReturnBudget();
        }
    }
}
