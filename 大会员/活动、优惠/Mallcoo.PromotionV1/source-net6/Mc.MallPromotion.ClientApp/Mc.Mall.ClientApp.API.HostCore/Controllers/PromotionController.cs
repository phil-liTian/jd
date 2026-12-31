using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.CacheUtil;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Raven.Rpc.IContractModel;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 优惠
    /// </summary>
    [Route("[controller]/[action]")]
    [ApiController]
    public class PromotionController : BaseApiController
    {
        #region 业务
        private readonly PromotionSecondService proSecondService;
        private readonly PromotionCategoryService proCateService;
        private readonly PromotionService proService;
        private readonly PromotionSignService proSignService;
        private readonly PromotionReceiveOrderService receiveService;
        private readonly ClientUser.Auth.CacheClient.UserAuthClient userAuthClient;

        public PromotionController(PromotionCategoryService proCateService,
            PromotionService proService, PromotionSignService proSignService,
            PromotionReceiveOrderService receiveService, ClientUser.Auth.CacheClient.UserAuthClient userAuthClient, PromotionSecondService proSecondService)
        {
            this.proCateService = proCateService;
            this.proService = proService;
            this.proSignService = proSignService;
            this.receiveService = receiveService;
            this.userAuthClient = userAuthClient;
            this.proSecondService = proSecondService;
        }
        #endregion

        #region 获取活动与优惠分类数据
        /// <summary>
        ///  获取活动与优惠分类数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<CategoryListResponse> GetCategoryTypeList(GetCategoryRequest request)
        {
            return proCateService.GetCategoryList(request);
        }
        /// <summary>
        ///  获取活动与优惠分类数据【定制】
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public Task<ActivityCategoryListResponse> GetActivityCategoryList(GetCategoryRequest request)
        {
            return proCateService.GetActivityCategoryList(request);
        }
        #endregion

        #region 列表
        /// <summary>
        /// 首页头(图片与一级分类)
        /// </summary>
        /// <param name="request"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<PromotionIndexResponse> GetListIndex(GetPromotionRequest request)
        {
            return proCateService.GetList(request);
        }

        /// <summary>
        /// 首页列表(活动优惠列表)
        /// </summary>
        /// <param name="request"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<PromotionIndexListResponse> GetProIndexList(GetPromotionRequest request)
        {
            return proService.GetProIndexListV2(request);
        }

        /// <summary>香港置地首页活动列表及当前用户可用的筛选标签。</summary>
        [CheckUserToken(IsThrowException = false)]
        [HttpPost]
        public Task<XgzdPromotionIndexListResponse> GetxgzdList(GetPromotionRequest request)
        {
            return proService.GetxgzdList(request, UID);
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<PromotionListResponse> GetList(GetPromotionRequest request)
        {
            return proService.GetList(request);
        }
        /// <summary>
        /// 获取分类列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<Service.ContractModel.ResponseModel<List<PromotionCategoryModel>>> GetCategoryList(GetPromotionRequest request)
        {
            return proCateService.GetCategoryList(request);
        }

        /// <summary>
        /// 获取分类
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="type">用途：1：活动 2：优惠</param>
        /// <returns></returns>
        [HttpPost]
        public Task<Service.ContractModel.ResponseModel<List<PromotionCategoryModel>>> GetCategoryListAll(long mallID, PromotionUsedForType type)
        {
            return proCateService.GetCategoryList(mallID, type);
        }
        #endregion

        #region 优惠活动 详情 券列表

        /// <summary>香港置地：查询当前登录会员的公寓、办公认证状态</summary>
        [CheckUserToken]
        [HttpPost]
        public Task<Service.ContractModel.ResponseModel<PromotionIdentityStatusModel>> GetxgzdIdentityStatus(PromotionIdentityRequest request)
        {
            return Service.Proxy.ZhongHuanIdentityClient.GetStatusAsync(request?.MallID ?? 0, UID);
        }

        #region 详情
        /// <summary>
        /// 详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PromotionResponse> Get(PromotionRequest request)
        {
            long uid = 0;
            PromotionResponse result = new PromotionResponse();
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
                res = await userAuthClient.GetUIDByTokenAsync(request.UserToken.Split(',')[0]);
                if (res.Data > 0)
                {
                    uid = res.Data;
                }
            }

            return await proService.GetPromotionDetail(request, uid);
        }

        /// <summary>
        /// 详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PromotionResponse> GetDetail(PromotionDetailRequest request)
        {
            long uid = 0;
            PromotionResponse result = new PromotionResponse();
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
                res = await userAuthClient.GetUIDByTokenAsync(request.UserToken.Split(',')[0]);
                if (res.Data > 0)
                {
                    uid = res.Data;
                }
            }
            long pid = 0;
            try
            {
                if (Int64.TryParse(request.PromotionID, out pid))
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }
                var pidString = proService.getPromotionIdString(pidStr: request.PromotionID);
                if(pidString != "")
                {
                    if (!Int64.TryParse(pidString, out pid))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }
                }
                else
                {
                    var strDecryptPid = Util.DESHelper.Decrypto(request.PromotionID);
                    if (!Int64.TryParse(strDecryptPid, out pid))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }
                    proService.setPromotionIdString(pidStr:request.PromotionID, pid: pid.ToString());
                }              
            }
            catch
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "优惠ID异常";
                return result;
            }

            var detailRequest = new PromotionRequest();
            detailRequest.MallID = request.MallID;
            detailRequest.PromotionID = pid;
            detailRequest.UserToken = request.UserToken;
            detailRequest.Header = request.Header;

            return await proService.GetPromotionDetail(detailRequest, uid);
        }

        #endregion

        #region 券列表
        /// <summary>
        /// 优惠券列表 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>        
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<List<DiscountModel>>> GetNoLoginDiscountList(PromotionRequest request)
        {
            //return proService.GetDiscountList(request, UID);
            request.UserToken = Mc.Web.Util.XSSHelper.XSSFilter(request.UserToken);
            var result = new Service.ContractModel.ResponseModel<List<DiscountModel>>();
            //var promotionEntity = await proService.GetPromotionByID(request.PromotionID);
            // 查询返回字段ID/MallID/UsedForType/RewardPlanList/CouponSysType/
            var promotionEntity = await proService.GetPromotionByIDIncludeField(request.PromotionID);
            #region 获取优惠券列表 
            if (promotionEntity != null && promotionEntity.UsedForType == Enum.PromotionUsedForType.Promotion)
            {
                if (promotionEntity.RewardPlanList != null && promotionEntity.RewardPlanList.Count > 0)
                {
                    var refidList = promotionEntity.RewardPlanList.Select(x => x.RefID).ToList();
                    //奖励计划(后台选择的奖励)
                    var selRewardPlanList = promotionEntity.RewardPlanList;

                    //获取商场关于卡券系统的配置信息【异步】，增加缓存，减少券的查询
                    var config = await HuiLocalCache<Coupon.API.ContractModel.DTO.V1.CouponConfigModel>.Instance().GetCache($"{promotionEntity.MallID}_GetCouponConfig", async () =>
                    {
                        return await GetCouponConfig(promotionEntity.MallID);
                    }, seconds: 60);
                    if (promotionEntity.CouponSysType == 2 && config.CouponSysType == 2) // 集团券查询
                    {
                        result.Code = 120;
                        result.Message = "没有接入集团券信息";
                        return result;
                    }
                    else
                    {
                        //查询券 GetCouponRuleListSync_Lapp
                        var param = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_LappParam()
                        {
                            MallID = request.MallID,
                            PICMIDList = refidList,
                            UserID = UID
                        };
                        //增加缓存，减少券的查询
                        var cruleList = await HuiLocalCache<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_LappModel>.Instance().GetCache($"{request.PromotionID}_noLogin_GetCouponRuleList_LappAsync", async () =>
                        {
                            return await GetCouponRuleList_LappAsync(param);
                        }, seconds: 60);

                        //获取显示的优惠券列表
                        if (cruleList != null && cruleList.GetCouponRuleList_LappOutList.Count > 0)
                        {
                            try
                            {
                                result.Data = GetDModel_List(cruleList.GetCouponRuleList_LappOutList, promotionEntity.IsShowLeftCouponCount);
                            }
                            catch (Exception ex)
                            { }
                        }
                    }


                }
                else
                {
                    result.Code = CodeEnum.Success.GetValue();
                    result.Message = CodeEnum.Success.Description();
                    return result;
                }
            }
            else
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = CodeEnum.Error.GetDesc();
                return result;
            }
            #endregion
            return result;
        }

        #region 券列表已登录
        /// <summary>
        /// 优惠券列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<List<DiscountModel>>> GetDiscountList(PromotionRequest request)
        {
            //return proService.GetDiscountList(request, UID);
            request.UserToken = Mc.Web.Util.XSSHelper.XSSFilter(request.UserToken);
            var result = new Service.ContractModel.ResponseModel<List<DiscountModel>>();

            // 查询返回字段ID/MallID/UsedForType/RewardPlanList/CouponSysType/,增加缓存edit by wulefu 2022-12-28
            var promotionEntity = await proService.GetPromotionByIDIncludeField(request.PromotionID);
            #region 获取优惠券列表 
            if (promotionEntity != null && promotionEntity.UsedForType == Enum.PromotionUsedForType.Promotion)
            {
                if (promotionEntity.RewardPlanList != null && promotionEntity.RewardPlanList.Count > 0)
                {
                    //奖励计划(后台选择的奖励)
                    var refidList = promotionEntity.RewardPlanList.Select(x => x.RefID).ToList();
                    //var config = await GetCouponConfig(promotionEntity.MallID);
                    //获取商场关于卡券系统的配置信息【异步】，增加缓存，减少券的查询
                    var config = await HuiLocalCache<Coupon.API.ContractModel.DTO.V1.CouponConfigModel>.Instance().GetCache($"{promotionEntity.MallID}_GetCouponConfig", async () =>
                    {
                        return await GetCouponConfig(promotionEntity.MallID);
                    }, seconds: 120);
                    if (promotionEntity.CouponSysType == 2 && config.CouponSysType == 2) // 集团券查询
                    {
                        result.Code = 120;
                        result.Message = "没有接入集团券信息";
                        return result;
                    }
                    else
                    {
                        var param = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_LappParam()
                        {
                            MallID = request.MallID,
                            PICMIDList = refidList,
                            UserID = UID
                        };
                        //增加缓存，减少券的查询
                        var cruleList = await HuiLocalCache<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_LappModel>.Instance().GetCache($"{request.PromotionID}{UID}_GetCouponRuleList_LappAsync", async () =>
                        {
                            return await GetCouponRuleList_LappAsync(param);
                        }, seconds: 5);

                        //获取显示的优惠券列表
                        if (cruleList != null && cruleList.GetCouponRuleList_LappOutList.Count > 0)
                        {
                            try
                            {
                                result.Data = GetDModel_List(cruleList.GetCouponRuleList_LappOutList, promotionEntity.IsShowLeftCouponCount);
                            }
                            catch { }
                            await proService.ApplyUserDayReceiveLimit(promotionEntity, result.Data, UID);
                        }
                    }
                }
                else
                {
                    result.Code = CodeEnum.Success.GetValue();
                    result.Message = CodeEnum.Success.Description();
                    return result;
                }
            }
            else
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = CodeEnum.Error.GetDesc();
                return result;
            }
            #endregion
            return result;
        }
        #endregion

        /// <summary>
        /// 获取可以显示在前台的卡券模板集合【C端接口】【异步】
        /// </summary>
        /// <returns></returns>
        private async Task<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_LappModel> GetCouponRuleList_LappAsync(Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_LappParam param)
        {
            var cruleList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleList_LappAsync(param);

            if (cruleList.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                return cruleList.Data;
            }
            return null;
        }
        private List<DiscountModel> GetDModel_List(List<Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_Lapp_Out> cruleList, bool isShowLeftCouponCount = false)
        {
            var disCountList = new List<DiscountModel>();
            foreach (var item in cruleList)
            {
                var discountModel = new DiscountModel();
                disCountList.Add(discountModel);

                discountModel.CID = item.CVIID;
                discountModel.Type = (int)item.Type;
                discountModel.ID = item.PICMID;
                discountModel.Name = item.Name;
                discountModel.Url = item.CoverImage;
                discountModel.SubTitle = item.Subtitle;
                discountModel.UserGetCount = item.UserGetCount;
                discountModel.UserReceiveCount = item.UserGetCount;
                discountModel.IsLessSurplus = false;
                discountModel.CouponSysType = 1;
                discountModel.IsShowLeftCouponCount = isShowLeftCouponCount;
                #region 有效期
                discountModel.TimeBeginAEnd = item.ValidityDateDesc;
                #endregion

                #region 领取状态判断
                if (item.IsExpire)
                {
                    discountModel.StatusDesc = "已过期";
                    discountModel.Status = -1;
                    continue;
                }
                if (item.StoreOverGount == 0)
                {
                    discountModel.StatusDesc = "已领完";
                    discountModel.Status = 0;
                    continue;
                }
                //计算是否为少量剩余
                int storCount = (item.StoreCount / 10);
                if (item.StoreOverGount <= storCount)
                {
                    discountModel.IsLessSurplus = true;
                }
                //是否已达到每日领取上限
                if (item.TodayIssuedQuantity >= item.EDMaxGet && !item.IsEDMaxGetInfinite)
                {
                    discountModel.StatusDesc = "已达到每日领取上限";
                    discountModel.Status = 4;
                    continue;
                }
                //处于可领取状态
                if (item.ReceiveState == Mc.CouponCenter.Enum.ReceiveState.NotReceive)
                {
                    discountModel.StatusDesc = "未领取";
                    discountModel.Status = 2;
                    continue;
                }
                //是否已达到每人领取上限
                if (item.UserGetCount >= item.EPMaxGetCount && !item.IsEPMaxGetInfinite)
                {
                    discountModel.StatusDesc = "已达到每人领取上限";
                    discountModel.Status = 1;

                    if (item.UserGetCount <= 1)
                    {
                        // 券接口中券ID已不返回,所以直接跳转到券包列表
                        // 前端逻辑 如果用户只领取了一张时则直接跳转到详细 如果多张则跳转列表
                        // 为了让前端H5与小程序不更改，把领取数据改为2 此值前端只用于显示了以及跳转券包判断
                        discountModel.UserGetCount = 2;
                    }

                    continue;
                }
                else
                {
                    //当前用户已领取过至少一次，但还未领完
                    discountModel.StatusDesc = "未领完";
                    discountModel.Status = 3;
                    continue;
                }
                #endregion
            }
            return disCountList;
        }
        #endregion

        #endregion

        #region 活动报名 相关
        /// <summary>
        /// 活动报名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<MyPromotionListResponse> MyPromotionList(MyPromotionRequest request)
        {
            var result = new MyPromotionListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            return await proService.MyPromotionList(request.MallID, UID, request.PageIndex, request.PageSize);
        }
        #endregion

        #region 领券
        /// <summary>
        /// 领券2.0 接口【待废弃，转异步领券】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<CouponResponseModel>> CouponInsert(CouponRequest request)
        {
            #region 信息校验
            Service.ContractModel.ResponseModel<CouponResponseModel> result = new Service.ContractModel.ResponseModel<CouponResponseModel>();
            CouponResponseModel returnModel = new CouponResponseModel();
            returnModel.IsAllSuccess = true;
            result.Data = returnModel;

            if (request == null || request.MallID == 0 || request.PromotionID == 0 || request.RefIDList == "" || UID == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.UserToken = Mc.Web.Util.XSSHelper.XSSFilter(request.UserToken);
            request.RefIDList = Mc.Web.Util.XSSHelper.XSSFilter(request.RefIDList);
            request.PromotionName = Mc.Web.Util.XSSHelper.XSSFilter(request.PromotionName);
            #endregion

            return await proService.CouponInsert(request: request, UID: UID);
        }

        #endregion

        #region 缓存数据
        [CheckUserToken]
        [HttpPost]
        public async Task<Mc.Mall.Service.ContractModel.ResponseModel<int>> GetConfig(PromotionConfigRequest req)
        {
            var config = await GetCouponConfig(req.MallID);
            var result = new Mc.Mall.Service.ContractModel.ResponseModel<int>();
            result.Data = config.CouponSysType;
            return result;
        }

        private async Task<Coupon.API.ContractModel.DTO.V1.CouponConfigModel> GetCouponConfig(long mallId)
        {
            var parm = new Mc.Coupon.API.ContractModel.DTO.V1.GetCouponConfigParam();
            parm.mallID = mallId;

            var result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponConfigAsync(parm);
            if (result.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                return result.Data;
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region 异步领取接口
        /// <summary>
        /// 领券【走后台任务】
        /// </summary>
        /// <param name="request"></param>
        /// <param name="UserID"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<ReceiveCouponResponseModel>> ReceiveCoupon(CouponRequest request)
        {
            #region 信息校验
            Service.ContractModel.ResponseModel<ReceiveCouponResponseModel> result = new Service.ContractModel.ResponseModel<ReceiveCouponResponseModel>();
            ReceiveCouponResponseModel returnModel = new ReceiveCouponResponseModel();
            result.Data = returnModel;

            if (request == null || request.MallID == 0 || request.PromotionID == 0 || request.RefIDList == "" || UID == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.UserToken = Mc.Web.Util.XSSHelper.XSSFilter(request.UserToken);
            request.RefIDList = Mc.Web.Util.XSSHelper.XSSFilter(request.RefIDList);
            request.PromotionName = Mc.Web.Util.XSSHelper.XSSFilter(request.PromotionName);
            #endregion

            // 获取客户端真实IP地址
            string clientIp = GetClientRealIpAddress();
            return await proService.ReceiveCoupon(request: request, UID: UID, clientIp: clientIp);
        }
        #endregion

        #region 查询用户领取记录
        /// <summary>
        /// 查询用户领券记录
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<GetUserReceiveResponse>> GetUserReveiveRecordList(GetUserReceiveRequest param)
        {
            return await proService.GetUserReveiveRecordList(param: param, userID: UID);
        }
        #endregion

        #region 查询用户领取状态
        /// <summary>
        /// 查询用户领取状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<GetReceiveOrderResponse> GetUserReceiveStatus(GetReceiveOrderRequest request)
        {
            return await receiveService.GetUserReceiveStatus(request: request, userID: UID);
        }
        #endregion

        #region 给12569定制接口
        /// <summary>
        /// 详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Discount.Service.ContractModel.ResponseModel<Tuple<string, long>>> GetOnePromotion(long mallID)
        {
            PromotionResponse result = new PromotionResponse();

            return await proService.CreateRefundTask(mallID);
        }

        /// <summary>
        /// 执行一条退款任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<Tuple<string, long>>> ExcuteOneRefundTask(long mallID)
        {
            PromotionResponse result = new PromotionResponse();

            return await proService.ExcuteRefundTask(mallID);
        }

        /// <summary>
        /// 根据场次ID来退
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<Tuple<string, long>> GetOnePromotionBySessionID(long sessionID)
        {
            PromotionResponse result = new PromotionResponse();

            return await proService.CreateRefundTaskBySessionID(sessionID);
        }
        #endregion

        #region 查询优惠日历
        /// <summary>
        /// 查询日历数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetPromotionResponse> GetPromotionCalendar(GetPromotionCalendarRequest request)
        {
            return await proSecondService.GetPromotionCalendar(request: request);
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
    }
}
