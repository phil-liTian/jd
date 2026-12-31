using Mc.Park.Service.WebApi.Controllers;
using Mc.Park.Service.WebApi.Filter;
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
    /// 保时捷
    /// </summary>
    public class PorscheController : BaseApiController
    {
        /// <summary>
        /// 保时捷订单任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> OrderNodeTask()
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            await porscheService.OrderNodeTask();
            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 出场任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [GetTraceID]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> OutNotify()
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            await porscheService.OutNotifyJob();
            await porscheService.OutNotifyRetryJob();
            result.Code = 1;
            return result;
        }


        /// <summary>
        /// 入场任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [GetTraceID]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> EnterNotify()
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            await porscheService.EnterNotifyJob();
            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 设置订单任务表状态为待执行
        /// </summary>
        /// <param name="OrderNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> SetOrderNodeTask(string OrderNo)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            result.Code = await porscheService._SetOrderTask(OrderNo);
            result.Code = 1;
            return result;
        }
    }
}
