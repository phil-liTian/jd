using Mc.Park.Service.WebApi.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using Raven.AspNetCore.WebApiExtensions.Tracing;

namespace Mc.Park.Service.WebApi.Controllers
{
    /// <summary>
    /// 一般任务
    /// </summary>
    public class TaskController : BaseApiController
    {
        /// <summary>
        /// UUID更新对应订单
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UUIDInfoUpdate()
        {
            ResponseModel result = new ResponseModel();
            await normalTaskService.UUIDInfoUpdate();
            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 渠道入场
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AuthEnterTask()
        {
            ResponseModel result = new ResponseModel();
            await authChannelsEnterNodeTaskService.AuthEnterTask();
            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 支付宝订单任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AliPayOrderTask()
        {
            ResponseModel result = new ResponseModel();
            await aliPayOrderNodeTaskService.OrderTask();
            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 支付宝订单任务1
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AliPayOrderTaskByMallID()
        {
            ResponseModel result = new ResponseModel();
            await aliPayOrderNodeTaskService.OrderTaskByMallID();
            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 历史任务记录清除
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AliPayOrderTaskClear()
        {
            ResponseModel result = new ResponseModel();
            await aliPayOrderNodeTaskService.AliPayOrderTaskClear();
            result.Code = 1;
            return result;
        }


        /// <summary>
        /// 渠道入场
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AuthEnterTaskWX()
        {
            ResponseModel result = new ResponseModel();
            await authChannelsEnterNodeTaskService.AuthEnterTaskWX();
            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 渠道入场
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AuthEnterTaskAli()
        {
            ResponseModel result = new ResponseModel();
            await authChannelsEnterNodeTaskService.AuthEnterTaskAli();
            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 渠道入场
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AuthEnterTaskJD()
        {
            ResponseModel result = new ResponseModel();
            await authChannelsEnterNodeTaskService.AuthEnterTaskJD();
            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 渠道入场
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AuthEnterTaskCMB()
        {
            ResponseModel result = new ResponseModel();
            await authChannelsEnterNodeTaskService.AuthEnterTaskCMB();
            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 渠道入场
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AuthEnterTaskWXPoint()
        {
            ResponseModel result = new ResponseModel();
            await authChannelsEnterNodeTaskService.AuthEnterTaskWXPoint();
            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 渠道入场 微信2.0
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AuthEnterTaskWXLast()
        {
            ResponseModel result = new ResponseModel();
            await authChannelsEnterNodeTaskService.AuthEnterTaskWXLast();
            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 渠道入场 微信2.0
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AuthEnterTaskWXLast1()
        {
            ResponseModel result = new ResponseModel();
            await authChannelsEnterNodeTaskService.AuthEnterTaskWXLast1();
            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 渠道入场 微信2.0
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AuthEnterTaskWXLast2()
        {
            ResponseModel result = new ResponseModel();
            await authChannelsEnterNodeTaskService.AuthEnterTaskWXLast2();
            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 渠道入场 微信2.0
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AuthEnterTaskWXLast3()
        {
            ResponseModel result = new ResponseModel();
            await authChannelsEnterNodeTaskService.AuthEnterTaskWXLast3();
            result.Code = 1;
            return result;
        }


        /// <summary>
        /// 清除入场任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AuthEnterTaskClear()
        {
            ResponseModel result = new ResponseModel();
            await authChannelsEnterNodeTaskService.AuthEnterTaskClear();
            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 发票状态补齐任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> OrderInvoiceFixTask()
        {
            ResponseModel result = new ResponseModel();
            await normalTaskService.OrderInvoiceFixTask();
            result.Code = 1;
            return result;
        }

        [HttpPost]
        [NonTracing]
        public async Task<ResponseModel> ParkOrderUpdateFeeId()
        {
            ResponseModel result = new ResponseModel();
            long mallId = 12505;
            var list = await parkOrderService.GetOrderFeeIdsMinutes(mallId);
            var i = 0;
            foreach (var item in list)
            {
                if (item.FeeID != null && item.FeeID.Contains("$"))
                {
                    i++;
                    var feeId = item.FeeID.Split('$')[0];
                    await parkOrderService.UpdateOrderFeeId(item.ID, feeId);
                }
            }
            result.Message = "ok,更新条数" + i;
            result.Code = 1;
            return result;
        }
    }
}
