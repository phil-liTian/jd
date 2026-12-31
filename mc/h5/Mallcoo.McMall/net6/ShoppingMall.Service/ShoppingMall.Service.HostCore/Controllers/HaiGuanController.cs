using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.HaiGuan;
using ShoppingMall.Service.HaiGuan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers
{
    /// <summary>
    /// 上报海关相关接口
    /// </summary>
    [Route("[controller]")]
    public class HaiGuanController : BaseApiController
    {

        /// <summary>
        /// 获取上报海关任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ReportList")]
        public ResponseModel<List<ReportCustomsTaskDTO>> GetList(GetReportListRequest request) {
            return ReportCustomsTaskService.GetInstance.GetList(request.Count);
        }

        /// <summary>
        /// 更新任务数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Report/UpdateTask")]
        public ResponseModel UpdateRepoetTask(UpdateRepoetTaskRequest request) {
            return ReportCustomsTaskService.GetInstance.UpdateRepoetTask(request);
        }
    }
}
