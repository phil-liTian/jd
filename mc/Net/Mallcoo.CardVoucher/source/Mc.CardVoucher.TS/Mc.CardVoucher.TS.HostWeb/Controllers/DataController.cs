using Mc.CardVoucher.TS.Service.HistoryDataKeep;
using Mc.CardVoucher.TS.Service.SequenceReset;
using Mc.CardVoucher.TS.Service.UpdateVcode;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.TS.HostWeb.Controllers
{
    /// <summary>
    /// 数据处理Controller
    /// </summary>
    [Route("Data/v1")]
    public class DataController : BaseApiController
    {
        /// <summary>
        /// 历史数据留存切割任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("History/Keep")]
        public async Task<JobResponse<string>> HistoryKeep()
        {
            return await DataKeepService.GetInstance.Work();
        }

        /// <summary>
        /// 券码补全任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("VCode/Complement")]
        public async Task<JobResponse<string>> VCodeComplement()
        {
            return await UpdateVcodeService.GetInstance.CouponVcodeUpdate();
        }

        /// <summary>
        /// 自增ID序列重置任务：计数器进入指定区间时跳过已被占用的ID区间
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Sequence/Reset")]
        public async Task<JobResponse<string>> SequenceReset()
        {
            return await SequenceResetService.GetInstance.Work();
        }
    }
}