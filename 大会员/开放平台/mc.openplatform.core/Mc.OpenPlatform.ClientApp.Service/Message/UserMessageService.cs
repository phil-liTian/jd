using Mc.Mall.Code;
using Mc.Mall.Service.ContractModel;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Message;
using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.OpenPlatform.ClientApp.Service.Message
{
    /// <summary>
    /// 推送消息服务
    /// </summary>
    public class UserMessageService
    {
        private ThirdPartyShopCodeRepositoryAsync tpscRep => RepositoryContainer.Resolve<ThirdPartyShopCodeRepositoryAsync>();

        /// <summary>
        /// 积分变更 单日150000
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> ChangeScore(long mallID, ChangeScoreParam param)
        {
            if (mallID <= 0 || (string.IsNullOrEmpty(param.Mobile) && string.IsNullOrEmpty(param.MallCardNo)) || param.ChangeScore == 0)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            var mallCardResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                Mobile = param.Mobile,
                CardNO = param.MallCardNo,
                MallID = mallID,
                IsDynamicCode = false,
                IsNotSyncMemberInfo = true
            });
            if (mallCardResponse.Code != (int)ClientCode.Success || mallCardResponse.Data == null)
                return ResponseBuilder.Create(ClientCode.NotMember);

            //添加支付宝积分清零消息发送任务

            #region 添加支付宝积分清零消息发送任务

            try
            {
                if (param.ScoreEvent == ScoreEvent.BonusClear_Redu)
                {
                    await Mc.ClientUser.Service.Client.APIClient.GetInstance.AddBonusClearSendMeassgeTaskAsync(new ClientUser.Service.ContractModel.AddAliPayBonusClearSendMeassgeTaskRequest
                    {
                        GroupID = 0,
                        MallID = mallID,
                        UID = mallCardResponse.Data.UID,
                        UserRefId = param.MallCardNo,
                        Mobile = param.Mobile,
                        CardNo = mallCardResponse.Data.CardNo,
                        CurrentBonus = param.CurScore,
                        ChangeBonus = param.ChangeScore,
                        ChangeTime = param.ChangeTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        BonusEvent = param.ScoreEvent.GetValue(),
                        SendTime = param.SendTime,
                        Remark = HttpUtility.UrlDecode(param.ChangeRemark, Encoding.UTF8)
                    });
                }

            }
            catch
            { }

            #endregion

            #region 消息中心推送2.0
            try
            {
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                parameters.Add("curScore", param.CurScore.ToString());
                parameters.Add("changeScore", param.ChangeScore.ToString());
                parameters.Add("changeTime", param.ChangeTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                parameters.Add("scoreType", param.ScoreEvent.GetDesc());
                parameters.Add("changeRemark", HttpUtility.UrlDecode(param.ChangeRemark, Encoding.UTF8));
                MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                {
                    Module = "point",
                    Event = "pointchange",
                    MallId = mallID,
                    Parameters = parameters,
                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallCardResponse.Data.UID }
                };
                //消息发送时间处理
                if (param.SendTime.HasValue && param.SendTime.Value.AddMinutes(1) > DateTime.Now)
                {
                    msgRequest.ExtConfig = new MessageCenter2.Client.Std.contract.ExtConfig() { SendTime = param.SendTime.Value };
                }
                Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(msgRequest);
            }
            catch (Exception ex)
            {

            }
            #endregion

            var result = ResponseBuilder.Create(ClientCode.Success);
            return result;
        }


        /// <summary>
        /// 消费积分变更 单日900
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> ConsumeChangeScore(CheckAPIAuthority basicInfo, ConsumeChangeScoreParam param)
        {
            if (basicInfo.MallID <= 0 || (string.IsNullOrEmpty(param.Mobile) && string.IsNullOrEmpty(param.MallCardNo)) ||
                param.Amount <= 0 || param.TradeTime == null || param.ChangeScore == 0)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            if (!param.McShopID.HasValue && string.IsNullOrEmpty(param.CrmShopID) && string.IsNullOrEmpty(param.DevShopID))
                return ResponseBuilder.Create(ClientCode.ParamsError);

            //Shop
            long shopId = 0;
            string shopName = string.Empty;

            //Only DevShopID has value
            if (!string.IsNullOrEmpty(param.DevShopID) && string.IsNullOrEmpty(param.CrmShopID) && !param.McShopID.HasValue)
            {
                var tpsc = await tpscRep.Get(basicInfo.MallID, basicInfo.DevID, param.DevShopID);
                if (tpsc != null)
                {
                    shopId = tpsc.ShopID;
                }
            }
            //Only McShopID has value
            if (shopId > 0 || (param.McShopID.HasValue && string.IsNullOrEmpty(param.CrmShopID) && string.IsNullOrEmpty(param.DevShopID)))
            {
                var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mc.Mall.Service.ContractModel.GetShopInfoRequest { MallID = basicInfo.MallID, ShopID = param.McShopID.Value });
                if (shopRes.Code == (int)ClientCode.Success && shopRes.Data != null && shopRes.Data.Status == ShopStatus.Normal)
                {
                    shopId = shopRes.Data.ShopID;
                    shopName = shopRes.Data.ShopName;
                }
            }
            //Only CrmShopID has value
            if (!string.IsNullOrEmpty(param.CrmShopID) && string.IsNullOrEmpty(param.DevShopID) && !param.McShopID.HasValue)
            {
                var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mc.Mall.Service.ContractModel.GetShopInfoRequest { MallID = basicInfo.MallID, ShopID = 0, ShopCode = param.CrmShopID });
                if (shopRes.Code == (int)ClientCode.Success && shopRes.Data != null && shopRes.Data.Status == ShopStatus.Normal)
                {
                    shopId = shopRes.Data.ShopID;
                    shopName = shopRes.Data.ShopName;
                }
            }

            if (shopId <= 0 || string.IsNullOrEmpty(shopName))
            {
                return new APIResponse { Code = (int)ClientCode.ParamsError, Message = "未找到相关商家" };
            }

            //会员卡
            var mallCardResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                Mobile = param.Mobile,
                CardNO = param.MallCardNo,
                MallID = basicInfo.MallID
            });

            if (mallCardResponse.Code != (int)ClientCode.Success || mallCardResponse.Data == null)
                return ResponseBuilder.Create(ClientCode.NotMember);

            #region 消息中心推送2.0
            try
            {
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                parameters.Add("money", param.Amount.ToString());
                parameters.Add("ShopName", shopName);
                parameters.Add("changeTime", param.TradeTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                parameters.Add("curScore", param.CurScore.ToString());
                parameters.Add("changeScore", param.ChangeScore.ToString());
                parameters.Add("changeRemark", HttpUtility.UrlDecode(param.ChangeRemark, Encoding.UTF8));
                parameters.Add("tradeTime", (param.TradeTime.ToString("yyyy年MM月dd日 HH:mm:ss")));
                MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                {
                    Module = "point",
                    Event = "pointchange_consume",
                    MallId = basicInfo.MallID,
                    Parameters = parameters,
                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallCardResponse.Data.UID }
                };

                Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(msgRequest);
            }
            catch (Exception ex)
            {

            }
            #endregion
            var result = ResponseBuilder.Create(ClientCode.Success);
            return result;
        }

        /// <summary>
        /// 积分过期提醒 单日300000
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> ExpireScore(long mallID, ExpireScoreParam param)
        {
            var result = new APIResponse();

            if (mallID <= 0 || (string.IsNullOrEmpty(param.Mobile) && string.IsNullOrEmpty(param.MallCardNo)))
                return ResponseBuilder.Create(ClientCode.ParamsError);

            var mallCardResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                Mobile = param.Mobile,
                CardNO = param.MallCardNo,
                MallID = mallID,
                IsDynamicCode = false,
                IsNotSyncMemberInfo = true
            });
            if (mallCardResponse.Code != (int)ClientCode.Success || mallCardResponse.Data == null)
                return ResponseBuilder.Create(ClientCode.NotMember);

            #region 消息中心推送2.0
            try
            {
                //消息推送参数
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                parameters.Add("ExpirePoint", param.CurExpireScore.ToString());
                parameters.Add("ExpirePointTotal", param.TotalExpireScore.ToString());
                parameters.Add("ExpireTime", param.ExpireTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                parameters.Add("curScore", mallCardResponse.Data.Bonus.ToString());
                MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                {
                    Module = "point",
                    Event = "PointExpireRemind",
                    MallId = mallID,
                    Parameters = parameters,
                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallCardResponse.Data.UID }
                };
                //消息发送时间处理
                if (param.SendTime.HasValue && param.SendTime.Value.AddMinutes(1) > DateTime.Now)
                {
                    msgRequest.ExtConfig = new MessageCenter2.Client.Std.contract.ExtConfig() { SendTime = param.SendTime.Value };
                }
                Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(msgRequest);
            }
            catch (Exception ex)
            {

            }
            #endregion

            result = ResponseBuilder.Create(ClientCode.Success);
            return result;
        }
    }
}
