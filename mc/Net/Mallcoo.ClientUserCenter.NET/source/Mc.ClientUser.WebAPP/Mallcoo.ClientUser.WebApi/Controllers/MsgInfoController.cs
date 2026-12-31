using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Mvc;


namespace Mc.ClientUser.API.HostCore.Controllers
{
    /// <summary>
    /// 消息管理
    /// </summary>
    public class MsgInfoController : BaseApiController
    {
        /// <summary>
        /// 根据MsgID获取MsgInfo
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMsgInfoByIDResponse> GetByID(GetMsgInfoByIDRequest request)
        {
            GetMsgInfoByIDResponse result = new GetMsgInfoByIDResponse();
            if (request == null || string.IsNullOrWhiteSpace(request.MsgID))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            // 消息中心1.0已下线，消息详情不再提供
            result.Code = CodeEnum.DataIsNull.GetValue();
            result.Message = "消息服务已下线";
            return result;
        }
    }
}
