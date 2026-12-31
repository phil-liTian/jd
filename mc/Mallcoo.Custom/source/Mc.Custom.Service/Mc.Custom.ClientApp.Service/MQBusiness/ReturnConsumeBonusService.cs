using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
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
    public class ReturnConsumeBonusService
    {

        #region 卓越集团
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> ReturnConsumeBonus_ZhuoYueGroup(MQReturnConsumeBonusRequest request)
        {
            try
            {
                var jsonData = new
                {
                    shopID = request.Data.ShopID.Value,
                    shopName = request.Data.ShopName,
                    userID = request.Data.UID,
                    cardNo = request.Data.CardNo,
                    mobile = request.Data.Mobile,
                    transID = request.Data.TradeID,
                    amount = request.Data.ConsumeAmount,
                    tradeTime = request.Data.TradeTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                    tradeSerialNo = request.Data.TradeSerialNo,
                    mallId = request.Data.MallID,
                    returnedOrderNo = request.Data.ReturnSerialNo,
                    returnedAmount = request.Data.ReturnAmount,
                    returnedTime = request.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    subtractScore = request.Data.ComsumeBonus,
                    actualSubtractScore = request.Data.RealBonus
                }.ToJson();
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "ReturnPoint",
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

        #region 恒泰集团

        /// <summary>
        /// 恒泰集团退货退积分同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> ReturnConsumeBonus_HengTaiGroup(MQReturnConsumeBonusRequest request)
        {
            try
            {
                MQNoResultResponse response = new MQNoResultResponse();
                var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UID
                });
                if (mallCard.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = mallCard.Code,
                        Message = mallCard.Message
                    };
                }
                string refid = mallCard.Data.CardNo;
                var result = await MallCardHelper.MallCardOutSideHelper.ReturnConsumeAsync(new MVip.Contract.Param.ReturnConsumeParam()
                {
                    MallID = request.Data.MallID,
                    QueryMode = new MVip.Contract.Param.QueryMode()
                    {
                        CardNo = refid,
                        Mobile = mallCard.Data.Mobile
                    },
                    ReturnAmount = request.Data.ReturnAmount,
                    Amount = request.Data.ConsumeAmount,
                    CurrentReturnID = request.Data.CurrentReturnID,
                    SerialNo = SerialNo(request.Data.UID, request.Data.CreateTime.ToTimestamp()),
                    TranslateTime = request.Data.TradeTime.Value,
                    ShopID = request.Data.ShopID.Value,
                    ReturnSerialNo = request.Data.ReturnSerialNo,
                    ShopCode = request.Data.ShopCode
                });
                await MallCardHelper.MallCardOutSideHelper.ModifyUserBonusAsync(new MVip.Contract.Param.ModifyBonusParam()
                {
                    MallID = request.Data.MallID,
                    Query = refid,
                    QueryType = MVip.Code.Enum.QueryType.CardNo,
                    QueryMode = new MVip.Contract.Param.QueryMode()
                    {
                        CardNo = refid,
                        Mobile = mallCard.Data.Mobile
                    },
                    Bonus = -request.Data.RealBonus,
                    Reason = "退货退积分"
                });
                response.Code = result.Code;
                response.Message = result.Message;
                return response;
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse()
                {
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        private static string SerialNo(long userId, string timeStamp)
        {
            string serialNo = $"{userId}{timeStamp}";
            if (serialNo.Length <= 20)
            {
                return serialNo;
            }
            else
            {
                return serialNo.Substring(0, 20);
            }
        }
        #endregion

    }
}
