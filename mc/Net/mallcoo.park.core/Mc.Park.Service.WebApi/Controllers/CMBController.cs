using Mc.Park.Service.WebApi.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.Service.WebApi
{
    /// <summary>
    /// 招行相关
    /// </summary>
    public class CMBController : BaseApiController
    {
        /// <summary>
        /// 入场任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> EnterNotify()
        {
            ResponseModel result = new ResponseModel();
            await cMBCarService.EnterNotifyJob();
            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 当天绑定信息推送
        /// </summary>
        /// <param name="OrderNo"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> StaticBindTask()
        {
            ResponseModel result = new ResponseModel();
            await cMBCarService.StaticBindTask();
            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 添加测试入场任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AddCMBEnterNotify()
        {
            ResponseModel result = new ResponseModel();
            await cMBCarService._AddEnterNotifyTask(10008, 333, "", 1777569, "京A00000", DateTime.Now, "Mallcoo测试商场", "15201934781");
            result.Code = 1;
            return result;
        }

    }
}
