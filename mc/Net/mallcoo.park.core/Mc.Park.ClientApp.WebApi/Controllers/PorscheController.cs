using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mobile.API.Util.Controllers;
using Mc.Park.ClientApp.WebApi.Filter;
using Mc.Park.Entity;
using Mc.Park.Service;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ClientApp.WebApi.Controllers
{
    /// <summary>
    /// 保时捷BasicApiController BaseApiController
    /// </summary>
    public class PorscheController : BaseApiController
    {
        static PorscheService porscheService = new PorscheService();

        /// <summary>
        /// 注册车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("/plates")]
        [PorscheParamCheck]
        [HttpPost]
        public async Task<RegisterPlatesResponse> RegisterPlates(RegisterPlatesRequest request)
        {
            var result = await porscheService.RegisterPlates(request);
            return result;
        }

        /// <summary>
        /// 注销车牌
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="plateNumber"></param>
        /// <returns></returns>
        [Route("/plates")]
        [PorscheParamCheck]
        [HttpGet]
        public async Task<PorscheResponseModel> UnRegisterPlates(string uid, string plateNumber, string plateColor = "")
        {
            var result = await porscheService.UnRegisterPlates(uid, plateNumber, plateColor);
            return result;
        }

        /// <summary>
        /// 降锁成功通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("/notification/unlockMessages")]
        [PorscheParamCheck]
        [HttpPost]
        public async Task<PorscheResponseModel> UnlockNotify(UnlockNotifyRequest request)
        {
            var result = await porscheService.UnlockNotify(request);
            return result;
        }

        /// <summary>
        /// 升锁成功通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("/notification/lockMessages")]
        [PorscheParamCheck]
        [HttpPost]
        public async Task<PorscheResponseModel> LockNotify(UnlockNotifyRequest request)
        {
            var result = await porscheService.LockNotify(request);
            return result;
        }

        /// <summary>
        /// 在场订单查询
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="plateNumber"></param>
        /// <returns></returns>
        [Route("/orders")]
        [PorscheParamCheck]
        [HttpGet]
        public async Task<OrdersResponse> Orders(string plateNumber, string uid = "")
        {
            var result = await porscheService.Orders(uid, plateNumber);
            return result;
        }

        /// <summary>
        /// 支付成功通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("/payOrder")]
        [PorscheParamCheck]
        [HttpPost]
        public async Task<PorscheResponseModel> OrderToPay(OrderToPayRequest request)
        {
            var result = await porscheService.OrderToPay(request);
            return result;
        }

        /// <summary>
        /// 场库列表查询
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="plateNumber"></param>
        /// <returns></returns>
        [Route("/parks")]
        [PorscheParamCheck]
        [HttpGet]
        public async Task<PorscheParkResponse> Parks(int pageSize, int pageNum)
        {
            var result = await porscheService.Parks(pageSize, pageNum);
            return result;
        }



        [HttpPost]
        public async Task<GroundLockResponse> GroundLock(GroundLockRequest request)
        {
            var result = await porscheService.GroundLock(request);
            return result;
        }
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> EntranceNotify(EntranceNotifyRequest request)
        {
            var result = await porscheService.EntranceNotify(request);
            return result;
        }
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> OutNotify(OutNotifyRequest request)
        {
            var result = await porscheService.OutNotify(request);
            return result;
        }
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayNotify(PayNotifyRequest request)
        {
            var result = await porscheService.PayNotify(request);
            return result;
        }

        #region 测试
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> AddTask(PayNotifyRequest request)
        {
            await porscheService.TestAddTask(request.OrderNo);
            return new Raven.Rpc.IContractModel.ResponseModel<int>();
        }

        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> OutNotifyJob(RequestModel request)
        {
            await porscheService.OutNotifyJob();
            await porscheService.OutNotifyRetryJob();
            return new Raven.Rpc.IContractModel.ResponseModel<int>();
        }
        #endregion

    }
}
