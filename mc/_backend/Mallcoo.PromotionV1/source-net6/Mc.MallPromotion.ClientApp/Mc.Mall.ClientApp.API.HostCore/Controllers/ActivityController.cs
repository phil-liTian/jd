using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.CacheUtil;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.ClientApp.Service.ContractModel.Activity;
using Mc.Mall.Code;
using Mc.Mobile.API.Util.Exceptions;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Raven.Rpc.IContractModel;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class ActivityController : BaseApiController
    {
        #region 业务
        private readonly ActivityService activitySer;
        private readonly ActivityDZService activityDZService;
        private readonly ActivitySecondService activitySecondSer;
        private readonly ActivityRemindService activityRemindService;
        private readonly ActivityBillingService billingSer;
        private readonly IFSActivityService ifsFSActivitySer;
        private readonly ClientUser.Auth.CacheClient.UserAuthClient userAuthClient;
        private readonly ActService actService;
        private readonly ActivityFavoriteService activityFavoriteService;
        private readonly ActInfoService actInfoService;

        public ActivityController(ActivityService activitySer, ActivityDZService activityDZService,
            ActivitySecondService activitySecondSer, ActivityRemindService activityRemindService,
            ActivityBillingService billingSer, IFSActivityService ifsFSActivitySer,
            ClientUser.Auth.CacheClient.UserAuthClient userAuthClient, ActService actService, ActivityFavoriteService activityFavoriteService,
            ActInfoService actInfoService)
        {
            this.activitySer = activitySer;
            this.activityDZService = activityDZService;
            this.activitySecondSer = activitySecondSer;
            this.activityRemindService = activityRemindService;
            this.billingSer = billingSer;
            this.ifsFSActivitySer = ifsFSActivitySer;
            this.userAuthClient = userAuthClient;
            this.actService = actService;
            this.activityFavoriteService = activityFavoriteService;
            this.actInfoService = actInfoService;
        }
        #endregion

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
            if (!string.IsNullOrWhiteSpace(request.UserToken))
            {
                request.UserToken = Mc.Web.Util.XSSHelper.XSSFilter(request.UserToken);
                var res = await userAuthClient.GetUIDByTokenAsync(request.UserToken.Split(',')[0]);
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
            // 获取客户端真实IP地址
            string clientIp = GetClientRealIpAddress();
            return await activitySer.ActivitySignUp(request,clientIp: clientIp);
        }

        #endregion

        #region key是否存在
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public bool SessionKeyExists(SessionKeyExistsRequest request)
        {
            return activitySer.KeyExists(request.SessionKey);
            //public void KeyExists(string sessionKey)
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
            // 获取客户端真实IP地址
            string clientIp = GetClientRealIpAddress();
            return await activitySer.ActivitySignUp(request,clientIp:clientIp);
        }
        #endregion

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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ActivitySessionResponseModel> GetSimpleChoiseSessionList(ActivitySessionRequest request)
        {
            var result = new ActivitySessionResponseModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            return await activitySer.GetSimpleChoiseSessionList(request: request, userId: UID);
        }

        /// <summary>
        /// 获取日期下的场次信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<SimpleDateSessionListResponse> GetSimpleChoiseSessionListByDate(ActivitySimpleSessionRequest request)
        {
            return await activitySer.GetSimpleChoiseSessionListByDate(request: request, userId: UID);            
        }
        /// <summary>
        /// 检查场次剩余数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<CheckSessionResponse> CheckSession(CheckSessionRequest request)
        {
            return await activitySer.CheckSession(request,userId:UID);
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
            var minutus = Util.WebConfig.Pay_ExpireMintues;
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

        /// <summary>
        /// 香港置地报名记录列表
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<XGZDSignListResponse> GetXGZDSignList(XGZDSignListRequest request)
        {
            var result = new XGZDSignListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var minutus = Util.WebConfig.Pay_ExpireMintues;
            return await activitySer.GetXGZDSignList(request: request, userId: UID, minutus: minutus);
        }
        #endregion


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
            if (param.MallID < 1)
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
            if (param.EndTime.Day - param.StartTime.Day > 153)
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

            if (UID < 1)
            {
                result.Code = 0;
                result.Message = "请登录后再使用";
                return result;
            }

            #endregion

            return await activitySer.GetActivityCalendarSignList(param: param, userId: UID);
        }

        /// <summary>按往期回顾和用户身份返回香港置地活动日历。</summary>
        [CheckUserToken]
        [HttpPost]
        public async Task<ActivityCalendarResponseModel> GetxgzdActivityCalendarSignList(ActivityCalendarRequest param)
        {
            if (param == null || param.MallID < 1)
            {
                return new ActivityCalendarResponseModel { Code = 0, Message = "商场ID必传" };
            }

            if (UID < 1)
            {
                return new ActivityCalendarResponseModel { Code = 0, Message = "请登录后再使用" };
            }

            if (param.IsUseParamDate == 0)
            {
                var today = DateTime.Today;
                var monthStart = today.AddDays(1 - today.Day);
                param.StartTime = monthStart.AddMonths(-1);
                param.EndTime = monthStart.AddMonths(2).AddSeconds(-1);
            }

            if (param.StartTime == default || param.EndTime == default || param.StartTime > param.EndTime)
            {
                return new ActivityCalendarResponseModel { Code = 0, Message = "有效时间不正确" };
            }

            if ((param.EndTime.Date - param.StartTime.Date).Days > 153)
            {
                return new ActivityCalendarResponseModel { Code = 0, Message = "查询日期区间不能大于5个月" };
            }

            return await activitySer.GetXgzdActivityCalendarSignList(param, UID);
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
            return await activitySer.CancelOrder(request: request, userID: UID);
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
                    res = await userAuthClient.GetUIDByTokenAsync(request.UserToken.Split(',')[0]);
                    if (res.Data > 0)
                    {
                        uid = res.Data;
                    }
                    else
                    {
                        throw new UserTokenErrorException();
                    }
                    return uid;

                }, seconds: 60);
                if (uid < 1)
                {
                    res = await userAuthClient.GetUIDByTokenAsync(request.UserToken.Split(',')[0]);
                    if (res.Data > 0)
                    {
                        uid = res.Data;
                    }
                    else
                    {
                        throw new UserTokenErrorException();
                    }
                    if (uid > 0)
                    {
                        HuiLocalCache<long>.Instance().Set($"{request.MallID}_{request.UserToken}_getuidbytokenasync", uid);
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
            return await billingSer.DoBilling(request: request, userID: UID, hui_Url: hui_url);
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

        #region 获取客户端真实IP地址
        /// <summary>
        /// 获取客户端真实IP地址
        /// </summary>
        /// <returns>客户端IP地址</returns>
        private string GetClientRealIpAddress()
        {
            var httpContext = HttpContext;
            if (httpContext == null)
                return string.Empty;

            // 首先检查X-Forwarded-For头，这是在代理服务器后获取真实IP的标准方式
            var forwardedFor = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedFor))
            {
                // X-Forwarded-For可能包含多个IP，第一个是原始客户端IP
                var ips = forwardedFor.Split(',', StringSplitOptions.RemoveEmptyEntries);
                if (ips.Length > 0)
                {
                    return ips[0].Trim();
                }
            }

            // 检查X-Real-IP头，这是另一种常见的代理头
            var realIp = httpContext.Request.Headers["X-Real-IP"].FirstOrDefault();
            if (!string.IsNullOrEmpty(realIp))
            {
                return realIp.Trim();
            }

            // 检查CF-Connecting-IP头，这是Cloudflare使用的头
            var cfConnectingIp = httpContext.Request.Headers["CF-Connecting-IP"].FirstOrDefault();
            if (!string.IsNullOrEmpty(cfConnectingIp))
            {
                return cfConnectingIp.Trim();
            }

            // 最后，使用直接连接的远程IP地址
            return httpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty;
        }
        #endregion

        #region 活动报名成功数量

        #endregion

        #region 查询用户是否需要提醒
        /// <summary>
        /// 查询用户是否需要提醒
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetRemindResponse> GetRemind(GetRemindRequest request)
        {
            // 调用服务方法
            return await actService.GetIsNeedSignRecordRemind(request, UID);
        }

        /// <summary>
        /// 标记提醒已读
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> Read(GetRemindRequest request)
        {
            // 调用服务方法
            return await actService.Read(request, UID);
        }
        #endregion

        #region 活动收藏
        /// <summary>
        /// 收藏活动
        /// </summary>
        /// <param name="request">收藏请求</param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ActivityFavoriteResponse> AddFavorite(ActivityFavoriteRequest request)
        {
            return await activityFavoriteService.AddFavorite(request, UID);
        }

        /// <summary>
        /// 取消收藏活动
        /// </summary>
        /// <param name="request">取消收藏请求</param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<CancelActivityFavoriteResponse> CancelFavorite(CancelActivityFavoriteRequest request)
        {
            return await activityFavoriteService.CancelFavorite(request, UID);
        }

        /// <summary>
        /// 获取活动收藏列表
        /// </summary>
        /// <param name="request">收藏列表请求</param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetActivityFavoriteListResponse> GetFavoriteList(GetActivityFavoriteListRequest request)
        {
            return await activityFavoriteService.GetFavoriteList(request, UID);
        }
        #endregion

        /// <summary>香港置地活动收藏列表，按收藏时间倒序，保留结束与禁用活动。</summary>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetXgzdFavoriteListResponse> GetxgzdFavoriteList(GetActivityFavoriteListRequest request)
        {
            return await activityFavoriteService.GetxgzdFavoriteList(request, UID);
        }

        #region 星天地活动列表查询
        /// <summary>
        /// 星天地活动列表查询
        /// </summary>
        /// <param name="request">查询请求</param>
        /// <returns></returns>
        [HttpPost]        
        public async Task<GetXtdActListResponse> GetXtdActList(GetXtdActListRequest request)
        {
            return await actInfoService.GetXtdActList(request);
        }
        #endregion

    }
}
