using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ServerHost.Controllers
{
    /// <summary>
    /// 进件业务
    /// </summary>
    [Route("[controller]/[action]")]
    public class ApplyBusinessController : ApiControllerBase
    {

        readonly IApplyBusinessService _applyBusinessService;

        public ApplyBusinessController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _applyBusinessService = ObjectFactory.GetInstance<IApplyBusinessService>(_services);
        }

        /// <summary>
        /// 验证打款金额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<bool>> SubmitVerifyAmount(ApplyMentVerifyAmountRequest request)
        {
            return await _applyBusinessService.SubmitVerifyAmount(request);
        }

        /// <summary>
        /// 获取商户进件相关信息
        /// 注意这个接口返回的值要脱敏
        /// 目前支持POS买单业务使用
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<GetAccountApplyMessageResponse>> GetAccountApplyMessage(GetAccountApplyMessageRequest request)
        {
            return await _applyBusinessService.GetAccountApplyMessage(request);

        }
        /// <summary>
        /// 提交分账接收方
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<ProfitShareRelationMaintainResponse>> AddShareProfitReceiver(ProfitShareRelationMaintainRequest request)
        {
            return await _applyBusinessService.SubmitAddShareProfitReceiver(request);
        }

        /// <summary>
        /// 附件上传
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<SubmitAttachUploadResult>> SubmitAttachUpload(SubmitAttachUploadRequest request)
        {
            return await _applyBusinessService.SubmitAttachUpload(request);
        }
    }
}
