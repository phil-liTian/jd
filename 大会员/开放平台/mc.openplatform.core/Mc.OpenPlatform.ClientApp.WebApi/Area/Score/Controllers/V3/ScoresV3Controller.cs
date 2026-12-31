using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Score.Param;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.Score.Param;
using Mc.OpenPlatform.ClientApp.Service.Score;
using Mc.OpenPlatform.ClientApp.Service.Shop;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Score.Controllers.V3
{
    /// <summary>
    /// 积分
    /// </summary>
    [Route("Score/v3")]
    public class ScoresV3Controller : BaseController
    {
        private static ScoreServiceV2 scoreServiceV2 = new ScoreServiceV2();
        private static ShopService shopService = new ShopService();

        /// <summary>
        /// 积分服务
        /// </summary>
        private static ScoreService scoreService = new ScoreService();
        /// <summary>
        /// CRM积分变更事件
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("VipBonus/Change/")]
        public async Task<APIResponse> ModifyVipBonusMQ([FromBody] ModifyVipBonusMQParam param)
        {
            if (param == null || string.IsNullOrEmpty(param.RefID) || !param.GetBonus.HasValue || !param.AfterBonus.HasValue || !param.CreateTime.HasValue || string.IsNullOrEmpty(param.ThirdPartyCardID))
                return ResponseBuilder.Create(ClientCode.ParamsError);

            if (!System.Enum.IsDefined(typeof(Mc.OpenPlatform.Enum.ScoreEvent), param.BonusAction))
            {
                return ResponseBuilder.Create(ClientCode.ParamsError, "该积分事件不存在");
            }

            var basicInfo = GetBasicInfo();

            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

            var result = await scoreService.ModifyVipBonusMQ(basicInfo, param);

            return result;
        }
    }
}
