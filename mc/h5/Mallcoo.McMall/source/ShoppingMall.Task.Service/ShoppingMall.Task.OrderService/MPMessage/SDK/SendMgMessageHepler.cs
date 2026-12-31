using ShoppingMall.Entity.Other;
using ShoppingMall.Entity.Task;
using ShoppingMall.Task.OrderService.MPMessage.SDK.request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.MPMessage.SDK
{
    public static class SendMgMessageHepler
    {
        /// <summary>
        /// 猫管家推送消息
        /// </summary>
        /// <param name="task"></param>
        /// <param name="userIds"></param>
        public static string SendMgMessage(MgMessageRequest request) {

          var res=  Mc.MP.Message.Service.Client.MsgService.Instance.SendTemplateMsg(new Mc.MP.Message.Service.Protocol.SendTemplateMsgRequest
            {
                JsonStr = request.JsonStr,
                TemplateMsgType = request.TemplateMsgType ,
                UserIds = request.UserIds
          });
            return Newtonsoft.Json.JsonConvert.SerializeObject(res);
        }


        /// <summary>
        /// 获取商户下得所有账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <param name="shopBaseConfig"></param>
        /// <returns></returns>
        public static List<long> GetUserIds (ShopBaseConfig shopBaseConfig)
        {
            if (shopBaseConfig.MgMessageType == Enum.other.MgMessageType.Part)
            {
                return shopBaseConfig.UserIds?.ToList() ?? new List<long>();
            }
            else
            {
                var request = new Mc.MPUserIdentity.ContractModel.GetUserListByMIDParam()
                {
                    MallID = shopBaseConfig.MallID,
                    ShopID = shopBaseConfig.ShopID,
                    PageIndex = 1,
                    PageSize = 9999,
                    Status = 1
                };
                var response = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetUserListByMID(request);
                if (response.Code == Mc.MPUserIdentity.Code.CodeEnum.Success && response.Data.DataList != null)
                {
                    return response.Data.DataList?.Select(o => o.ID).ToList() ?? new List<long>();
                }
                return new List<long>();
            }
        }
    }
}
