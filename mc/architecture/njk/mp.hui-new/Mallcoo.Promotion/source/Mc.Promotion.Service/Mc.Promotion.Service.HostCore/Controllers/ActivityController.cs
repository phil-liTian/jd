using Mc.Promotion.Code;
using Mc.Promotion.Service.ContractModel;
using Mc.Promotion.Service.ContractModel.Activity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Promotion.Service.HostCore.Controllers
{
    /// <summary>
    /// 活动接口
    /// </summary>
    public class ActivityController : BaseController
    {
        /// <summary>
        /// 活动服务层
        /// </summary>
        private static ActivityService activityService = new ActivityService();
        /// <summary>
        /// 活动提醒服务层
        /// </summary>
        private static ActivityNoticeService noticeService = new ActivityNoticeService();
        /// <summary>
        /// 活动订单服务层
        /// </summary>
        private static ActivityBillingService billingService = new ActivityBillingService();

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
            if (request == null||string.IsNullOrEmpty(request.OrderNo))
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

    }
}