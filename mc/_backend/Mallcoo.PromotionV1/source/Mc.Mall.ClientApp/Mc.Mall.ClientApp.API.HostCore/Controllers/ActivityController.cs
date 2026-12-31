using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;
using Mc.Mall.ClientApp.Service;
using System.Web.Http;
using Mc.Mobile.API.Util.Filters;
using Mc.Mall.ClientApp.Service.CacheUtil;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 活动
    /// </summary>
    public class ActivityController: BaseApiController
    {
        /// <summary>
        /// 活动业务数据
        /// </summary>
        private static ActivityService activitySer = new ActivityService();
        /// <summary>
        /// 活动定制业务
        /// </summary>
        private static ActivityDZService activityDZService = new ActivityDZService();

        /// <summary>
        /// 活动业务数据
        /// </summary>
        private static ActivitySecondService activitySecondSer = new ActivitySecondService();
        /// <summary>
        /// 活动开票业务
        /// </summary>
        private static ActivityBillingService billingSer = new ActivityBillingService();
   		/// <summary>
        /// 活动提醒业务
        /// </summary>
        private static ActivityRemindService activityRemindService = new ActivityRemindService();
        /// <summary>
        /// IFS活动业务
        /// </summary>
        private static IFSActivityService ifsFSActivitySer = new IFSActivityService();

        #region 活动详细
        /// <summary>
        /// 活动详细
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActivityResponse> GetActivityInfo(ActivityRequest request)
        {
            long uid = 0;
            ActivityResponse result = new ActivityResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            ResponseModel<long, int> res = new ResponseModel<long, int>();
            if (!string.IsNullOrWhiteSpace(request.UserToken))
            {
                request.UserToken = Mc.Web.Util.XSSHelper.XSSFilter(request.UserToken);
                res = await ClientUser.Auth.CacheClient.UserAuthClient.GetUIDByTokenAsync(request.UserToken.Split(',')[0]);
                if (res.Data > 0)
                {
                    uid = res.Data;
                }
            }
            return await activitySer.GetActivityDetail(request, uid);
        }

        #endregion
        
        #region 查询报名需要填写数据

        /// <summary>
        /// 查询报名需要填写的数据
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ActivitySignInfoResponse> GetSignUpInfo(ActivitySignInfoRequest request)
        {
            var result = new ActivitySignInfoResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await activitySer.GetSignUpInfo(mallID: request.MallID, promotionID: request.PromotionID, uid: UID);

            return result;
        }

        #endregion

        #region 活动报名

        #region 不需要填写报名信息--报名
        /// <summary>
        /// 不需要填写报名信息--报名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ActivitySubmitSignInfoResponse> SignUp(ActivitySignRequest request)
        {
            var result = new ActivitySubmitSignInfoResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.PromotionName = Mc.Web.Util.XSSHelper.XSSFilter(request.PromotionName);
            request.UID = UID;
            request.CompletePay_Url = Util.WebConfig.CompletePay_Url;
            request.Pay_Url = Util.WebConfig.Pay_Url;
            request.Pay_ExpireMintues = Util.WebConfig.Pay_ExpireMintues;
            return await activitySer.ActivitySignUp(request);
            //var resSignUp = await activitySer.SignUp(request);
            //result.Code = resSignUp.Code;
            //result.Message = resSignUp.Message;
            //result.Data = resSignUp.Data != null ? resSignUp.Data.SignResult : false;
            //return result;
        }

        #endregion

        #region 填写报名信息--报名
        /// <summary>
        /// 填写报名信息--报名
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ActivitySubmitSignInfoResponse> ActivitySignUpWithSignInfo(ActivitySignRequest request)
        {
            var result = new ActivitySubmitSignInfoResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.UID = UID;
            request.CompletePay_Url = Util.WebConfig.CompletePay_Url;
            request.Pay_Url = Util.WebConfig.Pay_Url;
            request.Pay_ExpireMintues = Util.WebConfig.Pay_ExpireMintues;
            return await activitySer.ActivitySignUp(request);
        }
        #endregion

        #endregion

        #region 信息确认页
        /// <summary>
        /// 信息确认页
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ActivityInfoConfirmResponse> ActivityInfoConfirm(ActivityInfoConfirmRequest request)
        {
            var result = new ActivityInfoConfirmResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            return await activitySer.GetActivityInfoConfirm(request, userId: UID);
        }

        #endregion

        #region 支付结果查询
        /// <summary>
        /// 支付结果查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ActivityPayResultModelResponse> GetOrderPayState(ActivityPayResultRequest request)
        {
            var result = new ActivityPayResultModelResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            return await activitySer.GetOrderPayState(request: request, payUrl: Util.WebConfig.Pay_Url);
        }

        #endregion 

        #region 场次选择
        /// <summary>
        /// 场次选择
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ActivitySessionResponseModel> GetChoiseSessionList(ActivitySessionRequest request)
        {
            var result = new ActivitySessionResponseModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            return await activitySer.GetChoiseSessionList(request: request, userId: UID);
        }
        #endregion

        #region 活动订单详细
        /// <summary>
        /// 活动订单详细
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ActivityInfoResponse> GetActivitySignDetail(ActivityInfoRequest request)
        {
            var result = new ActivityInfoResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var minutus= Util.WebConfig.Pay_ExpireMintues;
            var payUrl = Util.WebConfig.Pay_Url;
            if (request.Version == 1)
                return await activitySecondSer.GetActivitySignDetail(request: request, userId: UID, minutus: minutus, payUrl: payUrl);
            else
                return await activitySer.GetActivitySignDetail(request, userId: UID, minutus: minutus, payUrl: payUrl);
        }

        #endregion

        #region 报名记录列表
        /// <summary>
        /// 报名记录列表
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ActivitySignListResponse> GetSignList(ActivitySignListRequest request)
        {
            var result = new ActivitySignListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var minutus = Util.WebConfig.Pay_ExpireMintues;
            return await activitySer.GetSignList(request: request, userId: UID, minutus: minutus);
        }
        /// <summary>
        /// 报名记录列表 增加返回页面按钮是否展示
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ActivitySignRecoredResponse> GetSignListV2(ActivitySignListRequest request)
        {
            var result = new ActivitySignRecoredResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var minutus = Util.WebConfig.Pay_ExpireMintues;
            return await activitySer.GetSignListV2(request: request, userId: UID, minutus: minutus);
        }
        #endregion

        //

        #region 获取日历活动数据

        /// <summary>
        /// 返回活动日历报名信息
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ActivityCalendarResponseModel> GetActivityCalendarSignList(ActivityCalendarRequest param)
        {
            var result = new ActivityCalendarResponseModel();
            #region 参数判断
            if (param.MallID<1)
            {
                result.Code = 0;
                result.Message = "商场ID必传";
                return result;
            }

            if (param.IsUseParamDate == 0)
            {
                param.StartTime = DateTime.Now.AddDays(1 - DateTime.Now.Day).Date.AddMonths(-1);

                param.EndTime = DateTime.Now.AddDays(1 - DateTime.Now.Day).Date.AddMonths(2).AddSeconds(-1);
            }
            if(param.EndTime.Day - param.StartTime.Day > 153)
            {
                result.Code = 0;
                result.Message = "查询日期区间不能大于5个月";
                return result;
            }

            if (param.StartTime > param.EndTime)
            {
                result.Code = 0;
                result.Message = "有效时间不正确";
                return result;
            }

            if(UID<1)
            {
                result.Code = 0;
                result.Message = "请登录后再使用";
                return result;
            }

            #endregion

            return await activitySer.GetActivityCalendarSignList(param: param, userId: UID);
        }

        #endregion

        #region 取消订单
        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<CancelActivitySignResponse> CancelOrder(CancelActivitySignRequest request)
        {
            return await activitySer.CancelOrder(request: request,userID:UID);
        }
        #endregion

        #region 活动详细
        /// <summary>
        /// 活动详细
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActivityResponse> GetActivityInfoV2(ActivityRequest request)
        {
            long uid = 0;
            ActivityResponse result = new ActivityResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            ResponseModel<long, int> res = new ResponseModel<long, int>();
            if (!string.IsNullOrWhiteSpace(request.UserToken))
            {
                request.UserToken = Mc.Web.Util.XSSHelper.XSSFilter(request.UserToken);
                uid = await HuiLocalCache<long>.Instance().GetCache($"{request.MallID}_{request.UserToken}_getuidbytokenasync", async () =>
                {
                    res = await ClientUser.Auth.CacheClient.UserAuthClient.GetUIDByTokenAsync(request.UserToken.Split(',')[0]);
                    if (res.Data > 0)
                    {
                        uid = res.Data;
                    }
                    return uid;

                }, seconds: 60);   
                if(uid < 1)
                {
                    res = await ClientUser.Auth.CacheClient.UserAuthClient.GetUIDByTokenAsync(request.UserToken.Split(',')[0]);
                    if (res.Data > 0)
                    {
                        uid = res.Data;
                    }
                    if(uid > 0)
                    {
                        HuiLocalCache<long>.Instance().Set($"{request.MallID}_{request.UserToken}_getuidbytokenasync",uid);
                    }
                }
            }
            return await activitySer.GetActivityDetailV2(request, uid);
        }

        #endregion

        #region 申请退款
        /// <summary>
        /// 申请退款
        /// </summary>
        /// <param name="request">退款入参</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<RefundOrderResponse> RefundOrder(RefundOrderRequest request)
        {
            return await activitySecondSer.RefundOrder(request: request, userID: UID);
        }

        /// <summary>
        /// 申请退款
        /// </summary>
        /// <param name="request">退款入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<RefundOrderResponse> RefundOrderV2(RefundOrderRequest request)
        {
            return await activitySecondSer.RefundOrder(request: request, userID: UID);
        }


        #endregion

        #region 开始报名提醒【活动消息通知功能优化-7559】
        /// <summary>
        /// 开始报名提醒
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ResponseModel> SignStartRemind(SignRemindRequest request)
        {
            return await activityRemindService.SignStartRemind(request: request, userID: UID);
        }
        #endregion

        #region 无需报名活动开始提醒
        /// <summary>
        /// 无需报名活动开始提醒
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ResponseModel> ActivityStartRemind(ActivityStartRemindRequest request)
        {
            return await activityRemindService.ActivityStartRemind(request: request, userID: UID);
        }
        #endregion

        #region 定制报名订单列表

        #region 分类查询
        /// <summary>
        /// 报名记录列表
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ActivitySignListResponse> GetDZSignOrderList(ActivityOrderDZReqeust request)
        {
            var minutus = Util.WebConfig.Pay_ExpireMintues;
            return await activityDZService.GetSignOrderList(request: request, userId: UID, minutus: minutus);
        }
        #endregion

        #region 根据券ID集合查询
        /// <summary>
        /// 报名记录列表
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ActivitySignListResponse> GetDZSignOrderListByCouponIds(ActivityOrderVCodeDZRequest request)
        {
            var minutus = Util.WebConfig.Pay_ExpireMintues;
            return await activityDZService.GetSignOrderListByCouponIds(request: request, userId: UID, minutus: minutus);
        }
        #endregion

        #endregion

		#region 开票列表查询
        /// <summary>
        /// 开票列表查询
        /// </summary>
        /// <param name="request">入参</param>
        [CheckUserToken]
        [HttpPost]
        /// <returns></returns>
        public async Task<ActivityBillingReponse> GetBillingOrderList(ActivityBillingRequest request)
        {
            return await billingSer.GetBillingOrderList(request: request, userID: UID);
        }
        #endregion

        #region 开票
        /// <summary>
        /// 开票
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ActivityToBillingResponse> DoBilling(ActivityToBillingRequest request)
        {
            var hui_url = Util.WebConfig.Hui_Url;
            return await billingSer.DoBilling(request: request, userID: UID,hui_Url:hui_url);
        }
        #endregion

        #region IFS定制

        #region IFS 活动列表
        /// <summary>
        /// IFS定制列表接口
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IFSActivityResponse> GetActivityList(IFSActivityListRquest request)
        {
            return await ifsFSActivitySer.GetActivityList(request: request);
        }
        #endregion

        #region 优惠活动列表
        /// <summary>
        /// 优惠活动列表
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IFSPromotionResponse> GetPromotionList(IFSPromotionListRquest request)
        {
            return await ifsFSActivitySer.GetPromotionList(request: request);
        }
        #endregion

        #endregion

        #region 查询活动、优惠数据
        /// <summary>
        /// 查询活动、优惠数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<InformationResponse> GetInformation(InformationRequest request)
        {
            return await ifsFSActivitySer.GetInformation(request: request);
        }
        #endregion

        #region 数据处理
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> RefundDiscount(RequestModel request)
        {
            return await activitySer.RefundDiscount();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ClearOpTask(RequestModel request)
        {
            return await activitySer.ClearOpTask();
        }


        #endregion
    }
}
