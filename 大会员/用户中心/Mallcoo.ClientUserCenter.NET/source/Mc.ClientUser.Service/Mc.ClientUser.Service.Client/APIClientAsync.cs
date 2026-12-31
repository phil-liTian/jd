
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Raven.Rpc.HttpProtocol;
//using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using Mc.ClientUser.Service.ContractModel.LocalCRM;

namespace Mc.ClientUser.Service.Client
{
    public partial class APIClient
    {
        #region 积分接口
        /// <summary>
        /// 查询积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<BonusGetResponse> GetBonusAsync(BonusGetRequest request)
        {
            var res = _client.PostAsync<BonusGetRequest, BonusGetResponse>(APIUrl.GetBonus, request);
            return res;
        }
        /// <summary>
        /// 更改积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BonusPostResponse> ModifyVipBonusAsync(BonusPostRequest request)
        {
            var res = await _client.PostAsync<BonusPostRequest, BonusPostResponse>(APIUrl.ModifyVipBonus, request);
            return res;
        }
        /// <summary>
        /// 批量更改积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns> </returns>
        public async Task<ModifyVipBonusBatchResponse> ModifyVipBonusBatchAsync(ModifyVipBonusBatchRequest request)
        {
            var res = await _client.PostAsync<ModifyVipBonusBatchRequest, ModifyVipBonusBatchResponse>(APIUrl.ModifyVipBonusBatch, request);
            return res;
        }
        /// <summary>
        /// 根据积分动作查询积分活动赢获取的积分值(目前只支持活跃积分)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetGainByBonusActionResponse> GetGainByBonusActionAsync(GetGainByBonusActionRquest request)
        {
            var res = await _client.PostAsync<GetGainByBonusActionRquest, GetGainByBonusActionResponse>(APIUrl.GetGainByBonusAction, request);
            return res;
        }

        /// <summary>
        /// 拍照申请记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PosTicketBonusResponse> GetPosTicketBonusAsync(PosTicketBonusRequest request)
        {
            var res = await _client.PostAsync<PosTicketBonusRequest, PosTicketBonusResponse>(APIUrl.GetPosTicketBonus, request);
            return res;
        }

        /// <summary>
        /// 线下消费积分同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> UpdateCRMConsumeBonusAsync(UpdateCRMConsumeBonusResquest request)
        {
            var res = await _client.PostAsync<UpdateCRMConsumeBonusResquest, ResponseModel>(APIUrl.UpdateCRMConsumeBonus, request);
            return res;
        }
        /// <summary>
        /// 线下消费积分同步,支持多种支付方式，多种优惠方式
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> UpdateCRMConsumeBonusV2Async(UpdateCRMConsumeBonusResquestV2 request)
        {
            var res = await _client.PostAsync<UpdateCRMConsumeBonusResquestV2, ResponseModel>(APIUrl.UpdateCRMConsumeBonusV2, request);
            return res;
        }
        /// <summary>
        /// 车场积分回滚接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BonusRollbackResponse> BonusRollbackAsync(BonusRollbackRequest request)
        {
            var res = await _client.PostAsync<BonusRollbackRequest, BonusRollbackResponse>(APIUrl.BonusRollback, request);
            return res;
        }
        /// <summary>
        /// 积分回滚接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ModifyVipBonusRevokeResponse> ModifyVipBonusRevokeAsync(ModifyVipBonusRevokeRequest request)
        {
            var res = await _client.PostAsync<ModifyVipBonusRevokeRequest, ModifyVipBonusRevokeResponse>(APIUrl.ModifyVipBonusRevoke, request);
            return res;
        }
        #endregion

        #region 用户接口

        /// <summary>
        /// Get用户Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UserGetResponse> GetUserAsync(UserGetRequest request)
        {
            var res = await _client.PostAsync<UserGetRequest, UserGetResponse>(APIUrl.GetUser, request);
            return res;
        }

        /// <summary>
        /// 获取用户信息For 开放接口Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetUserForOpenResponse> GetUserForOpenAsync(GetUserForOpenRequest request)
        {
            var res = await _client.PostAsync<GetUserForOpenRequest, GetUserForOpenResponse>(APIUrl.GetUserForOpen, request);
            return res;
        }
        /// <summary>
        /// Post用户Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> PostUserAsync(UserPostRequestV2 request)
        {
            var res = await _client.PostAsync<UserPostRequestV2, ResponseModel>(APIUrl.PostUser, request);
            return res;
        }
        /// <summary>
        /// PostUserForOpen用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UserPostResponse> PostUserForOpenAsync(UserPostRequestV2 request)
        {
            var res = await _client.PostAsync<UserPostRequestV2, UserPostResponse>(APIUrl.PostUserForOpen, request);
            return res;
        }

        /// <summary>
        /// 手机号检查for register Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckUserByMobileCModelResponse> CheckUserByMobileForRegisterAsync(CheckUserByMobileCModelRequest request)
        {
            var res = await _client.PostAsync<CheckUserByMobileCModelRequest, CheckUserByMobileCModelResponse>(APIUrl.CheckUserByMobileForRegister, request);
            return res;
        }

        /// <summary>
        /// 修改用户密码Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ChangeUserPwdResponse> UpdateUserPwdAsync(ChangeUserPwdRequest request)
        {
            var res = await _client.PostAsync<ChangeUserPwdRequest, ChangeUserPwdResponse>(APIUrl.UpdateUserPwd, request);
            return res;
        }

        /// <summary>
        /// LoginAsync
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UserLoginCModelResponse> LoginAsync(UserLoginCModelRequest request)
        {
            var res = await _client.PostAsync<UserLoginCModelRequest, UserLoginCModelResponse>(APIUrl.Login, request);
            return res;
        }

        /// <summary>
        /// LoginWXAsync
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UserLoginCModelResponse> LoginWXAsync(WXLoginRequest request)
        {
            var res = await _client.PostAsync<WXLoginRequest, UserLoginCModelResponse>(APIUrl.LoginWX, request);
            return res;
        }
        /// <summary>
        /// LoginWXAsync
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UserLoginCModelResponse> LoginForThirdAsync(LoginForThirdRequest request)
        {
            var res = await _client.PostAsync<LoginForThirdRequest, UserLoginCModelResponse>(APIUrl.LoginForThird, request);
            return res;
        }

        /// <summary>
        /// LoginOut Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> LoginOutAsync(LoginOutRequest request)
        {
            var res = await _client.PostAsync<LoginOutRequest, ResponseModel>(APIUrl.LoginOut, request);
            return res;
        }
        /// <summary>
        /// LoginOff Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> LoginOffAsync(LoginOffRequest request)
        {
            var res = await _client.PostAsync<LoginOffRequest, ResponseModel>(APIUrl.LoginOff, request);
            return res;
        }
        /// <summary>
        /// LoginWxMini
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UserLoginCModelResponse> LoginWxMiniAsync(LoginWxMiniRequest request)
        {
            var res = await _client.PostAsync<LoginWxMiniRequest, UserLoginCModelResponse>(APIUrl.LoginWxMini, request);
            return res;
        }

        /// <summary>
        /// 会员状态查询Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMallCardStatusResponse> GetMallCardStatusAsync(GetMallCardStatusRequest request)
        {
            var res = await _client.PostAsync<GetMallCardStatusRequest, GetMallCardStatusResponse>(APIUrl.GetMallCardStatus, request);
            return res;
        }
        /// <summary>
        /// 会员状态查询Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMallCardStatusResponseV2> GetMallCardStatusV2Async(GetMallCardStatusRequest request)
        {
            var res = await _client.PostAsync<GetMallCardStatusRequest, GetMallCardStatusResponseV2>(APIUrl.GetMallCardStatusV2, request);
            return res;
        }
        /// <summary>
        /// 手机认证状态查询Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetAuthStatusByOauthIDResponse> GetAuthStatusByOauthIDAsync(GetAuthStatusByOauthIDRequest request)
        {
            var res = await _client.PostAsync<GetAuthStatusByOauthIDRequest, GetAuthStatusByOauthIDResponse>(APIUrl.GetAuthStatusByOauthID, request);
            return res;
        }
        /// <summary>
        /// merge用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UserMergeResponse> UserMergeAsync(UserMergeRequest request)
        {
            var res = await _client.PostAsync<UserMergeRequest, UserMergeResponse>(APIUrl.UserMerge, request);
            return res;
        }
        /// <summary>
        /// 用户绑定手机
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> UserBindMobileAsync(UserBindMobileRequest request)
        {
            var res = await _client.PostAsync<UserBindMobileRequest, ResponseModel>(APIUrl.UserBindMobile, request);
            return res;
        }
        /// <summary>
        /// 用户批量查询接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetUserBatchResponse> GetUserBatchAsync(GetUserBatchRequest request)
        {
            var res = await _client.PostAsync<GetUserBatchRequest, GetUserBatchResponse>(APIUrl.GetUserBatch, request);
            return res;
        }
        /// <summary>
        /// 用户查询拓展方法
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetUserExpandResponse> GetUserExpandAsync(GetUserExpandRequst request)
        {
            var res = await _client.PostAsync<GetUserExpandRequst, GetUserExpandResponse>(APIUrl.GetUserExpand, request);
            return res;
        }
        /// <summary>
        ///修改用户手机
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public async Task<ResponseModel> ChangeUserMobileCheckAsync(ChangeUserMobileRequest request)
        {
            var res = await _client.PostAsync<ChangeUserMobileRequest, ResponseModel>(APIUrl.ChangeUserMobileCheck, request);
            return res;
        }

        /// <summary>
        ///修改用户手机
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public async Task<ResponseModel> ChangeUserMobileAsync(ChangeUserMobileRequest request)
        {
            var res = await _client.PostAsync<ChangeUserMobileRequest, ResponseModel>(APIUrl.ChangeUserMobile, request);
            return res;
        }
        /// <summary>
        ///通过手机号开卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public async Task<CreateMallCardForOpenResponse> CreateMallCardForOpenAsync(CreateMallCardForOpenRequest request)
        {
            var res = await _client.PostAsync<CreateMallCardForOpenRequest, CreateMallCardForOpenResponse>(APIUrl.CreateMallCardForOpen, request);
            return res;
        }
        
        /// <summary>
        /// 修改用户手机（带国际区号）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ChangeMobileWithCountryCodeAsync(ChangeMobileWithoutNotificationRequest request)
        {
            return await _client.PostAsync<ChangeMobileWithoutNotificationRequest, ResponseModel>(APIUrl.ChangeMobileWithCountryCode, request);
        }

        /// <summary>
        /// 查询用户V2
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetUserV2Response> GetUserV2Async(GetUserV2Request request)
        {
            var res =await _client.PostAsync<GetUserV2Request, GetUserV2Response>(APIUrl.GetUserV2, request);
            return res;
        }

        /// <summary>
        /// 查询冻结用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetFreezedUserResponse> GetFreezedUserAsync(GetFreezedUserRequest request)
        {
            var res =await _client.PostAsync<GetFreezedUserRequest, GetFreezedUserResponse>(APIUrl.GetFreezedUser, request);
            return res;
        }
        #endregion

        #region 会员接口
        /// <summary>
        /// Get会员Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallCardGetResponse> GetMallCardAsync(MallCardGetRequest request)
        {
            var res = await _client.PostAsync<MallCardGetRequest, MallCardGetResponse>(APIUrl.GetMallCard, request);
            return res;
        }

        /// <summary>
        /// Post会员Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UserLoginCModelResponse> PostMallCardAsync(MallCardPostRequestV2 request)
        {
            var res = await _client.PostAsync<MallCardPostRequestV2, UserLoginCModelResponse>(APIUrl.PostMallCard, request);
            return res;
        }
        /// <summary>
        /// 更新会员卡数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> UpdateMallCardAsync(UpdateMallCardRequest request)
        {
            var res = await _client.PostAsync<UpdateMallCardRequest, ResponseModel>(APIUrl.UpdateMallCard, request);
            return res;
        }
        /// <summary>
        /// 会员第三方CRM开卡列表Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallCardThirdGetResponse> GetUserCardThirdListAsync(MallCardThirdGetRequest request)
        {
            var res = await _client.PostAsync<MallCardThirdGetRequest, MallCardThirdGetResponse>(APIUrl.GetUserCardThirdList, request);
            return res;
        }

        /// <summary>
        /// 获取会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMemberPrivilegeResponse> GetMemberPrivilegeAsync(GetMemberPrivilegeRequest request)
        {
            var res = await _client.PostAsync<GetMemberPrivilegeRequest, GetMemberPrivilegeResponse>(APIUrl.GetMemberPrivilege, request);
            return res;
        }

        /// <summary>
        /// 获取用户积分列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BonusHistoryCModelResponse> GetBonusHistoryListAsync(BonusHistoryCModelRequest request)
        {
            var res = await _client.PostAsync<BonusHistoryCModelRequest, BonusHistoryCModelResponse>(APIUrl.GetBonusHistoryList, request);
            return res;
        }

        /// <summary>
        /// 获取用户积分列表V2
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BonusHistoryCModelResponseV2> GetBonusHistoryListAsyncV2(BonusHistoryCModelRequest request)
        {
            var res = await _client.PostAsync<BonusHistoryCModelRequest, BonusHistoryCModelResponseV2>(APIUrl.GetBonusHistoryListV2, request);
            return res;
        }
        /// <summary>
        /// 获取积分详细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BonusHistoryDetallsRes> GetDetallsById(BonusHistoryWhereReq request)
        {
            try
            {
                var res = await _client.PostAsync<BonusHistoryWhereReq, BonusHistoryDetallsRes>(APIUrl.GetBonusHistoryDetails, request);
                return res;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// 解除会员卡绑定
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> UnBindMallCardAsync(UnBindMallCardRequest request)
        {
            var res = await _client.PostAsync<UnBindMallCardRequest, ResponseModel>(APIUrl.UnBindMallCard, request);
            return res;
        }

        /// <summary>
        /// 修改会员卡状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ChangeMallCardStatusAsync(ChangeMallCardStatusRequest request)
        {
            var res = await _client.PostAsync<ChangeMallCardStatusRequest, ResponseModel>(APIUrl.ChangeMallCardStatus, request);
            return res;
        }
        
        /// <summary>
        /// 根据会员手机号获取会员所在的商场的用户ID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMallCardUserIDResponse> GetMallCardUserIDAsync(GetMallCardUserIDRequest request) 
            => await _client.PostAsync<GetMallCardUserIDRequest, GetMallCardUserIDResponse>(APIUrl.GetMallCardUserID, request);

        #endregion

        #region SMS
        /// <summary>
        /// 验证短信验证码正确性Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<VerSMSCodeResponse> VerSMSCodeAsync(VerSMSCodeRequest request)
        {
            var res = await _client.PostAsync<VerSMSCodeRequest, VerSMSCodeResponse>(APIUrl.VerSMSCode, request);
            return res;
        }
        /// <summary>
        /// 发送短信验证码Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SendSMSCodeResponse> SendSMSCodeAsync(SendSMSCodeRequest request)
        {
            try
            {
                var res = await _client.PostAsync<SendSMSCodeRequest, SendSMSCodeResponse>(APIUrl.SendSMSCode, request);
                return res;

            }
            catch (Exception ex)
            {
                return null;
            }

        }
        #endregion

        #region Mall
        /// <summary>
        /// Get商场Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallGetResponse> GetMallAsync(MallGetRequest request)
        {
            var res = await _client.PostAsync<MallGetRequest, MallGetResponse>(APIUrl.GetMall, request);
            return res;
        }

        /// <summary>
        /// 获取升降级规则列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public async Task<GradeChangeRuleCModelResponse> GetGradeChangeRuleListAsync(GradeChangeRuleCModelRequest request)
        {
            var res = await _client.PostAsync<GradeChangeRuleCModelRequest, GradeChangeRuleCModelResponse>(APIUrl.GetGradeChangeRuleList, request);
            return res;
        }

        /// <summary>
        /// 获取升降级规则列表V2
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GradeChangeRuleV2CModelResponse> GetGradeChangeRuleV2ListAsync(GradeChangeRuleV2CModelRequest request)
        {
            var res = await _client.PostAsync<GradeChangeRuleV2CModelRequest, GradeChangeRuleV2CModelResponse>(APIUrl.GetGradeChangeRuleV2List, request);
            return res;
        }

        /// <summary>
        /// 获取会员卡升级相差条件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public async Task<GradeMarginConditionModelResponse> GetMallCardUpConditionAsync(GradeMarginConditionModelRequest request)
        {
            var res = await _client.PostAsync<GradeMarginConditionModelRequest, GradeMarginConditionModelResponse>(APIUrl.GetMallCardUpCondition, request);
            return res;
        }

        #endregion

        #region MallCardUpDe

        /// <summary>
        /// 会员升降级按现有升降级规则重新计算
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallCardUpDeResponse> MallCardUpDeGradeRecalculateAsync(MallCardUpDeRequest request)
        {
            var res = await _client.PostAsync<MallCardUpDeRequest, MallCardUpDeResponse>(APIUrl.MallCardUpDeGradeRecalculate, request);
            return res;
        }
        #endregion

        #region 会员卡设置
        /// <summary>
        /// Get商场会员卡Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallCardSettingResponse> GetMallCardSettingAsync(MallCardSettingGetRequest request)
        {
            var res = await _client.PostAsync<MallCardSettingGetRequest, MallCardSettingResponse>(APIUrl.GetMallCardSetting, request);
            return res;
        }

        /// <summary>
        /// 开卡字段初始化数据
        /// </summary>
        /// <returns></returns>
        public async Task<MallCardFieldsSettingResponse> GetMallCardFieldsSettingAsync()
        {
            var res = await _client.PostAsync<MallCardFieldsSettingResponse>(APIUrl.GetMallCardFieldsSetting, new Dictionary<string, string>());
            return res;
        }

        /// <summary>
        /// Post会员卡设置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> PostMallCardSettingAsync(MallCardSettingPostRequest request)
        {
            var res = await _client.PostAsync<MallCardSettingPostRequest, ResponseModel>(APIUrl.PostMallCardSetting, request);
            return res;
        }
        #endregion

        #region MemberCardConfig
        /// <summary>
        /// 会员卡等级初始化Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MemberCardConfigInitResponse> InitMemberCardConfigAsync(MemberCardConfigInitRequest request)
        {
            var res = await _client.PostAsync<MemberCardConfigInitRequest, MemberCardConfigInitResponse>(APIUrl.InitMemberCardConfig, request);
            return res;
        }
        /// <summary>
        /// 查询商场会员卡集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MemberCardConfigResponse> GetMemberCardConfigAsync(MemberCardConfigRequest request)
        {
            var res = await _client.PostAsync<MemberCardConfigRequest, MemberCardConfigResponse>(APIUrl.GetMemberCardConfig, request);
            return res;
        }
        /// <summary>
        /// 会员卡样变化通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> MemberCardConfigNotifyAsync(MemberCardConfigNotifyRequest request)
        {
            var res = await _client.PostAsync<MemberCardConfigNotifyRequest, ResponseModel>(APIUrl.MemberCardConfigNotify, request);
            return res;
        }
        /// <summary>
        /// 会员卡变化通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> MallCardNotifyAsync(MallCardNotifyRequest request)
        {
            var res = await _client.PostAsync<MallCardNotifyRequest, ResponseModel>(APIUrl.MallCardNotify, request);
            return res;
        }
        #endregion

        #region GetMemberState
        /// <summary>
        /// 会员卡等级初始化Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMemberStateResponse> GetMemberStateAsync(GetMemberStateRequest request)
        {
            var res = await _client.PostAsync<GetMemberStateRequest, GetMemberStateResponse>(APIUrl.GetMemberState, request);
            return res;
        }


        #endregion

        #region ReCreateMallcard
        /// <summary>
        /// 重新开卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ReCreateMallcardAsync(ReCreateMallcardRequest request)
        {
            var res = await _client.PostAsync<ReCreateMallcardRequest, ResponseModel>(APIUrl.ReCreateMallcard, request);
            return res;
        }


        #endregion

        #region CheckIn
        
        /// <summary>
        /// 获取签到基础信息（Async）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetCheckinRuleBasicInfoResponse> GetCheckinRuleBasicInfoAsync(GetCheckinRuleBasicInfoRequest request)
        {
            var res = await _client.PostAsync<GetCheckinRuleBasicInfoRequest, GetCheckinRuleBasicInfoResponse>(APIUrl.GetCheckinRuleBasicInfo, request);
            return res;
        }
        
        /// <summary>
        /// 签到前验证Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckInBeforeResponse> CheckInBeforeAsync(CheckInBeforeRequest request)
        {
            var res = await _client.PostAsync<CheckInBeforeRequest, CheckInBeforeResponse>(APIUrl.CheckInBefore, request);
            return res;
        }

        /// <summary>
        /// 签到Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckInResponse> CheckInAsync(CheckInRequest request)
        {
            var res = await _client.PostAsync<CheckInRequest, CheckInResponse>(APIUrl.CheckIn, request);
            return res;
        }

        /// <summary>
        /// 关注企微
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckInWecomFollowedResponse> CheckInFollowWecomAsync(CheckInWecomFollowedRequest request)
        {
            var res = await _client.PostAsync<CheckInWecomFollowedRequest, CheckInWecomFollowedResponse>(APIUrl.CheckinFollowWecom, request);
            return res;
        }

        #endregion

        #region ReCheckInReward

        /// <summary>
        /// 签到奖励重试
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ReCheckInRewardAsync(ReCheckInRewardRequest request)
        {
            var res = await _client.PostAsync<ReCheckInRewardRequest, ResponseModel>(APIUrl.ReCheckInReward, request);
            return res;
        }

        #endregion

        #region CheckinRecordList
        /// <summary>
        /// 签到列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckinRecordListResponse> CheckinRecordListAsync(CheckinRecordListRequest request)
        {
            var res = await _client.PostAsync<CheckinRecordListRequest, CheckinRecordListResponse>(APIUrl.CheckinRecordList, request);
            return res;
        }

        #endregion

        /// <summary>
        /// 获取签到奖励规则
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckinRewardRuleResponse> GetCheckinRewardRuleListAsync(CheckinRewardRuleRequest request)
        {
            var res = await _client.PostAsync<CheckinRewardRuleRequest, CheckinRewardRuleResponse>(APIUrl.GetCheckinRewardRuleList, request);
            return res;
        }

        /// <summary>
        /// 获取签到奖励规则概要
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckinRewardRuleSummaryResponse> GetCheckinRewardRuleSummaryAsync(CheckinRewardRuleRequest request)
        {
            var res = await _client.PostAsync<CheckinRewardRuleRequest, CheckinRewardRuleSummaryResponse>(APIUrl.GetCheckinRewardRuleSummary, request);
            return res;
        }

        #region IsOpenCheckIn
        /// <summary>
        /// 验证签到开关是否开启
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<IsOpenCheckInResponse> GetIsOpenCheckInAsync(IsOpenCheckInRequest request)
        {
            var res = await _client.PostAsync<IsOpenCheckInRequest, IsOpenCheckInResponse>(APIUrl.GetIsOpenCheckIn, request);
            return res;
        }

        #endregion

        #region GetNoticeFavoriteAndCheckinCount
        /// <summary>
        /// 获取未读消息数、关注品牌数、签到次数 async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetNoticeFavoriteAndCheckinCountResponse> GetNoticeFavoriteAndCheckinCountAsync(GetNoticeFavoriteAndCheckinCountRequest request)
        {
            var res = await _client.PostAsync<GetNoticeFavoriteAndCheckinCountRequest, GetNoticeFavoriteAndCheckinCountResponse>(APIUrl.GetNoticeFavoriteAndCheckinCount, request);

            return res;
        }

        #endregion

        #region GetCheckinType
        /// <summary>
        /// 获取未读消息数、关注品牌数、签到次数 async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetCheckinTypeResponse> GetCheckinTypeAsync(GetCheckinTypeRequest request)
        {
            var res = await _client.PostAsync<GetCheckinTypeRequest, GetCheckinTypeResponse>(APIUrl.GetCheckinType, request);
            return res;
        }
        #endregion

        #region UserCheckinDetail
        /// <summary>
        /// 用户签到详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UserCheckinDetailResponse> UserCheckinDetailAsync(UserCheckinDetailRequest request)
        {
            var res = await _client.PostAsync<UserCheckinDetailRequest, UserCheckinDetailResponse>(APIUrl.UserCheckinDetail, request);
            return res;
        }

        #endregion

        #region GetUserCouponList

        /// <summary>
        /// 用户签到券奖励列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UserCouponCModelResponse> UserCheckinDetailAsync(UserCouponCModelRequest request)
        {
            var res = await _client.PostAsync<UserCouponCModelRequest, UserCouponCModelResponse>(APIUrl.GetUserCouponList, request);
            return res;
        }
        #endregion
        #region GetCheckinRewardList
        /// <summary>
        /// 用户签到券奖励列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UserRewardCModelResponse> GetCheckinRewardListAsync(UserRewardCModelRequest request)
        {
            var res = await _client.PostAsync<UserRewardCModelRequest, UserRewardCModelResponse>(APIUrl.GetCheckinRewardList, request);
            return res;
        }
        #endregion

        #region GetCoupon

        /// <summary>
        /// 券领取
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetCouponResponse> GetCouponAsync(GetCouponRequest request)
        {
            var res = await _client.PostAsync<GetCouponRequest, GetCouponResponse>(APIUrl.GetCoupon, request);
            return res;
        }
        #endregion

        #region ConsumeBonusCheck

        /// <summary>
        /// 消费积分预计算
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ConsumeBonusCheckResponse> ConsumeBonusCheckAsync(ConsumeBonusCheckResquest request)
        {
            var res = await _client.PostAsync<ConsumeBonusCheckResquest, ConsumeBonusCheckResponse>(APIUrl.ConsumeBonusCheck, request);
            return res;
        }
        #endregion

        #region GetConsumeHistoryCheck

        /// <summary>
        /// 消费判重检查，判断当前项目下有无积分成功的记录
        /// </summary>
        public async Task<GetConsumeHistoryCheckResponse> GetConsumeHistoryCheckAsync(GetConsumeHistoryCheckRequest request)
        {
            var res = await _client.PostAsync<GetConsumeHistoryCheckRequest, GetConsumeHistoryCheckResponse>(APIUrl.GetConsumeHistoryCheck, request);
            return res;
        }
        #endregion

        #region GetConsumeBonus
        /// <summary>
        /// 消费积分预计算
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetConsumeBonusResponse> GetConsumeBonusAsync(GetConsumeBonusRequest request)
        {
            var res = await _client.PostAsync<GetConsumeBonusRequest, GetConsumeBonusResponse>(APIUrl.GetConsumeBonus, request);
            return res;
        }
        #endregion
        #region ReturnConsume
        /// <summary>
        /// 消费退
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ReturnConsumeResponse> ReturnConsumeAsync(ReturnConsumeRequest request)
        {
            var res = await _client.PostAsync<ReturnConsumeRequest, ReturnConsumeResponse>(APIUrl.ReturnConsume, request);
            return res;
        }
        #endregion

        #region WxSubscribe
        /// <summary>
        /// 微信关注
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> WxSubscribeAsync(WxSubRequest request)
        {
            var res = await _client.PostAsync<WxSubRequest, ResponseModel>(APIUrl.WxSubscribe, request);
            return res;
        }
        #endregion
        #region CancleWxSubRequest
        /// <summary>
        /// 微信取消关注
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> CancleWxSubAsync(CancleWxSubRequest request)
        {
            var res = await _client.PostAsync<CancleWxSubRequest, ResponseModel>(APIUrl.CancleWxSub, request);
            return res;
        }

        #endregion

        #region GetWxUserInfo
        /// <summary>
        /// 微信用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetWxUserInfoResponse> GetWxUserInfoAsync(GetWxUserInfoRequest request)
        {
            var res = await _client.PostAsync<GetWxUserInfoRequest, GetWxUserInfoResponse>(APIUrl.GetWxUserInfo, request);
            return res;
        }
        #endregion

        #region GetUserGiftPackage
        /// <summary>
        /// 用户大礼包
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetUserGiftPackageResponse> GetUserGiftPackageAsync(GetUserGiftPackageRequest request)
        {
            var res = await _client.PostAsync<GetUserGiftPackageRequest, GetUserGiftPackageResponse>(APIUrl.GetUserGiftPackage, request);
            return res;
        }

        #endregion

        #region RegisterPosTicket
        /// <summary>
        /// 拍照积分登记
        /// </summary>
        public async Task<ResponseModel> RegisterPosTicketAsync(RegisterPosTicketRequest request)
        {
            var res = await _client.PostAsync<RegisterPosTicketRequest, ResponseModel>(APIUrl.RegisterPosTicket, request);
            return res;
        }
        #endregion

        #region GetConsumeConfigAsync
        /// <summary>
        ///消费积分配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetConsumeConfigResponse> GetConsumeConfigAsync(GetConsumeConfigRequest request)
        {
            var res = await _client.PostAsync<GetConsumeConfigRequest, GetConsumeConfigResponse>(APIUrl.GetConsumeConfig, request);
            return res;
        }
        #endregion

        #region UpdateConBonusAsync
        /// <summary>
        ///批量标记消费积分满赠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UpdateConBonusResponse> UpdateConBonusAsync(UpdateConBonusRequest request)
        {
            var res = await _client.PostAsync<UpdateConBonusRequest, UpdateConBonusResponse>(APIUrl.UpdateConBonus, request);
            return res;
        }
        #endregion

        #region GetPreUserBonus
        /// <summary>
        ///获取积分引导数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PreUserBonusResponse> GetPreUserBonusAsync(PreUserBonusRequest request)
        {
            var res = await _client.PostAsync<PreUserBonusRequest, PreUserBonusResponse>(APIUrl.GetPreUserBonus, request);
            return res;
        }
        #endregion

        #region Test
        public async Task<ResponseModel> Test1Async(RequestModel request)
        {
            var res = await _client.PostAsync<RequestModel, ResponseModel>(APIUrl.Test, request);
            return res;
        }
        public async Task<ResponseModel> Test2Async(RequestModel request)
        {
            var res = await _client.PostAsync<RequestModel, ResponseModel>(APIUrl.Test2, request);
            return res;
        }
        #endregion

        #region GetConsumeOrderDetail
        /// <summary>
        /// 获取消费订单详情以及退货详情（提供给开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetConsumeOrderResponse> GetConsumeOrderDetailAsync(GetConsumeOrderRequest request)
        {
            var res = await _client.PostAsync<GetConsumeOrderRequest, GetConsumeOrderResponse>(APIUrl.GetConsumeOrderDetail, request);
            return res;
        }
        #endregion

        #region GetConsumeBonusList
        /// <summary>
        /// 获取消费积分记录详情（提供给开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetConsumeBonusModelResponse> GetConsumeBonusListAsync(GetConsumeBonusModelRequest request)
        {
            var res = await _client.PostAsync<GetConsumeBonusModelRequest, GetConsumeBonusModelResponse>(APIUrl.GetConsumeBonusList, request);
            return res;
        }
        #endregion
        #region GetGroupConsumeBonusList
        /// <summary>
        /// 获取集团消费积分记录详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetConsumeBonusModelResponse> GetGroupConsumeBonusListAsync(GetGroupConsumeBonusModelRequest request)
        {
            var res = await _client.PostAsync<GetGroupConsumeBonusModelRequest, GetConsumeBonusModelResponse>(APIUrl.GetGroupConsumeBonusList, request);
            return res;
        }
        #endregion

        #region ReturnConsumeForOpen
        /// <summary>
        /// 消费退积分接口（提供给开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ReturnConsumeResponse> ReturnConsumeForOpenAsync(ReturnConsumeForOpenRequest request)
        {
            var res = await _client.PostAsync<ReturnConsumeForOpenRequest, ReturnConsumeResponse>(APIUrl.ReturnConsumeForOpen, request);
            return res;
        }
        #endregion

        #region ConsumeDiscard
        /// <summary>
        /// 消费作废接口（仅作废不退货，成都IFS核查定制用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ConsumeDiscardResponse> ConsumeDiscardAsync(ConsumeDiscardRequest request)
        {
            var res = await _client.PostAsync<ConsumeDiscardRequest, ConsumeDiscardResponse>(APIUrl.ConsumeDiscard, request);
            return res;
        }

        /// <summary>
        /// Get shop receipt template list by shop ids
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ReceiptTemplateGetListResponse> GetShopReceiptTemplateListAsync(ReceiptTemplateGetListRequest request)
        {
            var res = await _client.PostAsync<ReceiptTemplateGetListRequest, ReceiptTemplateGetListResponse>(APIUrl.GetShopReceiptTemplateList, request);
            return res;
        }
        #endregion

        #region CheckIsConsBonusOrFullGift
        /// <summary>
        /// 检查消费数据是否参与消费积分或满赠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ConsBonusFullGiftResponse> CheckIsConsBonusOrFullGiftAsync(ConsBonusFullGiftRequest request)
        {
            var res = await _client.PostAsync<ConsBonusFullGiftRequest, ConsBonusFullGiftResponse>(APIUrl.CheckIsConsBonusOrFullGift, request);
            return res;
        }
        #endregion

        #region UserCardNotify
        /// <summary>
        /// UserCardNotify
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> UserCardNotifyAsync(ApliUserCardNotifyRequest request)
        {
            var res = await _client.PostAsync<ApliUserCardNotifyRequest, ResponseModel>(APIUrl.UserCardNotify, request);
            return res;
        }

        /// <summary>
        /// 支付宝用户取消授权通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> UserAuthCancelNotifyAsync(AlipayUserAuthCancelNotifyRequest request)
        {
            return await _client.PostAsync<AlipayUserAuthCancelNotifyRequest, ResponseModel>(APIUrl.UserAuthCancelNotify, request);
        }
        #endregion

        /// <summary>
        /// 集团商场微信登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> GroupLoginWXAsync(GroupLoginWXRequest request)
        {
            var res = await _client.PostAsync<GroupLoginWXRequest, ResponseModel>(APIUrl.GroupLoginWX, request);
            return res;
        }

        #region GetUserExpiredBounsAsync
        /// <summary>
        /// 获取用户到期积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UserExpiredBounsResponse> GetUserExpiredBounsAsync(UserExpiredBounsRequest request)
        {
            var res = await _client.PostAsync<UserExpiredBounsRequest, UserExpiredBounsResponse>(APIUrl.GetUserExpiredBouns, request);
            return res;
        }
        #endregion

        #region BonusClear
        /// <summary>
        /// 积分清零的积分计算或者积分清零操作
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BonusClearResponse> BonusClearAsync(BonusClearRequest request)
        {
            var res = await _client.PostAsync<BonusClearRequest, BonusClearResponse>(APIUrl.BonusClear, request);
            return res;
        }
        #endregion

        #region CheckPosTicketBonusIsExist
        /// <summary>
        /// 检查用户是否重复提交拍照积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckPTBonusIsExistResponse> CheckPosTicketBonusIsExistAsync(CheckPTBonusIsExistRequest request)
        {
            var res = await _client.PostAsync<CheckPTBonusIsExistRequest, CheckPTBonusIsExistResponse>(APIUrl.CheckPosTicketBonusIsExist, request);
            return res;
        }
        #endregion

        #region GetDefaultShippingAddres
        /// <summary>
        /// 查询用户默认收货地址
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ShippingAddressResponse> GetDefaultShippingAddresAsync(ShippingAddressRequest request)
        {
            var res = await _client.PostAsync<ShippingAddressRequest, ShippingAddressResponse>(APIUrl.GetDefaultShippingAddres, request);
            return res;
        }
        #endregion

        #region UpdateOnlineMallCard
        /// <summary>
        /// 修改线上会员卡等级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> UpdateOnlineMallCardAsync(UpdateOnlineMallCardRequest request)
        {
            var res = await _client.PostAsync<UpdateOnlineMallCardRequest, ResponseModel>(APIUrl.UpdateOnlineMallCard, request);
            return res;
        }
        #endregion
        #region AliPayMemberBenefit
        /// <summary>
        /// 口碑外部权益推送
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AliPayMemberBenefitAsync(AliPayMemberBenefitRequest request)
        {
            var res = await _client.PostAsync<AliPayMemberBenefitRequest, ResponseModel>(APIUrl.AliPayMemberBenefit, request);
            return res;
        }
        #endregion

        #region AdUserSNSEvent
        /// <summary>
        /// 新增UserSNSEvent信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AddUserSNSEventAsync(AddUserSNSEventRequest request)
        {
            var res = await _client.PostAsync<AddUserSNSEventRequest, ResponseModel>(APIUrl.AddUserSNSEvent, request);
            return res;
        }
        #endregion

        #region GetUserSNSInfo
        /// <summary>
        /// 获取SNS用户OpenID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetUserSNSInfoResponse> GetUserSNSInfoAsync(GetUserSNSInfoRequest request)
        {
            var res = await _client.PostAsync<GetUserSNSInfoRequest, GetUserSNSInfoResponse>(APIUrl.GetUserSNSInfo, request);
            return res;
        }
        #endregion

        #region GetBatchMallCard
        /// <summary>
        /// 批量获取会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetBatchMallCardResponse> GetBatchMallCardAsync(GetBatchMallCardRequest request)
        {
            var res = await _client.PostAsync<GetBatchMallCardRequest, GetBatchMallCardResponse>(APIUrl.GetBatchMallCard, request);
            return res;
        }
        #endregion

        #region GetBatchPagingMallCard
        /// <summary>
        /// 批量获取会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetBatchMallCardResponse> GetBatchPagingMallCardAsync(GetBatchPagingMallCardRequest request)
        {
            var res = await _client.PostAsync<GetBatchPagingMallCardRequest, GetBatchMallCardResponse>(APIUrl.GetBatchPagingMallCard, request);
            return res;
        }
        #endregion

        #region GetBatchUserSNSInfo
        /// <summary>
        /// 批量获取SNS用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetBatchUserSNSInfoResponse> GetBatchUserSNSInfoAsync(GetBatchUserSNSInfoRequest request)
        {
            var res = await _client.PostAsync<GetBatchUserSNSInfoRequest, GetBatchUserSNSInfoResponse>(APIUrl.GetBatchUserSNSInfo, request);
            return res;
        }
        #endregion
        #region GetUserSNSInfoByMallID
        /// <summary>
        /// 批量获取SNS用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetUserSNSInfoByMallIDResponse> GetUserSNSInfoByMallID(GetUserSNSInfoByMallIDRequest request)
        {
            var res = await _client.PostAsync<GetUserSNSInfoByMallIDRequest, GetUserSNSInfoByMallIDResponse>(APIUrl.GetUserSNSInfoByMallID, request);
            return res;
        }
        #endregion

        #region GetBatchUser
        /// <summary>
        /// 批量获取用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetBatchUserResponse> GetBatchUserAsync(GetBatchUserRequest request)
        {
            var res = await _client.PostAsync<GetBatchUserRequest, GetBatchUserResponse>(APIUrl.GetBatchUser, request);
            return res;
        }
        #endregion

        #region GetBatchPagingUser
        /// <summary>
        /// 批量获取分页用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetBatchUserResponse> GetBatchPagingUserAsync(GetBatchPagingUserRequest request)
        {
            var res = await _client.PostAsync<GetBatchPagingUserRequest, GetBatchUserResponse>(APIUrl.GetBatchPagingUser, request);
            return res;
        }
        #endregion

        #region GetBatchUserID
        /// <summary>
        /// 批量获取用户ID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetBatchUserIDResponse> GetBatchUserIDAsync(GetBatchUserIDRequest request)
        {
            var res = await _client.PostAsync<GetBatchUserIDRequest, GetBatchUserIDResponse>(APIUrl.GetBatchUserID, request);
            return res;
        }
        #endregion

        #region GetBatchUserInfo
        /// <summary>
        /// 批量获取用户资料
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetBatchUserInfoResposne> GetBatchUserInfoAsync(GetBatchUserInfoRequest request)
        {
            var res = await _client.PostAsync<GetBatchUserInfoRequest, GetBatchUserInfoResposne>(APIUrl.GetBatchUserInfo, request);
            return res;
        }
        #endregion
        #region AddMemberTag
        /// <summary>
        /// 通过手机号给会员打标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AddMemberTagAsync(AddMemberTagRequest request)
        {
            var res = await _client.PostAsync<AddMemberTagRequest, ResponseModel>(APIUrl.AddMemberTag, request);
            return res;
        }
        #endregion
        #region DeleteMemberTag
        /// <summary>
        /// 通过手机号删除会员标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> DeleteMemberTagAsync(DeleteMemberTagRequest request)
        {
            var res = await _client.PostAsync<DeleteMemberTagRequest, ResponseModel>(APIUrl.DeleteMemberTag, request);
            return res;
        }
        #endregion
        #region GetWaitApprovePTBonusCount
        /// <summary>
        /// 获取商场待审核拍照积分数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetWaitApprovePTBonusResponse> GetWaitApprovePTBonusAsync(GetWaitApprovePTBonusRequest request)
        {
            var res = await _client.PostAsync<GetWaitApprovePTBonusRequest, GetWaitApprovePTBonusResponse>(APIUrl.GetWaitApprovePTBonus, request);
            return res;
        }
        #endregion

        #region AddAliPayVipCardConfig
        /// <summary>
        /// 添加支付宝付费会员卡模板
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AddAliPayVipCardConfigAsync(AliPayVipCardConfigRequest request)
        {
            var res = await _client.PostAsync<AliPayVipCardConfigRequest, ResponseModel>(APIUrl.AddAliPayVipCardConfig, request);
            return res;
        }
        #endregion

        #region BindAliPayVipMember
        /// <summary>
        /// 支付宝付费会员绑定Mallcoo会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> BindAliPayVipMemberAsync(AliPayVipMemberRequest request)
        {
            var res = await _client.PostAsync<AliPayVipMemberRequest, ResponseModel>(APIUrl.BindAliPayVipMember, request);
            return res;
        }

        #endregion

        #region GetMemberTagByUserID
        /// <summary>
        /// 根据用户ID获取会员标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMemberTagByUserIDResponse> GetMemberTagByUserIDAsync(GetMemberTagByUserIDRequest request)
        {
            var res = await _client.PostAsync<GetMemberTagByUserIDRequest, GetMemberTagByUserIDResponse>(APIUrl.GetMemberTagByUserID, request);
            return res;
        }
        #endregion

        #region BindTmallMember
        /// <summary>
        /// 绑定Tmall会员
        /// </summary>
        /// <returns></returns>
        public async Task<BindTmallMemberResponse> BindTmallMemberAsync(BindTmallMemberRequest request)
        {
            var res = await _client.PostAsync<BindTmallMemberRequest, BindTmallMemberResponse>(APIUrl.BindTmallMember, request);
            return res;
        }
        #endregion

        #region AddReceiptVerifyRecord
        /// <summary>
        /// 提交众包审核单
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> AddReceiptVerifyRecordAsync(AddReceiptVerifyRecordRequest request)
        {
            var res = await _client.PostAsync<AddReceiptVerifyRecordRequest, ResponseModel>(APIUrl.AddReceiptVerifyRecord, request);
            return res;
        }
        #endregion

        #region GetUserIDByFace
        /// <summary>
        /// 通过人脸获取用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetUserIDByFaceResponse> GetUserIDByFaceAsync(GetUserIDByFaceRequest request)
        {
            var res = await _client.PostAsync<GetUserIDByFaceRequest, GetUserIDByFaceResponse>(APIUrl.GetUserIDByFace, request);
            return res;
        }
        #endregion
        #region BindUserFaceByMoible
        /// <summary>
        /// 根据手机号绑定人脸与用户关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BindUserFaceByMobileResponse> BindUserFaceByMobileAsync(BindUserFaceByMobileRequest request)
        {
            var res = await _client.PostAsync<BindUserFaceByMobileRequest, BindUserFaceByMobileResponse>(APIUrl.BindUserFaceByMobile, request);
            return res;
        }
        #endregion
        #region GetUserCheckInList
        /// <summary>
        /// 获取用户签到信息集合
        /// </summary>
        /// <returns></returns>
        public async Task<UserCheckInListResponse> GetUserCheckInListAsync(UserCheckInListRequest request)
        {
            var res = await _client.PostAsync<UserCheckInListRequest, UserCheckInListResponse>(APIUrl.GetUserCheckInList, request);
            return res;
        }
        #endregion
        #region MemberNotice
        /// <summary>
        /// 会员变更通知
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> MemberNoticeAsync(MemberNoticeRquest request)
        {
            var res = await _client.PostAsync<MemberNoticeRquest, ResponseModel>(APIUrl.MemberNotice, request);
            return res;
        }
        #endregion
        #region MemberNotice
        /// <summary>
        /// 本地crm等级变更发送mq
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> MallCardUpGradeMQAsync(MallCardUpGradeMQRequest request)
        {
            var res = await _client.PostAsync<MallCardUpGradeMQRequest, ResponseModel>(APIUrl.MallCardUpGradeMQ, request);
            return res;
        }
        #endregion

        #region GetMmeberCardConfigSNS
        /// <summary>
        /// 获取第三方平台关联信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMemberCardConfigSNSResponse> GetMemberCardConfigSNSAsync(GetMemberCardConfigSNSRequest request)
        {
            var res = await _client.PostAsync<GetMemberCardConfigSNSRequest, GetMemberCardConfigSNSResponse>(APIUrl.GetMemberCardConfigSNS, request);
            return res;
        }
        #endregion

        #region GetMemberTagList
        /// <summary>
        /// 获取会员标签（商场）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMemberTagListResponse> GetMemberTagListAsync(GetMemberTagListRequest request)
        {
            var res = await _client.PostAsync<GetMemberTagListRequest, GetMemberTagListResponse>(APIUrl.GetMemberTagList, request);
            return res;
        }
        #endregion

        #region GetUserAgreementConfig
        /// <summary>
        /// 获取用户协议配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetUserAgreementConfigResponse> GetUserAgreementConfigAsync(GetUserAgreementConfigRequest request)
        {
            var res = await _client.PostAsync<GetUserAgreementConfigRequest, GetUserAgreementConfigResponse>(APIUrl.GetUserAgreementConfig, request);
            return res;
        }
        #endregion

        #region GetUserAgreementConfig
        /// <summary>
        /// 检查用户是否需要确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckUserAgreementConfirmResponse> CheckUserAgreementConfirmAsync(CheckUserAgreementConfirmRequest request)
        {
            var res = await _client.PostAsync<CheckUserAgreementConfirmRequest, CheckUserAgreementConfirmResponse>(APIUrl.CheckUserAgreementConfirm, request);
            return res;
        }
        #endregion

        #region GetUserAgreementConfig
        /// <summary>
        /// 用户确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> UserAgreementConfirmAsync(UserAgreementConfirmRequest request)
        {
            var res = await _client.PostAsync<UserAgreementConfirmRequest, ResponseModel>(APIUrl.UserAgreementConfirm, request);
            return res;
        }
        #endregion
        #region GetGradeRecord
        /// <summary>
        /// 获取会员等级变更记录信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetGradeRecordResponse> GetGradeRecordAsync(GetGradeRecordRequest request)
        {
            var res = await _client.PostAsync<GetGradeRecordRequest, GetGradeRecordResponse>(APIUrl.GetGradeRecord, request);
            return res;
        }
        #endregion

        #region ReturnConsumeReward
        /// <summary>
        /// 消费奖励退(生成退货单据)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ReturnConsumeResponse> ReturnConsumeRewardAsync(ReturnConsumeRequest request)
        {
            var res = await _client.PostAsync<ReturnConsumeRequest, ReturnConsumeResponse>(APIUrl.ReturnConsumeReward, request);
            return res;
        }
        #endregion

        #region ChangeOnlineUserMobile
        /// <summary>
        /// 本地crm修改线上用户手机接口
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> ChangeOnlineUserMobileAsync(ChangeOnlineUserMobileRequest request)
        {
            var res = await _client.PostAsync<ChangeOnlineUserMobileRequest, ResponseModel>(APIUrl.ChangeOnlineUserMobile, request);
            return res;
        }
        #endregion

        #region LocalCRM

        #region SendBonusLimitMQ
        /// <summary>
        /// 发送积分超上线发布订阅事件接口(暂提供给开放平台)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> SendBonusLimitMQAsync(SendBonusLimitMQRequest request)
        {
            var res = await _client.PostAsync<SendBonusLimitMQRequest, ResponseModel>(APIUrl.SendBonusLimitMQ, request);
            return res;
        }
        #endregion

        #region ModifyVipBonusMQ
        /// <summary>
        /// 本地crm等级变更发送mq
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> ModifyVipBonusMQAsync(ModifyVipBonusMQRequest request)
        {
            var res = await _client.PostAsync<ModifyVipBonusMQRequest, ResponseModel>(APIUrl.ModifyVipBonusMQ, request);
            return res;
        }
        #endregion

        #region ChangeUserMobileMQ
        /// <summary>
        /// 修改线上用户手机
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> ChangeUserMobileMQAsync(ChangeUserMobileMQRequest request)
        {
            var res = await _client.PostAsync<ChangeUserMobileMQRequest, ResponseModel>(APIUrl.ChangeUserMobileMQ, request);
            return res;
        }

        #region AddMallCardMQ
        /// <summary>
        /// 本地crm会员新增事件
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> AddMallCardMQAsync(AddMallCardMQRequest request)
        {
            var res = await _client.PostAsync<AddMallCardMQRequest, ResponseModel>(APIUrl.AddMallCardMQ, request);
            return res;
        }
        #endregion
        #endregion

        #region ChangeMallCardStatusMQ
        /// <summary>
        /// 本地crm修改会员状态事件
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> ChangeMallCardStatusMQAsync(ChangeMallCardStatusMQRequest request)
        {
            var res = await _client.PostAsync<ChangeMallCardStatusMQRequest, ResponseModel>(APIUrl.ChangeMallCardStatusMQ, request);
            return res;
        }
        #endregion

        #region ChangeUserStatusMQ
        /// <summary>
        /// 本地crm修改用户状态事件
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> ChangeUserStatusMQAsync(ChangeUserStatusMQRequest request)
        {
            var res = await _client.PostAsync<ChangeUserStatusMQRequest, ResponseModel>(APIUrl.ChangeUserStatusMQ, request);
            return res;
        }
        #endregion

        #region ChangeUserInfoMQ
        /// <summary>
        /// 本地crm修改用户资料事件
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> ChangeUserInfoMQAsync(ChangeUserInfoMQRequet request)
        {
            var res = await _client.PostAsync<ChangeUserInfoMQRequet, ResponseModel>(APIUrl.ChangeUserInfoMQ, request);
            return res;
        }
        #endregion

        #region ConsumeBonusMQ
        /// <summary>
        /// 本地CRM消费积分事件
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> ConsumeBonusMQAsync(ConsumeBonusMQRequest request)
        {
            var res =await _client.PostAsync<ConsumeBonusMQRequest, ResponseModel>(APIUrl.ConsumeBonusMQ, request);
            return res;
        }
        #endregion

        /// <summary>
        /// 本地CRM退货退积分事件
        /// </summary>
        /// <param name="requet"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ReturnConsumeMQAsync(ReturnConsumeMQRequest requet)
        {
            var res =await _client.PostAsync<ReturnConsumeMQRequest, ResponseModel>(APIUrl.ReturnConsumeMQ, requet);
            return res;
        }

        /// <summary>
        /// 本地CRM消费积分作废事件
        /// </summary>
        /// <param name="requet"></param>
        /// <returns></returns>
        public async Task<ResponseModel> DiscardConsBonusMQAsync(DiscardConsBonusMQRequest requet)
        {
            var res = await _client.PostAsync<DiscardConsBonusMQRequest, ResponseModel>(APIUrl.DiscardConsBonusMQ, requet);
            return res;
        }

        /// <summary>
        /// 本地CRM积分审核事件
        /// </summary>
        /// <param name="requet"></param>
        /// <returns></returns>
        public async Task<ResponseModel> BonusVerifyMQAsync(BonusVerifyMQRequest requet)
        {
            var res = await _client.PostAsync<BonusVerifyMQRequest, ResponseModel>(APIUrl.BonusVerifyMQ, requet);
            return res;
        }
        /// <summary>
        /// 本地crm用户黑白名单变更事件
        /// </summary>
        /// <param name="requet"></param>
        /// <returns></returns>
        public async Task<ResponseModel> UserRiskMQAsync(UserRiskMQRequest requet)
        {
            var res = await _client.PostAsync<UserRiskMQRequest, ResponseModel>(APIUrl.UserRiskMQ, requet);
            return res;
        }

        #endregion


        #region GetWaitApproveBonusLimit
        /// <summary>
        /// 获取商场待审核的超上限积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetWaitApproveBonusLimitResponse> GetWaitApproveBonusLimitAsync(GetWaitApproveBonusLimitRequest request)
        {
            var res = await _client.PostAsync<GetWaitApproveBonusLimitRequest, GetWaitApproveBonusLimitResponse>(APIUrl.GetWaitApproveBonusLimit, request);
            return res;
        }
        #endregion
        #region GetAliPayCRMConfig
        /// <summary>
        /// 获取支付宝会员卡配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetAliPayCRMConfigResponse> GetAliPayCRMConfigAsync(GetAliPayCRMConfigRequest request)
        {
            var res = await _client.PostAsync<GetAliPayCRMConfigRequest, GetAliPayCRMConfigResponse>(APIUrl.GetAliPayCRMConfig, request);
            return res;
        }
        #endregion

        #region AliPayCardUpgrade
        /// <summary>
        /// 保存支付宝项目级会员卡模板
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SaveAliPayProjectTemplateResponse> SaveProjectTemplateAsync(SaveAliPayProjectTemplateRequest request)
        {
            var res = await LongRunningClient.PostAsync<SaveAliPayProjectTemplateRequest, SaveAliPayProjectTemplateResponse>(APIUrl.SaveAliPayProjectTemplate, request);
            return res;
        }
        #endregion
        #region RegisterPosTicketBonus
        /// <summary>
        /// 拍照积分登记(暂MP后台调用&&返回Dto对象字段ID)
        /// </summary>
        public async Task<RegisterPosTicketBonusResponse> RegisterPosTicketBonusAsync(RegisterPosTicketBonusRequest request)
        {
            var res = await _client.PostAsync<RegisterPosTicketBonusRequest, RegisterPosTicketBonusResponse>(APIUrl.RegisterPosTicketBonus, request);
            return res;
        }
        #endregion
        #region GetLightUID
        /// <summary>
        /// 获取lightuid
        /// </summary>
        public async Task<GetLightUIDResponse> GetLightUIDAsync(GetLightUIDRequest request)
        {
            var res = await _client.PostAsync<GetLightUIDRequest, GetLightUIDResponse>(APIUrl.GetLightUID, request);
            return res;
        }
        #endregion

        #region {GetDynamicMemberNo}
        /// <summary>
        /// 获取动态会员码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetDynamicMemberNoResponse> GetDynamicMemberNoAsync(GetDynamicMemberNoRequest request)
        {
            var res = await _client.PostAsync<GetDynamicMemberNoRequest, GetDynamicMemberNoResponse>(APIUrl.GetDynamicMemberNo, request);
            return res;
        }
        #endregion

        #region GetMallCardSNS
        /// <summary>
        /// 获取会员与第三方SNS平台关联
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMallCardSNSResponse> GetMallCardSNSAsync(GetMallCardSNSRequest request)
        {
            var res = await _client.PostAsync<GetMallCardSNSRequest, GetMallCardSNSResponse>(APIUrl.GetMallCardSNS, request);
            return res;
        }
        #endregion

        #region GetFailPosTicketBonusCount
        /// <summary>
        /// 获取商场审核失败拍照积分数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetFailPosTicketBonusResponse> GetFailPosTicketBonusAsync(GetFailPosTicketBonusRequest request)
        {
            var res = await _client.PostAsync<GetFailPosTicketBonusRequest, GetFailPosTicketBonusResponse>(APIUrl.GetFailPosTicketBonus, request);
            return res;
        }
        #endregion
        #region GetBonusClearConfig
        /// <summary>
        /// 获取积分清零配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetBonusClearConfigResponse> GetBonusClearConfigAsync(GetBonusClearConfigRequest request)
        {
            var res = await _client.PostAsync<GetBonusClearConfigRequest, GetBonusClearConfigResponse>(APIUrl.GetBonusClearConfig, request);
            return res;
        }
        #endregion
        #region CRMBonusVerifyCallBack
        /// <summary>
        /// 线下积分审核回调接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> CRMBonusVerifyCallBackAsync(CRMBonusVerifyCallBackRequest request)
        {
            var res = await _client.PostAsync<CRMBonusVerifyCallBackRequest, ResponseModel>(APIUrl.CRMBonusVerifyCallBack, request);
            return res;
        }
        #endregion

        #region CRMBonusInvalidCallBack
        /// <summary>
        /// 线下积分作废回调接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> CRMBonusInvalidCallBackAsync(CRMBonusInvalidCallBackRequest request)
        {
            var res = await _client.PostAsync<CRMBonusInvalidCallBackRequest, ResponseModel>(APIUrl.CRMBonusInvalidCallBack, request);
            return res;
        }
        #endregion

        #region GetClearBonusDetail
        /// <summary>
        /// 获取用户积分清零明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetClearBonusDetailResponse> GetClearBonusDetailAsync(GetClearBonusDetailRequest request)
        {
            var res = await _client.PostAsync<GetClearBonusDetailRequest, GetClearBonusDetailResponse>(APIUrl.GetClearBonusDetail, request);
            return res;
        }
        #endregion

        #region GetMallCardByDynamicMemberNo
        /// <summary>
        /// 获取会员信息-根据动态会员码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMallCardByDynamicNoResponse> GetMallCardByDynamicMemberNoAsync(GetMallCardByDynamicNoRequest request)
        {
            var res = await _client.PostAsync<GetMallCardByDynamicNoRequest, GetMallCardByDynamicNoResponse>(APIUrl.GetMallCardByDynamicMemberNo, request);
            return res;
        }
        #endregion

       

        #region GetMallCardPreDeCondition
        /// <summary>
        /// 获取会员预降级记录
        /// </summary>
        /// <returns></returns>
        public async Task<GetMallCardPreDeConditionResponse> GetMallCardPreDeConditionAsync(GetMallCardPreDeConditionRequest request)
        {
            var res = await _client.PostAsync<GetMallCardPreDeConditionRequest, GetMallCardPreDeConditionResponse>(APIUrl.GetMallCardPreDeCondition, request);
            return res;
        }
        #endregion

        #region GetAsyncOpenCard
        /// <summary>
        /// 获取异步开卡信息
        /// </summary>
        /// <returns></returns>
        public async Task<GetAsyncOpenCardResponse> GetAsyncOpenCardAsync(GetAsyncOpenCardRequest request)
        {
            var res = await _client.PostAsync<GetAsyncOpenCardRequest, GetAsyncOpenCardResponse>(APIUrl.GetAsyncOpenCard, request);
            return res;
        }
        #endregion

        #region LoginAliPayMini
        /// <summary>
        /// 支付宝小程序登录
        /// </summary>
        /// <returns></returns>
        public async Task<LoginAliPayMiniResponse> LoginAliPayMiniAsync(LoginAliPayMiniRequest request)
        {
            var res = await _client.PostAsync<LoginAliPayMiniRequest, LoginAliPayMiniResponse>(APIUrl.LoginAliPayMini, request);
            return res;
        }
        #endregion

        #region GroupLoginAliPayMini
        /// <summary>
        /// 集团商场微信登录-集团切换商场
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> GroupLoginAliPayMiniAsync(GroupLoginAliPayMiniRequest request)
        {
            var res = await _client.PostAsync<GroupLoginAliPayMiniRequest, ResponseModel>(APIUrl.GroupLoginAliPayMini, request);
            return res;
        }
        #endregion

        #region PostUserV2
        /// <summary>
        /// Post用户Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> PostUserV2Async(UserPostRequestV2 request)
        {
            var res = await _client.PostAsync<UserPostRequestV2, ResponseModel>(APIUrl.PostUserV2, request);
            return res;
        }
        #endregion

        #region GetLightUser
        /// <summary>
        /// 获取LightUser
        /// </summary>
        public async Task<GetLightUserResponse> GetLightUserAsync(GetLightUserRequest request)
        {
            var res = await _client.PostAsync<GetLightUserRequest, GetLightUserResponse>(APIUrl.GetLightUser, request);
            return res;
        }
        #endregion

        #region AutoIntegralAuth
        /// <summary>
        /// 支付宝自动积分授权
        /// </summary>
        public async Task<ResponseModel> AutoIntegralAuthAsync(AliPayAutoIntegralAuthRequest request)
        {
            var res = await _client.PostAsync<AliPayAutoIntegralAuthRequest, ResponseModel>(APIUrl.AutoIntegralAuth, request);
            return res;
        }
        #endregion

        #region GetAutoIntegralAuth
        /// <summary>
        /// 获取支付宝自动积分授权
        /// </summary>
        public async Task<GetAliPayAutoIntegralAuthResponse> GetAutoIntegralAuthAsync(GetAliPayAutoIntegralAuthRequest request)
        {
            var res = await _client.PostAsync<GetAliPayAutoIntegralAuthRequest, GetAliPayAutoIntegralAuthResponse>(APIUrl.GetAutoIntegralAuth, request);
            return res;
        }
        #endregion

        #region AutoIntegralAuth
        /// <summary>
        /// 删除支付宝自动积分授权
        /// </summary>
        public async Task<ResponseModel> DelAutoIntegralAuthAsync(DelAliPayAutoIntegralAuthRequest request)
        {
            var res = await _client.PostAsync<DelAliPayAutoIntegralAuthRequest, ResponseModel>(APIUrl.DelAutoIntegralAuth, request);
            return res;
        }
        #endregion

        #region AddBonusClearSendMeassgeTask
        /// <summary>
        /// 添加支付宝积分清零消息发送任务
        /// </summary>
        public async Task<ResponseModel> AddBonusClearSendMeassgeTaskAsync(AddAliPayBonusClearSendMeassgeTaskRequest request)
        {
            var res = await _client.PostAsync<AddAliPayBonusClearSendMeassgeTaskRequest, ResponseModel>(APIUrl.AddBonusClearSendMeassgeTask, request);
            return res;
        }
        #endregion

        #region UserSNSTokenNotify
        /// <summary>
        /// 用户SNSToken变更
        /// </summary>
        public async Task<ResponseModel> UserSNSTokenNotifyAsync(UserSNSTokenNotifyRequest request)
        {
            var res = await _client.PostAsync<UserSNSTokenNotifyRequest, ResponseModel>(APIUrl.UserSNSTokenNotify, request);
            return res;
        }
        #endregion
        #region GetUserSNSToken
        /// <summary>
        /// 获取用户SNSToken
        /// </summary>
        public async Task<GetUserSNSTokenResponse> GetUserSNSTokenAsync(GetUserSNSTokenRequest request)
        {
            var res = await _client.PostAsync<GetUserSNSTokenRequest, GetUserSNSTokenResponse>(APIUrl.GetUserSNSToken, request);
            return res;
        }
        #endregion
        #region GetUserExpiredBounsPlan
        /// <summary>
        /// 获取用户积分清零计划
        /// </summary>
        public async Task<UserExpiredBounsPlanResponse> GetUserExpiredBounsPlanAsync(UserExpiredBounsPlanRequest request)
        {
            var res = await _client.PostAsync<UserExpiredBounsPlanRequest, UserExpiredBounsPlanResponse>(APIUrl.GetUserExpiredBounsPlan, request);
            return res;
        }
        #endregion

        #region LoginOffMallCard
        /// <summary>
        /// 会员注销(暂后台使用)-只注销会员
        /// </summary>
        public async Task<ResponseModel> LoginOffMallCardAsync(LoginOffMallCardRequest request)
        {
            var res = await _client.PostAsync<LoginOffMallCardRequest, ResponseModel>(APIUrl.LoginOffMallCard, request);
            return res;
        }
        #endregion

        #region LoginYunShanFuMini
        /// <summary>
        /// 云闪付小程序登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<LoginYunShanFuMiniResponse> LoginYunShanFuMiniAsync(LoginYunShanFuMiniRequest request)
        {
            var res =await _client.PostAsync<LoginYunShanFuMiniRequest, LoginYunShanFuMiniResponse>(APIUrl.LoginYunShanFuMini, request);
            return res;
        }
        #endregion

        #region  YunshanfuUserCardNotify
        /// <summary>
        /// 云闪付删卡回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> YunshanfuUserCardNotifyAsync(YunshanfuUserCardNotifyRequest request)
        {
            var res =await _client.PostAsync<YunshanfuUserCardNotifyRequest, ResponseModel>(APIUrl.YunshanfuUserCardNotify, request);
            return res;
        }
        
        /// <summary>
        /// 云闪付用户取消授权通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> YunshanfuUserAuthCancelNotifyAsync(YunshanfuUserAuthCancelNotifyRequest request)
        {
            return await _client.PostAsync<YunshanfuUserAuthCancelNotifyRequest, ResponseModel>(APIUrl.YunshanfuUserAuthCancelNotify, request);
        }
        #endregion

        #region { 用户自动积分授权 }

        /// <summary>
        /// 用户自动积分授权创建
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AutoIntegralAuthSNSCreateAsync(AutoIntegralAuthSNSCreateRequest request)
        {
            return await _client.PostAsync<AutoIntegralAuthSNSCreateRequest, ResponseModel>(APIUrl.AutoIntegralAuthSNSCreate, request);
        }
        
        /// <summary>
        /// 用户自动积分授权是否已授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<bool>> AutoIntegralAuthSNSExistsAsync(AutoIntegralAuthSNSExistsRequest request)
        {
            return await _client.PostAsync<AutoIntegralAuthSNSExistsRequest, ResponseModel<bool>>(APIUrl.AutoIntegralAuthSNSExists, request);
        }

        #endregion
        
        #region { User Auth Code }

        /// <summary>
        /// 生成用户授权码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> UserAuthCodeCreateAsync(UserAuthCodeCreateRequest request)
        {
            return await _client.PostAsync<UserAuthCodeCreateRequest, ResponseModel<string>>(APIUrl.UserAuthCodeCreate, request);
        }
        
        /// <summary>
        /// 使用用户授权码（并校验）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> UserAuthCodeUseAsync(UserAuthCodeUsedRequest request)
        {
            return await _client.PostAsync<UserAuthCodeUsedRequest, ResponseModel<string>>(APIUrl.UserAuthCodeUse, request);
        }

        #endregion

        #region 用户协议V2
        /// <summary>
        /// 获取用户协议配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetUserAgreementConfigV2Response> GetUserAgreementConfigV2Async(GetUserAgreementConfigV2Request request)
        {
            var res = await _client.PostAsync<GetUserAgreementConfigV2Request, GetUserAgreementConfigV2Response>(APIUrl.GetUserAgreementConfigV2, request);
            return res;
        }

        /// <summary>
        /// 检查用户是否需要确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckUserAgreementConfirmV2Response> CheckUserAgreementConfirmV2Async(CheckUserAgreementConfirmV2Request request)
        {
            var res = await _client.PostAsync<CheckUserAgreementConfirmV2Request, CheckUserAgreementConfirmV2Response>(APIUrl.CheckUserAgreementConfirmV2, request);
            return res;
        }

        /// <summary>
        /// 用户确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> UserAgreementConfirmV2Async(UserAgreementConfirmV2Request request)
        {
            var res = await _client.PostAsync<UserAgreementConfirmV2Request, ResponseModel>(APIUrl.UserAgreementConfirmV2, request);
            return res;
        }

        #endregion

        #region MallCardGradeRetain
        /// <summary>
        /// 会员卡等级保级成功提醒
        /// </summary>
        public async Task<ResponseModel> MallCardGradeRetainAsync(MallCardGradeRetainRequest request)
        {
            var res = await _client.PostAsync<MallCardGradeRetainRequest, ResponseModel>(APIUrl.MallCardGradeRetain, request);
            return res;
        }
        #endregion

        /// <summary>
        /// 获取会员最近一次等级变更记录信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetLastGradeRecordResponse> GetLastGradeRecordAsync(GetGradeRecordRequest request)
        {
            var res = await _client.PostAsync<GetGradeRecordRequest, GetLastGradeRecordResponse>(APIUrl.GetLastGradeRecord, request);
            return res;
        }

        /// <summary>
        /// 验证Token
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckTokenResponse> CheckTokenAsync(CheckTokenRequest request)
        {
            var res =await _client.PostAsync<CheckTokenRequest, CheckTokenResponse>(APIUrl.CheckToken, request);
            return res;
        }

        /// <summary>
        /// 获取升降级规则列表(新版)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public async Task<NewGradeChangeRuleResponse> GetNewGradeChangeRuleListAsync(NewGradeChangeRuleRequest request)
        {
            var res =await _client.PostAsync<NewGradeChangeRuleRequest, NewGradeChangeRuleResponse>(APIUrl.GetNewGradeChangeRuleList, request);
            return res;
        }

        /// <summary>
        /// 获取会员预降级记录(新版)
        /// </summary>
        /// <returns></returns>
        public async Task<GetMallCardPreDeConditionResponse> GetNewMallCardPreDeConditionAsync(GetMallCardPreDeConditionRequest request)
        {
            var res =await _client.PostAsync<GetMallCardPreDeConditionRequest, GetMallCardPreDeConditionResponse>(APIUrl.GetNewMallCardPreDeCondition, request);
            return res;
        }

        #region 微信会员卡接口
        /// <summary>
        /// 微信会员卡激活事件通知
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> UserOpenCardNotifyAsync(WxUserCardOpenCardNotifyRequest request)
        {
            var res =await _client.PostAsync<WxUserCardOpenCardNotifyRequest, ResponseModel>(APIUrl.UserOpenCardNotify, request);
            return res;
        }
        /// <summary>
        /// 微信小白盒半屏拉新激活通知
        /// </summary>
        public async Task<ResponseModel> MemberCardActivateNotifyAsync(WxUserCardOpenCardNotifyRequest request)
        {
            var res = await _client.PostAsync<WxUserCardOpenCardNotifyRequest, ResponseModel>(APIUrl.MemberCardActivateNotify, request);
            return res;
        }
        /// <summary>
        /// 微信会员卡管理通知（暂时为删卡通知）
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> UserCardManageNotifyAsync(WxUserCardManageNotifyRequest request)
        {
            var res =await _client.PostAsync<WxUserCardManageNotifyRequest, ResponseModel>(APIUrl.UserCardManageNotify, request);
            return res;
        }
        /// <summary>
        /// 获取微信会员卡配置
        /// </summary>
        /// <returns></returns>
        public async Task<GetWxMemberCardConfigResponse> GetWxMemberCardConfigAsync(GetWxMemberCardConfigRequest request)
        {
            var res =await _client.PostAsync<GetWxMemberCardConfigRequest, GetWxMemberCardConfigResponse>(APIUrl.GetWxMemberCardConfig, request);
            return res;
        }
        /// <summary>
        /// 微信会员卡变化通知
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> WxMemberConfigNotifyAsync(WxMemberConfigNotifyRequest request)
        {
            var res =await _client.PostAsync<WxMemberConfigNotifyRequest, ResponseModel>(APIUrl.WxMemberConfigNotify, request);
            return res;
        }
        #endregion

        /// <summary>
        /// 绑定用户与SNS关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> BindUserAndUserSNSInfoAsync(BindUserAndUserSNSInfoRequest request)
        {
            var res =await _client.PostAsync<BindUserAndUserSNSInfoRequest, ResponseModel>(APIUrl.BindUserAndUserSNSInfo, request);
            return res;
        }

        /// <summary>
        /// 获取SNS用户OpenID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetNewUserSNSInfoResponse> GetNewUserSNSInfoAsync(GetNewUserSNSInfoRequest request)
        {
            var res =await _client.PostAsync<GetNewUserSNSInfoRequest, GetNewUserSNSInfoResponse>(APIUrl.GetNewUserSNSInfo, request);
            return res;
        }

        #region 用户隐私协议
        /// <summary>
        /// 获取用户协议配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetPrivacyAgreementResponse> GetPrivacyAgreementAsync(GetPrivacyAgreementRequest request)
        {
            var res =await _client.PostAsync<GetPrivacyAgreementRequest, GetPrivacyAgreementResponse>(APIUrl.GetPrivacyAgreement, request);
            return res;
        }

        /// <summary>
        /// 检查用户是否需要确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> PrivacyAgreementAuthAsync(PrivacyAgreementAuthRequest request)
        {
            var res =await _client.PostAsync<PrivacyAgreementAuthRequest, ResponseModel>(APIUrl.PrivacyAgreementAuth, request);
            return res;
        }

        /// <summary>
        /// 隐私协议撤回
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> PrivacyAgreementRevokeAsync(PrivacyAgreementRevokeRequest request)
        {
            var res = await _client.PostAsync<PrivacyAgreementRevokeRequest, ResponseModel>(APIUrl.PrivacyAgreementRevoke, request);
            return res;
        }

        /// <summary>
        /// 查询用户是否已授权隐私协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckUserPrivacyAuthResponse> CheckUserPrivacyAuthAsync(CheckUserPrivacyAuthRequest request)
        {
            var res = await _client.PostAsync<CheckUserPrivacyAuthRequest, CheckUserPrivacyAuthResponse>(APIUrl.CheckUserPrivacyAuth, request);
            return res;
        }
        #endregion
        /// <summary>
        /// 获取微信会员卡业务配置
        /// </summary>
        /// <returns></returns>
        public async Task<GetWxMemberBusConfigResponse> GetWxMemberBusConfigAsync(GetWxMemberBusConfigRequest request)
        {
            var res =await _client.PostAsync<GetWxMemberBusConfigRequest, GetWxMemberBusConfigResponse>(APIUrl.GetWxMemberBusConfig, request);
            return res;
        }
        /// <summary>
        /// 小票识别接口
        /// </summary>
        /// <returns></returns>
        public async Task<ReceiptDiscernResponse> ReceiptDiscernAsync(ReceiptDiscernRequest request)
        {
            var res =await _client.PostAsync<ReceiptDiscernRequest, ReceiptDiscernResponse>(APIUrl.ReceiptDiscern, request);
            return res;
        }

        #region 新版协议接口
        /// <summary>
        /// 获取用户协议配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetNewUserAgreementConfigResponse> GetNewUserAgreementConfigAsync(GetNewUserAgreementConfigRequest request)
        {
            var res = await _client.PostAsync<GetNewUserAgreementConfigRequest, GetNewUserAgreementConfigResponse>(APIUrl.GetNewUserAgreementConfig, request);
            return res;
        }
        /// <summary>
        /// 检查用户是否需要确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<NewCheckUserAgreementConfirmResponse> NewCheckUserAgreementConfirmAsync(NewCheckUserAgreementConfirmRequest request)
        {
            var res = await _client.PostAsync<NewCheckUserAgreementConfirmRequest, NewCheckUserAgreementConfirmResponse>(APIUrl.NewCheckUserAgreementConfirm, request);
            return res;
        }
        /// <summary>
        /// 用户确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> NewUserAgreementConfirmAsync(NewUserAgreementConfirmRequest request)
        {
            var res = await _client.PostAsync<NewUserAgreementConfirmRequest, ResponseModel>(APIUrl.NewUserAgreementConfirm, request);
            return res;
        }
        /// <summary>
        /// 获取用户协议内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetUserAgreementContentResponse> GetUserAgreementContentAsync(GetUserAgreementContentRequest request)
        {
            var res = await _client.PostAsync<GetUserAgreementContentRequest, GetUserAgreementContentResponse>(APIUrl.GetUserAgreementContent, request);
            return res;
        }

        /// <summary>
        /// 获取用户隐私协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetNewPrivacyAgreementResponse> GetNewPrivacyAgreementAsync(GetNewPrivacyAgreementRequest request)
        {
            var res = await _client.PostAsync<GetNewPrivacyAgreementRequest, GetNewPrivacyAgreementResponse>(APIUrl.GetNewPrivacyAgreement, request);
            return res;
        }

        /// <summary>
        /// 获取隐私协议内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetPrivacyAgreementContentResponse> GetPrivacyAgreementContentAsync(GetPrivacyAgreementContentRequest request)
        {
            var res = await _client.PostAsync<GetPrivacyAgreementContentRequest, GetPrivacyAgreementContentResponse>(APIUrl.GetPrivacyAgreementContent, request);
            return res;
        }
        #endregion

        /// <summary>
        /// 查询用户资料修改记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetUserInfoChangeHistoryResponse> GetUserInfoChangeHistoryAsync(GetUserInfoChangeHistoryRequest request)
        {
            var res =await _client.PostAsync<GetUserInfoChangeHistoryRequest, GetUserInfoChangeHistoryResponse>(APIUrl.GetUserInfoChangeHistory, request);
            return res;
        }

        /// <summary>
        /// 查询用户资料修改记录明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetUserInfoChangeItemsResponse> GetUserInfoChangeItemsAsync(GetUserInfoChangeItemsRequest request)
        {
            var res =await _client.PostAsync<GetUserInfoChangeItemsRequest, GetUserInfoChangeItemsResponse>(APIUrl.GetUserInfoChangeItems, request);
            return res;
        }

        /// <summary>
        /// 获取升降级备注配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetGradeCommentConfigResponse> GetGradeCommentConfigAsync(GetGradeCommentConfigRequest request)
        {
            var res =await _client.PostAsync<GetGradeCommentConfigRequest, GetGradeCommentConfigResponse>(APIUrl.GetGradeCommentConfig, request);
            return res;
        }

        /// <summary>
        /// 查询消费积分汇总(批量)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetConsBonusSumBatchResponse> GetConsBonusSumBatchAsync(GetConsBonusSumBatchRequest request)
        {
            var res = await _client.PostAsync<GetConsBonusSumBatchRequest, GetConsBonusSumBatchResponse>(APIUrl.GetConsBonusSumBatch, request);
            return res;
        }

        /// <summary>
        /// 获取用户消费金额总和
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetConsumeAmonutSumResponse> GetConsumeAmonutSumAsync(GetConsumeAmonutSumRequest request)
        {
            var res = await _client.PostAsync<GetConsumeAmonutSumRequest, GetConsumeAmonutSumResponse>(APIUrl.GetConsumeAmonutSum, request);
            return res;
        }

        #region 招商定制接口
        /// <summary>
        /// 查询荟豆历史
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetZsskHuiDouListResponse> ZsskGetHuiDouListAsync(GetZsskHuiDouListRequest request)
        {
            var res = await _client.PostAsync<GetZsskHuiDouListRequest, GetZsskHuiDouListResponse>(APIUrl.ZsskGetHuiDouList, request);
            return res;
        }
        /// <summary>
        /// 查询荟豆详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetZsskHuiDouDetailResponse> ZsskGetHuiDouDetailAsync(GetZsskHuiDouDetailRequest request)
        {
            var res =await _client.PostAsync<GetZsskHuiDouDetailRequest, GetZsskHuiDouDetailResponse>(APIUrl.ZsskGetHuiDouDetail, request);
            return res;
        }

        /// <summary>
        /// 切换成社商银行的时候，crm中用户积分拆解详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetCrmUserBonusDetailListResponse> GetCrmUserBonusDetailListAsync(GetCrmUserBonusDetailListRequest request)
        {
            var res = await _client.PostAsync<GetCrmUserBonusDetailListRequest, GetCrmUserBonusDetailListResponse>(APIUrl.ZsskGetCrmUserBonusDetailList, request);
            return res;
        }

        #endregion

        /// <summary>
        /// 获取高级配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetAdvanceConfigResponse> GetAdvanceConfigAsync(GetAdvanceConfigRequest request)
        {
            var res = await _client.PostAsync<GetAdvanceConfigRequest, GetAdvanceConfigResponse>(APIUrl.GetAdvanceConfig, request);
            return res;
        }

        /// <summary>
        /// 获取风控中心分级处置配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetUserRiskCenterDisposeConfigResponse> GetUserRiskCenterDisposeConfigAsync(GetUserRiskCenterDisposeConfigRequest request)
        {
            var res = await _client.PostAsync<GetUserRiskCenterDisposeConfigRequest, GetUserRiskCenterDisposeConfigResponse>(APIUrl.GetUserRiskCenterDisposeConfig, request);
            return res;
        }

        /// <summary>
        /// 解绑SNSInfo关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> UnBindUserSNSInfoAsync(UnBindUserSNSInfoRequest request)
        {
            var res = await _client.PostAsync<UnBindUserSNSInfoRequest, ResponseModel>(APIUrl.UnBindUserSNSInfo, request);
            return res;
        }
        
        /// <summary>
        /// 抖音无感积分可积分判定
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<DouyinPointsEligibilityModel>> CheckPointsEligibleAsync(DouyinPointsEligibilityRequest request)
        {
            var res = await _client.PostAsync<DouyinPointsEligibilityRequest, ResponseModel<DouyinPointsEligibilityModel>>(APIUrl.DouyinCheckPointsEligible, request);
            return res;
        }
        
        

        /// <summary>
        /// 校验抖音账户与商场（项目）是否匹配
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<DouyinMallCheckModel>> CheckMallAccountAsync(DouyinMallCheckRequest request)
        {
            var res =await _client.PostAsync<DouyinMallCheckRequest, ResponseModel<DouyinMallCheckModel>>(APIUrl.DouyinCheckMallAccount, request);
            return res;
        }

        #region GetBonusDiscardReason
        /// <summary>
        /// 获取作废原因配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BonusDiscardReasonGetResponse> GetBonusDiscardReasonAsync(BonusDiscardReasonGetRequest request)
        {
            var res = await _client.PostAsync<BonusDiscardReasonGetRequest, BonusDiscardReasonGetResponse>(APIUrl.GetBonusDiscardReason, request);
            return res;
        }
        #endregion
    }
}
