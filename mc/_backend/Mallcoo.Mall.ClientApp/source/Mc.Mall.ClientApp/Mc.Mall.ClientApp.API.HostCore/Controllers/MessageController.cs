using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Protocol;
using Mc.Mobile.API.Util.Filters;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 消息中心
    /// </summary>
    public class MessageController : BaseApiController
    {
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
            var response = await AppPushConsumerService.Instance.GetMessages(model);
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
