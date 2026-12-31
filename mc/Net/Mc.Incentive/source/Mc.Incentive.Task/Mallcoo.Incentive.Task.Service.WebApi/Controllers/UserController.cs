using Mc.ClientUser.Service.ContractModel;
using Mc.HF.ContractModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Incentive.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 用户相关
    /// </summary>
    public class UserController : ControllerBase
    {
        /// <summary>
        /// 所有表的用户信息补全
        /// </summary>
        [HttpPost]
        [HttpGet]
        [Route("User/UserCompletion")]
        public async Task<JobResponse> UserCompletion()
        {
            return await UserService.GetInstance.Completion();
        }
    }
}
