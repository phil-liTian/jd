using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Utilities.Zlib;
using ShoppingMall.ClientApp.Service.HostWeb.Core;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ClientApp.ServiceModel.Response;
using System.Diagnostics;
using System.IO;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 定制aigc相关
    /// </summary>
    [Route("custom")]
    public class CustomChatController : BaseApiController
    {
        /// <summary>
        /// 智能会话
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("chattest")]
        [CheckUserToken]
        public IActionResult ChatTest(ChatReuqest request)
        {
            Response.Headers.Add("Transfer-Encoding", "chunked");
            var uid = UID;
            return new PushStreamResult("application/json", async (outputStream, context) =>
            {
                await ChatService.GetInstance.ChatTest(outputStream, request, UID);
            });
        }

        /// <summary>
        /// 获取寄语
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("chat/getwishs")]
        //[NonTracing]
        //[CheckUserToken]
        public IActionResult GetWishes(GetWishesRequest request)
        {
            //var uid = UID;
            string traceId = ChatService.GetInstance.GetTraceID();
            return new PushStreamResult("application/json", async (outputStream, context) =>
            {
                await ChatService.GetInstance.GetWishes(outputStream, request, 0, traceId);
            });
        }

        /// <summary>
        /// 智能会话
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("chat")]
        //[NonTracing]
        [CheckUserToken]
        public IActionResult Chat(ChatReuqest request)
        {
            //var uid = UID;
            string traceId = ChatService.GetInstance.GetTraceID();
            return new PushStreamResult("application/json", async (outputStream, context) =>
            {
                await ChatService.GetInstance.Chat(outputStream, request, UID, traceId);
            });
        }

        /// <summary>
        /// 获取会话历史
        /// </summary>
        /// <param name="request"></param>
        [HttpPost]
        [Route("chat/history")]
        [CheckUserToken]
        public async Task<ResponseModel<GetChatHistoryModel>> GetChatHistory(GetChatHistoryRequest request)
        {
            return await ChatService.GetInstance.GetChatHistory(request, UID);
        }

        /// <summary>
        /// 获取订单小卡片
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("chat/OrderChat")]
        [CheckUserToken]
        public ResponseModel<GetOrderCardInfoModel> GetOrderCardInfo(GetOrderCardInfoRequest request)
        {
            return ChatService.GetInstance.GetOrderCardInfo(request, UID);
        }

        /// <summary>
        /// 获取用户订单信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        [Route("chat/UserOrders")]
        public ResponseModel<List<GetUserOrdersModel>> GetUserOrders(GetUserOrdersForChatRequest request)
        {
            return ChatService.GetInstance.GetUserOrdersForChat(request, UID, 10);
        }
    }
}