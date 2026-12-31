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
    public class GrouponOrderService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> GrouponOrderSync(GrouponOrderSyncRequest request)
        {
            switch (request.MallType)
            {
                case "ZYDataSync":
                    return await GrouponOrder_ZuoYue(request.Data);
                case "FXDataSync":
                    return await GrouponOrder_FXGroup(request.Data);
            }
            return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1 };
        }

        #region 复星集团
        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> GrouponOrder_FXGroup(GrouponOrderSyncModel model)
        {
            try
            {
                var config = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest { MallID = model.MallID, ConfigKey = "FxGroup_DataSync_Config" });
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
                    MallID = model.MallID,
                    UserID = model.UserId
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
                    MallID = model.MallID,
                    UID = model.UserId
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
                    transTime = model.PayTime.StringToDateTime().DateTimeToString("yyyy-MM-dd HH:mm:ss"),
                    orderNo = model.TuanId.ToString(),
                    amount = model.PayCash.ToDouble(),
                    amountReal = model.PayCash.ToDouble()
                }.ToJson();
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = model.MallID,
                    Method = "Fx_ExternalTran_Register",
                    Args = new List<string>() { json }
                });
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        #endregion

        #region 卓越集团

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> GrouponOrder_ZuoYue(GrouponOrderSyncModel model)
        {
            try
            {
                var mallCard = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = model.MallID,
                    UserID = model.UserId
                });
                if (mallCard.Code != 1)
                {
                    return new MQNoResultResponse() { Code = mallCard.Code, Message = mallCard.Message };
                }
                var jsonData = new
                {
                    userId = model.UserId,
                    tuanId = model.UserId,
                    tuanType = model.TuanType,
                    tuanName = model.TuanName,
                    payTime = model.PayTime,
                    buyCount = model.BuyCount,
                    totalPrice = model.TotalPrice,
                    payCash = model.PayCash,
                    scorePrice = model.ScorePrice,
                    usedScore = model.UsedScore,
                    userMobile = mallCard.Data.Mobile,
                }.ToJson();
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = model.MallID,
                    Method = "GrouponOrder",
                    Args = new List<string>() { jsonData }
                });
                return new MQNoResultResponse() { };
            }
            catch (Exception)
            {

                throw;
            }
        }
        #endregion

    }
}
