using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.MessageCenter.Protocol.Std;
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
            MsgInfoRequest reqMsg = new MsgInfoRequest()
            {
                MsgId = request.MsgID
            };
            var res = await Mc.MessageCenter.Client.Std.AppPushConsumerService.Instance.GetMessage(reqMsg);
            if (res.Code != CodeEnum.Success.GetValue())
            {
                result.Code = res.Code;
                result.Message = res.Message;
                return result;
            }

            result.Data = ModelConverter.ConvertObject<MsgInfo, MsgInfoCModel>(res.Data);
            return result;
        }
    }
}
