using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Code;

namespace ShoppingMall.Service.HostCore.Controllers
{
    [Route("[controller]")]
    public class JDCPTController : BaseApiController
    {
        #region 开普勒商品库存校验

        /// <summary>
        /// 开普勒商品库存校验
        /// 接入Hangfire调度
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("StockVerify")]
        public async Task<JobResponse> StockVerify(JobRequest<string> request)
        {
            var res = new JobResponse();
            if (request == null || string.IsNullOrEmpty(request.Data))
            {
                res.Code = -1;
                res.Message = "Data is null";
                return res;
            }

            var verifyRes=await JDCPTService.GetInstance.StockVerify(request.Data);

            res.Code = verifyRes.Code == (int)CodeEnum.Success ? 1 : -1;
            res.Message = verifyRes.Message;
            return res;
        }

        #endregion
    }
}
