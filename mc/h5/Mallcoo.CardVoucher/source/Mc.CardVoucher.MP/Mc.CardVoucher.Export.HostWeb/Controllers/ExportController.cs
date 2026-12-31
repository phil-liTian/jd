using Mc.CardVoucher.TaskService.Export;
using Mc.HF.ContractModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.Export.HostWeb.Controllers
{
    /// <summary>
    /// 导出Controller
    /// </summary>
    [Route("Export")]
    public class ExportController : BaseApiController
    {
        /// <summary>
        /// 数据导出 - 券明细列表
        /// </summary>
        /// <returns></returns>
        [Route("CardVoucherInfoListServiceTask")]
        [HttpPost]
        [HttpGet]
        public async System.Threading.Tasks.Task<JobResponse<string>> CardVoucherInfoListServiceTask()
        {
            //异步处理
            System.Threading.Tasks.Task.Run(async () =>
            {
                await ExportUnificationService.GetInstance.CardVoucherInfoListServiceTaskLock();
            });

            return JobResponse.Ok(null, "触发完成");
        }

        /// <summary>
        /// 数据导出 - 猫管家券明细列表
        /// </summary>
        /// <returns></returns>
        [Route("McCardVoucherInfoListServiceTask")]
        [HttpPost]
        [HttpGet]
        public async System.Threading.Tasks.Task<JobResponse<string>> McCardVoucherInfoListServiceTask()
        {
            //异步处理
            System.Threading.Tasks.Task.Run(async () =>
            {
                await ExportUnificationService.GetInstance.McCardVoucherInfoListServiceTaskLock();
            });

            return JobResponse.Ok(null, "触发完成");
        }

        /// <summary>
        /// 数据导出 - 券库存投放记录列表
        /// </summary>
        /// <returns></returns>
        [Route("CardVoucherPutInChannelServiceTask")]
        [HttpPost]
        [HttpGet]
        public async System.Threading.Tasks.Task<JobResponse<string>> CardVoucherPutInChannelServiceTask()
        {
            //异步处理
            System.Threading.Tasks.Task.Run(async () =>
            {
                await ExportUnificationService.GetInstance.CardVoucherPutInChannelServiceTaskLock();
            });

            return JobResponse.Ok(null, "触发完成");
        }

        /// <summary>
        /// 数据导出 - 主动发券
        /// </summary>
        /// <returns></returns>
        [Route("DeliveryPointListServiceTask")]
        [HttpPost]
        [HttpGet]
        public async System.Threading.Tasks.Task<JobResponse<string>> DeliveryPointListServiceTask()
        {
            //异步处理
            System.Threading.Tasks.Task.Run(async () =>
            {
                await ExportUnificationService.GetInstance.DeliveryPointListServiceTaskLock();
            });

            return JobResponse.Ok(null, "触发完成");
        }

        /// <summary>
        /// 数据导出 - 后台发券详情
        /// </summary>
        /// <returns></returns>
        [Route("MPPutInCouponListServiceTask")]
        [HttpPost]
        [HttpGet]
        public async System.Threading.Tasks.Task<JobResponse<string>> MPPutInCouponListServiceTask()
        {
            //异步处理
            System.Threading.Tasks.Task.Run(async () =>
            {
                await ExportUnificationService.GetInstance.MPPutInCouponListServiceTaskLock();
            });

            return JobResponse.Ok(null, "触发完成");
        }

        /// <summary>
        /// 数据导出 - 第三方券记录
        /// </summary>
        /// <returns></returns>
        [Route("ThirdPartyVCodeServiceTask")]
        [HttpPost]
        [HttpGet]
        public async System.Threading.Tasks.Task<JobResponse<string>> ThirdPartyVCodeServiceTask()
        {
            //异步处理
            System.Threading.Tasks.Task.Run(async () =>
            {
                await ExportUnificationService.GetInstance.ThirdPartyVCodeServiceTaskLock();
            });

            return JobResponse.Ok(null, "触发完成");
        }

        /// <summary>
        /// 数据导出 - 券转赠记录
        /// </summary>
        /// <returns></returns>
        [Route("CouponDonationExportTask")]
        [HttpPost]
        [HttpGet]
        public async System.Threading.Tasks.Task<JobResponse<string>> CouponDonationExportTask()
        {
            //异步处理
            System.Threading.Tasks.Task.Run(async () =>
            {
                await ExportUnificationService.GetInstance.CouponDonationExportServiceTaskLock();
            });

            return JobResponse.Ok(null, "触发完成");
        }
    }
}