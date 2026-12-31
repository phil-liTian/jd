using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.MQBusiness
{
    /// <summary>
    /// 券发放
    /// </summary>
    public class CouponSendNotifyService
    {
        #region 卓越集团

        /// <summary>
        /// 卓越集团--券发放
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> CouponSendNotify_ZhuoYueGroup(MQCouponSendNotifyModel request)
        {
            try
            {
                var mallCard = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UserID
                });
                if (mallCard.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = mallCard.Code,
                        Message = mallCard.Message
                    };
                }
                var jsonData = new
                {
                    mallID = request.MallID,
                    userID = request.UserID,
                    cardNo = mallCard.Data.CardNo,
                    mobile = mallCard.Data.Mobile,
                    cardVoucherID = request.CardVoucherRuleID,
                    cardVoucherType = request.Type.GetValue(),
                    cardVouchesendTimerName = request.Name,
                    sendTime = request.SendTime.DateTimeToString(),
                    sendVouchersChannel = request.ChannelEnumValue.GetValue(),
                    voucherState = Mc.CouponCenter.Enum.UseCouponState.Normal.GetValue(),
                    effectiveDays = request.OverdueTime.DateTimeToString()
                }.ToJson();
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "CouponSend",
                    Args = new List<string>() { jsonData }
                });
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 500, Message = ex.Message };
            }
        }
        #endregion

    }
}
