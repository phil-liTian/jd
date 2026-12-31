using Mc.CardVoucher.TS.Service.MpSend;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.TS.MpSend.HostWeb.Controllers
{
    /// <summary>
    /// 后台发券
    /// </summary>
    [Route("MPSend/v1")]
    public class MpSendController : BaseApiController
    {
        #region 后台发券任务执行分解并写入hangfire
        /// <summary>
        /// 后台发券调用卡券接口进行发券
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Disassemble/ToHangire")]
        public async Task<JobResponse<string>> DisassembleToHangire()
        {
            return await MpSendDisassembleService.GetInstance.StartDisassemble();
        }
        #endregion

        #region 后台发券任务从BI中拉取用户数据任务
        /// <summary>
        /// 后台发券任务从BI中拉取用户数据任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Import/ForBI")]
        public async Task<JobResponse<string>> ImportForBI()
        {
            return await MpSendImportBIUserService.GetInstance.ImportBIMPPutInCouponUserInfo();
        }
        #endregion

        #region 推送到hangfire中去的失败任务重试
        /// <summary>
        /// 推送到hangfire中去的失败任务重试
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Retry/FailTask")]
        public async Task<JobResponse<string>> RetryFailTask()
        {
            return await MPSendRequestTaskRetryService.GetInstance.Retry();
        }
        #endregion
    }
}