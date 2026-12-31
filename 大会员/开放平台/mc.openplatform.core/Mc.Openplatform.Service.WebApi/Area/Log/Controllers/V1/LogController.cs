using Mc.OpenPlatform.MP.Service;
using Mc.OpenPlatform.Service.ContractModel;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.Log;
using Mc.OpenPlatform.Service.WebApi.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.WebApi.Area.Log.Controllers.V1
{
    /// <summary>
    /// 开放平台日志统计。由 TSP 定时调用，进程内不跑定时任务。
    /// </summary>
    [Route("Log/v1")]
    public class LogController : BaseController
    {
        private readonly ILogger<LogController> _logger;

        public LogController(ILogger<LogController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// 按水位汇总下一个已结束小时的请求次数，覆盖写入 OpenAPICallStat。
        /// </summary>
        [HttpPost]
        [Route("BuildOpenAPICallStat")]
        public async Task<ResponseModel<BuildOpenAPICallStatModel>> BuildOpenAPICallStat()
        {
            var result = await new OpenAPICallStatService().BuildAsync();
            var model = new BuildOpenAPICallStatModel
            {
                Processed = result.Processed,
                StatHour = result.StatHour,
                CallCount = result.CallCount,
                RowCount = result.RowCount,
                LastSealedHour = result.LastSealedHour
            };
            var response = new ResponseModel<BuildOpenAPICallStatModel> { Data = model };
            if (result.Busy)
            {
                response.Code = 0;
                response.Message = result.Message;
            }
            else if (result.Failed)
            {
                response.Code = -1;
                response.Message = result.Message;
                _logger.LogError("BuildOpenAPICallStat 失败：{Message}", result.Message);
            }
            else if (!result.Processed)
            {
                response.Message = result.Message;
            }
            return response;
        }
    }
}
