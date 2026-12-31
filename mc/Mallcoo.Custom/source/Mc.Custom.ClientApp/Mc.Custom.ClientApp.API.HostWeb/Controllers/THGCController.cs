using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Results;
using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.THGC;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Filter;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 天环广场接口
    /// </summary>
    public class THGCController : BaseController<THGCService>
    {
        /// <summary>
        /// 试用列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<OnTrialProductListResponse>>> OnTrialProductConfigList(OnTrialProductListRequest request)
        {
            return await GetResult2(baseBusiness.OnTrialProductConfigList, request);
        }

        /// <summary>
        /// 试用商品详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<OnTrialProductDetailResponse>> GetOnTrialProductConfig(OnTrialProductRequest request)
        {
            return await GetResult2(baseBusiness.GetOnTrialProductConfig, request);
        }
        /// <summary>
        /// 试用商品详情【申请页】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<OnTrialProductApplyResponse>> GetOnTrialProductApply(OnTrialProductRequest request)
        {
            return await GetResult2(baseBusiness.GetOnTrialProductApply, request);
        }

        /// <summary>
        /// 创建订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> CreateOrder(ApplyOnTrialProductRequest request)
        {
            return await GetResult2(baseBusiness.CreateOrder, request);
        }
        [HttpPost]
        //[CheckUserToken]
        public async Task<ResponseModel<bool>> koujian(ApplyOnTrialProductRequest request)
        {
            return await GetResult2(baseBusiness.koujian, request);
        }
        

        /// <summary>
        /// 订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<PageResponseModel<List<TrialOrderListResponse>>> TrialOrderList(TrialOrderListRequest request)
        {
            return await GetResult(baseBusiness.TrialOrderList, request);
        }
        /// <summary>
        /// 订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<TrialOrderDetailResponse>> TrialOrderDetail(TrialOrderDetailRequest request)
        {
            return await GetResult2(baseBusiness.TrialOrderDetail, request);
        }
        /// <summary>
        /// 退单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> ReturnProduct(ReturnTrialOrderRequest request)
        {
            return await GetResult2(baseBusiness.ReturnProduct, request);
        }



        /// <summary>
        /// 试用列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<PageResponseModel<List<TrialReportListResponse>>> TrialReportList(TrialReportListRequest request)
        {
            return await GetResult(baseBusiness.TrialReportList, request);
        }

        /// <summary>
        /// 试用详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<TrialReportDetailResponse>> GetTrialReportDetail(TrialReportDetailRequest request)
        {
            return await GetResult2(baseBusiness.GetTrialReportDetail, request);
        }

        /// <summary>
        /// 保存、提交试用报告
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> SubmitTrialReport(SubmitTrialReportRequest request)
        {
            return await GetResult2(baseBusiness.SubmitTrialReport, request);
        }

    }
}
