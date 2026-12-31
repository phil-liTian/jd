using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.ContractModel.LocalCRM;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Score.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Score.Param;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User;
using Mc.OpenPlatform.ClientApp.Service;
using Mc.OpenPlatform.ClientApp.Service.Score;
using Mc.OpenPlatform.ClientApp.Service.Shop;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Score.Controllers.V1
{
    /// <summary>
    /// 积分
    /// </summary>
    [Route("Score/v1")]
    public class ScoresController : BaseController
    {
        #region 实例化
        /// <summary>
        /// 积分服务
        /// </summary>
        private static ScoreService scoreService = new ScoreService();
        /// <summary>
        /// 商户服务
        /// </summary>
        private static ShopService shopService = new ShopService();
        /// <summary>
        /// 用户服务
        /// </summary>
        private static UserService userService = new UserService();
        #endregion

        #region 积分变更通知(CRM调用)

        /// <summary>
        /// 积分变更通知
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Change/Inform/")]
        public async Task<APIResponse> ChangeInform([FromBody] ScoreChangeInformParam param)
        {
            if (param == null)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            if (string.IsNullOrWhiteSpace(param.TransID) || string.IsNullOrWhiteSpace(param.ThirdPartyCardID) || param.TradeAmount <= 0 ||
                string.IsNullOrWhiteSpace(param.CrmShopID))// || param.Score == 0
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

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

            var sid = await shopService.GetShopID(basicInfo.MallID, null, param.CrmShopID, string.Empty, basicInfo.DevID);

            var result = await scoreService.ChangeInform(basicInfo, sid, param);

            return result;
        }
        #endregion

        /// <summary>
        /// 查询会员即将清零积分
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/UserExpiredBouns/")]
        public async Task<APIResponse<GetUserExpiredBounsModel>> GetUserExpiredBouns([FromBody] GetUserExpiredBounsParam param)
        {
            if (param == null || (string.IsNullOrEmpty(param.Mobile) && string.IsNullOrEmpty(param.MallCardNo)))
                return ResponseBuilder.Create<GetUserExpiredBounsModel>(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<GetUserExpiredBounsModel>(ClientCode.BasicInfoIsNull);

            UserBatchCModel user = null;
            if (!string.IsNullOrEmpty(param.Mobile))
            {
                user = await userService.GetUser(basicInfo.MallID, 2, param.Mobile);
            }
            else if (!string.IsNullOrEmpty(param.MallCardNo))
            {
                user = await userService.GetUser(basicInfo.MallID, 3, param.MallCardNo);
            }
            else
            {
                return ResponseBuilder.Create<GetUserExpiredBounsModel>(ClientCode.ParamsError);
            }

            if (user == null)
                return ResponseBuilder.Create<GetUserExpiredBounsModel>(ClientCode.UserIsNull);

            var result = await scoreService.GetUserExpiredBouns(basicInfo, user.UserID, param);

            return result;
        }

        /// <summary>
        /// 积分超上限事件通知
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("OverLimit/Inform/")]
        public async Task<APIResponse> UploadBonusLimitMQ([FromBody] UploadBonusLimitMQParam param)
        {
            if (param == null || string.IsNullOrEmpty(param.RefID))
                return ResponseBuilder.Create(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

            var result = await scoreService.UploadBonusLimitMQ(basicInfo, param);

            return result;
        }

        /// <summary>
        /// CRM积分变更事件
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("VipBonus/Change/")]
        public async Task<APIResponse> ModifyVipBonusMQ([FromBody] ModifyVipBonusMQParam param)
        {
            if (param == null || string.IsNullOrEmpty(param.RefID) || !param.GetBonus.HasValue || !param.AfterBonus.HasValue || !param.CreateTime.HasValue || string.IsNullOrEmpty(param.CardRefID))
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

        /// <summary>
        /// CRM积分处理结果通知（第三方CRM专用）
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Verify/Inform/")]
        public async Task<APIResponse> BonusVerifyInform([FromBody] BonusVerifyInformParam param)
        {
            if (param == null || string.IsNullOrEmpty(param.RefID) || !param.Bonus.HasValue || !param.CurrentBonus.HasValue || !param.BonusVerifyTime.HasValue)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            if (!System.Enum.IsDefined(typeof(Mc.OpenPlatform.Enum.ScoreEvent), param.BonusAction))
            {
                return ResponseBuilder.Create(ClientCode.ParamsError, "该积分事件不存在");
            }

            var basicInfo = GetBasicInfo();

            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

            var result = await scoreService.CRMBonusVerifyInform(basicInfo, param);

            return result;
        }


        /// <summary>
        /// CRM积分审核事件（猫酷CRM专用）
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Bonus/Audit/")]
        public async Task<APIResponse> BonusAudit([FromBody] BonusVerifyInformParam param)
        {
            if (param == null || string.IsNullOrEmpty(param.RefID) || !param.Bonus.HasValue || !param.CurrentBonus.HasValue || !param.BonusVerifyTime.HasValue)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            if (!System.Enum.IsDefined(typeof(Mc.OpenPlatform.Enum.ScoreEvent), param.BonusAction))
            {
                return ResponseBuilder.Create(ClientCode.ParamsError, "该积分事件不存在");
            }

            var basicInfo = GetBasicInfo();

            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.BonusVerifyMQAsync(new BonusVerifyMQRequest
            {
                MallID = basicInfo.MallID,
                BonusAction = (ClientUser.Enum.BonusAction)param.BonusAction,
                RefID = param.RefID,
                Desc = System.Web.HttpUtility.UrlDecode(param.Desc, Encoding.UTF8),
                Bonus = param.Bonus.Value,
                BonusVerifyStatus = (ClientUser.Enum.BonusVerifyStatus)param.BonusVerifyStatus,
                BonusVerifyTime = param.BonusVerifyTime.Value,
                CurrentBonus = param.CurrentBonus.Value,
                AsyncStatus = (ClientUser.Enum.BonusAsyncStatus)param.AsyncStatus
            });

            var result = new APIResponse();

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
        /// 线下积分作废回调
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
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

            var result = await scoreService.CRMBonusInvalidCallBack(basicInfo, param);

            return result;
        }

        #region 消费积分事件
        [HttpPost]
        [Route("ConsumeBonus")]
        public async Task<APIResponse> ConsumeBonus([FromBody] ConsumeBonusParam param)
        {
            var result = new APIResponse();
            try
            {
                if (string.IsNullOrWhiteSpace(param.CardRefID) || string.IsNullOrWhiteSpace(param.RefID))
                {
                    return ResponseBuilder.Create(ClientCode.ParamsError);
                }


                //获取基础信息
                var basicInfo = GetBasicInfo();
                if (basicInfo == null)
                {
                    return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);
                };
                if (param.MBonusActivityRuleInfoList?.Count > 0)
                {
                    param.MBonusActivityRuleInfoList.ForEach(t =>
                    {
                        t.RuleName = System.Web.HttpUtility.UrlDecode(t.RuleName);
                    });
                }
                var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ConsumeBonusMQAsync(new ConsumeBonusMQRequest
                {
                    CardRefID = param.CardRefID,
                    RefID = param.RefID,
                    Mobile = param.Mobile,
                    MallID = basicInfo.MallID,
                    Bonus = param.Bonus,
                    CurrentBonus = param.CurrentBonus,
                    ShopID = param.ShopID,
                    Amount = param.Amount,
                    TradeNo = param.TradeNo,
                    TradeSerialNo = param.TradeSerialNo,
                    DeviceID = param.DeviceID,
                    TradeTime = param.TradeTime,
                    TradeID = param.TradeID,
                    ConsBonusOrigin = param.ConsBonusOrigin,
                    AppChannelID = param.AppChannelID,
                    AppChannelName = System.Web.HttpUtility.UrlDecode(param.AppChannelName),
                    Desc = System.Web.HttpUtility.UrlDecode(param.Remark),
                    BusinessSourceID = param.BusinessSourceID,
                    BusinessSourceData = System.Web.HttpUtility.UrlDecode(param.BusinessSourceData),
                    BasicConsumeBonus = param.BasicConsumeBonus.HasValue ? param.BasicConsumeBonus.Value : 0,
                    CardTypeID = param.CardTypeID,
                    ConsumePhotoList = param.ConsumePhotoList,
                    CreateTime = param.CreateTime,
                    MBonusActivityRuleInfoList = param.MBonusActivityRuleInfoList
                });

                if (response.Code != (int)ClientCode.Success)
                {
                    result.Code = response.Code;
                    result.Message = response.Message;
                    return result;
                }

                return ResponseBuilder.Create(ClientCode.Success);
            }
            catch (Exception)
            {
                return ResponseBuilder.Create(ClientCode.Error);
            }
        }
        #endregion
    }
}
