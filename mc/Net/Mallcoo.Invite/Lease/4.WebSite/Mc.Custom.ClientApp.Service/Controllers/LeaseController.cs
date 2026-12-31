using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.HostCore.Controllers;
using Mc.PayCenter.Protocol.Std;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Custom.ClientApp.Service.Controllers
{
    /// <summary>
    /// 物品租借
    /// </summary>
    public class LeaseController : BaseApiController
    {
        /// <summary>
        /// 支付中心支付成功回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayBookOrderNotifyByPayCenter(AppPayNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
            if (notify == null)
            {
                result.Code = 0;
                result.Message = "参数异常";
                return result;
            }
            return await LeaseService.PayBookOrderNotify(notify);
        }

        /// <summary>
        /// 支付中心退款成功回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> RefundCallBackNotifyByPayCenter(AppRefundNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
            if (notify == null)
            {
                result.Code = 0;
                result.Message = "参数异常";
                return result;
            }
            return await LeaseService.RefundCallBackNotify(notify);
        }

        /// <summary>
        /// 库存提醒定时任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ReminderJob(BaseRequest request)
        {
            await LeaseService.ReminderJob();
            return new ResponseModel();
        }

        /// <summary>
        /// 订单管理定时任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> OrderManagerJob(BaseRequest request)
        {
            await LeaseService.OrderManagerJob();
            return new ResponseModel();
        }

        /// <summary>
        /// 订单通知周期任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> OrderReminderJob(BaseRequest request)
        {
            await LeaseService.OrderReminderJob();
            return new ResponseModel();
        }

        /// <summary>
        /// 租借使用费支付中心支付成功回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayUseFeeNotifyByPayCenter(AppPayNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
            if (notify == null)
            {
                result.Code = 0;
                result.Message = "参数异常";
                return result;
            }
            return await LeaseService.PayUseFeeNotify(notify);
        }
    }
}
