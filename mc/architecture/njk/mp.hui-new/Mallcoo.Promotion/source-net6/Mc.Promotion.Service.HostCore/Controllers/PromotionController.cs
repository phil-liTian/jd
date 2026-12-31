using Mc.HF.ContractModels;
using Mc.Promotion.Code;
using Mc.Promotion.Service.ContractModel;
using Mc.Promotion.Service.ContractModel.Activity;
using Mc.Promotion.Service.ContractModel.Promotion;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Promotion.Service.HostCore.Controllers
{
    [Route("[controller]/[action]")]
    public class PromotionController: BaseController
    {
        #region 业务
        private readonly PromotionService proService;
        public PromotionController(PromotionService proService)
        {
            this.proService = proService;
        }
        #endregion

        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PromotionListResponse> GetList(PromotionListRequest request)
        {
            PromotionListResponse result = new PromotionListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await proService.GetList(request);
            return result;
        }

        /// <summary>
        /// 列表（返回数量支持分页）
        /// </summary>
        /// <param name="request"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PromotionListWithTotalResponse> GetListWithTotal(PromotionListWithTotalRequest request)
        {
            PromotionListWithTotalResponse result = new PromotionListWithTotalResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await proService.GetListWithTotal(request);
            return result;
        }

        /// <summary>
        /// 详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PromotionResponse> Get(PromotionRequest request)
        {
            //long uid = 0;
            PromotionResponse result = new PromotionResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await proService.Get(request);
            return result;
        }

        #region 优惠、活动、团购
        /// <summary>
        /// 团购、优惠、活动
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActListResponse> GetActList(GetActListRequest shopRequest)
        {
            return await proService.GetPG_ByShop(shopRequest);
        }
        #endregion


        /// <summary>
        /// 根据优惠ID列表或集团ID查优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PromotionBatchResponse> GetPromotionBatchByIDList(GetPromotionBatchByIDRequest request)
        {
            if (request == null)
            {
                return new PromotionBatchResponse
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = CodeEnum.ParamsError.GetDesc()
                };
            }
            return await proService.GetPromotionListByIDList(request.PromotionIDList, request.GroupID);
        }


        #region HangFire 调用  异步发券
        /// <summary>
        /// HangFire 调用  改为写入hangfire数据，然后由hangfire调用发券
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> PromotionSendCoupon()
        {
            //await proService.PromotionSendCoupon();

            await proService.WriteToHangFire();

            return new ResponseModel();
        }

        #endregion

        #region HangFire调用 发券异常导致数据异常
        /// <summary>
        /// 重置发券任务,减少重试次数【任务执行10分钟还未发券成功的直接更改为领取超时】
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ResetSendCouponTask()
        {
            await proService.ResetTask();

            return new ResponseModel();
        }

        #endregion


        #region hangfire回调方法
        /// <summary>
        /// hangfire回调方法
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JobResponse> HangFireCallSendCoupon(JobRequestInt64 request)
        {
            return await proService.HangFireCallSendCoupon(request: request);
        }

        #endregion

        #region 回滚优惠核心数据
        /// <summary>
        /// 回滚优惠核心数据
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JobResponse> DiscountReset()
        {
            return await proService.DiscountReset();
        }
        #endregion

        #region 查询活动与优惠数据【定制--仅返回ID与状态】
        /// <summary>
        ///  查询活动与优惠数据【定制--仅返回ID、名称与状态】
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PromotionBatchDZResponse> GetBatchByIDList(GetBatchByIDListRequest request)
        {
            return await proService.GetBatchByIDList(request);
        }
        #endregion
    }
}
