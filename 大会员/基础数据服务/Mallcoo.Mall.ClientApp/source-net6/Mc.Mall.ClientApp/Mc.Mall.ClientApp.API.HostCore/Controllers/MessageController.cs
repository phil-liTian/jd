using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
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
    /// <remarks>
    /// 消息中心1.0（msg.service.mallcoo.cn）已下线，本控制器保留路由、入参、返回结构不变，
    /// 统一返回空数据 + 成功，避免客户端报错。
    /// </remarks>
    [ApiController]
    [Route("[controller]/[action]")]
    public class MessageController : BaseApiController
    {
        [CheckUserToken]
        [HttpPost]
        public Task<GetMessageHistoryPageResponse> GetList(MessageListRequest request)
        {
            var result = new GetMessageHistoryPageResponse();
            result.Data = new MessageHistoryPageModel();

            if(request.MallId <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return Task.FromResult(result);
            }

            //消息中心1.0已下线，恒返回空列表
            result.Data = MessageResultHelper.EmptyPage(request.IsPaging, request.PageIndex, request.PageSize);
            return Task.FromResult(result);
        }
    }
}
