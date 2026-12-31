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
    /// 消息推送相关
    /// </summary>
    [Route("Message")]
    [ApiController]
    public class MessageController : ControllerBase
    {
        private readonly MessageTaskService messageTaskService;
        public MessageController(MessageTaskService messageTaskService)
        {
            this.messageTaskService = messageTaskService;
        }
        /// <summary>
        /// 消息推送
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("SendMsg")]
        public async Task<JobResponse> SendMsg()
        {
            return await messageTaskService.SendMsg();
        }
    }
}
