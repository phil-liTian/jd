using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Mall.Code;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.Service.WebApi.Controllers
{
    /// <summary>
    /// 优惠管理
    /// </summary>
    public class DiscountManageController : BaseApiController
    {
        /// <summary>
        /// 发放立减优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GrantReductionResponse> GrantReduction(GrantReductionRequest request)
        {
            GrantReductionResponse result = new GrantReductionResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (request.UID == 0)
            {
                request.UID = UID;
            }
            result = await discountManageService.GrantReduction(request.MallID, request.UID, request.UUID);
            return result;
        }


        /// <summary>
        /// 处理过期停车减免
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GrantReductionResponse> HandleShopReduction()
        {
            GrantReductionResponse result = new GrantReductionResponse();
            result = await discountManageService.HandleShopReduction();
            return result;
        }

        /// <summary>
        /// 统计周期任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<GrantReductionResponse> HandleSROrderTask()
        {
            GrantReductionResponse result = new GrantReductionResponse();
            await shopReductionTaskService.OrderNodeTask();
            return result;
        }
    }
}
