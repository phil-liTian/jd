using OuterApi.Models.HandsFree;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace OuterApi.Controllers
{
    /// <summary>
    /// 恒隆 HandsFree
    /// </summary>
    [RoutePrefix("HandsFree")]
    public class HandsFreeController : BaseApiController
    {
        /// <summary>
        /// 测试接口
        /// </summary>
        /// <returns></returns>
        [Route("invoke")]
        [HttpGet]
        public IHttpActionResult Invoke()
        {
            return ResponseMessage(new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent("OK") });
        }

        /// <summary>
        /// 号码隐私保护 消息回执
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("SecretReport")]
        [HttpPost]
        public async Task<OuterApi.Models.OuterAPIResponseModel<bool>> SecretReport(SecretReportRequest request)
        {
            if (request != null)
            {
                var requestModel = new Mc.Custom.ClientApp.Service.ContractModel.OuterAPI.OuterAPISecretReport()
                {
                    unconnected_cause = request.unconnected_cause,
                    out_id = request.out_id,
                    release_dir = request.release_dir,
                    sms_number = request.sms_number,
                    release_time = request.release_time,
                    free_ring_time = request.free_ring_time,
                    ring_time = request.ring_time,
                    call_out_time = request.call_out_time,
                    start_time = request.start_time,
                    release_cause = request.release_cause,
                    call_time = request.call_time,
                    called_display_no = request.called_display_no,
                    peer_no = request.peer_no,
                    secret_no = request.secret_no,
                    phone_no = request.phone_no,
                    call_id = request.call_id,
                    ring_record_url = request.ring_record_url,
                    record_url = request.record_url,
                    sub_id = request.sub_id,
                    pool_key = request.pool_key,
                    call_type = request.call_type,
                    control_msg = request.control_msg,
                };
                //保存用户信息
               var result = await Mc.Custom.Client.APIClient.GetInstance.OuterAPIHLHandsFreeSecretReport(requestModel);
                if (result.Code == 1)
                {
                    return new OuterApi.Models.OuterAPIResponseModel<bool> { Code = 1, Data = true };
                }
            }
            return new OuterApi.Models.OuterAPIResponseModel<bool> { Code = 0, Data = false };
        }
    }
}