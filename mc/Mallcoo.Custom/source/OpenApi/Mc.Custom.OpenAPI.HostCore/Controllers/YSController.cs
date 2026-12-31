using Mc.Custom.OpenAPI.ContractModel.YS;
using Mc.Custom.OpenAPI.HostCore.Filter;
using Mc.Custom.OpenAPI.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.OpenAPI.HostCore.Controllers
{
    /// <summary>
    /// 悦商接口
    /// </summary>
    [YSParamCheck]
    public class YSController: BaseApiController
    {
        /// <summary>
        /// 查询会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<QueryUserResponse> QueryUser(QueryUserRequest request)
        {
            return await YueShangService.QueryUser(request);
        }

        /// <summary>
        /// 消费积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ConsumeBonusResponse> ConsumeBonus(ConsumeBonusRequest request)
        {
            return await YueShangService.ConsumeBonus(request);
        }

        /// <summary>
        /// 退单反向积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ConsumeBonusResponse> BackConsumeBonus(ConsumeBonusRequest request)
        {
            return await YueShangService.BackConsumeBonus(request);
        }


        /// <summary>
        /// 更新会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UpdateCardResponse> UpdateCard(UpdateCardRequest request)
        {
            return await YueShangService.UpdateCard(request);
        }
    }
}
