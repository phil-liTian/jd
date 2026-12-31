using Mc.Mobile.API.Util.Filters;
using Mc.Tuan.API.ContractModel;
using Mc.Tuan.API.ContractModel.Message;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.API.Controllers
{
    /// <summary>
    /// 团购提醒
    /// </summary>
    public class TuanMessageController : BaseApiController
    {
        readonly ITuanQueryService _tuanService;
        readonly IApplyMsgService _msgService;
        public TuanMessageController()
        {
            _tuanService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanQueryService>();
            _msgService = GlobalAppContext.ServiceProvider.GetRequiredService<IApplyMsgService>();
        }

        /// <summary>
        /// 旧版本设置开团提醒，因结果不满足，所以要使用新版本的接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ApplyTuanMsgResponse> ApplyMessage(ApplyTuanMsgRequest request)
        {
            try
            {
                ApplyTuanMsgV2Response msgV2;
                if (request.Canceled)
                {
                    msgV2 = await _msgService.Canceled(UID, request.TuanId);
                }
                else
                {
                    msgV2 = await _msgService.Apply(UID, request.TuanId);
                }
                return new ApplyTuanMsgResponse(msgV2.ShowMessage, msgV2.ApplyResult);
            }
            catch (Exception ex)
            {
                return new ApplyTuanMsgResponse(-500, ex.Message, false);
            }
        }

        /// <summary>
        /// 新版本设置开团提醒
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<ApplyTuanMsgV2Response>> ApplyMessageV2(ApplyTuanMsgRequest request)
        {
            ResponseModel<ApplyTuanMsgV2Response> result = new ResponseModel<ApplyTuanMsgV2Response>()
            {
                Code = 1,
                Data = new ApplyTuanMsgV2Response(),
                Message = "成功"
            };
            try
            {
                if (request.Canceled)
                {
                    var cancelResult = await _msgService.Canceled(UID, request.TuanId);
                    result.Data = cancelResult;
                    result.Code = cancelResult.ApplyResult ? 1 : -100;
                    result.Message = cancelResult.ApplyResult ? "成功" : cancelResult.ShowLabelMessage;
                }
                else
                {
                    var applyResult = await _msgService.Apply(UID, request.TuanId);
                    result.Data = applyResult;
                    result.Code = applyResult.ApplyResult ? 1 : -100;
                    result.Message = applyResult.ApplyResult ? "成功" : applyResult.ShowLabelMessage;
                }
                return result;
            }
            catch (Exception ex)
            {
                result.Code = -500;
                result.Message = ex.Message;
                result.Data.ApplyResult = false;
                return result;
            }
        }

    }
}
