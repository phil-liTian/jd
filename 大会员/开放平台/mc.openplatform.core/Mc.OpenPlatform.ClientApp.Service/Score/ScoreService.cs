using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.ContractModel.LocalCRM;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Score.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Score.Param;
using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.Score
{
    public class ScoreService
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
        /// 积分变更据通知 单日4747
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> ChangeInform(CheckAPIAuthority basicInfo, long shopId, ScoreChangeInformParam param)
        {
            var result = new APIResponse();

            //var app = await appRepAsync.GetByAppID(basicInfo.AppID);

            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateCRMConsumeBonusAsync(new UpdateCRMConsumeBonusResquest
            {
                MallID = basicInfo.MallID,
                TradeNo = param.TransID,
                CardID = param.ThirdPartyCardID,
                BonusAction = (ClientUser.Enum.BonusAction)param.ScoreEvent,
                Amount = param.TradeAmount,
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
                PayType = param.PayType.HasValue ? param.PayType.Value : 0,
                BusinessSourceID = 1,
                BusinessSourceData = basicInfo.AppID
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

        /// <summary>
        /// 查询会员即将清零积分 单日1476
        /// </summary>
        /// <param name="basicInfo"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetUserExpiredBounsModel>> GetUserExpiredBouns(CheckAPIAuthority basicInfo, long userID, GetUserExpiredBounsParam param)
        {
            var result = new APIResponse<GetUserExpiredBounsModel>();

            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserExpiredBounsAsync(new UserExpiredBounsRequest
            {
                MallID = basicInfo.MallID,
                UserID = userID
            });

            if (response.Code != (int)ClientCode.Success)
            {
                result.Code = response.Code;
                result.Message = response.Message;

                return result;
            }
            result.Data = new GetUserExpiredBounsModel()
            {
                Bonus = response.Data.Bonus,
                ClearTime = response.Data.ClearTime
            };

            result.Code = (int)ClientCode.Success;
            result.Message = "成功";

            return result;
        }

        /// <summary>
        /// 积分超上限事件通知 单日6396
        /// </summary>
        /// <param name="basicInfo"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> UploadBonusLimitMQ(CheckAPIAuthority basicInfo, UploadBonusLimitMQParam param)
        {
            var result = new APIResponse();

            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.SendBonusLimitMQAsync(new ClientUser.Service.ContractModel.LocalCRM.SendBonusLimitMQRequest
            {
                MallID = basicInfo.MallID,
                RefID = param.RefID,
                ShopCode = param.ShopCode,
                Value = param.Value,
                RuleValue = param.RuleValue,
                BonusAction = param.BonusAction,
                CurBonusAction = param.CurBonusAction,
                BonusLimitSceneType = param.BonusLimitSceneType,
                BonusLimitObjType = param.BonusLimitObjType,
                BonusLimitActionType = param.BonusLimitActionType,
                BonusLimitTimeType = param.BonusLimitTimeType,
                Desc = System.Web.HttpUtility.UrlDecode(param.Desc, Encoding.UTF8),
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

        /// <summary>
        /// CRM积分变更事件 单日125万
        /// </summary>
        /// <param name="basicInfo"></param>
        /// <param name="userID"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> ModifyVipBonusMQ(CheckAPIAuthority basicInfo, ModifyVipBonusMQParam param)
        {
            var result = new APIResponse();

            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusMQAsync(new ClientUser.Service.ContractModel.LocalCRM.ModifyVipBonusMQRequest
            {
                MallID = basicInfo.MallID,
                CardRefID = param.CardRefID,
                GetBonus = param.GetBonus.Value,
                AfterBonus = param.AfterBonus.Value,
                BonusAction = (ClientUser.Enum.BonusAction)param.BonusAction,
                RefID = param.RefID,
                CreateTime = param.CreateTime.Value,
                //BusinessSourceID = 1,
                //BusinessSourceData = basicInfo.AppID,
                //2021-11-09修改
                BusinessSourceID = param.BusinessSourceID,
                BusinessSourceData = System.Web.HttpUtility.UrlDecode(param.BusinessSourceData),
                Desc = System.Web.HttpUtility.UrlDecode(param.Desc, Encoding.UTF8),
                CardTypeID = param.CardTypeID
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

        /// <summary>
        /// CRM积分处理结果 单日4600
        /// </summary>
        /// <param name="basicInfo"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> CRMBonusVerifyInform(CheckAPIAuthority basicInfo, BonusVerifyInformParam param)
        {
            var result = new APIResponse();

            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CRMBonusVerifyCallBackAsync(new CRMBonusVerifyCallBackRequest
            {
                MallID = basicInfo.MallID,
                BonusAction = (ClientUser.Enum.BonusAction)param.BonusAction,
                RefID = param.RefID,
                Desc = System.Web.HttpUtility.UrlDecode(param.Desc, Encoding.UTF8),
                Bonus = param.Bonus.Value,
                BonusVerifyStatus = (ClientUser.Enum.BonusVerifyStatus)param.BonusVerifyStatus,
                BonusVerifyTime = param.BonusVerifyTime.Value,
                CurrentBonus = param.CurrentBonus.Value                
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

        /// <summary>
        /// 线下积分作废回调 一年无访问
        /// </summary>
        /// <param name="basicInfo"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> CRMBonusInvalidCallBack(CheckAPIAuthority basicInfo, CRMBonusInvalidCallBackParam param)
        {
            var result = new APIResponse();

            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CRMBonusInvalidCallBackAsync(new CRMBonusInvalidCallBackRequest
            {
                MallID = basicInfo.MallID,
                BonusAction = (ClientUser.Enum.BonusAction)param.BonusAction,
                RefID = param.RefID,
                Desc = System.Web.HttpUtility.UrlDecode(param.Desc, Encoding.UTF8),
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
