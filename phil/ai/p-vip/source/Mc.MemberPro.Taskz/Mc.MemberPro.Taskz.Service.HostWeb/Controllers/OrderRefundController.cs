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
    /// 退单任务Controller
    /// </summary>
    [ApiController]
    [Route("OrderRefund")]
    public class OrderRefundController : ControllerBase
    {
        private readonly SendPrivilegeService sendPrivilegeService;
        private readonly RefundService refundService;
        private readonly CouponReturnService couponReturnService;
        public OrderRefundController(SendPrivilegeService sendPrivilegeService, RefundService refundService, CouponReturnService couponReturnService)
        {
            this.sendPrivilegeService = sendPrivilegeService;
            this.refundService = refundService;
            this.couponReturnService = couponReturnService;
        }
        /// <summary>
        /// 退款单对应发放权益作废任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("SendInvalid")]
        public async Task<JobResponse<string>> SendInvalid()
        {
            return await sendPrivilegeService.SendInvalid();
        }

        /// <summary>
        /// 自动退款任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Refund")]
        public async Task<JobResponse<string>> Refund()
        {
            return await refundService.OrderRefund();
        }

        /// <summary>
        /// 自动驳回待审核退款单任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("RejectAudit")]
        public async Task<JobResponse<string>> RejectAudit()
        {
            return await refundService.RejectAudit();
        }

        /// <summary>
        /// 退券任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("RollbackCoupon")]
        public async Task<JobResponse<string>> StartRollbackJob()
        {
            return await couponReturnService.StartRollbackJob();
        }
    }
}
