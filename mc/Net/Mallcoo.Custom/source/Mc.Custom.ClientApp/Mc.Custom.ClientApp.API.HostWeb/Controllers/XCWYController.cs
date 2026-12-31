using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.MemberCard;
using Mc.Custom.ClientApp.Service.ContractModel.XC;
using Mc.Custom.ClientApp.Service.ContractModel.XCWY;
using Mc.Custom.ClientApp.Service.ContractModel.XCWY.CMember;
using Mc.Custom.ClientApp.Service.ContractModel.XCWY.Model;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 新城吾悦接口
    /// </summary>
    public class XCWYController : BaseController<XCWYService>
    {
        #region 报名配置
        [HttpPost]
        public async Task<ApplyConfigResponse> GetApplyConfigByMallID(ApplyRequest request)
        {
            var res = await baseBusiness.GetApplyConfigByMallID(request);
            return res;
        }
        #endregion

        #region 报名信息
        [HttpPost]
        [CheckUserToken]
        public async Task<ApplyResponse> GetApplyMessage(ApplyRequest request)
        {
            request.UserID = UID;
            var res = await baseBusiness.GetApplyMessage(request);
            return res;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<ApplyMessageResponse> SaveApplyMessage(SaveApplyRequest request)
        {
            request.UserID = UID;
            var res = await baseBusiness.SaveApplyMessage(request);
            return res;
        }

        /// <summary>
        /// 奖励游戏机会
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> RewardGames(ApplyRequest request)
        {
            request.UserID = UID;
            var res = await baseBusiness.RewardGames(request);
            return res;
        }
        #endregion


        #region WJWY 武进吾悦广场扫码导航获取配置
        [HttpPost]
        public async Task<QRNavigatorConfigResponse> GetQRNavConfig(QRNavigatorConfigRequest request)
        {
            var res = await baseBusiness.GetQRNavConfig(request);
            return res;
        }
        [HttpPost]
        public async Task<ResponseModel<string>> GetMapSvg(QRNavigatorConfigRequest request)
        {
            var res = await baseBusiness.GetMapSvg(request);
            return res;

        }
        [HttpPost]
        public async Task<BizInfoResponse> GetMapInfo(QRNavigatorConfigRequest request)
        {
            var res = await baseBusiness.GetMapInfo(request);
            return res;

        }
        [HttpPost]
        public async Task<BizInfoResponse> GetBizMapLocation(QRNavigatorConfigRequest request)
        {
            var res = await baseBusiness.GetBizMapLocation(request);
            return res;

        }
        #endregion


        #region 无牌进出场接口
        /// <summary>
        /// 无牌进出场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<NoCarNotifyResponse> NoCarNotify(NoCarNotifyRequest request)
        {
            var res = await baseBusiness.NoCarNotify(request);
            if (request.Type == 2 && res.Code == 1 && res.Data != null)
            {
                // 增加判断是否需要登录
                var need_login = await MallExtentionConfigService.GetMallExtentionConfigHasDefaultCache(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                {
                    MallID = request.MallID,
                    ConfigKey = "NoPlateCarNeedLogin"
                });
                if (need_login.Code == 1 && need_login.Data != null && need_login.Data.ConfigValue == "1")
                {
                    res.Data.NeedLogin = true;
                }

                var use_barcode_field = await MallExtentionConfigService.GetMallExtentionConfigHasDefaultCache(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                {
                    MallID = request.MallID,
                    ConfigKey = "UseBarCodeField"//使用barcode字段传值
                });
                if (use_barcode_field.Code == 1 && use_barcode_field.Data != null && use_barcode_field.Data.ConfigValue == "1")
                {
                    res.Data.UseBarCode = true;
                }
            }
            return res;
        }

        /// <summary>
        /// 无牌车入场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<NoCarNotifyResponse> UnlicensedCarIn(NoCarNotifyRequest request)
        {
            return await baseBusiness.UnlicensedCarInOrOut(request);
        }

        /// <summary>
        /// 无牌车出场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<NoCarNotifyResponse> UnlicensedCarOut(NoCarNotifyRequest request)
        {
            var res = await baseBusiness.UnlicensedCarInOrOut(request);
            if (request.Type == 2 && res.Code == 1 && res.Data != null)
            {
                // 增加判断是否需要登录
                var need_login = await MallExtentionConfigService.GetMallExtentionConfigHasDefaultCache(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                {
                    MallID = request.MallID,
                    ConfigKey = "NoPlateCarNeedLogin"
                });
                if (need_login.Code == 1 && need_login.Data != null && need_login.Data.ConfigValue == "1")
                {
                    res.Data.NeedLogin = true;
                }
            }
            return res;
        }

        /// <summary>
        /// 登陆后的无牌车展示页面
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> NoCarResult(NoCarNotifyRequest request)
        {
            return await baseBusiness.NoCarResult(request);
        }
        #endregion

        #region 查询实时车牌
        /// <summary>
        /// 查询出口处实时车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<NoCarNotifyResponse> GetRealTimePlateNo(NoCarNotifyRequest request)
        {
            return await baseBusiness.GetRealTimePlateNo(request);
        }
        #endregion

        #region 出口处二码合二为一
        /// <summary>
        /// 合二为一
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<NoCarNotifyResponse> GetOutPlateNo(NoCarNotifyRequest request)
        {
            return await baseBusiness.GetOutPlateNo(request);
        }
        #endregion

        #region 智齿接口
        [HttpPost]
        public async Task<GetZCAuthResponse> GetUID(GetZCAuthRequest request)
        {
            return await XCWYService.GetUID(request, Util.Config.EnvironmentType);
        }

        [HttpPost]
        public async Task<GetMallCardDetailResponse> GetDetail(GetMallCardDetailRequest request)
        {
            return await XCWYService.GetDetial(request, Util.Config.EnvironmentType);
        }
        #endregion

        #region 新城集团切换商场定制

        /// <summary>
        /// 新城集团切换商场定制
        /// 返回城市拼音首字母
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<MallsResponse>>> GroupMalls(MallsRequest request)
        {
            return await GetResult(baseBusiness.GetMalls, request);
        }
        #endregion
        /// <summary>
        /// 新城获取会员升级要求
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<UpgradeDifferenceModel>> UpgradeDifference(ConfigKeyRequest request)
        {
            return await GetResult(base.baseBusiness.UpgradeDifference, request);
        }
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<UpgradeDifferenceModelV2>> UpgradeDifferenceV2(ConfigKeyRequest request)
        {
            return await GetResult(base.baseBusiness.UpgradeDifferenceV2, request);
        }

        
        /// <summary>
        /// 新城获取会员升级要求
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckUserToken]
        public async Task<ResponseModel<List<CardDetail>>> HierarchicalPrivilege(ConfigKeyRequest request)
        {
            return await GetResult(base.baseBusiness.HierarchicalPrivilege, request);
        }

        /// <summary>
        /// 新城集团联名登录-生成ticket
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> GetMPSinglePointTicket(GetMPSinglePointTicketRequest request)
        {
            return await GetResult(base.baseBusiness.GetMPSinglePointTicket, request);
        }

        /// <summary>
        /// 联名登录-ticket验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> MPSinglePointTicketAuth(MPSinglePointTicketAuthRequest request)
        {
            return await GetResult(baseBusiness.MPSinglePointTicketAuth, request);
        }

        /// <summary>
        /// 新城集团联名登录-ticket验证
        /// </summary>
        /// <param name="ticket"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<System.Net.Http.HttpResponseMessage> MPSinglePointTicketAuth(string ticket, long prjId = 0)
        {
            var res = await GetResult(base.baseBusiness.MPSinglePointTicketAuth, new MPSinglePointTicketAuthRequest()
            {
                Ticket = ticket,
                PrjID  =prjId
            });
            var result = "<cas:serviceResponse xmlns:cas=\"http://www.yale.edu/tp/cas\">{0}</cas:serviceResponse>";
            if (res.Code == 1)
            {
                result = string.Format(result, $"<cas:user>{res.Data}</cas:user>");
            }
            else
            {
                result = string.Format(result, $"<cas:authenticationFailure code=\"INVALID_TICKET\">无效ticket</cas:authenticationFailure>");
            }
            return new System.Net.Http.HttpResponseMessage()
            {
                Content = new System.Net.Http.StringContent(result, Encoding.UTF8, "application/xml")
            };
        }

        /// <summary>
        /// 吾悦待同步订单定时积分服务
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> XCTradeBonusJob(BaseRequest request)
        {
            return await baseBusiness.XCTradeBonusJob();
        }

        /// <summary>
        /// 新城定制首页配置
        /// </summary>
        /// <param name="baseMallIdRequest"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<HomeConfig>> XCHomeConfig(ConfigKeyRequest baseMallIdRequest)
        {
            return await GetResult(baseBusiness.XCHomeConfig, baseMallIdRequest);
        }
        /// <summary>
        /// 新城定制首页 集团商场 轮播图配置
        /// </summary>
        /// <param name="baseMallIdRequest"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<HomeConfig>> XCGroupHomeBannerConfig(ConfigKeyRequest baseMallIdRequest)
        {
            return await GetResult(baseBusiness.XCGroupHomeBannerConfig, baseMallIdRequest);
        }

        /// <summary>
        /// 新城定制集团首页广告配置
        /// </summary>
        /// <param name="baseMallIdRequest"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<HomeConfig>> XCGroupHomeADConfig(ConfigKeyRequest baseMallIdRequest)
        {
            return await GetResult(baseBusiness.XCGroupHomeADConfig, baseMallIdRequest);
        }


        /// <summary>
        /// 新城定制热门搜索
        /// </summary>
        /// <param name="baseMallIdRequest"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<string>>> HotSearch(BaseMallIdRequest baseMallIdRequest)
        {
            return await GetResult2(baseBusiness.XCHotSearch, baseMallIdRequest);
        }

        /// <summary>
        /// 历史搜索记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<List<SearchKeyHis>>> SearchKeys(GetSearchKey request)
        {
            return await GetResult2(baseBusiness.GetHisSearchKey, request);
        }

        /// <summary>
        /// 一键清空历史记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> DelHisSearchKey(BaseMallIdUIDRequest request)
        {
            return await GetResult2(baseBusiness.DelHisSearchKey, request);
        }

        /// <summary>
        /// 添加搜索记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> AddHis(AddSearchKeys request)
        {
            return await GetResult2(baseBusiness.AddHis, request);
        }

        /// <summary>
        /// 吾悦精选头图
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<List<ImageInfo>>> WYchoice(BaseMallIdRequest request)
        {
            return await GetResult2(baseBusiness.WYchoice, request);
        }

        /// <summary>
        /// 吾悦精选商铺列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PageResponseModel<List<BrandActivity>>> WYBrandActivity(BrandActivityRequest request)
        {
            return await GetResult(baseBusiness.WYBrandActivity, request);
        }
        /// <summary>
        /// 团购商品数据查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<XCTuan_m>> TuanList(TuanRequest request)
        {
            return await GetResult2(baseBusiness.TuanList, request);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<XCWYCMemberInfoResponse> queryCMemberInfo(QueryCMemberInfoRequest request)
        {
            request.userID = UID;
            return await baseBusiness.queryCMemberInfo(request);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<RegisterCMemberResponse> registerCMember(RegisterCMemberRequest request)
        {
            request.userID = UID;
            return await baseBusiness.registerCMember(request);
        }


        /// <summary>
        /// 营销产品对应的核销券重新绑定
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> RefreshMarketingProductBindCoupon(RefreshMarketingProductBindCouponByRelatedCouponIDRequest request)
        {
            return await baseBusiness.RefreshMarketingProductBindCoupon(request);
        }

        /// <summary>
        /// 营销产品对应的券模板的券核销记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<GetCouponListByMarketingProductIDRes>> GetCouponListByMarketingProductID(GetCouponListByMarketingProductIDRequest request)
        {
            return await baseBusiness.GetCouponListByMarketingProductID(request);
        }

        /// <summary>
        /// 活动终止事件通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> MarketingProductEventEndNotice(MarketingProductEventEndNoticeRequest request)
        {
            return await baseBusiness.MarketingProductEventEndNotice(request);
        }

        /// <summary>
        /// 营销产品对应的券模板详细记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<GetMarketingProductBindListByMainPrjIDRes>> GetMarketingProductBindListByMainPrjID(GetMarketingProductBindListByMainPrjIDRequest request)
        {
            return await baseBusiness.GetMarketingProductBindListByMainPrjID(request);
        }


        /// <summary>
        /// 营销产品绑定记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<GetCouponTemplateListByMarketingProductIDResult>>> GetCouponTemplateListByMarketingProductID(GetCouponTemplateListByMarketingProductIDRequest request)
        {
            return await baseBusiness.GetCouponTemplateListByMarketingProductID(request);
        }

        /// <summary>
        /// 会员 月消费账单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<GetMemberMonthConsumeBill>> GetMemberMonthConsumeBill(BaseMallIdUIDRequest request)
        {
            request.UID = UID;
            return await baseBusiness.GetMemberMonthConsumeBill(request);
        }

        #region 营销产品定时任务
        /// <summary>
        /// 营销产品同步(每日1点)
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel MarketingProductSync()
        {
            new Task(async () =>
            {
                await baseBusiness.MarketingProductSync();
            }).Start();
            return new ResponseModel();
        }

        /// <summary>
        /// 营销券刷新
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel MarketingCouponRefresh()
        {
            new Task(async () =>
            {
                await baseBusiness.MarketingCouponRefresh();
            }).Start();
            return new ResponseModel();
        }
        #endregion

    }
}
