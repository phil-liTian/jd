using Mc.Custom.ClientApp.Service.ContractModel.PayCenter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class CBJTService
    {

        #region 消息订阅处理
        /// <summary>
        /// 消息订阅 - 商圈积分通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQOfflineConsumeNotify(MQOfflineConsumeNotifyModel model)
        {
            if (model.PlatformType!=1&& model.PlatformType != 2) {
                return new ContractModel.MQ.MQNoResultResponse()
                {
                    Code=1,
                    Message="非支付宝和微信商圈积分"
                };
            }
            #region 获取用户信息
            var userRes =await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID=model.MallId,
                UID=model.UserId
            });
            if (userRes.Code!=1) {

                return new ContractModel.MQ.MQNoResultResponse()
                {
                    Code= userRes.Code,
                    Message=userRes.Message

                };
            }
            #endregion

            #region  传第三方接口
            var param = new Dictionary<string, string>()
                    {
                        { "payType", model.PlatformType==1?"ALIPAY":"WEIXIN"},
                        { "mallStoreId",model.ShopId.ToString()},
                        { "phone",userRes.Data.Mobile},
                        { "isRefunded",model.TradeType==1?"0":"1"},
                        { "mallId",model.MallId.ToString()},
                        { "wxPublicAppId",model.ChannelMallId.ToString()},
                        { "wxPublicOpenId",model.ChannelUserId}
                    };
            if (model.TradeType == 1)
            { //支付
                param.Add("tradeNo", model.TradeNo);
                param.Add("totalAmount", model.Amount.ToString());
                param.Add("gmtPayment", model.TradeTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "");
            } else if (model.TradeType == 2) {
                param.Add("tradeNo", model.RefundTradeNo);
                param.Add("originTradeNo", model.TradeNo);
                param.Add("totalAmount", model.RefundAmount.ToString());
                param.Add("gmtPayment", model.RefundTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "");
            }
            var thirdRes =await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = model.MallId == 10276 ? 11041 : model.MallId,
                Method = "GooagooBusinessCircleQuickPay",
                Args = new List<string> { Newtonsoft.Json.JsonConvert.SerializeObject(param) }
            });
            return new ContractModel.MQ.MQNoResultResponse()
            {
                Code= thirdRes.Code,
                Message=thirdRes.Message
            };
            #endregion 
        }
        #endregion
    }
}
