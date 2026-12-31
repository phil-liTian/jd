using Mc.Mall.Code;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.WebApi.Controllers
{
    public class ExportTaskController : BaseApiController
    {
        /// <summary>
        /// 添加导出
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ExportAddResponse> ExportAdd(ExportAddRequest request)
        {
            ExportAddResponse result = new ExportAddResponse();
            if (request == null || request.MallID == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await exportTaskService.ExportAdd(request);
            return result;
        }

        /// <summary>
        /// 重试订单
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ExportByIdResponse> ExportById(ExportByIdRequest request)
        {
            ExportByIdResponse result = new ExportByIdResponse();
            if (request == null || string.IsNullOrWhiteSpace(request.TaskId))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await exportTaskService.ExportById(request.TaskId);
            return result;
        }
    }
}
