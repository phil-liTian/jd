using Raven.AspNet.WebApiExtensions.Tracing;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.ServiceModel.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Cors;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Response;
using System.IO;
using System.Text;
using System.Threading;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 定制aigc相关
    /// </summary>
    public class CustomChatController : BaseApiController
    {
        /// <summary>
        /// 智能会话
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("custom/chattest")]
        [CheckUserToken]
        public HttpResponseMessage ChatTest(ChatReuqest request)
        {
            var response = Request.CreateResponse();
            response.Headers.TransferEncodingChunked = true;
            response.Content = new PushStreamContent(async (stream, httpContent, transportContext) =>
            {
                await ChatService.GetInstance.ChatTest(response, stream, request, UID);
            }, "application/json");
            return response;
        }

        /// <summary>
        /// 获取寄语
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("custom/chat/getwishs")]
        //[NonTracing]
        //[CheckUserToken]
        public HttpResponseMessage GetWishes(GetWishesRequest request)
        {
            var response = Request.CreateResponse();
            response.Headers.TransferEncodingChunked = true;
            string traceId = ChatService.GetInstance.GetTraceID();
            response.Content = new PushStreamContent(async (stream, httpContent, transportContext) =>
            {
                await ChatService.GetInstance.GetWishes(response, stream, request, 0, traceId);
            }, "application/json");
            return response;
        }

        /// <summary>
        /// 智能会话
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("custom/chat")]
        //[NonTracing]
        [CheckUserToken]
        public HttpResponseMessage Chat(ChatReuqest request)
        {
            var response = Request.CreateResponse();
            response.Headers.TransferEncodingChunked = true;
            string traceId = ChatService.GetInstance.GetTraceID();
            response.Content = new PushStreamContent(async (stream, httpContent, transportContext) =>
            {
                await ChatService.GetInstance.Chat(response, stream, request, UID, traceId);
            }, "application/json");
            return response;
        }

        /// <summary>
        /// 获取会话历史
        /// </summary>
        /// <param name="request"></param>
        [HttpPost]
        [Route("custom/chat/history")]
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
        [Route("custom/chat/OrderChat")]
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
        [Route("custom/chat/UserOrders")]
        public ResponseModel<List<GetUserOrdersModel>> GetUserOrders(GetUserOrdersForChatRequest request)
        {
            return ChatService.GetInstance.GetUserOrdersForChat(request, UID, 10);
        }
    }
}