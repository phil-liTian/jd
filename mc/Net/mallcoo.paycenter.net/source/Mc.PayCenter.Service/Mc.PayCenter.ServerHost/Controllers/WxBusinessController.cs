using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ServerHost.Controllers
{
    [Route("[controller]/[action]")]
    public class WxBusinessController : ApiControllerBase
    {
        readonly IWxBusinessService _wxBusinessService;
        public WxBusinessController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _wxBusinessService = ObjectFactory.GetInstance<IWxBusinessService>(_services);
        }


        [HttpGet]
        public IActionResult Invoke()
        {
            return new JsonResult("OK");
        }
        /// <summary>
        /// 图片上传API
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<MediaUploadResponse>> WxMediaUpload(MediaUploadRequest request)
        {
            try
            {
                var response = await _wxBusinessService.WxMediaUpload(request);
                return new PayResponse<MediaUploadResponse>(response);

            }
            catch (McPayException ex)
            {
                return PayResponse<MediaUploadResponse>.Error(ex.Code, ex.Msg);
            }
            catch (System.Exception ex)
            {
                return PayResponse<MediaUploadResponse>.Error(-1, ex.Message);
            }
        }

        /// <summary>
        /// 修改结算信息API
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<ModifySettleMentResponse>> ModifySettlementInfo(ModifySettleMentRequest request)
        {
            try
            {
                var response = await _wxBusinessService.ModifySettlement(request);
                return new PayResponse<ModifySettleMentResponse>(response);

            }
            catch (McPayException ex)
            {
                return PayResponse<ModifySettleMentResponse>.Error(ex.Code, ex.Msg);
            }
            catch (System.Exception ex)
            {
                return PayResponse<ModifySettleMentResponse>.Error(-1, ex.Message);
            }
        }
        //[HttpGet]
        //public async Task<PayResponse<ModifySettleMentResponse>> QuerySettlementInfo(long accountId)
        //{
        //    try
        //    {
        //        var response = await _wxBusinessService.QuerySettlementInfo(accountId);
        //        return new PayResponse<ModifySettleMentResponse>(response);

        //    }
        //    catch (McPayException ex)
        //    {
        //        return PayResponse<ModifySettleMentResponse>.Error(ex.Code, ex.Msg);
        //    }
        //    catch (System.Exception ex)
        //    {
        //        return PayResponse<ModifySettleMentResponse>.Error(-1, ex.Message);
        //    }
        //}


        /// <summary>
        /// 同步创建进件工单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<ApplyMentOrderResponse>> CreateApplyMentOrder(ApplyMentOrderRequest request)
        {
            try
            {
                var response = await _wxBusinessService.CreateMallApplyMentOrderSync(request);
                return new PayResponse<ApplyMentOrderResponse>(response);

            }
            catch (McPayException ex)
            {
                return PayResponse<ApplyMentOrderResponse>.Error(ex.Code, ex.Msg);
            }
            catch (System.Exception ex)
            {
                return PayResponse<ApplyMentOrderResponse>.Error(-1, ex.Message);
            }
        }

    }
}
