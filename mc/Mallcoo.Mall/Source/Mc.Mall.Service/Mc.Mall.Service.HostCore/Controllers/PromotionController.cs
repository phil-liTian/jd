using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.HostCore.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.Service.HostCore.Controllers
{
    [TracingLog]
    public class PromotionController : BaseApiController
    {
        /// <summary>
        /// 获取用于核销的活动列表
        /// </summary>
        [HttpPost]
        public Task<GetActivityList_ForConsumeResponse> GetActivityList_ForConsume(GetActivityList_ForConsumeRequest request)
        {
            return PromotionService.GetActivityList_ForConsume(request);
        }

        /// <summary>
        /// 活动入场核销
        /// </summary>
        /// <returns>
        /// 该入场券已被核销！502；核销失败503；无效入场券！用户未报名本活动！504
        /// </returns>
        [HttpPost]
        public Task<ResponseModel> ConsumeActivity(ConsumeActivityRequest request)
        {
            return PromotionService.ConsumeActivity(request);
        }

        /// <summary>
        /// 活动报名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<ResponseModel<bool>> SignUp(PromotionSignRequest request)
        {
            return PromotionService.SignUp(request);
        }
    }
}
