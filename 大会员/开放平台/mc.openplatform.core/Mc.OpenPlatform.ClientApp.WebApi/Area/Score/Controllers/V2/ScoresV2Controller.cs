using Mc.ClientUser.Service.ContractModel.LocalCRM;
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

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Score.Controllers.V2
{
    /// <summary>
    /// 积分
    /// </summary>
    [Route("Score/v2")]
    public class ScoresV2Controller : BaseController
    {

        private static ScoreServiceV2 scoreServiceV2 = new ScoreServiceV2();
        private static ShopService shopService = new ShopService();


        #region 积分变更通知(CRM调用)

        /// <summary>
        /// 积分变更通知
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Change/Inform/")]
        public async Task<APIResponse> ChangeInform([FromBody] ContractModel.DTO.API.V2.Score.Param.ScoreChangeInformParam param)
        {

            if (param == null)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            if ((string.IsNullOrWhiteSpace(param.ThirdPartyCardID) && string.IsNullOrWhiteSpace(param.Mobile))
                || param.PayAmount < 0
                || string.IsNullOrWhiteSpace(param.CrmShopID))// || param.Score == 0
            {
                return ResponseBuilder.Create(ClientCode.ParamsError);
            }

            if (!(param.ScoreEvent == Enum.ScoreEvent.Cost || param.ScoreEvent == Enum.ScoreEvent.Cost_Return))
            {
                return ResponseBuilder.Create(ClientCode.ParamsError);
            }

            if (param.ScoreEvent == Enum.ScoreEvent.Cost && param.Score < 0)
            {
                return ResponseBuilder.Create(ClientCode.ParamsError);
            }
            if (param.ScoreEvent == Enum.ScoreEvent.Cost_Return && param.Score > 0)
            {
                return ResponseBuilder.Create(ClientCode.ParamsError);
            }

            if (param.TotalAmount < 0 || param.PromotionAmount < 0)
            {
                return ResponseBuilder.Create(ClientCode.ParamsError, "订单总金额或优惠总金额格式错误");
            }

            var consumePromotionList = param.ConsumePromotionList;
            if (consumePromotionList != null && consumePromotionList.Count > 0)
            {
                foreach (var item in consumePromotionList)
                {
                    if (item.Amount <= 0)
                    {
                        return ResponseBuilder.Create(ClientCode.ParamsError, "优惠明细列表优惠金额格式错误");
                    }
                }
            }

            var consumePayList = param.ConsumePayList;
            if (consumePayList != null && consumePayList.Count > 0)
            {
                foreach (var item in consumePayList)
                {
                    if (item.Amount <= 0)
                    {
                        return ResponseBuilder.Create(ClientCode.ParamsError, "支付明细列表支付金额格式错误");
                    }
                }
            }

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

            var sid = await shopService.GetShopID(basicInfo.MallID, null, param.CrmShopID, string.Empty, basicInfo.DevID);
            if (sid==0) {
                return ResponseBuilder.Create(ClientCode.ParamsError, "参数异常：未找到相关商家,CrmShopID未绑定猫酷商户");
            }

            var result = await scoreServiceV2.ChangeInform(basicInfo, sid, param);

            return result;
        }
        #endregion

        /// <summary>
        /// 线下积分作废回调
        /// </summary>
        /// <param name="param"></param>
        [HttpPost]
        [Route("Invalid/Inform/")]
        public async Task<APIResponse> BonusInvalidCallBack([FromBody] CRMBonusInvalidCallBackParam param)
        {
            if (param == null || string.IsNullOrEmpty(param.RefID))
                return ResponseBuilder.Create(ClientCode.ParamsError);

            if (!System.Enum.IsDefined(typeof(Mc.OpenPlatform.Enum.ScoreEvent), param.BonusAction))
            {
                return ResponseBuilder.Create(ClientCode.ParamsError, "该积分事件不存在");
            }

            var basicInfo = GetBasicInfo();

            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

            var result = new APIResponse();

            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.DiscardConsBonusMQAsync(new DiscardConsBonusMQRequest
            {
                MallID = basicInfo.MallID,
                BonusAction = (ClientUser.Enum.BonusAction)param.BonusAction,
                RefID = param.RefID,
                Desc = System.Web.HttpUtility.UrlDecode(param.Desc, Encoding.UTF8),
                CardRefID = param.CardRefID
            });

            if (response.Code != (int)ClientCode.Success)
            {
                result.Code = response.Code;
                result.Message = response.Message;

                return result;
            }

            result.Code = (int)ClientCode.Success;
            result.Message = "成功";

            return result;
        }
    }
}
