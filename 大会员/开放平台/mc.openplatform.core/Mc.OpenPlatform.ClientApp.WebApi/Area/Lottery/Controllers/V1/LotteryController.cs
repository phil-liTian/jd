using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Lottery;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Lottery.Controllers.V1
{
    /// <summary>
    /// 抽奖
    /// </summary>
    [Route("Lottery/v1")]
    public class LotteryController : BaseController
    {
        private static Mc.OpenPlatform.ClientApp.Service.Lottery.LotteryService lotteryService = new Mc.OpenPlatform.ClientApp.Service.Lottery.LotteryService();

        /// <summary>
        /// 增加用户抽奖机会  单日900
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Chance/Add")]
        public async Task<APIResponse> AddChance([FromBody]AddChanceParam param)
        {
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
            {
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);
            }
            return await lotteryService.AddChance(basicInfo.MallID, param);
        }

        /// <summary>
        /// 扣减用户抽奖机会
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Chance/Reduce")]
        public async Task<APIResponse> ReduceChance([FromBody]ReduceUserChanceParam param)
        {
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
            {
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);
            }
            return await lotteryService.ReduceChance(basicInfo.MallID, param);
        }

        /// <summary>
        /// 查询用户抽奖机会
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Chance/Get")]
        public async Task<APIResponse<GetUserChanceModel>> GetChance([FromBody]GetUserChanceParam param)
        {
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
            {
                return ResponseBuilder.Create<GetUserChanceModel>(ClientCode.BasicInfoIsNull);
            }
            return await lotteryService.GetChance(basicInfo.MallID, param);
        }
    }


}
