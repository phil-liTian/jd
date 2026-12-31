using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.HengTai;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 恒泰
    /// </summary>
    public class HengTaiController : BaseApiController
    {
        /// <summary>
        /// 同步销售数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SyncSalesDataJob(BaseRequest request)
        {
           return await  HengTaiService.SyncSalesDataJob(request);
        }
        /// <summary>
        /// 给定特定的区间同步数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SyncSalesDataJobByTime(SyncSalesDataRequest request) 
        {
            return await HengTaiService.SyncSalesDataJobByTime(request);
        }

        /// <summary>
        /// 同步销售数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SyncSalesDataV2Job(BaseRequest request)
        {
            return await HengTaiService.SyncSalesDataV2Job(request);
        }
        /// <summary>
        /// 给定特定的区间同步数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SyncSalesDataV2JobByTime(SyncSalesDataRequest request)
        {
            return await HengTaiService.SyncSalesDataV2JobByTime(request);
        }

        /// <summary>
        /// 同步销售数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SyncSalesDataV3Job(BaseRequest request)
        {
            return await HengTaiService.SyncSalesDataV3Job(request);
        }
        /// <summary>
        /// 给定特定的区间同步数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SyncSalesDataV3JobByTime(SyncSalesDataRequest request)
        {
            return await HengTaiService.SyncSalesDataV3JobByTime(request);
        }
    }
}
