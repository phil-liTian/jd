using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.FXDC;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.MQBusiness
{
    /// <summary>
    /// 
    /// </summary>
    public class ParkOrderService
    {

        #region 复星集团
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> ParkOrder_FXGroup(MQPayParkFeeMsgModel request)
        {
            try
            {
                var config = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest { MallID = request.MallID, ConfigKey = "FxGroup_DataSync_Config" });
                if (config == null || config.Data == null)
                {
                    return new MQNoResultResponse() { Code = 0, Message = "FxGroup_DataSync_Config：参数未配置" };
                }
                var syncParam = config.Data.ConfigValue.ToJsonObject<FxDataSyncParam>();
                if (syncParam == null)
                {
                    return new MQNoResultResponse() { Code = 0, Message = "FxGroup_DataSync_Config：参数未配置" };
                }
                if (!syncParam.IsEnable)
                {
                    return new MQNoResultResponse() { Code = 0, Message = "数据同步未启用" };
                }
                var mallCard = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new MallCardGetRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UID
                });
                if (mallCard.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = mallCard.Code,
                        Message = mallCard.Message
                    };
                }
                var userInfo = await CommonService.GetInstance.GetUserinfo(new UserGetRequest()
                {
                    MallID = request.MallID,
                    UID = request.UID
                });
                if (userInfo.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = userInfo.Code,
                        Message = userInfo.Message
                    };
                }
                var json = new
                {
                    customNo = mallCard.Data.CardNo,
                    industryCode = syncParam.IndustryCode,
                    transTime = request.Time.DateTimeToString(),
                    orderNo = request.OrderTradeNo.ToString(),
                    amount = request.OrderPrice,
                    amountReal = request.OrderPrice,
                }.ToJson();
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "Fx_ExternalTran_Register",
                    Args = new List<string>() { json }
                });
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 0, Message = ex.Message };
            }
        }
        #endregion

        #region MyRegion
        /// <summary>
        /// 卓悦汇 车场订单同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> ParkOrder_ZhuoYueGroup(MQPayParkFeeMsgModel request)
        {
            try
            {
                var mallCard = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UID
                });
                string cardCode = "";
                if (mallCard.Code == 1)
                {
                    var cardConfig = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
                    {
                        MallID = request.MallID
                    });
                    if (cardConfig.Code == 1)
                    {
                        if (mallCard.Data.CardTypeID.HasValue)
                        {
                            cardCode = cardConfig.Data.FirstOrDefault(s => s.ID == mallCard.Data.CardTypeID.Value)?.Code;
                        }
                        else
                        {
                            cardCode = cardConfig.Data.FirstOrDefault(s => s.CardLevel == mallCard.Data.CardLevel)?.Code;
                        }
                    }
                }

                var json = new
                {
                    mallID = request.MallID,
                    userID = request.UID,
                    parkName = request.ParkName,
                    carNo = request.PlateNo,
                    paidAmount = request.OrderPrice,
                    totalDiscount = request.FreeAmount,
                    payType = request.Action,
                    payTime = request.Time,
                    mobile = mallCard?.Data?.Mobile,
                    project = mallCard?.Data?.MallID,
                    couponTypeID = "5",
                    cardTypeID = cardCode,
                    inTime = request.InTime,
                    parkingMinutes = request.ParkingMinutes,
                    parkingTotalFee = request.OrderPrice + request.FreeAmount
                };
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "ParkOrder",
                    Args = new List<string>() { json.ToJson() }
                });
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 0, Message = ex.Message };
            }
        }
        #endregion

    }
}
