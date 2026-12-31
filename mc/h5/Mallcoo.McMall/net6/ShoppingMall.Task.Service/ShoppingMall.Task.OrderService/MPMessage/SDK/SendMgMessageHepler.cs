using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.ContractModel.Message.Mg;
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
        public static string SendMgMessage(MgMessageRequest request)
        {
            //将后台用户ID转换为openid
            List<string> userOpenIds = GetOpenIdsByUserIds(request.UserIds);

            Mc.MessageCenter2.Client.Std.contract.SendBatchMessageRequest sendReqeust = GetSendRequest(request, userOpenIds);

            var sendResponse = Mc.MessageCenter2.Client.Std.MessageService.Instance.SendBatchMessageSync(sendReqeust);
            return Newtonsoft.Json.JsonConvert.SerializeObject(sendResponse);
        }

        /// <summary>
        /// 获取发放入参
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userOpenIds"></param>
        /// <returns></returns>
        private static Mc.MessageCenter2.Client.Std.contract.SendBatchMessageRequest GetSendRequest(MgMessageRequest request, List<string> userOpenIds)
        {
            var sendReqeust = new Mc.MessageCenter2.Client.Std.contract.SendBatchMessageRequest()
            {
                //确认固定传10000
                MallId = 10000,
                Event = request.TemplateMsgType,
                Parameters = request.Parameters,
                Order = new Mc.MessageCenter2.Client.Std.contract.OrderCollection()
                {
                    TotalBatchCount = 1,
                    TotalUserCount = userOpenIds.Count,
                    //跟海青确认为：order 内部的businessId与batchId要唯一  你这个业务可以直接传入guid也行
                    BusinessId = Guid.NewGuid().ToString("N"),
                    BatchId = Guid.NewGuid().ToString("N")
                },
                UserAuthList = new List<Mc.MessageCenter2.Client.Std.contract.UserAuth>(userOpenIds.Count)
            };
            //用户ID赋值
            foreach (string openId in userOpenIds)
            {
                sendReqeust.UserAuthList.Add(new Mc.MessageCenter2.Client.Std.contract.UserAuth()
                {
                    Source = 1,
                    SourceUserId = openId,
                });
            }

            return sendReqeust;
        }

        /// <summary>
        /// 将订单消息体转换为字典
        /// </summary>
        /// <param name="orderMv"></param>
        /// <returns></returns>
        public static Dictionary<string, string> OrderMessageMvToDic(OrderMessageMv orderMv)
        {
            Dictionary<string, string> dic = new Dictionary<string, string>();
            dic.Add(nameof(orderMv.Title), orderMv.Title);
            dic.Add(nameof(orderMv.OrderId), orderMv.OrderId.ToString());
            dic.Add(nameof(orderMv.OrderNo), orderMv.OrderNo);
            dic.Add(nameof(orderMv.ProductName), orderMv.ProductName);
            dic.Add(nameof(orderMv.OrderAmount), orderMv.OrderAmount);
            dic.Add(nameof(orderMv.PayStatus), orderMv.PayStatus);
            dic.Add(nameof(orderMv.PayTime), orderMv.PayTime);
            dic.Add(nameof(orderMv.Remark), orderMv.Remark);
            return dic;
        }

        /// <summary>
        /// 将退单消息转换为字典
        /// </summary>
        /// <param name="returnMv"></param>
        /// <returns></returns>
        public static Dictionary<string, string> ReturnOrderMessageMvToDic(ReturnOrderMessageMv returnMv)
        {
            Dictionary<string, string> dic = new Dictionary<string, string>();
            dic.Add(nameof(returnMv.Title), returnMv.Title);
            dic.Add(nameof(returnMv.AftersaleType), returnMv.AftersaleType);
            dic.Add(nameof(returnMv.ProductName), returnMv.ProductName);
            dic.Add(nameof(returnMv.OrderNo), returnMv.OrderNo);
            dic.Add(nameof(returnMv.orderId), returnMv.orderId.ToString());
            dic.Add(nameof(returnMv.ReturnOrderId), returnMv.ReturnOrderId.ToString());
            dic.Add(nameof(returnMv.ApplyTime), returnMv.ApplyTime);
            dic.Add(nameof(returnMv.Remark), returnMv.Remark);
            return dic;
        }


        /// <summary>
        /// 获取商户下得所有账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <param name="shopBaseConfig"></param>
        /// <returns></returns>
        public static List<long> GetUserIds(ShopBaseConfig shopBaseConfig)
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


        /// <summary>
        /// 获取一批指定的后台用户对应的微信openID
        /// </summary>
        /// <param name="userIds">后台用户ID集合</param>
        /// <returns></returns>
        public static List<string> GetOpenIdsByUserIds(List<long> userIds)
        {
            List<string> userOpenIds = new List<string>(userIds.Count);
            foreach (long userId in userIds)
            {
                CMSUserSModel cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(userId);
                if (cmsUser != null && !string.IsNullOrWhiteSpace(cmsUser.WeiXinOpenID))
                {
                    userOpenIds.Add(cmsUser.WeiXinOpenID);
                }
            }

            return userOpenIds;
        }
    }
}
