using Mc.CardVoucher.TS.Service.MpSend;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.TS.MpSend.HostWeb.Controllers
{
    /// <summary>
    /// 后台发券推送消息Controller
    /// </summary>
    [Route("MpSendMsg/v1")]
    public class MpSendMsgController : BaseApiController
    {
        #region 后台发券 - 用户发消息解禁任务
        /// <summary>
        /// 后台发券 - 用户发消息解禁任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("LiftBanUserTask")]
        public async Task<JobResponse<string>> LiftBanUserTask()
        {
            return await MpSendMsgService.GetInstance.LiftBanUserTask();
        }
        #endregion


        #region 后台发券 - 用户发券成功后发消息任务
        /// <summary>
        /// 后台发券 - 用户发券成功后发消息任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("SendUserMsgTask")]
        public async Task<JobResponse<string>> SendUserMsgTask()
        {
            return await MpSendMsgService.GetInstance.SendUserMsgTask();
        }
        #endregion
    }
}
