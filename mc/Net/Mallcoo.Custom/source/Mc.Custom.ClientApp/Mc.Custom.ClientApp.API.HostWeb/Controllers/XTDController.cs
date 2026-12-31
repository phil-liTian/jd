using Mc.CacheEntity;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.IFS;
using Mc.Custom.ClientApp.Service.ContractModel.Parking;
using Mc.Custom.ClientApp.Service.ContractModel.XTD;
using Mc.Custom.Enum.XTD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 新天地
    /// </summary>
    public class XTDController : BaseApiController
    {

        #region 业主认证
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> IsOwnerCertification(OwnerCertificationRequest request)
        {
            return await XTDService.IsOwnerCertification(request, UID);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> OwnerCertification(OwnerCertificationRequest request)
        {
            return await XTDService.OwnerCertification(request, UID);
        }

        /// <summary>
        /// 临时接口（用于刷数据）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<bool>> OwnerCertificationForImport(OwnerCertificationRequest request)
        {
            return await XTDService.OwnerCertificationForImport(request);
        }
        #endregion

        #region 获取邀请活动
        [HttpPost]
        public async Task<InvitingActivityResponse> GetInvitingActivity(InvitingActivityRequest request)
        {
            return await XTDService.GetInvitingActivity(request);
        }

        [HttpPost]
        public async Task<ResponseModel<string>> GetInvitingUserName(InvitedUserNameRequest request)
        {
            return await XTDService.GetInvitedUserName(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<InvitedHistoryResponse> GetInvitedHistory(InvitedHistoryRequest request)
        {
            return await XTDService.GetInvitedHistory(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<InviteRewardResponse> GetInviteReward(InvitingRecordRequest request)
        {
            return await XTDService.GetInvitedReward(request);
        }

        /// <summary>
        /// 邀请成功逻辑
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> InviteSuccess(InvitSuccessRequest request)
        {
            return await XTDService.InviteSuccess(request);
        }
        #endregion

        #region 兑换东航积分
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> CeAirBonusExchange(CeAirBonusExchangeRequest request)
        {
            return await XTDService.CeAirBonusExchange(request, UID);
        }
        #endregion

        #region 中国银行积分兑换Token获取
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> GetBocAuthUrl(CommonRequest request)
        {
            request.UID = UID;

            // 缓存处理
            string redisKey = XtdBOCAuth_CE.GetKey(request.MallID + "_" + request.UID);
            var redisModel = await RedisServiceClient.CacheInstance.GetAsync<XtdBOCAuth_CE>(redisKey);
            if (redisModel == null)// 查数据库
            {
                var authUrlRes = await XTDService.GetBocAuthUrl(request, Util.Config.EnvironmentType);
                if (authUrlRes.Code != 1)
                {
                    return authUrlRes;
                }
                // 添加缓存
                RedisServiceClient.CacheInstance.Set<XtdBOCAuth_CE>(redisKey, new XtdBOCAuth_CE
                {
                    UID = request.UID,
                    MallID = request.MallID,
                    AuthUrl = authUrlRes.Data
                }, TimeSpan.FromHours(5));
                return authUrlRes;
            }

            return new ResponseModel<string>
            {
                Data = redisModel.AuthUrl
            };
        }
        #endregion

        /// <summary>
        /// 获取会员标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<XTDUserTagResponse> GetUserTags(CommonRequest request)
        {
            request.UID = UID;
            return await XTDService.GetUserTags(request);
        }

        /// <summary>
        /// 授权登陆接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> XTDBigScreenLogin(XTDBigScreenLoginRequest request)
        {
            var uid = UID;
            return await XTDService.XTDBigScreenLogin(request, uid);
        }

        //已迁移至OpenAPIController
        ///// <summary>
        /////返回数据接口
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<XTDBigScreenLoginResponse> XTDBigScreenInfo(XTDBigScreenLoginRequest request)
        //{
        //    return await XTDService.XTDBigScreenLoginQuery(request);
        //}
        /// <summary>
        /// 返回生成二维码Url
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ClientUser.Service.ContractModel.ResponseModel> XTDBigScreenLoginUrl(XTDBigScreenLoginRequest request)
        {
            string Custom_SiteDomain = System.Configuration.ConfigurationManager.AppSettings["Custom_SiteDomain"];
            return new ClientUser.Service.ContractModel.ResponseModel
            {
                Code = 1,
                Message = Custom_SiteDomain + "/XTD/BlankLand"
            };
        }
        #region 小程序和用户的对应关系
        /// <summary>
        /// 获取小程序用户的状态
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<long>> GetWeixinMiniUserState(XTDWeixinMiniUserStateRequest request)
        {
            return await XTDService.GetWeixinMiniUserState(request);
        }
        /// <summary>
        /// 保存小程序用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SetWeixinMiniUser(XTDWeixinMiniUserStateRequest request)
        {
            return await XTDService.SetWeixinMiniUser(request);
        }
        #endregion

        #region 首页定制
        /// <summary>
        /// 获取多个组件配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<XTDComponentsResponse> GetXTDComponentsList(XTDComponentsRequest request)
        {
            return await XTDService.GetXTDComponentsList(request);

        }

        /// <summary>
        /// 获取单个组件配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<XTDComponentItemResponse> GetXTDComponents(XTDComponentsItemRequest request)
        {
            return await XTDService.GetXTDComponents(request);
        }
        /// <summary>
        /// 获取头组件用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<HeaderComponentUserModel>> GetHeaderComponentUser(HeaderComponentUserRequest request)
        {
            request.UID = UID;
            return await XTDService.GetHeaderComponentUser(request);
        }

        /// <summary>
        /// 获取团购信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<Tuan.API.ContractModel.TuanList.TuanListResult> GetTuanListByIds(Tuan.API.ContractModel.TuanList.GetTuanListByIdsRequest request)
        {
            return await Tuan.Service.Client.APIClient.GetInstance.GetTuanListByIdsAsync(request);
        }
        #endregion

        #region 团购配置
        [HttpPost]
        public async Task<GrouponConfigResponse> GetGrouponConfig(GrouponConfigRequest request)
        {
            return await XTDService.GetGrouponConfig(request);
        }
        #endregion

        #region 会员日配置
        /// <summary>
        /// 获取新天地VIP会员日前端数据接口初版
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetXTDMemberDayResponse> GetGetXTDMemberDayByMallID(GetXTDMemberDayRequest request)
        {
            return await XTDService.GetGetXTDMemberDayByMallID(request);
        }
        /// <summary>
        /// 获取新天地VIP会员日的页面配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<XTDMemberDayResponse> GetMemberDayPage(XTDMemberDayRequest request) {

            return await XTDService.GetMemberDayPage(request);
        }
        /// <summary>
        /// 获取新天地VIP会员日前端数据接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UpdateMemberDayConfig()
        {
            return await XTDService.UpdateMemberDayConfig();
        }
        /// <summary>
        /// 添加会员日的模板
        /// 此接口内部使用
        /// 有就更新，没有就添加
        /// </summary>
        [HttpPost]
        public async Task<ResponseModel> AddVIPConfigTemplate(AddVIPConfigTemplateRequest request)
        {
            return await XTDService.AddVIPConfigTemplate(request);
        }
        #endregion

        #region 信息采集  
        /// <summary>
        /// 获取信息详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<AncillaryInfoListResponse> GetAncillaryInfoList(AncillaryInfoListRequest request)
        {
            request.UID = UID;
            return await XTDService.GetAncillaryInfoList(request);
        }
        /// <summary>
        /// 编辑资料信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<EditAncillaryInfoResponse> EditAncillaryInfo(EditAncillaryInfoRequest request)
        {
            request.UID = UID;
            return await XTDService.EditAncillaryInfo(request);
        }
        /// <summary>
        /// 添加资料信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<long>> SubmitAncillaryInfo(SubmitInfoRequest request)
        {

            request.UID = UID;
            return await XTDService.SubmitAncillaryInfo(request);
        }
        /// <summary>
        /// 删除资料信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> DelAncillaryInfo(DelAncillaryInfoRequest request)
        {
            request.UID = UID;
            return await XTDService.DelAncillaryInfo(request);
        }
        /// <summary>
        /// 根据ID获获取收集信息配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<EditAncillaryInfoResponse> GetAncillaryInfoSetting(AncillaryInfoSettingRequest request)
        {
            return await XTDService.GetAncillaryInfoSetting(request);
        }
        /// <summary>
        /// 刷新数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> RefreshAncillaryInfo(BaseMallIdRequest request)
        {
            return await XTDService.RefreshAncillaryInfo(request);
        }
        #endregion

        #region 定时服务
        /// <summary>
        /// 定时查询商户数据，用于小程序首页定制组件显示
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel XTD_ShopDataJob(BaseRequest request) {

            new Task(async () =>
            {
                await XTDService.XTD_ShopDataJob(request);
            }).Start();
            return new ResponseModel();
        }
        #endregion

        #region  降级&积分清零组件
        /// <summary>
        ///获取降级和积分清零的提示
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<MemberTipsResponse> GetMemberTips(MemberTipsRequest request)
        {
            request.UID = UID;
            return await XTDService.GetMemberTips(request);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<UserExpiredBounsTipsResponse> GetUserExpiredBonus(MemberTipsRequest request) {
            request.UID = UID;
            return await XTDService.GetUserExpiredBonus(request);
        }
        #endregion

        #region 礼品列表页配置
        /// <summary>
        ///获取礼品配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<GiftConfigModel>> GetGiftConfig(BaseMallIdRequest request) 
        {
            return await XTDService.GetGiftConfig(request);
        }
        /// <summary>
        /// 获取定制分组礼品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<long>>> GetGiftGroup(GiftGroupRequest request)
        {
            return await XTDService.GetGiftGroup(request);
        }
        #endregion

        #region 剩余车位
        /// <summary>
        /// 获取停车场配置
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public  async Task<ResponseModel<List<ParkExtendModel>>> GetParkList(BaseMallIdRequest request)
        {
            return await XTDService.GetParkList(request);
        }


        #endregion

        #region 商户同步
        /// <summary>
        /// 商户同步
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel SyncShop()
        {
            return XTDService.SyncShop();
        }

        /// <summary>
        /// 商户同步
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel SyncShopV2()
        {
            return XTDService.SyncShopV2();
        }

        /// <summary>
        /// 重新同步商户
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel ReSyncShop()
        {
            return XTDService.ReSyncShop();
        }

        /// <summary>
        /// 商户审核通过
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ShopAuditPass(ShopAuditPassRequest request)
        {
            return await XTDService.ShopAuditPass(request);
        }
        #endregion

        #region  建行银行卡 -廿享卡
        /// <summary>
        /// 获取廿享卡会员信息以及绑定廿享卡
        /// Source=ITDXCX表示绑定
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<XTDBankMemberModel>> GetBankMember(BankMemberRequest request)
        {
            request.UID = UID;
            return await XTDService.GetBankMember(request);
        }
        /// <summary>
        /// 更新绑定建行银行卡信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> UpdateBankMember(UpdateBankMemberRequest request) 
        {
            request.UID = UID;
            return await XTDService.UpdateBankMember(request);
        }
        #endregion

        #region 即将清零积分计划显示
        /// <summary>
        /// 即将清零积分显示
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public  async Task<ResponseModel<UserExpiredBounsPlanModel>> ExpiredBounsRecord(ExpiredBounsRecordRequest request)
        {
            request.UID = UID;
            return await XTDService.ExpiredBounsRecord(request);
        }
        /// <summary>
        /// 即将清零积分显示
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<double>> AllExpiredBouns(BaseMallIdUIDRequest request)
        {
            request.UID = UID;
            return await XTDService.AllExpiredBouns(request);
        }
        #endregion
        #region VIP预约车位
        /// <summary>
        /// 查询预约车位
        /// </summary>
        /// <param name="request"></param>
        /// <param name="UID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<VIPParkingAreaModel>> GetVIPParkingArea(VIPParkingAreaRequest request)
        {
            return await XTDService.GetVIPParkingArea(request,UID);
        }
        /// <summary>
        /// 预约
        /// </summary>
        /// <param name="request"></param>
        /// <param name="UID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> ReservationParkingPlace(ReservationParkingPlaceRequest request)
        {
            return await XTDService.ReservationParkingPlace(request, UID);
        }
        /// <summary>
        /// 预约记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public  async Task<ResponseModel<List<ParkingReservationOrderModel>>> GetReservationOrder(ReservationOrderRequest request)
        {
           return await XTDService.GetReservationOrder(request,UID);
        }
        /// <summary>
        /// 取消预约
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> CancelReservationParkingPlace(CancelReservationParkingPlaceRequest request)
        {
            return await XTDService.CancelReservationParkingPlace(request);
        }
        /// <summary>
        /// 插入测试
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<long>> TestVIPParkingArea(BaseMallIdRequest request) {

            return await XTDService.TestVIPParkingArea(request);
        }
        /// <summary>
        /// 进出场通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ParkingEnterExitNotify(EnterExitNotify request)
        {
            return await XTDService.ParkingEnterExitNotify(request);
        }
        /// <summary>
        /// 预约订单定时程序
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ParkingReservationOrderJob(BaseRequest request)
        {
            return await XTDService.ParkingReservationOrderJob(request);
        }

        /// <summary>
        /// 手动处理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ManualEndParkingReservationOrder(ManualEndRequest request)
        {
            return await XTDService.ManualEndParkingReservationOrder(request);
        }


        /// <summary>
        /// 车位预约 - 推送历史订单信息到BI
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> ParkingReservationSendOldOrderToBIAsync(Service.ContractModel.XTD.ParkingReservationSendOldOrderToBIRequest request)
        {
            if (request.MallID == 0)
            {
                return new ResponseModel<string>() { Code = 0, Message = "参数错误" };
            }
            if (request.OrderId.HasValue)
            {
                return await XTDService.SendOrderToBIAsync(request.MallID, request.OrderId.Value);
            }
            else if (request.StartTime.HasValue && request.EndTime.HasValue && (request.Status != null && request.Status.Count() > 0))
            {
                return await XTDService.SendOrdersToBIAsync(request.MallID, request.StartTime.Value, request.EndTime.Value, request.Status);
            }
            else
            {
                return new ResponseModel<string>() { Code = 0, Message = "参数错误" };
            }
        }

        /// <summary>
        /// 更新车位
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public  async Task<ResponseModel<long>> TestUpdateVIPParkingArea(TestUpdateVIPParkingArea request)
        {
            return await XTDService.TestUpdateVIPParkingArea(request);
        }
        #endregion

        #region 绿色聚合页
        /// <summary>
        /// 获取绿色聚合页配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<XTDGreenPolymerizationModel>> GetGreenPolymerizationConfig(BaseMallIdUIDRequest request)
        {
            request.UID = UID;
            return await XTDService.GetGreenPolymerizationConfig(request);
        }
        #endregion

        #region  黑卡相关定制
        /// <summary>
        /// 获取黑卡聚合页相关数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public  async Task<ResponseModel<XTDBlackCardPageConfig>> GetBlackCardInfo(BaseMallIdRequest request)
        {
            return await XTDService.GetBlackCardInfo(request,UID);
        }

        /// <summary>
        /// 验证是否是黑卡会员
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<CheckBlackCard>> CheckBlackCard(BaseMallIdRequest request)
        { 
           return await XTDService.CheckBlackCard(request, UID);
        }
        #endregion
        #region 定制升降级规则
        /// <summary>
        /// 获取自定义升降级规则
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<CardRuleConfigModel>>> GetCardRuleConfig(BaseMallIdRequest request)
        {
            return await XTDService.GetCardRuleConfig(request);
        }
        #endregion

        #region 岭南天地 企点客服数据推送
        /// <summary>
        /// 企点客服数据推送
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> CustomerServicePush(CustomerServicePushRequest request)
        {
            return new ResponseModel();
        }
        /// <summary>
        /// 推送企点信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SetQiDianCustInfo(SetQiDianCustInfoRequest request) 
        {
            return await XTDService.SetQiDianCustInfo(request);
        }
        #endregion
    }
}
