using Mc.ClientUser.Service.ContractModel;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.Score.Param;
using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.Score
{
    public class ScoreServiceV2
    {
        #region 初始化

        /// <summary>
        /// 应用--异步仓储
        /// </summary>
        private AppRepositoryAsync appRepAsync
        {
            get { return RepositoryContainer.Resolve<AppRepositoryAsync>(); }
        }
        #endregion

        /// <summary>
        /// 积分变更据通知 单日80万次
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> ChangeInform(CheckAPIAuthority basicInfo, long shopId, ScoreChangeInformParam param)
        {
            var result = new APIResponse();

            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateCRMConsumeBonusV2Async(new UpdateCRMConsumeBonusResquestV2
            {
                MallID = basicInfo.MallID,
                TradeNo = param.TransID,
                CardID = param.ThirdPartyCardID,
                BonusAction = (ClientUser.Enum.BonusAction)param.ScoreEvent,
                PayAmount = param.PayAmount,
                TradeTime = param.TradeTime,
                ShopID = shopId,
                ShopCode = param.CrmShopID,
                ConsumeTradeNo = param.TradeSerialNo,
                DeviceNO = param.PosID,
                ReturnTime = param.ReturnTime,
                ReturnAmount = param.ReturnAmount,
                Bonus = param.Score,
                AppChannelID = basicInfo.AppID,
                AppChannelName = basicInfo.AppName,
                TotalAmount = param.TotalAmount,//
                PromotionAmount = param.PromotionAmount,
                ConsumePromotionList = param.ConsumePromotionList,
                ConsumePayList = param.ConsumePayList,
                BusinessSourceID = 1,
                BusinessSourceData = basicInfo.AppID,
                BonusChannel = param.BonusChannel,
                Mobile = param.Mobile,
                Remark=param.Remark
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
