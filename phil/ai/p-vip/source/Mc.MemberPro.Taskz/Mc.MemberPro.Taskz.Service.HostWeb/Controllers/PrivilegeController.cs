using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.MemberPro.Taskz.Service.HostWeb.Controllers
{
    /// <summary>
    /// 接收BI上传的权益相关
    /// </summary>
    [Route("Privilege")]
    [ApiController]
    public class PrivilegeController : ControllerBase
    {
        private readonly PrivilegeTaskService privilegeTaskService;
        public PrivilegeController(PrivilegeTaskService privilegeTaskService)
        {
            this.privilegeTaskService = privilegeTaskService;
        }
        /// <summary>
        ///接收BI上传的权益发放记录任务
        /// </summary>
        /// <returns></returns>
        [Route("BISubscribe")]
        [HttpPost]
        [HttpGet]
        public JobResponse BISubscribe() {
            return privilegeTaskService.BISubscribe();
        }


        /// <summary>
        ///接收BI上传的权益发放记录任务【用于退款】
        /// </summary>
        /// <returns></returns>
        [Route("BISubscribe_ForRefund")]
        [HttpPost]
        [HttpGet]
        public JobResponse<string> BISubscribe_ForRefund()
        {
            return privilegeTaskService.BISubscribe_ForRefund();
        }
    }
}
