using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.MessageCenter.Client.Std;
using Mc.MessageCenter.Protocol.Std;
using Mc.Mobile.API.Util.Filters;
using Mc.Util;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 消息中心
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class MessageController : BaseApiController
    {
        private readonly AppPushConsumerService appPushConsumerService;

        public MessageController(AppPushConsumerService appPushConsumerService)
        {
            this.appPushConsumerService = appPushConsumerService;
        }

        [CheckUserToken]
        [HttpPost]
        public async Task<GetMessageHistoryPageResponse> GetList(MessageListRequest request)
        {
            GetMessageHistoryPageResponse result = new GetMessageHistoryPageResponse();
            result.Data = new MessageHistoryPageModel();

            if(request.MallId <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var model = new MessageListModel
            {
                IsPaging = request.IsPaging,
                MallId = request.MallId,
                PageSize = request.PageSize,
                UserId = UID,
                LastId = request.LastId,
                LastTime = request.LastTime
            };
            var response = await appPushConsumerService.GetMessages(model);
            if (response.Code != CodeEnum.Success.GetValue())
            {
                result.Code = response.Code;
                result.Message = response.Des;
                return result;
            }
            result.Data = ModelConverter.ConvertObject<MessageHistoryPage, MessageHistoryPageModel>(response.Data);
            return result;

            //return new ResponseModel<MessageHistoryPage> { Code = response.Code, Message = response.Des, Data = response.Data };
        }
    }
}
