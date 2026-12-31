using System.Threading.Tasks;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Incentive.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 导出相关
    /// </summary>
    public class ExportController : ControllerBase
    {
        /// <summary>
        /// 导出数据Excel
        /// </summary>
        [HttpPost]
        [HttpGet]
        [Route("Export/ExportJoinRecordList")]
        public async Task<JobResponse> ExportJoinRecordList()
        {
            return await ExportService.GetInstance.ExportJoinRecordList();
        }
    }
}
