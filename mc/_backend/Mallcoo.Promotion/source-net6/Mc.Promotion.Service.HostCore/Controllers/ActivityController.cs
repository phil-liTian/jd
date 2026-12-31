using Mc.Promotion.Code;
using Mc.Promotion.Service.ContractModel;
using Mc.Promotion.Service.ContractModel.Activity;
using Mc.Promotion.Service.ContractModel.Activity.Param;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Promotion.Service.HostCore.Controllers
{
    [Route("[controller]/[action]")]
    public class ActivityController : BaseController
    {
        #region service
        /// <summary>
        /// 活动服务层
        /// </summary>
        private readonly ActivityService activityService;
        /// <summary>
        /// 活动提醒服务层
        /// </summary>
        private readonly ActivityNoticeService noticeService;
        /// <summary>
        /// 活动订单服务层
        /// </summary>
        private readonly ActivityBillingService billingService;
        /// <summary>
        /// 多场次循环周期
        /// </summary>
        private readonly ActCycleCustomService actCycleCustomService;
        /// <summary>
        /// 构造
        /// </summary>
        public ActivityController(ActivityService activityService, ActivityBillingService billingService, ActivityNoticeService noticeService,
            ActCycleCustomService actCycleCustomService)
        {
            this.activityService = activityService;
            this.billingService = billingService;
            this.noticeService = noticeService;
            this.actCycleCustomService = actCycleCustomService;
        }
        #endregion


        /// <summary>
        /// 根据活动ID或集团商场ID查询活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActivityBatchResponse> GetActivityBatchByIDList(GetActivityBatchByIDRequest request)
        {
            if (request == null)
            {
                return new ActivityBatchResponse
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = CodeEnum.ParamsError.GetDesc()
                };
            }
            return await activityService.GetActivityListByIDList(request.ActivityIDList, request.GroupID);
        }

        /// <summary>
        /// 根据订单号查询订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetOrderByOrderNoResponse> GetOrderByOrderNo(GetOrderByOrderNoRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.OrderNo))
            {
                return new GetOrderByOrderNoResponse
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = CodeEnum.ParamsError.GetDesc()
                };
            }
            return await activityService.GetOrderByOrderNo(request.OrderNo);
        }

        /// <summary>
        /// 活动提醒
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ActivityNotice()
        {
            await noticeService.Execcute();
            return new ResponseModel();
        }

        /// <summary>
        /// 活动开票状态
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ActivityBilling()
        {
            await billingService.Execcute();
            return new ResponseModel();
        }
        #region 查询活动、优惠数据
        /// <summary>
        /// 查询活动、优惠数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<InformationResponse> GetInformationList(InformationRequest request)
        {
            return await activityService.GetInformation(request: request);
        }
        #endregion

        #region 根据订单ID查询

        /// <summary>
        /// 根据订单ID查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetOrderDetailResponse> GetOrderDetail(GetOrderDetailRequest request)
        {
            if (request == null || request.OrderID < 1 || request.UserID < 1)
            {
                return new GetOrderDetailResponse
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = CodeEnum.ParamsError.GetDesc()
                };
            }
            return await activityService.GetOrderDetail(orderID: request.OrderID,userID:request.UserID,isSearchSignInfo:request.IsSearchSignInfo);
        }
        #endregion

        #region 申请退单
        /// <summary>
        /// 申请退单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<RefundOrderResponose> RefundOrder(RefundOrderRequest request)
        {
            if(request == null || request.UserID < 1 || request.OrderID < 1 ||request.MallID < 1)
            {
                return new RefundOrderResponose
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = CodeEnum.ParamsError.GetDesc()
                };
            }
            return await activityService.RefundOrder(request: request);
        }
        #endregion

		#region 活动多场次周期
        /// <summary>
        /// 活动多场次周期【每日的23:50:00】
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ResetCycleSession()
        {
            return await actCycleCustomService.ResetCycleSession();
        }
        #endregion

        #region 活动场次redis更新
        /// <summary>
        /// 活动场次redis预热
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ExecuteRedisResponse> ExecuteRedis()
        {
            return await activityService.ExecuteRedis();
        }
        #endregion

    }
}
