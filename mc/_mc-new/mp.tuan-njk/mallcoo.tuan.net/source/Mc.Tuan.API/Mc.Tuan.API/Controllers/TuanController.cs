using Mc.ClientUser.Auth.CacheClient;
using Mc.Mall.Code;
using Mc.Mobile.API.Util.Filters;
using Mc.Tuan.AllClientService;
using Mc.Tuan.API.ContractModel.Category;
using Mc.Tuan.API.ContractModel.Coupon;
using Mc.Tuan.API.ContractModel.Dto;
using Mc.Tuan.API.ContractModel.Group;
using Mc.Tuan.API.ContractModel.TuanDetail;
using Mc.Tuan.API.ContractModel.TuanList;
using Mc.Tuan.API.Util;
using Mc.Tuan.Code;
using Mc.Tuan.Enum;
using Mc.Tuan.Service;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.Util;
using Mc.Tuan.Util.Cache;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Raven.Rpc.IContractModel;

namespace Mc.Tuan.API.Controllers
{
    public class TuanController : BaseApiController
    {
        ITuanQueryService _tuanQueryService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanQueryService>();
        ITuanService _tuanService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanService>();
        ITuanSettingService _tuanSettingService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanSettingService>();
        readonly IApplyMsgService _msgService = GlobalAppContext.ServiceProvider.GetRequiredService<IApplyMsgService>();
        readonly Log _log = new Log(nameof(TuanController));
        IOrderCommonService _orderCommonService = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderCommonService>();
        private ClientUserService clientUserService  = GlobalAppContext.ServiceProvider.GetRequiredService<ClientUserService>();
        private IUserRiskService userRiskService = GlobalAppContext.ServiceProvider.GetRequiredService<IUserRiskService>();

        private UserAuthClient  userAuthClient = GlobalAppContext.ServiceProvider.GetRequiredService<UserAuthClient>();


        /// <summary>
        /// 团购列表页查询接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public async Task<TuanListResponse> List(TuanListRequest request)
        {
            TuanListResponse result = new TuanListResponse();
            result = await TradeCache.Instance().GetCache(request.GetCacheKey(), async () =>
            {
                return await _tuanQueryService.GetTuanList(request);
            }, 5, request.PageIndex < 3);

            if (result.Code == APIResponseCode.Success.GetValue())
            {
                var globalconfig = await _tuanQueryService.GetGlobalConfig(request.MallId);
                result.Data.TuanListType = globalconfig == null ? 0 : (int)globalconfig.TuanListType;
                result.Data.ServerTime = Tuan.Util.Common.ConvertDateTimeInt(DateTime.Now);
                result.Data.ShowSoldout = globalconfig == null ? false : globalconfig.ShowSoldout;
                result.Data.TuanImageShowType = globalconfig == null || globalconfig.ImageShowType == TuanImageShowType.None ? 1 : (int)globalconfig.ImageShowType;
                return result;
            }
            else
            {
                return new TuanListResponse() { Code = result.Code, Message = result.Message };
            }
        }

        /// <summary>
        /// 查询团购的分类列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public async Task<ResponseModel<CategoryListResponse, int>> CategoryList(CategoryListRequest request)
        {
            ResponseModel<CategoryListResponse, int> result = new ResponseModel<CategoryListResponse, int>()
            {
                Code = 1,
                Data = new CategoryListResponse()
                {
                    List = new List<CategoryDto>()
                }
            };
            var categoryList = await _tuanQueryService.CategoryList(request.MallId);
            result.Data.List = categoryList;
            return result;
        }

        /// <summary>
        /// 查询团购的分类列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public async Task<CategoryItemListResponse> GetTuanCategoryList(CategoryListRequest request)
        {
            var result = new CategoryItemListResponse();
            result.Data = new CategoryItemListModel();
            if (request == null || request.MallId < 1)
            {
                result.Code = 2;
            }
            var categoryList = await _tuanQueryService.CategoryList(request.MallId);
            if (categoryList != null && categoryList.Count > 0)
            {
                result.Data.Categories = categoryList;
            }
            return result;
        }


        /// <summary>
        /// 检查用户的会员属性是否满足
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        [CheckUserToken]
        public async Task<CheckUserMemberResponse> CheckUserMember(CheckUserMemberRequest request)
        {
            CheckUserMemberResponse res = new CheckUserMemberResponse();
            res.Data = new CheckUserMemberModel();
            List<KeyValuePair<string, DateTime>> eventTimes = null;
            if (request._diag)
                eventTimes = DiagnoseHelper.CreateEventTimes();
            request.UserID = UID;
            var checkResult = await _tuanQueryService.CheckUserMember(request, eventTimes);
            if (request._diag)
                checkResult.Message = DiagnoseHelper.PrintEventTimes(eventTimes);
            return checkResult;
        }

        /// <summary>
        /// 团购详情页查询接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public async Task<TuanDetailResponse> Detail(TuanDetailRequest request)
        {
            if (!MutilMallFilter.checkMall(request.MallId,Request))
            {
                return new TuanDetailResponse() { Code = APIResponseCode.SourceForbidden.GetValue(), Message = APIResponseCode.SourceForbidden.GetDesc() };
            }

            List<KeyValuePair<string, DateTime>> eventTimes = null;
            if (request._diag)
            {
                eventTimes = DiagnoseHelper.CreateEventTimes();
            }
            var result = await _tuanQueryService.GetTuanDetail(request.MallId, request.TuanId, true);
            if (result.Code != APIResponseCode.Success.GetValue())
            {
                return new TuanDetailResponse() { Code = result.Code, Message = result.Message };
            }

            var tuan = result.Data.Item1;

            bool isLimit = tuan.BuyLimitParams.GeneralBuyLimit > 0;
            int buyLimit = tuan.BuyLimitParams.GeneralBuyLimit;
            var applied = false;
            long uid = 0;
            string extraChanceDesc = "";
            var res = await userAuthClient.GetUIDByTokenAsync(UserToken, ProjectType);
            if (res.Data > 0)
                uid = res.Data;
            bool displayRefund = false;
            if (tuan.CanRefund || tuan.ExpireAutoRefund)
            {
                //这个地方可以缓存1分钟
                var refundRes = await _tuanQueryService.GetRefundReadme(request.MallId);
                displayRefund = refundRes.Code == (int)APIResponseCode.Success && !string.IsNullOrEmpty(refundRes.Data);
            }

            //获取营销活动详情,以缓存5秒
            tuan = await _tuanQueryService.GetActivityDetail(tuan, request.MallId);
            //如果团购没有开始，查询是否设置开团提醒
            if (uid > 0 && (Mc.Tuan.Util.Common.StampToDateTime(tuan.BeginTime.ToString()) - DateTime.Now).TotalSeconds > 60)
            {
                applied = await _msgService.Exists(uid, request.TuanId, tuan.Version, tuan.BeginTime);
            }
            //获取全局配置
            var globalConfig = await _tuanQueryService.GetGlobalConfig(request.MallId);

            return new TuanDetailResponse()
            {
                Code = result.Code,
                Message = request._diag ? DiagnoseHelper.PrintEventTimes(eventTimes) : result.Message,
                Data = new TuanDetailModel()
                {
                    ServerTime = Tuan.Util.Common.ConvertDateTimeInt(DateTime.Now),
                    StrServerTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    Tuan = tuan,
                    TuanGoods = result.Data.Item2,
                    IsLimit = isLimit,
                    BuyLimit = buyLimit,
                    DisplayRefund = displayRefund,
                    NewPay = _tuanSettingService.UseNewPay(request.MallId),
                    Applied = applied,
                    ExtraChanceDesc = extraChanceDesc,
                    TuanImageShowType = globalConfig == null || globalConfig.ImageShowType == TuanImageShowType.None ? 1 : (int)globalConfig.ImageShowType
                }
            };
        }

        /// <summary>
        /// 团购商品确定提交接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        [CheckUserToken]
        public async Task<TuanConfirmDetailResponse> DetailConfirm(TuanDetailRequest request)
        {
            //获取团购
            var tuanResult = await _tuanQueryService.GetTuanDetailConfirm(request.MallId, request.TuanId);
            //判断下单接口的逻辑
            userRiskService.AnalysisResponse(request.MallId, UID, tuanResult.Code);
            if (tuanResult.Code != APIResponseCode.Success.GetValue())
            {
                return new TuanConfirmDetailResponse() { Code = tuanResult.Code, Message = tuanResult.Message };
            }
            var tuan = tuanResult.Data;

            //转换实体
            TuanDetailDto tuanDetailDto = tuan.ConvertDto();
            int buyLimit = 0;
            long totalScore = 0;

            bool isBuyChanceLimit = false;
            int buyChanceTotalLimit = 0;
            int canUseBuyChance = 0;

            bool isOpenBuyerMsg = true;
            //是否开启限购
            bool isOpenBuyLimit = false;
            if (tuan.BuyLimitParams != null && tuan.BuyLimitParams.IsSetLimit())
            {
                isOpenBuyLimit = true;
            }

            //判断是否属于营销活动机会购
            var checkBuyChanceActivity = await _tuanQueryService.CheckBuyChanceForMarketing(request.MallId, request.TuanId);
            if (checkBuyChanceActivity != null && checkBuyChanceActivity.Data != null && checkBuyChanceActivity.Data.IsBuyChanceLimit == true)
            {
                isBuyChanceLimit = true;
            }

            //全局限购以及周期性限购,单笔限购
            if (isOpenBuyLimit)
            {
                var buyLimitDto = await _tuanService.GetTuanUserBuyLimitAsync(tuan, UID);
                buyLimit = buyLimitDto.BuyableQuantity;
            }
            tuanDetailDto.BuyLimitParams.BuyableQuantity = buyLimit;
            tuanDetailDto.BuyLimitParams.IsOpenLimit = isOpenBuyLimit;

            if (isBuyChanceLimit)
            {
                var buyChanceActivityInfo = await _tuanQueryService.GetBuyChanceMarketingInfo(request.MallId, request.TuanId, UID);
                if (buyChanceActivityInfo != null && buyChanceActivityInfo.Data != null)
                {
                    buyChanceTotalLimit = buyChanceActivityInfo.Data.BuyChanceTotalLimit;
                    canUseBuyChance = buyChanceActivityInfo.Data.CanUseBuyChance;
                }
            }

            //废除detailDto中的是否可以使用积分抵扣的内容，逻辑不是很严谨
            tuanDetailDto.IsAllowScoreDeduct = false;
            if (tuan.IsAllowScoreDeduct && request.DataSource.HasValue && request.DataSource == 10)
            {
                tuanDetailDto.IsAllowScoreDeduct = true;
                //查询不出来的积分情况，目前是给0
                var card = await clientUserService.GetMallCard(request.MallId, UID, true);
                if (card.Code == 1 && card.Data != null)
                {
                    totalScore = Convert.ToInt64(card.Data.Bonus);
                }
            }

            //获取全局配置
            var globalconfig = await _tuanQueryService.GetGlobalConfig(request.MallId);
            //是否展示买家留言
            if (globalconfig != null && globalconfig.IsOpenBuyerMsg.HasValue && globalconfig.IsOpenBuyerMsg == false)
            {
                isOpenBuyerMsg = false;
            }

            return new TuanConfirmDetailResponse()
            {
                Code = tuanResult.Code,
                Message = tuanResult.Message,
                Data = new TuanConfirmDetailModel()
                {
                    Tuan = tuanDetailDto,
                    IsLimit = isOpenBuyLimit,
                    BuyLimit = buyLimit,
                    TotalScore = totalScore,
                    IsBuyChanceLimit = isBuyChanceLimit,
                    BuyChanceTotalLimit = buyChanceTotalLimit,
                    CanUseBuyChance = canUseBuyChance,
                    IsOpenBuyerMsg = isOpenBuyerMsg,
                }
            };
        }

        /// <summary>
        /// 团购详情快照查询接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public async Task<TuanDetailSnapshotResponse> DetailSnapshot(TuanDetailSnapshotRequest request)
        {
            var result = await _tuanQueryService.GetTuanDetailSnapshot(request);
            if (result.Data != null)
            {
                result.Data.NewPay = _tuanSettingService.UseNewPay(request.MallId);
            }
            return result;
        }

        /// <summary>
        /// 团购分享信息查询接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public async Task<ShareResponse> Share(ShareRequest request)
        {
            //request = new ShareRequest() { MallId = 100081, TuanId = 9 };

            var result = await _tuanQueryService.GetTuanShare(request.MallId, request.TuanId);
            if (result.Code == APIResponseCode.Success.GetValue())
            {
                var response = new ShareResponse()
                {
                    Code = result.Code,
                    Message = result.Message,
                    Data = new ShareModel()
                    {
                        Picture = result.Data.SharePicture,
                        Title = result.Data.ShareTitle,
                        Content = result.Data.ShareContent,
                    }
                };
                return response;
            }
            else
            {
                return new ShareResponse() { Code = result.Code, Message = result.Message };
            }
        }

        /// <summary>
        /// 团购券详情接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public async Task<RuleDetailResponse> CouponDetail(RuleDetailRequest request)
        {
            //request = new RuleDetailRequest() { MallId = 10008, CVRID = 301 };

            var result = await _tuanQueryService.GetCouponDetail(request.MallId, request.CVRID);
            if (result.Code == APIResponseCode.Success.GetValue())
            {
                return new RuleDetailResponse()
                {
                    Code = result.Code,
                    Message = result.Message,
                    Data = new RuleDetailModel()
                    {
                        TuanGoodDetail = result.Data,
                    }
                };
            }
            else
            {
                return new RuleDetailResponse() { Code = result.Code, Message = result.Message };
            }
        }

        /// <summary>
        /// 团购退款说明查询接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public async Task<RefundReadmeResponse> RefundReadme(RefundReadmeRequest request)
        {
            var result = await _tuanQueryService.GetRefundReadme(request.MallId);

            return result;
        }

        /// <summary>
        /// 获取正在拼单的拼单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public async Task<GroupFoundListResponse> GetGroupOrderList(GroupFoundListRequest request)
        {
            var result = await _tuanQueryService.GetGroupOrderList(request.MallId, request.TuanId, request.UserId, request.Count);
            int totalNumber = await _tuanQueryService.GetSpellingPerpleNumber(request.MallId, request.TuanId);
            return new GroupFoundListResponse()
            {
                Code = result.Code,
                Data = new GroupFoundListModel()
                {
                    ServerTime = Tuan.Util.Common.ConvertDateTimeInt(DateTime.Now),
                    GroupOrders = result.Data,
                    TotalOfferedNumber = totalNumber
                }
            };
        }

        /// <summary>
        /// 获取拼团详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public async Task<GroupDetailResponse> GetGroupDetail(GroupDetailRequest request)
        {
            var result = await _tuanQueryService.GetGroupOrderDetail(request.MallId, request.TuanId, request.GroupId, request.UserId);
            return new GroupDetailResponse()
            {
                Code = result.Code,
                Data = new GroupDetailModel()
                {
                    ServerTime = Tuan.Util.Common.ConvertDateTimeInt(DateTime.Now),
                    GroupInfo = result.Data
                }
            };
        }

        /// <summary>
        /// 验证营销活动限制
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<CheckActivityLimitResponse> CheckMarketActivityLimit(CheckActivityLimitRequest request)
        {
            CheckActivityLimitResponse res = new CheckActivityLimitResponse();
            res.Data = new CheckActivityLimitModel();
            request.UserID = UID;

            var tuan = await _tuanQueryService.GetTuanAsync(request.TuanID, true);

            #region 全局限购以及周期性限购
            //是否开启限购
            if (tuan.BuyLimitParams != null && (tuan.BuyLimitParams.GeneralBuyLimit > 0 || tuan.BuyLimitParams.DayBuyLimit > 0 || tuan.BuyLimitParams.WeekBuyLimit > 0 || tuan.BuyLimitParams.MonthBuyLimit > 0))
            {
                var buyLimitDto = await _tuanService.GetTuanUserBuyLimitAsync(tuan, request.UserID);

                if (buyLimitDto != null && buyLimitDto.BuyableQuantity <= 0)
                {
                    if (buyLimitDto.buyLimitType == BuyLimitType.General || buyLimitDto.buyLimitType== BuyLimitType.SingleBuyLimit)
                    {
                        res.Code = APIResponseCode.BuyLimit.GetValue();
                        res.Message = APIResponseCode.BuyLimit.GetDesc();
                    }
                    else
                    {
                        res.Code = APIResponseCode.CyclicBuyLimit.GetValue();
                        res.Message = string.Format(APIResponseCode.CyclicBuyLimit.GetDesc(), buyLimitDto.buyLimitType.GetDesc(), buyLimitDto.BuyLimitQuantity);
                    }
                    return res;
                }
            }
            #endregion

            var result = await _tuanQueryService.CheckMarketActivityLimit(request);
            res.Data = result.Data;
            if (result.Code != APIResponseCode.Success.GetValue())
            {
                res.Code = result.Code;
                res.Message = result.Message;
            }
            return res;
        }

        /// <summary>
        /// 团购首页分享信息查询接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public async Task<ShareResponse> TuanHomeShare(ShareRequest request)
        {
            var result = await _tuanQueryService.GetTuanHomeShare(request.MallId);
            if (result.Code == APIResponseCode.Success.GetValue())
            {
                var response = new ShareResponse()
                {
                    Code = result.Code,
                    Message = result.Message,
                    Data = new ShareModel()
                    {
                        Picture = result.Data.SharePicture,
                        Title = result.Data.ShareTitle,
                        Content = result.Data.ShareContent,
                    }
                };
                return response;
            }
            else
            {
                return new ShareResponse() { Code = result.Code, Message = result.Message };
            }
        }

        /// <summary>
        /// H5团购分享信息查询接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public async Task<ShareResponse> HFiveShare(ShareRequest request)
        {
            //request = new ShareRequest() { MallId = 100081, TuanId = 9 };

            var result = await _tuanQueryService.GetTuanShare(request.MallId, request.TuanId);
            if (result.Code == APIResponseCode.Success.GetValue())
            {
                var response = new ShareResponse()
                {
                    Code = result.Code,
                    Message = result.Message,
                    Data = new ShareModel()
                    {
                        Picture = result.Data.HSharePicture,
                        Title = result.Data.HShareTitle,
                        Content = result.Data.HShareContent,
                    }
                };

                if (string.IsNullOrEmpty(response.Data.Title) || string.IsNullOrEmpty(response.Data.Picture))
                {
                    var tuan = await _tuanQueryService.GetTuanAsync(request.TuanId, true);
                    if (tuan != null)
                    {
                        if (string.IsNullOrEmpty(response.Data.Title))
                            response.Data.Title = tuan.Name;
                        if (string.IsNullOrEmpty(response.Data.Picture))
                            response.Data.Picture = string.IsNullOrEmpty(tuan.SmallImage) ? tuan.BigImage : tuan.SmallImage;
                    }
                }

                return response;
            }
            else
            {
                return new ShareResponse() { Code = result.Code, Message = result.Message };
            }
        }

        [HttpGet]
        [HttpPost]
        public async Task<TuanByShopResponse> GetTuanByShopList(GetTuanByShopRequest request)
        {
            return await _tuanService.GetTuanByShop(request);
        }

        #region 获取提醒信息
        /// <summary>
        /// 查询用户是否需要提醒
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetRemindResponse> GetRemind(GetRemindRequest request)
        {
            return await _tuanService.GetIsNeedSignRecordRemind(request, UID);
        }
        #endregion

        #region 标记
        /// <summary>
        /// 标记
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Tuan.API.ContractModel.ResponseModel> Read(GetRemindRequest request)
        {
            return await _tuanService.Read(request:request,UID);
        }
        #endregion


    }
}
