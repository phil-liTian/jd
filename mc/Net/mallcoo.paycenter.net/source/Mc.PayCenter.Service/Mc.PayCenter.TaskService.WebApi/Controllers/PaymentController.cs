using Mc.HF.ContractModels;
using Mc.PayCenter.ITaskService;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.TaskService.WebApi.Controllers
{
    [Route("[controller]/[action]")]
    public class PaymentController : ApiControllerBase
    {
        readonly IPaymentService _paymentService;


        public PaymentController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _paymentService = Mc.PayCenter.Util.ObjectFactory.GetInstance<IPaymentService>(_services);
        }



        #region 支付通知应用系统

        [HttpPost]
        public async Task<JobResponse<string>> PayNotifyEnqueue(int limit = 200)
        {
            var result = await _paymentService.PayNotifyEnqueue(limit);
            return JobResponse<string>.Create(result.Data, result.Code, result.Message);
        }

        [HttpPost]
        public async Task<JobResponse<string>> PayNotifyDequeue(JobRequest<string> request)
        {
            if (request == null || string.IsNullOrEmpty(request.Data))
            {
                return JobResponse.Bad("请求参数失败");
            }
            var result = await _paymentService.PayNotifyDequeue(request.Data);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }
        #endregion


    }
}
