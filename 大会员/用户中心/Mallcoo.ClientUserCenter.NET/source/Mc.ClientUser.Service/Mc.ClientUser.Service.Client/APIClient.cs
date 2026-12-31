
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
        private static APIClient _instance = null;
        private RpcHttpClient _client;
        private RpcHttpClient _longRunningClient;
        //private Func<string> tokenFunc;

        /// <summary>
        /// 获取实例
        /// </summary>
        public static APIClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行APIClient.Init初始化方法");
                }
                return _instance;
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private APIClient(RpcHttpClient client)
        {
            _client = client;
            //_client.RequestContentDataHandler += APIClient_RequestContentDataHandler;

        }

        //private void APIClient_RequestContentDataHandler(ref object data)
        //{
        //    if (tokenFunc != null)
        //    {
        //        var reqModel = (data as RequestModel);
        //        if (reqModel != null)
        //        {
        //            reqModel.Header.Token = tokenFunc();
        //        }
        //    }
        //}

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new APIClient(client);
        }

        /// <summary>
        /// 初始化长耗时请求客户端
        /// </summary>
        /// <param name="client"></param>
        public static void InitLongRunning(RpcHttpClient client)
        {
            if (_instance == null)
            {
                throw new Exception("请先执行APIClient.Init初始化方法");
            }
            _instance._longRunningClient = client;
        }

        /// <summary>
        /// 长耗时请求客户端，未单独初始化时复用默认客户端
        /// </summary>
        private RpcHttpClient LongRunningClient
        {
            get { return _longRunningClient ?? _client; }
        }

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="tokenFunc"></param>
        //public void RegisterTokenFunc(Func<string> tokenFunc)
        //{
        //    this.tokenFunc = tokenFunc;
        //}

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="data"></param>
        //protected override void RequestContentDataHandler(ref object data)
        //{
        //    if (tokenFunc != null && data is RequestModel)
        //    {
        //        (data as RequestModel).Header.Token = tokenFunc();
        //    }
        //    //base.RequestContentDataHandler(ref data);
        //}

        #region 积分接口
        /// <summary>
        /// 查询积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public BonusGetResponse GetBonus(BonusGetRequest request)
        {
            var res = _client.Post<BonusGetRequest, BonusGetResponse>(APIUrl.GetBonus, request);
            //res.Data
            return res;
        }

        /// <summary>
        /// 更改积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public BonusPostResponse ModifyVipBonus(BonusPostRequest request)
        {
            var res = _client.Post<BonusPostRequest, BonusPostResponse>(APIUrl.ModifyVipBonus, request);
            return res;
        }
        /// <summary>
        /// 批量更改积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ModifyVipBonusBatchResponse ModifyVipBonusBatch(ModifyVipBonusBatchRequest request)
        {
            var res = _client.Post<ModifyVipBonusBatchRequest, ModifyVipBonusBatchResponse>(APIUrl.ModifyVipBonusBatch, request);
            return res;
        }

        /// <summary>
        /// 根据积分动作查询积分活动赢获取的积分值(目前只支持活跃积分)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetGainByBonusActionResponse GetGainByBonusAction(GetGainByBonusActionRquest request)
        {
            var res = _client.Post<GetGainByBonusActionRquest, GetGainByBonusActionResponse>(APIUrl.GetGainByBonusAction, request);
            return res;
        }

        /// <summary>
        /// 拍照申请记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PosTicketBonusResponse GetPosTicketBonus(PosTicketBonusRequest request)
        {
            var res = _client.Post<PosTicketBonusRequest, PosTicketBonusResponse>(APIUrl.GetPosTicketBonus, request);
            return res;
        }
        /// <summary>
        /// 线下消费积分同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel UpdateCRMConsumeBonus(UpdateCRMConsumeBonusResquest request)
        {
            var res = _client.Post<UpdateCRMConsumeBonusResquest, ResponseModel>(APIUrl.UpdateCRMConsumeBonus, request);
            return res;
        }
        /// <summary>
        /// 线下消费积分同步,支持多种支付方式，多种优惠方式
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel UpdateCRMConsumeBonusV2(UpdateCRMConsumeBonusResquestV2 request)
        {
            var res = _client.Post<UpdateCRMConsumeBonusResquestV2, ResponseModel>(APIUrl.UpdateCRMConsumeBonusV2, request);
            return res;
        }
        /// <summary>
        /// 车场积分回滚接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public BonusRollbackResponse BonusRollback(BonusRollbackRequest request)
        {
            var res = _client.Post<BonusRollbackRequest, BonusRollbackResponse>(APIUrl.BonusRollback, request);
            return res;
        }
        /// <summary>
        /// 积分回滚接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ModifyVipBonusRevokeResponse ModifyVipBonusRevoke(ModifyVipBonusRevokeRequest request)
        {
            var res = _client.Post<ModifyVipBonusRevokeRequest, ModifyVipBonusRevokeResponse>(APIUrl.ModifyVipBonusRevoke, request);
            return res;
        }

        #endregion

        #region 用户接口
        /// <summary>
        /// Get用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public UserGetResponse GetUser(UserGetRequest request)
        {
            var res = _client.Post<UserGetRequest, UserGetResponse>(APIUrl.GetUser, request);
            return res;
        }

        /// <summary>
        /// 获取用户信息For 开放接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetUserForOpenResponse GetUserForOpen(GetUserForOpenRequest request)
        {
            var res = _client.Post<GetUserForOpenRequest, GetUserForOpenResponse>(APIUrl.GetUserForOpen, request);
            return res;
        }

        /// <summary>
        /// Post用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel PostUser(UserPostRequestV2 request)
        {
            var res = _client.Post<UserPostRequestV2, ResponseModel>(APIUrl.PostUser, request);
            return res;
        }
        /// <summary>
        /// PostUserForOpen用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public UserPostResponse PostUserForOpen(UserPostRequestV2 request)
        {
            var res = _client.Post<UserPostRequestV2, UserPostResponse>(APIUrl.PostUserForOpen, request);
            return res;
        }


        /// <summary>
        /// 手机号检查for register
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CheckUserByMobileCModelResponse CheckUserByMobileForRegister(CheckUserByMobileCModelRequest request)
        {
            var res = _client.Post<CheckUserByMobileCModelRequest, CheckUserByMobileCModelResponse>(APIUrl.CheckUserByMobileForRegister, request);
            return res;
        }


        /// <summary>
        /// 修改用户密码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ChangeUserPwdResponse UpdateUserPwd(ChangeUserPwdRequest request)
        {
            var res = _client.Post<ChangeUserPwdRequest, ChangeUserPwdResponse>(APIUrl.UpdateUserPwd, request);
            return res;
        }

        /// <summary>
        /// Login
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public UserLoginCModelResponse Login(UserLoginCModelRequest request)
        {
            var res = _client.Post<UserLoginCModelRequest, UserLoginCModelResponse>(APIUrl.Login, request);
            return res;
        }

        /// <summary>
        /// LoginWX
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public UserLoginCModelResponse LoginWX(WXLoginRequest request)
        {
            var res = _client.Post<WXLoginRequest, UserLoginCModelResponse>(APIUrl.LoginWX, request);
            return res;
        }
        /// <summary>
        /// LoginForThird
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public UserLoginCModelResponse LoginForThird(LoginForThirdRequest request)
        {
            var res = _client.Post<LoginForThirdRequest, UserLoginCModelResponse>(APIUrl.LoginForThird, request);
            return res;
        }
        /// <summary>
        /// LoginOut
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel LoginOut(LoginOutRequest request)
        {
            var res = _client.Post<LoginOutRequest, ResponseModel>(APIUrl.LoginOut, request);
            return res;
        }
        /// <summary>
        /// LoginOff
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel LoginOff(LoginOffRequest request)
        {
            var res = _client.Post<LoginOffRequest, ResponseModel>(APIUrl.LoginOff, request);
            return res;
        }
        /// <summary>
        /// LoginWxMini
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public UserLoginCModelResponse LoginWxMini(LoginWxMiniRequest request)
        {
            var res = _client.Post<LoginWxMiniRequest, UserLoginCModelResponse>(APIUrl.LoginWxMini, request);
            return res;
        }


        /// <summary>
        /// 会员状态查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetMallCardStatusResponse GetMallCardStatus(GetMallCardStatusRequest request)
        {
            var res = _client.Post<GetMallCardStatusRequest, GetMallCardStatusResponse>(APIUrl.GetMallCardStatus, request);
            return res;
        }
        /// <summary>
        /// 会员认证状态查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetMallCardStatusResponseV2 GetMallCardStatusV2(GetMallCardStatusRequest request)
        {
            var res = _client.Post<GetMallCardStatusRequest, GetMallCardStatusResponseV2>(APIUrl.GetMallCardStatusV2, request);
            return res;
        }
        /// <summary>
        /// 手机认证状态查询Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetAuthStatusByOauthIDResponse GetAuthStatusByOauthID(GetAuthStatusByOauthIDRequest request)
        {
            var res = _client.Post<GetAuthStatusByOauthIDRequest, GetAuthStatusByOauthIDResponse>(APIUrl.GetAuthStatusByOauthID, request);
            return res;
        }
        /// <summary>
        /// merge用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public UserMergeResponse UserMerge(UserMergeRequest request)
        {
            var res = _client.Post<UserMergeRequest, UserMergeResponse>(APIUrl.UserMerge, request);
            return res;
        }
        /// <summary>
        /// 用户绑定手机
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel UserBindMobile(UserBindMobileRequest request)
        {
            var res = _client.Post<UserBindMobileRequest, ResponseModel>(APIUrl.UserBindMobile, request);
            return res;
        }
        /// <summary>
        /// 用户批量查询接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetUserBatchResponse GetUserBatch(GetUserBatchRequest request)
        {
            var res = _client.Post<GetUserBatchRequest, GetUserBatchResponse>(APIUrl.GetUserBatch, request);
            return res;
        }
        /// <summary>
        /// 用户查询拓展方法
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetUserExpandResponse GetUserExpand(GetUserExpandRequst request)
        {
            var res = _client.Post<GetUserExpandRequst, GetUserExpandResponse>(APIUrl.GetUserExpand, request);
            return res;
        }
        /// <summary>
        ///修改用户手机
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public ResponseModel ChangeUserMobileCheck(ChangeUserMobileRequest request)
        {
            var res = _client.Post<ChangeUserMobileRequest, ResponseModel>(APIUrl.ChangeUserMobileCheck, request);
            return res;
        }
        /// <summary>
        ///修改用户手机
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public ResponseModel ChangeUserMobile(ChangeUserMobileRequest request)
        {
            var res = _client.Post<ChangeUserMobileRequest, ResponseModel>(APIUrl.ChangeUserMobile, request);
            return res;
        }
        /// <summary>
        ///通过手机号开卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public CreateMallCardForOpenResponse CreateMallCardForOpen(CreateMallCardForOpenRequest request)
        {
            var res = _client.Post<CreateMallCardForOpenRequest, CreateMallCardForOpenResponse>(APIUrl.CreateMallCardForOpen, request);
            return res;
        }
        
        /// <summary>
        /// 修改用户手机（带国际区号）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel ChangeMobileWithCountryCode(ChangeMobileWithoutNotificationRequest request)
        {
            return _client.Post<ChangeMobileWithoutNotificationRequest, ResponseModel>(APIUrl.ChangeMobileWithCountryCode, request);
        }

        /// <summary>
        /// 查询用户V2
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetUserV2Response GetUserV2(GetUserV2Request request)
        {
            var res = _client.Post<GetUserV2Request, GetUserV2Response>(APIUrl.GetUserV2, request);
            return res;
        }

        /// <summary>
        /// 查询冻结用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetFreezedUserResponse GetFreezedUser(GetFreezedUserRequest request)
        {
            var res = _client.Post<GetFreezedUserRequest, GetFreezedUserResponse>(APIUrl.GetFreezedUser, request);
            return res;
        }
        #endregion

        #region 会员接口
        /// <summary>
        /// Get会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public MallCardGetResponse GetMallCard(MallCardGetRequest request)
        {
            var res = _client.Post<MallCardGetRequest, MallCardGetResponse>(APIUrl.GetMallCard, request);
            return res;
        }

        /// <summary>
        /// Post会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public UserLoginCModelResponse PostMallCard(MallCardPostRequestV2 request)
        {
            var res = _client.Post<MallCardPostRequestV2, UserLoginCModelResponse>(APIUrl.PostMallCard, request);
            return res;
        }
        /// <summary>
        /// 更新会员卡数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel UpdateMallCard(UpdateMallCardRequest request)
        {
            var res = _client.Post<UpdateMallCardRequest, ResponseModel>(APIUrl.UpdateMallCard, request);
            return res;
        }


        /// <summary>
        /// 会员第三方CRM开卡列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public MallCardThirdGetResponse GetUserCardThirdList(MallCardThirdGetRequest request)
        {
            var res = _client.Post<MallCardThirdGetRequest, MallCardThirdGetResponse>(APIUrl.GetUserCardThirdList, request);
            return res;
        }


        /// <summary>
        /// 获取会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetMemberPrivilegeResponse GetMemberPrivilege(GetMemberPrivilegeRequest request)
        {
            var res = _client.Post<GetMemberPrivilegeRequest, GetMemberPrivilegeResponse>(APIUrl.GetMemberPrivilege, request);
            return res;
        }

        /// <summary>
        /// 获取用户积分列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public BonusHistoryCModelResponse GetBonusHistoryList(BonusHistoryCModelRequest request)
        {
            var res = _client.Post<BonusHistoryCModelRequest, BonusHistoryCModelResponse>(APIUrl.GetBonusHistoryList, request);
            return res;
        }
        /// <summary>
        /// 获取用户积分列表V2
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public BonusHistoryCModelResponseV2 GetBonusHistoryListV2(BonusHistoryCModelRequest request)
        {
            var res = _client.Post<BonusHistoryCModelRequest, BonusHistoryCModelResponseV2>(APIUrl.GetBonusHistoryListV2, request);
            return res;
        }
        /// <summary>
        /// 解除会员卡绑定
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel UnBindMallCard(UnBindMallCardRequest request)
        {
            var res = _client.Post<UnBindMallCardRequest, ResponseModel>(APIUrl.UnBindMallCard, request);
            return res;
        }
        /// <summary>
        /// 修改会员卡状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel ChangeMallCardStatus(ChangeMallCardStatusRequest request)
        {
            var res = _client.Post<ChangeMallCardStatusRequest, ResponseModel>(APIUrl.ChangeMallCardStatus, request);
            return res;
        }

        /// <summary>
        /// 根据会员手机号获取会员所在的商场的用户ID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetMallCardUserIDResponse GetMallCardUserID(GetMallCardUserIDRequest request) 
            => _client.Post<GetMallCardUserIDRequest, GetMallCardUserIDResponse>(APIUrl.GetMallCardUserID, request);

        #endregion

        #region SMS
        /// <summary>
        /// 验证短信验证码正确性
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public VerSMSCodeResponse VerSMSCode(VerSMSCodeRequest request)
        {
            var res = _client.Post<VerSMSCodeRequest, VerSMSCodeResponse>(APIUrl.VerSMSCode, request);
            return res;
        }


        /// <summary>
        /// 发送短信验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public SendSMSCodeResponse SendSMSCode(SendSMSCodeRequest request)
        {
            var res = _client.Post<SendSMSCodeRequest, SendSMSCodeResponse>(APIUrl.SendSMSCode, request);
            return res;
        }


        #endregion

        #region Mall
        /// <summary>
        /// Get商场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public MallGetResponse GetMall(MallGetRequest request)
        {
            var res = _client.Post<MallGetRequest, MallGetResponse>(APIUrl.GetMall, request);
            return res;
        }

        /// <summary>
        /// 获取升降级规则列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public GradeChangeRuleCModelResponse GetGradeChangeRuleList(GradeChangeRuleCModelRequest request)
        {
            var res = _client.Post<GradeChangeRuleCModelRequest, GradeChangeRuleCModelResponse>(APIUrl.GetGradeChangeRuleList, request);
            return res;
        }

        /// <summary>
        /// 获取升降级规则列表V2
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public GradeChangeRuleV2CModelResponse GetGradeChangeRuleV2List(GradeChangeRuleV2CModelRequest request)
        {
            var res = _client.Post<GradeChangeRuleV2CModelRequest, GradeChangeRuleV2CModelResponse>(APIUrl.GetGradeChangeRuleV2List, request);
            return res;
        }

        /// <summary>
        /// 获取会员卡升级相差条件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public async Task<GradeMarginConditionModelResponse> GetMallCardUpCondition(GradeMarginConditionModelRequest request)
        {
            var res = await _client.PostAsync<GradeMarginConditionModelRequest, GradeMarginConditionModelResponse>(APIUrl.GetMallCardUpCondition, request);
            return res;
        }

        /// <summary>
        /// 获取签到奖励规则
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CheckinRewardRuleResponse GetCheckinRewardRuleList(CheckinRewardRuleRequest request)
        {
            var res = _client.Post<CheckinRewardRuleRequest, CheckinRewardRuleResponse>(APIUrl.GetCheckinRewardRuleList, request);
            return res;
        }
        #endregion

        #region MallCardUpDe

        /// <summary>
        /// 会员升降级按现有升降级规则重新计算
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallCardUpDeResponse> MallCardUpDeGradeRecalculate(MallCardUpDeRequest request)
        {
            var res = await _client.PostAsync<MallCardUpDeRequest, MallCardUpDeResponse>(APIUrl.MallCardUpDeGradeRecalculate, request);
            return res;
        }
        #endregion

        #region IsOpenCheckIn
        /// <summary>
        /// 验证签到开关是否开启
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<IsOpenCheckInResponse> GetIsOpenCheckIn(IsOpenCheckInRequest request)
        {
            var res = await _client.PostAsync<IsOpenCheckInRequest, IsOpenCheckInResponse>(APIUrl.GetIsOpenCheckIn, request);
            return res;
        }

        #endregion

        #region 会员卡设置
        /// <summary>
        /// Get商场会员卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public MallCardSettingResponse GetMallCardSetting(MallCardSettingGetRequest request)
        {
            var res = _client.Post<MallCardSettingGetRequest, MallCardSettingResponse>(APIUrl.GetMallCardSetting, request);
            return res;
        }

        /// <summary>
        /// 初始化注册开卡配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public MallCardSettingResponse InitMallCardSetting(MallCardSettingGetRequest request)
        {
            var res = _client.Post<MallCardSettingGetRequest, MallCardSettingResponse>(APIUrl.InitMallCardSetting, request);
            return res;
        }

        /// <summary>
        /// 开卡字段初始化数据
        /// </summary>
        /// <returns></returns>
        public MallCardFieldsSettingResponse GetMallCardFieldsSetting()
        {
            var res = _client.Post<MallCardFieldsSettingResponse>(APIUrl.GetMallCardFieldsSetting, new Dictionary<string, string>());
            return res;
        }

        /// <summary>
        /// Post会员卡设置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel PostMallCardSetting(MallCardSettingPostRequest request)
        {
            var res = _client.Post<MallCardSettingPostRequest, ResponseModel>(APIUrl.PostMallCardSetting, request);
            return res;
        }
        #endregion


        #region MemberCardConfig
        /// <summary>
        /// 会员卡等级初始化
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public MemberCardConfigInitResponse InitMemberCardConfig(MemberCardConfigInitRequest request)
        {
            var res = _client.Post<MemberCardConfigInitRequest, MemberCardConfigInitResponse>(APIUrl.InitMemberCardConfig, request);
            return res;
        }
        /// <summary>
        /// 查询商场会员卡集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public MemberCardConfigResponse GetMemberCardConfig(MemberCardConfigRequest request)
        {
            var res = _client.Post<MemberCardConfigRequest, MemberCardConfigResponse>(APIUrl.GetMemberCardConfig, request);
            return res;
        }
        /// <summary>
        /// 会员卡样变化通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel MemberCardConfigNotify(MemberCardConfigNotifyRequest request)
        {
            var res = _client.Post<MemberCardConfigNotifyRequest, ResponseModel>(APIUrl.MemberCardConfigNotify, request);
            return res;
        }
        /// <summary>
        /// 会员卡变化通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel MallCardNotify(MallCardNotifyRequest request)
        {
            var res = _client.Post<MallCardNotifyRequest, ResponseModel>(APIUrl.MallCardNotify, request);
            return res;
        }

        #endregion

        #region GetMemberState
        /// <summary>
        /// 会员卡等级初始化
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetMemberStateResponse GetMemberState(GetMemberStateRequest request)
        {
            var res = _client.Post<GetMemberStateRequest, GetMemberStateResponse>(APIUrl.GetMemberState, request);
            return res;
        }


        #endregion

        #region ReCreateMallcard
        /// <summary>
        /// 重新开卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel ReCreateMallcard(ReCreateMallcardRequest request)
        {
            var res = _client.Post<ReCreateMallcardRequest, ResponseModel>(APIUrl.ReCreateMallcard, request);
            return res;
        }


        #endregion

        #region CheckIn

        /// <summary>
        /// 获取签到基础信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetCheckinRuleBasicInfoResponse GetCheckinRuleBasicInfo(GetCheckinRuleBasicInfoRequest request)
        {
            var res = _client.Post<GetCheckinRuleBasicInfoRequest, GetCheckinRuleBasicInfoResponse>(APIUrl.GetCheckinRuleBasicInfo, request);
            return res;
        }

        /// <summary>
        /// 签到前验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CheckInBeforeResponse CheckInBefore(CheckInBeforeRequest request)
        {
            var res = _client.Post<CheckInBeforeRequest, CheckInBeforeResponse>(APIUrl.CheckInBefore, request);
            return res;
        }

        /// <summary>
        /// 签到
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CheckInResponse CheckIn(CheckInRequest request)
        {
            var res = _client.Post<CheckInRequest, CheckInResponse>(APIUrl.CheckIn, request);
            return res;
        }

        /// <summary>
        /// 关注企微
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CheckInWecomFollowedResponse CheckInFollowWecom(CheckInWecomFollowedRequest request)
        {
            var res = _client.Post<CheckInWecomFollowedRequest, CheckInWecomFollowedResponse>(APIUrl.CheckinFollowWecom, request);
            return res;
        }

        #endregion
        #region ReCheckInReward

        /// <summary>
        /// 签到奖励重试
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel ReCheckInReward(ReCheckInRewardRequest request)
        {
            var res = _client.Post<ReCheckInRewardRequest, ResponseModel>(APIUrl.ReCheckInReward, request);
            return res;
        }

        #endregion

        #region CheckinRecordList
        /// <summary>
        /// 签到列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CheckinRecordListResponse CheckinRecordList(CheckinRecordListRequest request)
        {
            var res = _client.Post<CheckinRecordListRequest, CheckinRecordListResponse>(APIUrl.CheckinRecordList, request);
            return res;
        }

        #endregion

        #region GetNoticeFavoriteAndCheckinCount
        /// <summary>
        ///  获取未读消息数、关注品牌数、签到次数 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetNoticeFavoriteAndCheckinCountResponse GetNoticeFavoriteAndCheckinCount(GetNoticeFavoriteAndCheckinCountRequest request)
        {
            var res = _client.Post<GetNoticeFavoriteAndCheckinCountRequest, GetNoticeFavoriteAndCheckinCountResponse>(APIUrl.GetNoticeFavoriteAndCheckinCount, request);
            return res;
        }

        #endregion

        #region GetCheckinType
        /// <summary>
        /// 获取未读消息数、关注品牌数、签到次数 async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetCheckinTypeResponse GetCheckinType(GetCheckinTypeRequest request)
        {
            var res = _client.Post<GetCheckinTypeRequest, GetCheckinTypeResponse>(APIUrl.GetCheckinType, request);
            return res;
        }
        #endregion

        #region UserCheckinDetail
        /// <summary>
        /// 用户签到详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public UserCheckinDetailResponse UserCheckinDetail(UserCheckinDetailRequest request)
        {
            var res = _client.Post<UserCheckinDetailRequest, UserCheckinDetailResponse>(APIUrl.UserCheckinDetail, request);
            return res;
        }

        #endregion

        #region GetUserCouponList

        /// <summary>
        /// 用户签到券奖励列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public UserCouponCModelResponse GetUserCouponList(UserCouponCModelRequest request)
        {
            var res = _client.Post<UserCouponCModelRequest, UserCouponCModelResponse>(APIUrl.GetUserCouponList, request);
            return res;
        }
        #endregion
        #region GetCheckinRewardList

        /// <summary>
        /// 用户签到券奖励列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public UserRewardCModelResponse GetCheckinRewardList(UserRewardCModelRequest request)
        {
            var res = _client.Post<UserRewardCModelRequest, UserRewardCModelResponse>(APIUrl.GetCheckinRewardList, request);
            return res;
        }
        #endregion

        #region GetCoupon

        /// <summary>
        /// 券领取
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetCouponResponse GetCoupon(GetCouponRequest request)
        {
            var res = _client.Post<GetCouponRequest, GetCouponResponse>(APIUrl.GetCoupon, request);
            return res;
        }
        #endregion

        #region ConsumeBonusCheck

        /// <summary>
        /// 消费积分预计算
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ConsumeBonusCheckResponse ConsumeBonusCheck(ConsumeBonusCheckResquest request)
        {
            var res = _client.Post<ConsumeBonusCheckResquest, ConsumeBonusCheckResponse>(APIUrl.ConsumeBonusCheck, request);
            return res;
        }
        #endregion

        #region GetConsumeHistoryCheck

        /// <summary>
        /// 消费判重检查，判断当前项目下有无积分成功的记录
        /// </summary>
        public GetConsumeHistoryCheckResponse GetConsumeHistoryCheck(GetConsumeHistoryCheckRequest request)
        {
            var res = _client.Post<GetConsumeHistoryCheckRequest, GetConsumeHistoryCheckResponse>(APIUrl.GetConsumeHistoryCheck, request);
            return res;
        }
        #endregion

        #region GetConsumeBonus
        /// <summary>
        /// 消费积分预计算
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetConsumeBonusResponse GetConsumeBonus(GetConsumeBonusRequest request)
        {
            var res = _client.Post<GetConsumeBonusRequest, GetConsumeBonusResponse>(APIUrl.GetConsumeBonus, request);
            return res;
        }
        #endregion

        #region ReturnConsume
        /// <summary>
        /// 消费退
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ReturnConsumeResponse ReturnConsume(ReturnConsumeRequest request)
        {
            var res = _client.Post<ReturnConsumeRequest, ReturnConsumeResponse>(APIUrl.ReturnConsume, request);
            return res;
        }
        #endregion

        #region WxSubscribe
        /// <summary>
        /// 微信关注
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel WxSubscribe(WxSubRequest request)
        {
            var res = _client.Post<WxSubRequest, ResponseModel>(APIUrl.WxSubscribe, request);
            return res;
        }
        #endregion
        #region CancleWxSub
        /// <summary>
        /// 微信取消关注
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel CancleWxSub(CancleWxSubRequest request)
        {
            var res = _client.Post<CancleWxSubRequest, ResponseModel>(APIUrl.CancleWxSub, request);
            return res;
        }
        #endregion

        #region GetWxUserInfo
        /// <summary>
        /// 微信用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetWxUserInfoResponse GetWxUserInfo(GetWxUserInfoRequest request)
        {
            var res = _client.Post<GetWxUserInfoRequest, GetWxUserInfoResponse>(APIUrl.GetWxUserInfo, request);
            return res;
        }
        #endregion

        #region GetUserGiftPackage
        /// <summary>
        /// 用户大礼包
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetUserGiftPackageResponse GetUserGiftPackage(GetUserGiftPackageRequest request)
        {
            var res = _client.Post<GetUserGiftPackageRequest, GetUserGiftPackageResponse>(APIUrl.GetUserGiftPackage, request);
            return res;
        }

        #endregion
        #region RegisterPosTicket
        /// <summary>
        /// 拍照积分登记
        /// </summary>
        public ResponseModel RegisterPosTicket(RegisterPosTicketRequest request)
        {
            var res = _client.Post<RegisterPosTicketRequest, ResponseModel>(APIUrl.RegisterPosTicket, request);
            return res;
        }
        #endregion

        #region GetConsumeConfig
        /// <summary>
        ///消费积分配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetConsumeConfigResponse GetConsumeConfig(GetConsumeConfigRequest request)
        {
            var res = _client.Post<GetConsumeConfigRequest, GetConsumeConfigResponse>(APIUrl.GetConsumeConfig, request);
            return res;
        }
        #endregion

        #region UpdateConBonus
        /// <summary>
        ///批量标记消费积分满赠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public UpdateConBonusResponse UpdateConBonus(UpdateConBonusRequest request)
        {
            var res = _client.Post<UpdateConBonusRequest, UpdateConBonusResponse>(APIUrl.UpdateConBonus, request);
            return res;
        }
        #endregion

        #region GetPreUserBonus
        /// <summary>
        ///获取积分引导数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PreUserBonusResponse GetPreUserBonus(PreUserBonusRequest request)
        {
            var res = _client.Post<PreUserBonusRequest, PreUserBonusResponse>(APIUrl.GetPreUserBonus, request);
            return res;
        }
        #endregion

        #region Test
        public ResponseModel Test1(RequestModel request)
        {
            var res = _client.Post<RequestModel, ResponseModel>(APIUrl.Test, request);
            return res;
        }
        public ResponseModel Test2(RequestModel request)
        {
            var res = _client.Post<RequestModel, ResponseModel>(APIUrl.Test2, request);
            return res;
        }


        #endregion

        //protected override void ErrorResponseHandler<TResult>(ref TResult result, HttpResponseMessage httpResponse)
        //{
        //    //base.ErrorResponseHandler<TResult>(ref result, httpResponse);
        //    //throw new Exception(httpResponse.ToString());
        //}

        #region GetConsumeOrderDetail
        /// <summary>
        /// 获取消费订单详情以及退货详情（提供给开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetConsumeOrderResponse GetConsumeOrderDetail(GetConsumeOrderRequest request)
        {
            var res = _client.Post<GetConsumeOrderRequest, GetConsumeOrderResponse>(APIUrl.GetConsumeOrderDetail, request);
            return res;
        }
        #endregion

        #region GetConsumeBonusList
        /// <summary>
        /// 获取消费积分记录详情（提供给开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetConsumeBonusModelResponse GetConsumeBonusList(GetConsumeBonusModelRequest request)
        {
            var res = _client.Post<GetConsumeBonusModelRequest, GetConsumeBonusModelResponse>(APIUrl.GetConsumeBonusList, request);
            return res;
        }
        #endregion
        #region GetGroupConsumeBonusList
        /// <summary>
        /// 获取集团消费积分记录详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetConsumeBonusModelResponse GetGroupConsumeBonusList(GetGroupConsumeBonusModelRequest request)
        {
            var res = _client.Post<GetGroupConsumeBonusModelRequest, GetConsumeBonusModelResponse>(APIUrl.GetGroupConsumeBonusList, request);
            return res;
        }
        #endregion

        #region ReturnConsumeForOpen
        /// <summary>
        /// 消费退积分接口（提供给开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ReturnConsumeResponse ReturnConsumeForOpen(ReturnConsumeForOpenRequest request)
        {
            var res = _client.Post<ReturnConsumeForOpenRequest, ReturnConsumeResponse>(APIUrl.ReturnConsumeForOpen, request);
            return res;
        }
        #endregion

        #region ConsumeDiscard
        /// <summary>
        /// 消费作废接口（仅作废不退货，成都IFS核查定制用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ConsumeDiscardResponse ConsumeDiscard(ConsumeDiscardRequest request)
        {
            var res = _client.Post<ConsumeDiscardRequest, ConsumeDiscardResponse>(APIUrl.ConsumeDiscard, request);
            return res;
        }

        #region GetShopReceiptTemplateList
        /// <summary>
        /// Get shop receipt template list by shop ids
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ReceiptTemplateGetListResponse GetShopReceiptTemplateList(ReceiptTemplateGetListRequest request)
        {
            var res = _client.Post<ReceiptTemplateGetListRequest, ReceiptTemplateGetListResponse>(APIUrl.GetShopReceiptTemplateList, request);
            return res;
        }
        #endregion
        #endregion

        #region CheckIsConsBonusOrFullGift
        /// <summary>
        /// 检查消费数据是否参与消费积分或满赠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ConsBonusFullGiftResponse CheckIsConsBonusOrFullGift(ConsBonusFullGiftRequest request)
        {
            var res = _client.Post<ConsBonusFullGiftRequest, ConsBonusFullGiftResponse>(APIUrl.CheckIsConsBonusOrFullGift, request);
            return res;
        }
        #endregion

        #region UserCardNotify
        /// <summary>
        /// UserCardNotify
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel UserCardNotify(ApliUserCardNotifyRequest request)
        {
            var res = _client.Post<ApliUserCardNotifyRequest, ResponseModel>(APIUrl.UserCardNotify, request);
            return res;
        }

        /// <summary>
        /// 支付宝用户取消授权通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel UserAuthCancelNotify(AlipayUserAuthCancelNotifyRequest request)
        {
            return _client.Post<AlipayUserAuthCancelNotifyRequest, ResponseModel>(APIUrl.UserAuthCancelNotify, request);
        }
        #endregion

        /// <summary>
        /// 集团商场微信登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel GroupLoginWX(GroupLoginWXRequest request)
        {
            var res = _client.Post<GroupLoginWXRequest, ResponseModel>(APIUrl.GroupLoginWX, request);
            return res;
        }

        #region GetUserExpiredBouns
        /// <summary>
        /// 获取用户到期积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public UserExpiredBounsResponse GetUserExpiredBouns(UserExpiredBounsRequest request)
        {
            var res = _client.Post<UserExpiredBounsRequest, UserExpiredBounsResponse>(APIUrl.GetUserExpiredBouns, request);
            return res;
        }

        #endregion

        #region BonusClear
        /// <summary>
        /// 积分清零的积分计算或者积分清零操作
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public BonusClearResponse BonusClear(BonusClearRequest request)
        {
            var res = _client.Post<BonusClearRequest, BonusClearResponse>(APIUrl.BonusClear, request);
            return res;
        }
        #endregion

        #region CheckPosTicketBonusIsExist
        /// <summary>
        /// 检查用户是否重复提交拍照积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CheckPTBonusIsExistResponse CheckPosTicketBonusIsExist(CheckPTBonusIsExistRequest request)
        {
            var res = _client.Post<CheckPTBonusIsExistRequest, CheckPTBonusIsExistResponse>(APIUrl.CheckPosTicketBonusIsExist, request);
            return res;
        }
        #endregion

        #region GetDefaultShippingAddres
        /// <summary>
        /// 查询用户默认收货地址
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ShippingAddressResponse GetDefaultShippingAddres(ShippingAddressRequest request)
        {
            var res = _client.Post<ShippingAddressRequest, ShippingAddressResponse>(APIUrl.GetDefaultShippingAddres, request);
            return res;
        }
        #endregion

        #region UpdateOnlineMallCard
        /// <summary>
        /// 修改线上会员卡等级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel UpdateOnlineMallCard(UpdateOnlineMallCardRequest request)
        {
            var res = _client.Post<UpdateOnlineMallCardRequest, ResponseModel>(APIUrl.UpdateOnlineMallCard, request);
            return res;
        }
        #endregion
        #region AliPayMemberBenefit
        /// <summary>
        /// 口碑外部权益推送
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel AliPayMemberBenefit(AliPayMemberBenefitRequest request)
        {
            var res = _client.Post<AliPayMemberBenefitRequest, ResponseModel>(APIUrl.AliPayMemberBenefit, request);
            return res;
        }
        #endregion

        #region AdUserSNSEvent
        /// <summary>
        /// 新增UserSNSEvent信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel AddUserSNSEvent(AddUserSNSEventRequest request)
        {
            var res = _client.Post<AddUserSNSEventRequest, ResponseModel>(APIUrl.AddUserSNSEvent, request);
            return res;
        }
        #endregion

        #region GetUserSNSInfo
        /// <summary>
        /// 获取SNS用户OpenID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetUserSNSInfoResponse GetUserSNSInfo(GetUserSNSInfoRequest request)
        {
            var res = _client.Post<GetUserSNSInfoRequest, GetUserSNSInfoResponse>(APIUrl.GetUserSNSInfo, request);
            return res;
        }
        #endregion

        #region GetBatchMallCard
        /// <summary>
        /// 批量获取会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetBatchMallCardResponse GetBatchMallCard(GetBatchMallCardRequest request)
        {
            var res = _client.Post<GetBatchMallCardRequest, GetBatchMallCardResponse>(APIUrl.GetBatchMallCard, request);
            return res;
        }
        #endregion

        #region GetBatchPagingMallCard
        /// <summary>
        /// 批量获取会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetBatchMallCardResponse GetBatchPagingMallCard(GetBatchPagingMallCardRequest request)
        {
            var res = _client.Post<GetBatchPagingMallCardRequest, GetBatchMallCardResponse>(APIUrl.GetBatchPagingMallCard, request);
            return res;
        }
        #endregion

        #region GetBatchUserSNSInfo
        /// <summary>
        /// 批量获取SNS用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetBatchUserSNSInfoResponse GetBatchUserSNSInfo(GetBatchUserSNSInfoRequest request)
        {
            var res = _client.Post<GetBatchUserSNSInfoRequest, GetBatchUserSNSInfoResponse>(APIUrl.GetBatchUserSNSInfo, request);
            return res;
        }
        #endregion
        #region GetUserSNSInfoByMallID
        /// <summary>
        /// 批量获取SNS用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetUserSNSInfoByMallIDResponse GetUserSNSInfoByMallIDAsync(GetUserSNSInfoByMallIDRequest request)
        {
            var res = _client.Post<GetUserSNSInfoByMallIDRequest, GetUserSNSInfoByMallIDResponse>(APIUrl.GetUserSNSInfoByMallID, request);
            return res;
        }
        #endregion

        #region GetBatchUser
        /// <summary>
        /// 批量获取用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetBatchUserResponse GetBatchUser(GetBatchUserRequest request)
        {
            var res = _client.Post<GetBatchUserRequest, GetBatchUserResponse>(APIUrl.GetBatchUser, request);
            return res;
        }
        #endregion

        #region GetBatchPagingUser
        /// <summary>
        /// 批量获取分页用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetBatchUserResponse GetBatchPagingUser(GetBatchPagingUserRequest request)
        {
            var res = _client.Post<GetBatchPagingUserRequest, GetBatchUserResponse>(APIUrl.GetBatchPagingUser, request);
            return res;
        }
        #endregion

        #region GetBatchUserID
        /// <summary>
        /// 批量获取用户ID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetBatchUserIDResponse GetBatchUserID(GetBatchUserIDRequest request)
        {
            var res = _client.Post<GetBatchUserIDRequest, GetBatchUserIDResponse>(APIUrl.GetBatchUserID, request);
            return res;
        }
        #endregion

        #region GetBatchUserInfo
        /// <summary>
        /// 批量获取用户资料
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetBatchUserInfoResposne GetBatchUserInfo(GetBatchUserInfoRequest request)
        {
            var res = _client.Post<GetBatchUserInfoRequest, GetBatchUserInfoResposne>(APIUrl.GetBatchUserInfo, request);
            return res;
        }
        #endregion
        #region AddMemberTag
        /// <summary>
        /// 通过手机号给会员打标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel AddMemberTag(AddMemberTagRequest request)
        {
            var res = _client.Post<AddMemberTagRequest, ResponseModel>(APIUrl.AddMemberTag, request);
            return res;
        }
        #endregion
        #region DeleteMemberTag
        /// <summary>
        /// 通过手机号删除会员标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel DeleteMemberTag(DeleteMemberTagRequest request)
        {
            var res = _client.Post<DeleteMemberTagRequest, ResponseModel>(APIUrl.DeleteMemberTag, request);
            return res;
        }
        #endregion

        #region AddAliPayVipCardConfig
        /// <summary>
        /// 添加支付宝付费会员卡模板
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel AddAliPayVipCardConfig(AliPayVipCardConfigRequest request)
        {
            var res = _client.Post<AliPayVipCardConfigRequest, ResponseModel>(APIUrl.AddAliPayVipCardConfig, request);
            return res;
        }
        #endregion

        #region BindAliPayVipMember
        /// <summary>
        /// 支付宝付费会员绑定Mallcoo会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel BindAliPayVipMember(AliPayVipMemberRequest request)
        {
            var res = _client.Post<AliPayVipMemberRequest, ResponseModel>(APIUrl.BindAliPayVipMember, request);
            return res;
        }

        #endregion

        #region GetMemberTagByUserID
        /// <summary>
        /// 根据用户ID获取会员标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetMemberTagByUserIDResponse GetMemberTagByUserID(GetMemberTagByUserIDRequest request)
        {
            var res = _client.Post<GetMemberTagByUserIDRequest, GetMemberTagByUserIDResponse>(APIUrl.GetMemberTagByUserID, request);
            return res;
        }
        #endregion
        #region BindTmallMember
        /// <summary>
        /// 绑定Tmall会员
        /// </summary>
        /// <returns></returns>
        public BindTmallMemberResponse BindTmallMember(BindTmallMemberRequest request)
        {
            var res = _client.Post<BindTmallMemberRequest, BindTmallMemberResponse>(APIUrl.BindTmallMember, request);
            return res;
        }
        #endregion

        #region GetWaitApprovePTBonusCount
        /// <summary>
        /// 获取商场待审核拍照积分数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetWaitApprovePTBonusResponse GetWaitApprovePTBonus(GetWaitApprovePTBonusRequest request)
        {
            var res = _client.Post<GetWaitApprovePTBonusRequest, GetWaitApprovePTBonusResponse>(APIUrl.GetWaitApprovePTBonus, request);
            return res;
        }
        #endregion
        #region GetUserIDByFace
        /// <summary>
        /// 通过人脸获取用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetUserIDByFaceResponse GetUserIDByFace(GetUserIDByFaceRequest request)
        {
            var res = _client.Post<GetUserIDByFaceRequest, GetUserIDByFaceResponse>(APIUrl.GetUserIDByFace, request);
            return res;
        }
        #endregion
        #region BindUserFaceByMoible
        /// <summary>
        /// 根据手机号绑定人脸与用户关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public BindUserFaceByMobileResponse BindUserFaceByMobile(BindUserFaceByMobileRequest request)
        {
            var res = _client.Post<BindUserFaceByMobileRequest, BindUserFaceByMobileResponse>(APIUrl.BindUserFaceByMobile, request);
            return res;
        }
        #endregion

        #region AddReceiptVerifyRecord
        /// <summary>
        /// 提交众包审核单
        /// </summary>
        /// <returns></returns>
        public ResponseModel AddReceiptVerifyRecord(AddReceiptVerifyRecordRequest request)
        {
            var res = _client.Post<AddReceiptVerifyRecordRequest, ResponseModel>(APIUrl.AddReceiptVerifyRecord, request);
            return res;
        }
        #endregion

        #region GetUserCheckInList
        /// <summary>
        /// 获取用户签到信息集合
        /// </summary>
        /// <returns></returns>
        public UserCheckInListResponse GetUserCheckInList(UserCheckInListRequest request)
        {
            var res = _client.Post<UserCheckInListRequest, UserCheckInListResponse>(APIUrl.GetUserCheckInList, request);
            return res;
        }
        #endregion

        #region MemberNotice
        /// <summary>
        /// 会员变更通知
        /// </summary>
        /// <returns></returns>
        public ResponseModel MemberNotice(MemberNoticeRquest request)
        {
            var res = _client.Post<MemberNoticeRquest, ResponseModel>(APIUrl.MemberNotice, request);
            return res;
        }
        #endregion
       


       

        #region GetMmeberCardConfigSNS
        /// <summary>
        /// 获取第三方平台关联信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetMemberCardConfigSNSResponse GetMemberCardConfigSNS(GetMemberCardConfigSNSRequest request)
        {
            var res = _client.Post<GetMemberCardConfigSNSRequest, GetMemberCardConfigSNSResponse>(APIUrl.GetMemberCardConfigSNS, request);
            return res;
        }
        #endregion

        #region GetMemberTagList
        /// <summary>
        /// 获取会员标签（商场）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetMemberTagListResponse GetMemberTagList(GetMemberTagListRequest request)
        {
            var res = _client.Post<GetMemberTagListRequest, GetMemberTagListResponse>(APIUrl.GetMemberTagList, request);
            return res;
        }
        #endregion

        #region GetUserAgreementConfig
        /// <summary>
        /// 获取用户协议配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetUserAgreementConfigResponse GetUserAgreementConfig(GetUserAgreementConfigRequest request)
        {
            var res = _client.Post<GetUserAgreementConfigRequest, GetUserAgreementConfigResponse>(APIUrl.GetUserAgreementConfig, request);
            return res;
        }
        #endregion

        #region GetUserAgreementConfig
        /// <summary>
        /// 检查用户是否需要确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CheckUserAgreementConfirmResponse CheckUserAgreementConfirm(CheckUserAgreementConfirmRequest request)
        {
            var res = _client.Post<CheckUserAgreementConfirmRequest, CheckUserAgreementConfirmResponse>(APIUrl.CheckUserAgreementConfirm, request);
            return res;
        }
        #endregion

        #region GetUserAgreementConfig
        /// <summary>
        /// 用户确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel UserAgreementConfirm(UserAgreementConfirmRequest request)
        {
            var res = _client.Post<UserAgreementConfirmRequest, ResponseModel>(APIUrl.UserAgreementConfirm, request);
            return res;
        }
        #endregion
        #region GetGradeRecord
        /// <summary>
        /// 获取会员等级变更记录信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetGradeRecordResponse GetGradeRecord(GetGradeRecordRequest request)
        {
            var res = _client.Post<GetGradeRecordRequest, GetGradeRecordResponse>(APIUrl.GetGradeRecord, request);
            return res;
        }
        #endregion

        #region ReturnConsumeReward
        /// <summary>
        /// 消费奖励退(生成退货单据)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ReturnConsumeResponse ReturnConsumeReward(ReturnConsumeRequest request)
        {
            var res = _client.Post<ReturnConsumeRequest, ReturnConsumeResponse>(APIUrl.ReturnConsumeReward, request);
            return res;
        }
        #endregion
      
        #region GetWaitApproveBonusLimit
        /// <summary>
        /// 获取商场待审核的超上限积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetWaitApproveBonusLimitResponse GetWaitApproveBonusLimit(GetWaitApproveBonusLimitRequest request)
        {
            var res = _client.Post<GetWaitApproveBonusLimitRequest, GetWaitApproveBonusLimitResponse>(APIUrl.GetWaitApproveBonusLimit, request);
            return res;
        }
        #endregion

        #region GetAliPayCRMConfig
        /// <summary>
        /// 获取支付宝会员卡配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetAliPayCRMConfigResponse GetAliPayCRMConfig(GetAliPayCRMConfigRequest request)
        {
            var res = _client.Post<GetAliPayCRMConfigRequest, GetAliPayCRMConfigResponse>(APIUrl.GetAliPayCRMConfig, request);
            return res;
        }
        #endregion

        #region AliPayCardUpgrade
        /// <summary>
        /// 保存支付宝项目级会员卡模板
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public SaveAliPayProjectTemplateResponse SaveProjectTemplate(SaveAliPayProjectTemplateRequest request)
        {
            var res = LongRunningClient.Post<SaveAliPayProjectTemplateRequest, SaveAliPayProjectTemplateResponse>(APIUrl.SaveAliPayProjectTemplate, request);
            return res;
        }
        #endregion

        #region RegisterPosTicketBonus
        /// <summary>
        /// 拍照积分登记(暂MP后台调用&&返回Dto对象字段ID)
        /// </summary>
        public RegisterPosTicketBonusResponse RegisterPosTicketBonus(RegisterPosTicketBonusRequest request)
        {
            var res = _client.Post<RegisterPosTicketBonusRequest, RegisterPosTicketBonusResponse>(APIUrl.RegisterPosTicketBonus, request);
            return res;
        }
        #endregion
        #region GetLightUID
        /// <summary>
        /// 获取lightuid
        /// </summary>
        public GetLightUIDResponse GetLightUID(GetLightUIDRequest request)
        {
            var res = _client.Post<GetLightUIDRequest, GetLightUIDResponse>(APIUrl.GetLightUID, request);
            return res;
        }
        #endregion
        #region {GetDynamicMemberNo}
        /// <summary>
        /// 获取动态会员码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetDynamicMemberNoResponse GetDynamicMemberNo(GetDynamicMemberNoRequest request)
        {
            var res = _client.Post<GetDynamicMemberNoRequest, GetDynamicMemberNoResponse>(APIUrl.GetDynamicMemberNo, request);
            return res;
        }
        #endregion
        #region GetMallCardSNS
        /// <summary>
        /// 获取会员与第三方SNS平台关联
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetMallCardSNSResponse GetMallCardSNS(GetMallCardSNSRequest request)
        {
            var res = _client.Post<GetMallCardSNSRequest, GetMallCardSNSResponse>(APIUrl.GetMallCardSNS, request);
            return res;
        }
        #endregion

        #region GetFailPosTicketBonusCount
        /// <summary>
        /// 获取商场审核失败拍照积分数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetFailPosTicketBonusResponse GetFailPosTicketBonus(GetFailPosTicketBonusRequest request)
        {
            var res = _client.Post<GetFailPosTicketBonusRequest, GetFailPosTicketBonusResponse>(APIUrl.GetFailPosTicketBonus, request);
            return res;
        }
        #endregion
        #region GetBonusClearConfig
        /// <summary>
        /// 获取积分清零配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetBonusClearConfigResponse GetBonusClearConfig(GetBonusClearConfigRequest request)
        {
            var res = _client.Post<GetBonusClearConfigRequest, GetBonusClearConfigResponse>(APIUrl.GetBonusClearConfig, request);
            return res;
        }
        #endregion

        #region CRMBonusVerifyCallBack
        /// <summary>
        /// 线下积分审核回调接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel CRMBonusVerifyCallBack(CRMBonusVerifyCallBackRequest request)
        {
            var res = _client.Post<CRMBonusVerifyCallBackRequest, ResponseModel>(APIUrl.CRMBonusVerifyCallBack, request);
            return res;
        }
        #endregion

        #region CRMBonusInvalidCallBack
        /// <summary>
        /// 线下积分作废回调接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel CRMBonusInvalidCallBack(CRMBonusInvalidCallBackRequest request)
        {
            var res = _client.Post<CRMBonusInvalidCallBackRequest, ResponseModel>(APIUrl.CRMBonusInvalidCallBack, request);
            return res;
        }
        #endregion

        #region GetClearBonusDetail
        /// <summary>
        /// 获取用户积分清零明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetClearBonusDetailResponse GetClearBonusDetail(GetClearBonusDetailRequest request)
        {
            var res = _client.Post<GetClearBonusDetailRequest, GetClearBonusDetailResponse>(APIUrl.GetClearBonusDetail, request);
            return res;
        }
        #endregion

        #region GetMallCardByDynamicMemberNo
        /// <summary>
        /// 获取会员信息-根据动态会员码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetMallCardByDynamicNoResponse GetMallCardByDynamicMemberNo(GetMallCardByDynamicNoRequest request)
        {
            var res = _client.Post<GetMallCardByDynamicNoRequest, GetMallCardByDynamicNoResponse>(APIUrl.GetMallCardByDynamicMemberNo, request);
            return res;
        }
        #endregion

        
        #region GetMallCardPreDeCondition
        /// <summary>
        /// 获取会员预降级记录
        /// </summary>
        /// <returns></returns>
        public GetMallCardPreDeConditionResponse GetMallCardPreDeCondition(GetMallCardPreDeConditionRequest request)
        {
            var res = _client.Post<GetMallCardPreDeConditionRequest, GetMallCardPreDeConditionResponse>(APIUrl.GetMallCardPreDeCondition, request);
            return res;
        }
        #endregion

        #region GetAsyncOpenCard
        /// <summary>
        /// 获取异步开卡信息
        /// </summary>
        /// <returns></returns>
        public GetAsyncOpenCardResponse GetAsyncOpenCard(GetAsyncOpenCardRequest request)
        {
            var res = _client.Post<GetAsyncOpenCardRequest, GetAsyncOpenCardResponse>(APIUrl.GetAsyncOpenCard, request);
            return res;
        }
        #endregion

        #region LoginAliPayMini
        /// <summary>
        /// 支付宝小程序登录
        /// </summary>
        /// <returns></returns>
        public LoginAliPayMiniResponse LoginAliPayMini(LoginAliPayMiniRequest request)
        {
            var res = _client.Post<LoginAliPayMiniRequest, LoginAliPayMiniResponse>(APIUrl.LoginAliPayMini, request);
            return res;
        }
        #endregion

        #region GroupLoginAliPayMini
        /// <summary>
        /// 集团商场支付宝登录-集团切换商场
        /// </summary>
        /// <returns></returns>
        public ResponseModel GroupLoginAliPayMini(GroupLoginAliPayMiniRequest request)
        {
            var res = _client.Post<GroupLoginAliPayMiniRequest, ResponseModel>(APIUrl.GroupLoginAliPayMini, request);
            return res;
        }
        #endregion

        #region PostUserV2
        /// <summary>
        /// Post用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel PostUserV2(UserPostRequestV2 request)
        {
            var res = _client.Post<UserPostRequestV2, ResponseModel>(APIUrl.PostUserV2, request);
            return res;
        }
        #endregion

        #region GetLightUser
        /// <summary>
        /// 获取LightUser
        /// </summary>
        public GetLightUserResponse GetLightUser(GetLightUserRequest request)
        {
            var res = _client.Post<GetLightUserRequest, GetLightUserResponse>(APIUrl.GetLightUser, request);
            return res;
        }
        #endregion

        #region AutoIntegralAuth
        /// <summary>
        /// 支付宝自动积分授权
        /// </summary>
        public ResponseModel AutoIntegralAuth(AliPayAutoIntegralAuthRequest request)
        {
            var res = _client.Post<AliPayAutoIntegralAuthRequest, ResponseModel>(APIUrl.AutoIntegralAuth, request);
 return res;
        }
  #endregion
        #region ChangeOnlineUserMobile
        /// <summary>
        /// 本地crm修改线上用户手机接口
        /// </summary>
        /// <returns></returns>
        public ResponseModel ChangeOnlineUserMobile(ChangeOnlineUserMobileRequest request)
        {
            var res = _client.Post<ChangeOnlineUserMobileRequest, ResponseModel>(APIUrl.ChangeOnlineUserMobile, request);
            return res;
        }
        #endregion

        #region GetAutoIntegralAuth
        /// <summary>
        /// 获取支付宝自动积分授权
        /// </summary>
        public GetAliPayAutoIntegralAuthResponse GetAutoIntegralAuth(GetAliPayAutoIntegralAuthRequest request)
        {
            var res = _client.Post<GetAliPayAutoIntegralAuthRequest, GetAliPayAutoIntegralAuthResponse>(APIUrl.GetAutoIntegralAuth, request);
 return res;
        }
 #endregion
        #region LocalCRM

        #region MemberNotice
        /// <summary>
        /// 本地crm等级变更发送mq
        /// </summary>
        /// <returns></returns>
        public ResponseModel MallCardUpGradeMQ(MallCardUpGradeMQRequest request)
        {
            var res = _client.Post<MallCardUpGradeMQRequest, ResponseModel>(APIUrl.MallCardUpGradeMQ, request);
            return res;
        }
        #endregion

        #region SendBonusLimitMQ
        /// <summary>
        /// 本地crm积分超上线事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel SendBonusLimitMQ(SendBonusLimitMQRequest request)
        {
            var res = _client.Post<SendBonusLimitMQRequest, ResponseModel>(APIUrl.SendBonusLimitMQ, request);
            return res;
        }
        #endregion

        #region ModifyVipBonusMQ
        /// <summary>
        /// 本地crm积分变更事件
        /// </summary>
        /// <returns></returns>
        public ResponseModel ModifyVipBonusMQ(ModifyVipBonusMQRequest request)
        {
            var res = _client.Post<ModifyVipBonusMQRequest, ResponseModel>(APIUrl.ModifyVipBonusMQ, request);
            return res;
        }
        #endregion

        #region ChangeUserMobileMQ
        /// <summary>
        /// 本地crm修改线上用户手机事件
        /// </summary>
        /// <returns></returns>
        public ResponseModel ChangeUserMobileMQ(ChangeUserMobileMQRequest request)
        {
            var res = _client.Post<ChangeUserMobileMQRequest, ResponseModel>(APIUrl.ChangeUserMobileMQ, request);
            return res;
        }
        #endregion

        #region ChangeMallCardStatusMQ
        /// <summary>
        /// 本地crm修改会员状态事件
        /// </summary>
        /// <returns></returns>
        public ResponseModel ChangeMallCardStatusMQ(ChangeMallCardStatusMQRequest request)
        {
            var res = _client.Post<ChangeMallCardStatusMQRequest, ResponseModel>(APIUrl.ChangeMallCardStatusMQ, request);
            return res;
        }
        #endregion

        #region AddMallCardMQ
        /// <summary>
        /// 本地crm会员新增事件
        /// </summary>
        /// <returns></returns>
        public ResponseModel AddMallCardMQ(AddMallCardMQRequest request)
        {
            var res = _client.Post<AddMallCardMQRequest, ResponseModel>(APIUrl.AddMallCardMQ, request);
            return res;
        }
        #endregion

        #region AutoIntegralAuth
        /// <summary>
        /// 删除支付宝自动积分授权
        /// </summary>
        public ResponseModel DelAutoIntegralAuth(DelAliPayAutoIntegralAuthRequest request)
        {
            var res = _client.Post<DelAliPayAutoIntegralAuthRequest, ResponseModel>(APIUrl.DelAutoIntegralAuth, request);
  return res;
        }
        #endregion

        #region AddBonusClearSendMeassgeTask
        /// <summary>
        /// 添加支付宝积分清零消息发送任务
        /// </summary>
        public ResponseModel AddBonusClearSendMeassgeTask(AddAliPayBonusClearSendMeassgeTaskRequest request)
        {
            var res = _client.Post<AddAliPayBonusClearSendMeassgeTaskRequest, ResponseModel>(APIUrl.AddBonusClearSendMeassgeTask, request);
            return res;
        }
        #endregion

        #region ChangeUserStatusMQ
        /// <summary>
        /// 本地crm修改用户状态事件
        /// </summary>
        /// <returns></returns>
        public ResponseModel ChangeUserStatusMQ(ChangeUserStatusMQRequest request)
        {
            var res = _client.Post<ChangeUserStatusMQRequest, ResponseModel>(APIUrl.ChangeUserStatusMQ, request);
            return res;
        }
        #endregion

        #region UserSNSTokenNotify
        /// <summary>
        /// 用户SNSToken变更
        /// </summary>
        public ResponseModel UserSNSTokenNotify(UserSNSTokenNotifyRequest request)
        {
            var res = _client.Post<UserSNSTokenNotifyRequest, ResponseModel>(APIUrl.UserSNSTokenNotify, request);
  return res;
        }
        #endregion
        #region ChangeUserInfoMQ
        /// <summary>
        /// 本地crm修改用户资料事件
        /// </summary>
        /// <returns></returns>
        public ResponseModel ChangeUserInfoMQ(ChangeUserInfoMQRequet request)
        {
            var res = _client.Post<ChangeUserInfoMQRequet, ResponseModel>(APIUrl.ChangeUserInfoMQ, request);
            return res;
        }
        #endregion

        #region GetUserSNSToken
        /// <summary>
        /// 获取用户SNSToken
        /// </summary>
        public GetUserSNSTokenResponse GetUserSNSToken(GetUserSNSTokenRequest request)
        {
            var res = _client.Post<GetUserSNSTokenRequest, GetUserSNSTokenResponse>(APIUrl.GetUserSNSToken, request);
            return res;
        }
        #endregion
        #region GetUserExpiredBounsPlan
        /// <summary>
        /// 获取用户积分清零计划
        /// </summary>
        public UserExpiredBounsPlanResponse GetUserExpiredBounsPlan(UserExpiredBounsPlanRequest request)
        {
            var res = _client.Post<UserExpiredBounsPlanRequest, UserExpiredBounsPlanResponse>(APIUrl.GetUserExpiredBounsPlan, request);
            return res;
        }
 
        #endregion

        #region ConsumeBonusMQ
        /// <summary>
        /// 本地CRM消费积分事件
        /// </summary>
        /// <returns></returns>
        public ResponseModel ConsumeBonusMQ(ConsumeBonusMQRequest request)
        {
            var res = _client.Post<ConsumeBonusMQRequest, ResponseModel>(APIUrl.ConsumeBonusMQ, request);
            return res;
        }
        #endregion

        /// <summary>
        /// 本地CRM退货退积分事件
        /// </summary>
        /// <param name="requet"></param>
        /// <returns></returns>
        public ResponseModel ReturnConsumeMQ(ReturnConsumeMQRequest requet)
        {
            var res = _client.Post<ReturnConsumeMQRequest, ResponseModel>(APIUrl.ReturnConsumeMQ, requet);
            return res;
        }

        /// <summary>
        /// 本地CRM消费积分作废事件
        /// </summary>
        /// <param name="requet"></param>
        /// <returns></returns>
        public ResponseModel DiscardConsBonusMQ(DiscardConsBonusMQRequest requet)
        {
            var res = _client.Post<DiscardConsBonusMQRequest, ResponseModel>(APIUrl.DiscardConsBonusMQ, requet);
            return res;
        }

        /// <summary>
        /// 本地CRM积分审核事件
        /// </summary>
        /// <param name="requet"></param>
        /// <returns></returns>
        public ResponseModel BonusVerifyMQ(BonusVerifyMQRequest requet)
        {
            var res = _client.Post<BonusVerifyMQRequest, ResponseModel>(APIUrl.BonusVerifyMQ, requet);
            return res;
        }

        /// <summary>
        /// 本地crm用户黑白名单变更事件
        /// </summary>
        /// <param name="requet"></param>
        /// <returns></returns>
        public ResponseModel UserRiskMQ(UserRiskMQRequest requet)
        {
            var res = _client.Post<UserRiskMQRequest, ResponseModel>(APIUrl.UserRiskMQ, requet);
            return res;
        }
        #endregion

        #region LoginOffMallCard
        /// <summary>
        /// 会员注销(暂后台使用)-只注销会员
        /// </summary>
        public ResponseModel LoginOffMallCard(LoginOffMallCardRequest request)
        {
            var res = _client.Post<LoginOffMallCardRequest, ResponseModel>(APIUrl.LoginOffMallCard, request);
            return res;
        }
        #endregion

        #region LoginYunShanFuMini
        /// <summary>
        /// 云闪付小程序登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public LoginYunShanFuMiniResponse LoginYunShanFuMini(LoginYunShanFuMiniRequest request)
        {
            var res = _client.Post<LoginYunShanFuMiniRequest, LoginYunShanFuMiniResponse>(APIUrl.LoginYunShanFuMini, request);
            return res;
        }
        #endregion

        #region  YunshanfuUserCardNotify
        /// <summary>
        /// 云闪付删卡回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel YunshanfuUserCardNotify(YunshanfuUserCardNotifyRequest request)
        {
            var res = _client.Post<YunshanfuUserCardNotifyRequest, ResponseModel>(APIUrl.YunshanfuUserCardNotify, request);
            return res;
        }
        
        /// <summary>
        /// 云闪付用户取消授权通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel YunshanfuUserAuthCancelNotify(YunshanfuUserAuthCancelNotifyRequest request)
        {
            return _client.Post<YunshanfuUserAuthCancelNotifyRequest, ResponseModel>(APIUrl.YunshanfuUserAuthCancelNotify, request);
        }
        #endregion
        
        #region { 用户自动积分授权 }

        /// <summary>
        /// 用户自动积分授权创建
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel AutoIntegralAuthSNSCreate(AutoIntegralAuthSNSCreateRequest request)
        {
            return _client.Post<AutoIntegralAuthSNSCreateRequest, ResponseModel>(APIUrl.AutoIntegralAuthSNSCreate, request);
        }
        
        /// <summary>
        /// 用户自动积分授权是否已授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<bool> AutoIntegralAuthSNSExists(AutoIntegralAuthSNSExistsRequest request)
        {
            return _client.Post<AutoIntegralAuthSNSExistsRequest, ResponseModel<bool>>(APIUrl.AutoIntegralAuthSNSExists, request);
        }

        #endregion

        #region 用户协议V2
        /// <summary>
        /// 获取用户协议配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetUserAgreementConfigV2Response GetUserAgreementConfigV2(GetUserAgreementConfigV2Request request)
        {
            var res = _client.Post<GetUserAgreementConfigV2Request, GetUserAgreementConfigV2Response>(APIUrl.GetUserAgreementConfigV2, request);
            return res;
        }

        /// <summary>
        /// 检查用户是否需要确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CheckUserAgreementConfirmV2Response CheckUserAgreementConfirmV2(CheckUserAgreementConfirmV2Request request)
        {
            var res =_client.Post<CheckUserAgreementConfirmV2Request, CheckUserAgreementConfirmV2Response>(APIUrl.CheckUserAgreementConfirmV2, request);
            return res;
        }

        /// <summary>
        /// 用户确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel UserAgreementConfirmV2(UserAgreementConfirmV2Request request)
        {
            var res =_client.Post<UserAgreementConfirmV2Request, ResponseModel>(APIUrl.UserAgreementConfirmV2, request);
            return res;
        }

        #endregion

        #region MallCardGradeRetain
        /// <summary>
        /// 会员卡等级保级成功提醒
        /// </summary>
        public ResponseModel MallCardGradeRetain(MallCardGradeRetainRequest request)
        {
            var res = _client.Post<MallCardGradeRetainRequest, ResponseModel>(APIUrl.MallCardGradeRetain, request);
            return res;
        }
        #endregion

        /// <summary>
        /// 获取会员最近一次等级变更记录信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetLastGradeRecordResponse GetLastGradeRecord(GetGradeRecordRequest request)
        {
            var res = _client.Post<GetGradeRecordRequest, GetLastGradeRecordResponse>(APIUrl.GetLastGradeRecord, request);
            return res;
        }

        /// <summary>
        /// 验证Token
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CheckTokenResponse CheckToken(CheckTokenRequest request)
        {
            var res = _client.Post<CheckTokenRequest, CheckTokenResponse>(APIUrl.CheckToken, request);
            return res;
        }

        /// <summary>
        /// 获取升降级规则列表(新版)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public NewGradeChangeRuleResponse GetNewGradeChangeRuleList(NewGradeChangeRuleRequest request)
        {
            var res = _client.Post<NewGradeChangeRuleRequest, NewGradeChangeRuleResponse>(APIUrl.GetNewGradeChangeRuleList, request);
            return res;
        }

        /// <summary>
        /// 获取会员预降级记录(新版)
        /// </summary>
        /// <returns></returns>
        public GetMallCardPreDeConditionResponse GetNewMallCardPreDeCondition(GetMallCardPreDeConditionRequest request)
        {
            var res = _client.Post<GetMallCardPreDeConditionRequest, GetMallCardPreDeConditionResponse>(APIUrl.GetNewMallCardPreDeCondition, request);
            return res;
        }

        #region 微信会员卡接口
        /// <summary>
        /// 微信会员卡激活事件通知
        /// </summary>
        /// <returns></returns>
        public ResponseModel UserOpenCardNotify(WxUserCardOpenCardNotifyRequest request)
        {
            var res = _client.Post<WxUserCardOpenCardNotifyRequest, ResponseModel>(APIUrl.UserOpenCardNotify, request);
            return res;
        }
        /// <summary>
        /// 微信小白盒半屏拉新激活通知
        /// </summary>
        public ResponseModel MemberCardActivateNotify(WxUserCardOpenCardNotifyRequest request)
        {
            var res = _client.Post<WxUserCardOpenCardNotifyRequest, ResponseModel>(APIUrl.MemberCardActivateNotify, request);
            return res;
        }
        /// <summary>
        /// 微信会员卡管理通知（暂时为删卡通知）
        /// </summary>
        /// <returns></returns>
        public ResponseModel UserCardManageNotify(WxUserCardManageNotifyRequest request)
        {
            var res = _client.Post<WxUserCardManageNotifyRequest, ResponseModel>(APIUrl.UserCardManageNotify, request);
            return res;
        }
        /// <summary>
        /// 获取微信会员卡配置
        /// </summary>
        /// <returns></returns>
        public GetWxMemberCardConfigResponse GetWxMemberCardConfig(GetWxMemberCardConfigRequest request)
        {
            var res = _client.Post<GetWxMemberCardConfigRequest, GetWxMemberCardConfigResponse>(APIUrl.GetWxMemberCardConfig, request);
            return res;
        }
        /// <summary>
        /// 微信会员卡变化通知
        /// </summary>
        /// <returns></returns>
        public ResponseModel WxMemberConfigNotify(WxMemberConfigNotifyRequest request)
        {
            var res = _client.Post<WxMemberConfigNotifyRequest, ResponseModel>(APIUrl.WxMemberConfigNotify, request);
            return res;
        }
        #endregion

        /// <summary>
        /// 绑定用户与SNS关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel BindUserAndUserSNSInfo(BindUserAndUserSNSInfoRequest request)
        {
            var res = _client.Post<BindUserAndUserSNSInfoRequest, ResponseModel>(APIUrl.BindUserAndUserSNSInfo, request);
            return res;
        }

        /// <summary>
        /// 获取SNS用户OpenID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetNewUserSNSInfoResponse GetNewUserSNSInfo(GetNewUserSNSInfoRequest request)
        {
            var res = _client.Post<GetNewUserSNSInfoRequest, GetNewUserSNSInfoResponse>(APIUrl.GetNewUserSNSInfo, request);
            return res;
        }

        #region 用户隐私协议
        /// <summary>
        /// 获取用户协议配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetPrivacyAgreementResponse GetPrivacyAgreement(GetPrivacyAgreementRequest request)
        {
            var res = _client.Post<GetPrivacyAgreementRequest, GetPrivacyAgreementResponse>(APIUrl.GetPrivacyAgreement, request);
            return res;
        }

        /// <summary>
        /// 检查用户是否需要确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel PrivacyAgreementAuth(PrivacyAgreementAuthRequest request)
        {
            var res = _client.Post<PrivacyAgreementAuthRequest, ResponseModel>(APIUrl.PrivacyAgreementAuth, request);
            return res;
        }

        /// <summary>
        /// 隐私协议撤回
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel PrivacyAgreementRevoke(PrivacyAgreementRevokeRequest request)
        {
            var res = _client.Post<PrivacyAgreementRevokeRequest, ResponseModel>(APIUrl.PrivacyAgreementRevoke, request);
            return res;
        }

        /// <summary>
        /// 查询用户是否已授权隐私协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CheckUserPrivacyAuthResponse CheckUserPrivacyAuth(CheckUserPrivacyAuthRequest request)
        {
            var res = _client.Post<CheckUserPrivacyAuthRequest, CheckUserPrivacyAuthResponse>(APIUrl.CheckUserPrivacyAuth, request);
            return res;
        }
        #endregion

        /// <summary>
        /// 获取微信会员卡业务配置
        /// </summary>
        /// <returns></returns>
        public GetWxMemberBusConfigResponse GetWxMemberBusConfig(GetWxMemberBusConfigRequest request)
        {
            var res = _client.Post<GetWxMemberBusConfigRequest, GetWxMemberBusConfigResponse>(APIUrl.GetWxMemberBusConfig, request);
            return res;
        }

        /// <summary>
        /// 小票识别接口
        /// </summary>
        /// <returns></returns>
        public ReceiptDiscernResponse ReceiptDiscern(ReceiptDiscernRequest request)
        {
            var res = _client.Post<ReceiptDiscernRequest, ReceiptDiscernResponse>(APIUrl.ReceiptDiscern, request);
            return res;
        }

        #region 新版协议接口
        /// <summary>
        /// 获取用户协议配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetNewUserAgreementConfigResponse GetNewUserAgreementConfig(GetNewUserAgreementConfigRequest request)
        {
            var res = _client.Post<GetNewUserAgreementConfigRequest, GetNewUserAgreementConfigResponse>(APIUrl.GetNewUserAgreementConfig, request);
            return res;
        }
        /// <summary>
        /// 检查用户是否需要确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public NewCheckUserAgreementConfirmResponse NewCheckUserAgreementConfirm(NewCheckUserAgreementConfirmRequest request)
        {
            var res = _client.Post<NewCheckUserAgreementConfirmRequest, NewCheckUserAgreementConfirmResponse>(APIUrl.NewCheckUserAgreementConfirm, request);
            return res;
        }
        /// <summary>
        /// 用户确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel NewUserAgreementConfirm(NewUserAgreementConfirmRequest request)
        {
            var res = _client.Post<NewUserAgreementConfirmRequest, ResponseModel>(APIUrl.NewUserAgreementConfirm, request);
            return res;
        }
        /// <summary>
        /// 获取用户协议内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetUserAgreementContentResponse GetUserAgreementContent(GetUserAgreementContentRequest request)
        {
            var res = _client.Post<GetUserAgreementContentRequest, GetUserAgreementContentResponse>(APIUrl.GetUserAgreementContent, request);
            return res;
        }

        /// <summary>
        /// 获取用户隐私协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetNewPrivacyAgreementResponse GetNewPrivacyAgreement(GetNewPrivacyAgreementRequest request)
        {
            var res = _client.Post<GetNewPrivacyAgreementRequest, GetNewPrivacyAgreementResponse>(APIUrl.GetNewPrivacyAgreement, request);
            return res;
        }

        /// <summary>
        /// 获取隐私协议内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetPrivacyAgreementContentResponse GetPrivacyAgreementContent(GetPrivacyAgreementContentRequest request)
        {
            var res = _client.Post<GetPrivacyAgreementContentRequest, GetPrivacyAgreementContentResponse>(APIUrl.GetPrivacyAgreementContent, request);
            return res;
        }
        #endregion

        /// <summary>
        /// 查询用户资料修改记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetUserInfoChangeHistoryResponse GetUserInfoChangeHistory(GetUserInfoChangeHistoryRequest request)
        {
            var res = _client.Post<GetUserInfoChangeHistoryRequest, GetUserInfoChangeHistoryResponse>(APIUrl.GetUserInfoChangeHistory, request);
            return res;
        }

        /// <summary>
        /// 查询用户资料修改记录明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetUserInfoChangeItemsResponse GetUserInfoChangeItems(GetUserInfoChangeItemsRequest request)
        {
            var res = _client.Post<GetUserInfoChangeItemsRequest, GetUserInfoChangeItemsResponse>(APIUrl.GetUserInfoChangeItems, request);
            return res;
        }

        /// <summary>
        /// 获取升降级备注配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetGradeCommentConfigResponse GetGradeCommentConfig(GetGradeCommentConfigRequest request)
        {
            var res = _client.Post<GetGradeCommentConfigRequest, GetGradeCommentConfigResponse>(APIUrl.GetGradeCommentConfig, request);
            return res;
        }

        /// <summary>
        /// 查询消费积分汇总(批量)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetConsBonusSumBatchResponse GetConsBonusSumBatch(GetConsBonusSumBatchRequest request)
        {
            var res = _client.Post<GetConsBonusSumBatchRequest, GetConsBonusSumBatchResponse>(APIUrl.GetConsBonusSumBatch, request);
            return res;
        }

        /// <summary>
        /// 获取用户消费金额总和
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetConsumeAmonutSumResponse GetConsumeAmonutSum(GetConsumeAmonutSumRequest request)
        {
            var res = _client.Post<GetConsumeAmonutSumRequest, GetConsumeAmonutSumResponse>(APIUrl.GetConsumeAmonutSum, request);
            return res;
        }

        #region 招商定制接口
        /// <summary>
        /// 查询荟豆历史
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetZsskHuiDouListResponse ZsskGetHuiDouList(GetZsskHuiDouListRequest request)
        {
            var res = _client.Post<GetZsskHuiDouListRequest, GetZsskHuiDouListResponse>(APIUrl.ZsskGetHuiDouList, request);
            return res;
        }

        /// <summary>
        /// 查询荟豆详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetZsskHuiDouDetailResponse ZsskGetHuiDouDetail(GetZsskHuiDouDetailRequest request)
        {
            var res = _client.Post<GetZsskHuiDouDetailRequest, GetZsskHuiDouDetailResponse>(APIUrl.ZsskGetHuiDouDetail, request);
            return res;
        }

        /// <summary>
        /// 切换成社商银行的时候，crm中用户积分拆解详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetCrmUserBonusDetailListResponse GetCrmUserBonusDetailList(GetCrmUserBonusDetailListRequest request)
        {
            var res = _client.Post<GetCrmUserBonusDetailListRequest, GetCrmUserBonusDetailListResponse>(APIUrl.ZsskGetCrmUserBonusDetailList, request);
            return res;
        }
        #endregion


        /// <summary>
        /// 获取高级配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetAdvanceConfigResponse GetAdvanceConfig(GetAdvanceConfigRequest request)
        {
            var res = _client.Post<GetAdvanceConfigRequest, GetAdvanceConfigResponse>(APIUrl.GetAdvanceConfig, request);
            return res;
        }

        /// <summary>
        /// 获取风控中心分级处置配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetUserRiskCenterDisposeConfigResponse GetUserRiskCenterDisposeConfig(GetUserRiskCenterDisposeConfigRequest request)
        {
            var res = _client.Post<GetUserRiskCenterDisposeConfigRequest, GetUserRiskCenterDisposeConfigResponse>(APIUrl.GetUserRiskCenterDisposeConfig, request);
            return res;
        }

        /// <summary>
        /// 解绑SNSInfo关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel UnBindUserSNSInfo(UnBindUserSNSInfoRequest request)
        {
            var res = _client.Post<UnBindUserSNSInfoRequest, ResponseModel>(APIUrl.UnBindUserSNSInfo, request);
            return res;
        }

        #region GetBonusDiscardReason
        /// <summary>
        /// 获取作废原因配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public BonusDiscardReasonGetResponse GetBonusDiscardReason(BonusDiscardReasonGetRequest request)
        {
            var res = _client.Post<BonusDiscardReasonGetRequest, BonusDiscardReasonGetResponse>(APIUrl.GetBonusDiscardReason, request);
            return res;
        }
        #endregion
        
        

        /// <summary>
        /// 抖音无感积分可积分判定
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<DouyinPointsEligibilityModel> CheckPointsEligible(DouyinPointsEligibilityRequest request)
        {
            var res = _client.Post<DouyinPointsEligibilityRequest, ResponseModel<DouyinPointsEligibilityModel>>(APIUrl.DouyinCheckPointsEligible, request);
            return res;
        }
        
        

        /// <summary>
        /// 校验抖音账户与商场（项目）是否匹配
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<DouyinMallCheckModel> CheckMallAccount(DouyinMallCheckRequest request)
        {
            var res = _client.Post<DouyinMallCheckRequest, ResponseModel<DouyinMallCheckModel>>(APIUrl.DouyinCheckMallAccount, request);
            return res;
        }
        
        
    }
}
