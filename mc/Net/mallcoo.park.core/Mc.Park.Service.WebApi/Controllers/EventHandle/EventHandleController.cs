using Mc.Park.Service.ContractModel;
using Mc.Park.Service.WebApi.Controllers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.Service.WebApi
{
    /// <summary>
    /// 事件
    /// </summary>
    public class EventHandleController : BaseApiController
    {
        /// <summary>
        /// 事件
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> NodeTask()
        {
            ResponseModel result = new ResponseModel() { Code = 1 };
            await eventHandleService.NodeTask();
            return result;
        }

        /// <summary>
        /// 出入场事件
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> NodeTaskInOut()
        {
            ResponseModel result = new ResponseModel() { Code = 1 };
            await eventHandleService.NodeTaskInOut();
            return result;
        }

        /// <summary>
        /// 缴费、解绑车事件
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> NodeTaskOther()
        {
            ResponseModel result = new ResponseModel() { Code = 1 };
            await eventHandleService.NodeTaskOther();
            return result;
        }

        /// <summary>
        /// 清理事件
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> NodeTaskClear()
        {
            ResponseModel result = new ResponseModel() { Code = 1 };
            await eventHandleService.NodeTaskClear();
            return result;
        }
    }
}
