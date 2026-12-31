using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.AuctionPayment;
using Mc.Custom.ClientApp.Service.ContractModel.BJJRJ;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons.CouponPackage;
using Mc.Custom.ClientApp.Service.ContractModel.Deposit;
using Mc.Custom.ClientApp.Service.ContractModel.DianZiYan;
using Mc.Custom.ClientApp.Service.ContractModel.EC;
using Mc.Custom.ClientApp.Service.ContractModel.HGY;
using Mc.Custom.ClientApp.Service.ContractModel.HL;
using Mc.Custom.ClientApp.Service.ContractModel.InnerAuth;
using Mc.Custom.ClientApp.Service.ContractModel.Internal;
using Mc.Custom.ClientApp.Service.ContractModel.JMJT;
using Mc.Custom.ClientApp.Service.ContractModel.Logs;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.ClientApp.Service.ContractModel.OpenAPI;
using Mc.Custom.ClientApp.Service.ContractModel.WanDa;
using Mc.Custom.ClientApp.Service.ContractModel.WeBank;
using Mc.Custom.ClientApp.Service.ContractModel.WeiXin;
using Mc.Custom.ClientApp.Service.ContractModel.XCWY;
using Mc.Custom.ClientApp.Service.ContractModel.XCWY.Model;
using Mc.Custom.ClientApp.Service.ContractModel.XHJ;
using Mc.Custom.ClientApp.Service.ContractModel.XMJZ;
using Mc.Custom.ClientApp.Service.ContractModel.XTD;
using Mc.Custom.ClientApp.Service.ContractModel.YJHJ;
using Mc.Custom.ClientApp.Service.ContractModel.Zhuoyue;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Custom.Client
{
    /// <summary>
    /// 接口客户端
    /// </summary>
    public partial class APIClient
    {

        #region 定义
        private static APIClient _instance = null;
        private RpcHttpClient _client;
        private Func<string> tokenFunc;

        /// <summary>
        /// 获取实例
        /// </summary>
        public static APIClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行CustomAPIClient.Init初始化方法");
                }
                return _instance;
            }
        }
        #endregion

        #region 初始化
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private APIClient(RpcHttpClient client)
        {
            _client = client;
            _client.RequestContentDataHandler += APIClient_RequestContentDataHandler;
            _client.OnRequest += _client_OnRequest;
            _client.OnResponse += _client_OnResponse;
            _client.OnError += _client_OnError;

        }

        private void _client_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, RpcContext rpcContext)
        {
            ;
        }

        private void _client_OnResponse(System.Net.Http.HttpResponseMessage response, RpcContext rpcContext)
        {
            ;
        }

        private void _client_OnRequest(System.Net.Http.HttpRequestMessage request, RpcContext rpcContext)
        {
            var content = request.Content;
            ;
        }

        private void APIClient_RequestContentDataHandler(ref object data)
        {
            if (tokenFunc != null)
            {
                var reqModel = (data as RequestModel);
                if (reqModel != null)
                {
                    reqModel.Header.Token = tokenFunc();
                }
            }
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new APIClient(client);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tokenFunc"></param>
        public void RegisterTokenFunc(Func<string> tokenFunc)
        {
            this.tokenFunc = tokenFunc;
        }
        #endregion

        #region 团购订单
        /// <summary>
        /// 团购订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQGrouponOrderAsync(ClientApp.Service.ContractModel.MQ.GrouponOrderSyncRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MQ.GrouponOrderSyncRequest, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.GrouponOrderUrl, request);
        }
        #endregion

        #region 接口列表
        #region 商场扩展配置接口
        /// <summary>
        /// 根据指定的key查询配置项(异步)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallExtentionConfigResponse> GetMallExtentionConfigAsync(MallExtentionConfigRequest request)
        {
            return await _client.PostAsync<MallExtentionConfigRequest, MallExtentionConfigResponse>(APIUrl.GetMallExtentionConfig, request);
        }

        /// <summary>
        /// 根据指定的key查询配置项(同步)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public MallExtentionConfigResponse GetMallExtentionConfig(MallExtentionConfigRequest request)
        {
            return _client.Post<MallExtentionConfigRequest, MallExtentionConfigResponse>(APIUrl.GetMallExtentionConfig, request);
        }

        /// <summary>
        /// 根据商场批量查询配置项(异步)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallExtentionConfigListResponse> GetMallExtentionConfigListAsync(MallExtentionConfigRequest request)
        {
            return await _client.PostAsync<MallExtentionConfigRequest, MallExtentionConfigListResponse>(APIUrl.GetMallExtentionConfigList, request);
        }

        /// <summary>
        /// 根据商场批量查询配置项(同步)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public MallExtentionConfigListResponse GetMallExtentionConfigList(MallExtentionConfigRequest request)
        {
            return _client.Post<MallExtentionConfigRequest, MallExtentionConfigListResponse>(APIUrl.GetMallExtentionConfigList, request);
        }

        /// <summary>
        /// 根据指定的key查询配置项(异步)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallExtentionConfigResponse> GetMallExtentionConfigByKeyAsync(MallExtentionConfigRequest request)
        {
            return await _client.PostAsync<MallExtentionConfigRequest, MallExtentionConfigResponse>(APIUrl.GetMallExtentionConfigByKey, request);
        }
        #endregion
        #region 微信会员卡接口
        /// <summary>
        /// 根据商场和card_id查询开卡组件url
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WeiXinMemberCardActivateUrlResponse> GetWeiXinMemberCardActivateUrlAsync(WeiXinMemberCardActivateUrlRequest request)
        {
            return await _client.PostAsync<WeiXinMemberCardActivateUrlRequest, WeiXinMemberCardActivateUrlResponse>(APIUrl.GetWeiXinMemberCardActivateUrl, request);
        }
        /// <summary>
        /// 根据进入会员卡事件更新用户会员卡信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel<string>> WeiXinUserViewCardAsync(WeiXinUserViewCardRequest request)
        {
            return await _client.PostAsync<WeiXinUserViewCardRequest, ClientApp.Service.ContractModel.ResponseModel<string>>(APIUrl.UpdateWeiXinUserMemberCardInfo, request);
        }
        #endregion
        #region 微信小程序接口
        /// <summary>
        /// 微信小程序开通商场会员卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MiniProgram.MiniProgramOpenUserMallCardResponse> MiniProgramOpenUserMallCard(ClientApp.Service.ContractModel.MiniProgram.MiniProgramOpenUserMallCardRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MiniProgram.MiniProgramOpenUserMallCardRequest, ClientApp.Service.ContractModel.MiniProgram.MiniProgramOpenUserMallCardResponse>(APIUrl.MiniProgramOpenUserMallCard, request);
        }
        #endregion
        #region 港汇恒隆
        /// <summary>
        /// 港汇恒隆 卡等级提升申请
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.GHHL.MemberTypeUpCreateResponse> GHHLMemberCardTypeUpCreate(ClientApp.Service.ContractModel.GHHL.MemberTypeUpCreateRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.GHHL.MemberTypeUpCreateRequest, ClientApp.Service.ContractModel.GHHL.MemberTypeUpCreateResponse>(APIUrl.GHHLMemberCardTypeUpCreate, request);
        }
        /// <summary>
        /// 港汇恒隆 卡等级提升申请查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.GHHL.MemberTypeUpResponse> GHHLMemberCardTypeUpGet(ClientApp.Service.ContractModel.GHHL.MemberTypeUpRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.GHHL.MemberTypeUpRequest, ClientApp.Service.ContractModel.GHHL.MemberTypeUpResponse>(APIUrl.GHHLMemberCardTypeUpGet, request);
        }
        /// <summary>
        /// 港汇恒隆 卡等级提升审核
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel<bool>> GHHLMemberCardTypeUpCreate(ClientApp.Service.ContractModel.GHHL.MemberTypeUpApprovedRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.GHHL.MemberTypeUpApprovedRequest, ClientApp.Service.ContractModel.ResponseModel<bool>>(APIUrl.GHHLMemberCardTypeUpApproved, request);
        }
        #endregion
        #region 其他
        /// <summary>
        /// 根据扫码字符串拼接url(异步)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CustomResponse> GetScanUrlAsync(CustomRequest request)
        {
            return await _client.PostAsync<CustomRequest, CustomResponse>(APIUrl.GetScanUrl, request);
        }

        /// <summary>
        /// 根据扫码字符串拼接url(同步)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CustomResponse GetScanUrl(CustomRequest request)
        {
            return _client.Post<CustomRequest, CustomResponse>(APIUrl.GetScanUrl, request);
        }
        #endregion


        #region IFS第三方优惠
        /// <summary>
        /// 线下查询优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> GetOrAddThirdPartyDiscountAsync(GetOrAddThirdPartyDiscountRequest request)
        {
            return await _client.PostAsync<GetOrAddThirdPartyDiscountRequest, ResponseModel>(APIUrl.GetOrAddThirdPartyDiscount, request);
        }

        /// <summary>
        /// 线下使用优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> VerifyThirdPartyOfflineDiscountAsync(VerifyThirdPartyDiscountOfflineRequest request)
        {
            return await _client.PostAsync<VerifyThirdPartyDiscountOfflineRequest, ResponseModel>(APIUrl.VerifyThirdPartyOfflineDiscount, request);
        }
        #endregion

        #region 运动云 长风大悦城
        /// <summary>
        /// 添加会员魔镜身体数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AddBodyDataAsync(BodyDataRequest request)
        {
            return await _client.PostAsync<BodyDataRequest, ResponseModel>(APIUrl.AddBodyData, request);
        }

        /// <summary>
        /// 添加会员闸机数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AddGateDataAsync(GateRequest request)
        {
            return await _client.PostAsync<GateRequest, ResponseModel>(APIUrl.AddGateData, request);
        }

        /// <summary>
        /// 添加会员跑步仓数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AddRunningStoreDataAsync(RunningStoreRequest request)
        {
            return await _client.PostAsync<RunningStoreRequest, ResponseModel>(APIUrl.AddRunningStoreData, request);
        }

        #endregion

        #region 邀请发放奖励
        /// <summary>
        /// 邀请发放奖励
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<string>> InviteSuccess(InvitSuccessRequest request)
        {
            return await _client.PostAsync<InvitSuccessRequest, Raven.Rpc.IContractModel.ResponseModel<string>>(APIUrl.InviteSuccess, request);
        }
        #endregion

        #region 开绑卡奖励积分
        /// <summary>
        /// 开绑卡奖励积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<string>> BJJRJOpenOrBindingMallCard(BJJRJOpenOrBindingMallCardRequest request)
        {
            return await _client.PostAsync<BJJRJOpenOrBindingMallCardRequest, Raven.Rpc.IContractModel.ResponseModel<string>>(APIUrl.BJJRJOpenMallCard, request);
        }
        #endregion

        #region 付费会员状态变更
        /// <summary>
        /// 付费会员状态变更
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MemberPlus.MemberPlusChangeStatusResponse> MemberPlusChangeStatus(ClientApp.Service.ContractModel.MemberPlus.MemberPlusChangeStatusRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MemberPlus.MemberPlusChangeStatusRequest, ClientApp.Service.ContractModel.MemberPlus.MemberPlusChangeStatusResponse>(APIUrl.MemberPlusChangeStatus, request);
        }
        #endregion

        #region 消息订阅接口

        /// <summary>
        /// 会员退货退积分消息订阅接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQReturnConsumeBonusAsync(ClientApp.Service.ContractModel.MallCard.MQReturnConsumeBonusRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MallCard.MQReturnConsumeBonusRequest, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.MQReturnConsumeBonusUrl, request);
        }

        /// <summary>
        /// 会员状态变更消息订阅接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQMallCardChangeStatusAsync(ClientApp.Service.ContractModel.MallCard.MQMallCardChangeStatusRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MallCard.MQMallCardChangeStatusRequest, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.MQMallCardChangeStatusUrl, request);
        }

        /// <summary>
        /// 用户状态变更消息订阅接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQUserChangeStatusAsync(ClientApp.Service.ContractModel.MallCard.MQUserChangeStatusRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MallCard.MQUserChangeStatusRequest, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.MQUserChangeStatusUrl, request);
        }

        /// <summary>
        /// 用户注销消息订阅接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQUserLoginOffAsync(ClientApp.Service.ContractModel.MallCard.MQUserLoginOffRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MallCard.MQUserLoginOffRequest, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.MQUserLoginOffUrl, request);
        }
        /// <summary>
        /// 开绑卡消息订阅接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MallCard.MQOpenOrBindingMallCardResponse> MQOpenOrBindingMallCard(ClientApp.Service.ContractModel.MallCard.MQOpenOrBindingMallCardRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MallCard.MQOpenOrBindingMallCardRequest, ClientApp.Service.ContractModel.MallCard.MQOpenOrBindingMallCardResponse>(APIUrl.MQOpenOrBindingMallCard, request);
        }

        /// <summary>
        /// 等级变更消息订阅接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQGradeChange(ClientApp.Service.ContractModel.MallCard.MQGradeChangeRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MallCard.MQGradeChangeRequest, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.MQGradeChange, request);
        }

        /// <summary>
        /// 积分变动消息订阅接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQBonusChange(ClientApp.Service.ContractModel.MallCard.MQBonusChangeRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MallCard.MQBonusChangeRequest, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.MQBonusChange, request);
        }

        /// <summary>
        /// 券发放通知消息订阅接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQCouponSendNotify(ClientApp.Service.ContractModel.Coupons.MQCouponSendNotifyRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Coupons.MQCouponSendNotifyRequest, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.MQCouponSendNotify, request);
        }

        /// <summary>
        /// 消息订阅 - 商家销售V1
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQBIEvent401001(ClientApp.Service.ContractModel.MQ.MQBIEvent401001Request request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MQ.MQBIEvent401001Request, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.MQBIEvent401001, request);
        }
        /// <summary>
        /// 消息订阅 - CRM消费积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQBIEvent504002(ClientApp.Service.ContractModel.MQ.MQBIEvent504002Request request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MQ.MQBIEvent504002Request, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.MQBIEvent504002, request);
        }

        #region 券

        /// <summary>
        /// 消息订阅接口 - 券核销通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQCouponUseNotify(ClientApp.Service.ContractModel.Coupons.MQCouponUseNotifyRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Coupons.MQCouponUseNotifyRequest, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.MQCouponUseNotify, request);
        }

        /// <summary>
        /// 消息订阅接口 - 券撤销核销通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQCouponCancelUseNotify(ClientApp.Service.ContractModel.Coupons.MQCouponCancelUseNotifyRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Coupons.MQCouponCancelUseNotifyRequest, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.MQCouponCancelUseNotify, request);
        }

        /// <summary>
        /// 消息订阅接口 - 券过期通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQCouponExpireNotify(ClientApp.Service.ContractModel.MQ.MQBaseRequest<MQCouponExpireNotifyModel> request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MQ.MQBaseRequest<MQCouponExpireNotifyModel>, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.MQCouponExpireNotify, request);
        }
        /// <summary>
        /// 消息订阅接口 - 券作废通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQCouponInvalidNotify(ClientApp.Service.ContractModel.MQ.MQBaseRequest<MQCouponInvalidNotifyModel> request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MQ.MQBaseRequest<MQCouponInvalidNotifyModel>, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.MQCouponInvalidNotify, request);
        }

        /// <summary>
        /// 消息订阅接口 - 券同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQCustomCouponSyncNotify(MQCouponSyncRequest request)
        {
            return await _client.PostAsync<MQCouponSyncRequest, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.MQCustomCouponSyncNotify, request);
        }

        #endregion

        /// <summary>
        /// 用户消费消息订阅接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQUserConsume(ClientApp.Service.ContractModel.MQConsumeModel request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MQConsumeModel, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.MQUserConsume, request);
        }

        /// <summary>
        /// 用户消费消息订阅接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> ConsumeCardUpgrade(ClientApp.Service.ContractModel.MQConsumeModel request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MQConsumeModel, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.ConsumeCardUpgrade, request);
        }

        /// <summary>
        /// 用户消费积分订阅接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> ConsumeBonus(ClientApp.Service.ContractModel.MQConsumeBonus request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MQConsumeBonus, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.ConsumeBonus, request);
        }

        /// <summary>
        /// 完善会员信息消息订阅接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQPerfectUserInfo(ClientApp.Service.ContractModel.MallCard.MQPerfectUserInfoRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MallCard.MQPerfectUserInfoRequest, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.MQPerfectUserInfo, request);
        }

        /// <summary>
        /// IMS营销计划触发
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MQNoResultResponse> MQMarketingTask(MQMarketingTaskRequest request)
        {
            return await _client.PostAsync<MQMarketingTaskRequest, MQNoResultResponse>(APIUrl.MQMarketingTask, request);
        }

        /// <summary>
        /// IMS自动化规则引擎触达
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MQNoResultResponse> MQMarketingRuleActive(MQMarketingRuleActiveRequest request)
        {
            return await _client.PostAsync<MQMarketingRuleActiveRequest, MQNoResultResponse>(APIUrl.MQMarketingRuleActive, request);
        }
        /// <summary>
        /// 金茂会员打卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<JMJTMemberCheckResponse> MQJMJTMemberCheck(JMJTMemberCheckRequest request)
        {
            return await _client.PostAsync<JMJTMemberCheckRequest, JMJTMemberCheckResponse>(APIUrl.JMJTMemberCheck, request);
        }
        /// <summary>
        /// 厦门会员积分上限冻结会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> MQXMJZFreezeMembers(MQBonusLimitRequest request)
        {
            return await _client.PostAsync<MQBonusLimitRequest, ResponseModel>(APIUrl.XMJZFreezeMembers, request);
        }

        /// <summary>
        /// 停车场缴费消息订阅接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQPayParkFee(ClientApp.Service.ContractModel.MQ.MQPayParkFeeRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MQ.MQPayParkFeeRequest, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.MQPayParkFee, request);
        }

        /// <summary>
        /// 停车场车辆出入场消息订阅接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQParkingEnterOrExitNotify(ClientApp.Service.ContractModel.MQ.MQParkingEnterOrExitNotifyRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MQ.MQParkingEnterOrExitNotifyRequest, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.MQParkingEnterOrExitNotify, request);
        }
        /// <summary>
        /// 手机号变更订阅
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MallCard.MQUserMobileChangeResponse> MQUserMobileChange(ClientApp.Service.ContractModel.MallCard.MQUserMobileChangeRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MallCard.MQUserMobileChangeRequest, ClientApp.Service.ContractModel.MallCard.MQUserMobileChangeResponse>(APIUrl.MQUserMobileChange, request);
        }
        /// <summary>
        /// 会员保级成功事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MQNoResultResponse> MQGradeRetainNotify(MQGradeRetainRequest request)
        {
            return await _client.PostAsync<MQGradeRetainRequest, MQNoResultResponse>(APIUrl.MQGradeRetainNotify, request);
        }
        #endregion

        #region 查询商场卡等级对应折扣列表
        /// <summary>
        /// 查询商场卡等级对应折扣列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.GYYSFZ.DiscountConfigResponse> GYYSFZGetDiscountConfigByMallID(ClientApp.Service.ContractModel.GYYSFZ.DiscountConfigRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.GYYSFZ.DiscountConfigRequest, ClientApp.Service.ContractModel.GYYSFZ.DiscountConfigResponse>(APIUrl.GYYSFZGetDiscountConfigByMallID, request);
        }
        #endregion


        #region 查询指定会员卡等级及折扣率
        /// <summary>
        /// 查询指定会员卡等级及折扣率
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.GYYSFZ.DiscountInfoResponse> GYYSFZGetDiscountConfigByMemberInfo(ClientApp.Service.ContractModel.GYYSFZ.DiscountConfigRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.GYYSFZ.DiscountConfigRequest, ClientApp.Service.ContractModel.GYYSFZ.DiscountInfoResponse>(APIUrl.GYYSFZGetDiscountConfigByMemberInfo, request);
        }
        #endregion

        #region 查询指定商户 不同会员等级的折扣率
        /// <summary>
        /// 查询指定商户 不同会员等级的折扣率
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.NXYXC.ShopDiscountInfoResponse> NXYXCGetDiscountConfigByShopID(ClientApp.Service.ContractModel.NXYXC.GetShopDiscountConfigRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.NXYXC.GetShopDiscountConfigRequest, ClientApp.Service.ContractModel.NXYXC.ShopDiscountInfoResponse>(APIUrl.NXYXCGetDiscountConfigByShopID, request);
        }
        #endregion

        #region 招行联名奖励积分
        /// <summary>
        /// 招行联名奖励积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.CMBC.CMBCSignSuccessResponse> CMBCSignRewardBonus(ClientApp.Service.ContractModel.CMBC.CMBCSignSuccessRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.CMBC.CMBCSignSuccessRequest, ClientApp.Service.ContractModel.CMBC.CMBCSignSuccessResponse>(APIUrl.CMBCSignRewardBonus, request);
        }
        #endregion

        #region 缓存操作
        /// <summary>
        /// 设置redis缓存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> SetRedisData(RedisRequest request)
        {
            return await _client.PostAsync<RedisRequest, Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>>(APIUrl.SetRedisData, request);
        }

        /// <summary>
        /// 设置redis缓存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetRedisData(RedisRequest request)
        {
            return await _client.PostAsync<RedisRequest, Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>>(APIUrl.GetRedisData, request);
        }

        /// <summary>
        /// 清除redis缓存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> RemoveRedisData(RedisRequest request)
        {
            return await _client.PostAsync<RedisRequest, Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>>(APIUrl.RemoveRedisData, request);
        }
        #endregion

        #region 银联接口
        /// <summary>
        /// 银联支付即会员配置获取
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.UnionPay.GetPayMemberConfigResponse> UnionPayGetPayMemberConfig(ClientApp.Service.ContractModel.UnionPay.GetPayMemberConfigRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.UnionPay.GetPayMemberConfigRequest, ClientApp.Service.ContractModel.UnionPay.GetPayMemberConfigResponse>(APIUrl.UnionPayGetPayMemberConfig, request);
        }
        /// <summary>
        /// 新增银联支付即会员的会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel> UnionPayAddPayMemberInfo(ClientApp.Service.ContractModel.UnionPay.AddPayMemberInfoRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.UnionPay.AddPayMemberInfoRequest, ClientApp.Service.ContractModel.ResponseModel>(APIUrl.UnionPayAddPayMemberInfo, request);
        }
        #endregion

        #region 车位预约

        /// <summary>
        /// 车辆进出场通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel> ParkingReservationEnterExitNotify(ClientApp.Service.ContractModel.Parking.EnterExitNotify request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Parking.EnterExitNotify, ClientApp.Service.ContractModel.ResponseModel>(APIUrl.ParkingReservationEnterExitNotify, request);
        }

        /// <summary>
        /// 车辆逾期未入场通知接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel> ParkingReservationNotEnterOrderNotify(ClientApp.Service.ContractModel.Parking.ParkingReservationNotEnterOrderNotifyRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Parking.ParkingReservationNotEnterOrderNotifyRequest, ClientApp.Service.ContractModel.ResponseModel>(APIUrl.ParkingReservationNotEnterOrderNotify, request);
        }

        /// <summary>
        /// 车位预约 - 订单通知接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel> ParkingReservationOrderNotify(ClientApp.Service.ContractModel.Parking.ParkingReservationOrderNotifyRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Parking.ParkingReservationOrderNotifyRequest, ClientApp.Service.ContractModel.ResponseModel>(APIUrl.ParkingReservationOrderNotify, request);
        }

        /// <summary>
        /// 车位预约 - 推送订单信息到BI
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel<string>> ParkingReservationSendOrderToBIAsync(ClientApp.Service.ContractModel.Parking.ParkingReservationOrderDetailRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Parking.ParkingReservationOrderDetailRequest, ClientApp.Service.ContractModel.ResponseModel<string>>(APIUrl.ParkingReservationSendOrderToBIAsync, request);
        }

        #endregion

        #region 人脸识别

        /// <summary>
        /// 消息订阅-绑定人脸与用户关系事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel<string>> MQFaceBinduserFace(ClientApp.Service.ContractModel.Face.MQFaceBinduserFaceRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Face.MQFaceBinduserFaceRequest, ClientApp.Service.ContractModel.ResponseModel<string>>(APIUrl.MQFaceBinduserFace, request);
        }

        #endregion

        #region 定制开放平台接口

        /// <summary>
        /// 开放平台-查询商户列表接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.Shop.GetShopListResponse> OpenPlatformGetShopList(ClientApp.Service.ContractModel.Shop.GetShopListRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Shop.GetShopListRequest, ClientApp.Service.ContractModel.Shop.GetShopListResponse>(APIUrl.OpenPlatformGetShopList, request);
        }

        /// <summary>
        /// 开放平台-复星定制接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.BI.FXBIAPIResponse> OpenPlatformFXBI(ClientApp.Service.ContractModel.BI.FXBIAPIRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.BI.FXBIAPIRequest, ClientApp.Service.ContractModel.BI.FXBIAPIResponse>(APIUrl.OpenPlatformFXBI, request);
        }

        /// <summary>
        /// 定制BI接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.BI.BIAPIResponse> OpenPlatformBI(ClientApp.Service.ContractModel.BI.BaseBIAPIRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.BI.BaseBIAPIRequest, ClientApp.Service.ContractModel.BI.BIAPIResponse>(APIUrl.OpenPlatformBI, request);
        }

        /// <summary>
        /// 定制河心岛 通过手机号码查询可用券接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<HXDCouponRuleResponse> GetCanUseByMobile(HXDCouponRuleRequest request)
        {
            return await _client.PostAsync<HXDCouponRuleRequest, HXDCouponRuleResponse>(APIUrl.CouponGetCanUseByMobile, request);
        }
        /// <summary>
        /// 开放平台-定制通过手机号码查询可用折扣券接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<HXDCouponRuleResponse> GetDiscountCouponListByMobile(HXDCouponRuleRequest request)
        {
            return await _client.PostAsync<HXDCouponRuleRequest, HXDCouponRuleResponse>(APIUrl.CouponGetDiscountCouponListByMobile, request);
        }
        /// <summary>
        /// 定制河心岛 券 核销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<HXDBatchUseByVCodesResponse> BatchUseByVCodes(HXDBatchUserByCodesRequest request)
        {
            return await _client.PostAsync<HXDBatchUserByCodesRequest, HXDBatchUseByVCodesResponse>(APIUrl.CouponBatchUseByVCodes, request);
        }
        /// <summary>
        /// 定制河心岛 折扣券券 核销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<HXDBatchUseByVCodesResponse> DiscountCouponBatchUseByVCodes(HXDBatchUserByCodesRequest request)
        {
            return await _client.PostAsync<HXDBatchUserByCodesRequest, HXDBatchUseByVCodesResponse>(APIUrl.DiscountCouponBatchUseByVCodes, request);
        }
        /// <summary>
        /// 定制河心岛 消费订单同步接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ConsumerOrderSubmitOrderID(HXDConsumerOrderRequest request)
        {
            return await _client.PostAsync<HXDConsumerOrderRequest, ResponseModel>(APIUrl.CouponConsumerOrderSubmitOrderID, request);
        }

        /// <summary>
        /// 定制河心岛 券撤销核销接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<HXDCouponCancelUseResponse> CouponCancelUseBySerialNumber(HXDCouponCancelUseRequest request)
        {
            return await _client.PostAsync<HXDCouponCancelUseRequest, HXDCouponCancelUseResponse>(APIUrl.CouponCancelUseBySerialNumber, request);
        }

        /// <summary>
        ///  开放平台 - 获取商户折扣信息 - 按会员等级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.Shop.GetShopDiscountByMallCardTypeIDResponse> OpenAPIGetShopDiscountByMallCardTypeID(ClientApp.Service.ContractModel.Shop.GetShopDiscountByMallCardTypeIDRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Shop.GetShopDiscountByMallCardTypeIDRequest, ClientApp.Service.ContractModel.Shop.GetShopDiscountByMallCardTypeIDResponse>(APIUrl.OpenAPIGetShopDiscountByMallCardTypeID, request);
        }

        /// <summary>
        ///  开放平台 - 获取商户折扣信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.Shop.GetShopDiscountsResponse> OpenAPIGetShopDiscounts(ClientApp.Service.ContractModel.Shop.GetShopDiscountsRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Shop.GetShopDiscountsRequest, ClientApp.Service.ContractModel.Shop.GetShopDiscountsResponse>(APIUrl.OpenAPIGetShopDiscounts, request);
        }

        /// <summary>
        /// 开放平台 - 朝阳大悦城 查询用户IMS营销计划参与情况
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.OpenAPI.MarketingTaskCheckResponse> OpenAPIMarketingTaskCheck(ClientApp.Service.ContractModel.OpenAPI.MarketingTaskCheckRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.OpenAPI.MarketingTaskCheckRequest, ClientApp.Service.ContractModel.OpenAPI.MarketingTaskCheckResponse>(APIUrl.OpenAPIMarketingTaskCheck, request);
        }

        /// <summary>
        /// 开放平台 - 云泰积分商城销售数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ShoppingMall.YTShoppingMallSaleDataResponse> OpenAPIYTShoppingMallSaleData(ClientApp.Service.ContractModel.ShoppingMall.YTShoppingMallSaleDataRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.ShoppingMall.YTShoppingMallSaleDataRequest, ClientApp.Service.ContractModel.ShoppingMall.YTShoppingMallSaleDataResponse>(APIUrl.OpenAPIYTShoppingMallSaleData, request);
        }

        /// <summary>
        /// 开放平台 - 新天地大屏-登录信息查询接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.XTD.XTDBigScreenLoginResponse> OpenAPIXTDBigScreenInfo(ClientApp.Service.ContractModel.XTD.XTDBigScreenLoginRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.XTD.XTDBigScreenLoginRequest, ClientApp.Service.ContractModel.XTD.XTDBigScreenLoginResponse>(APIUrl.OpenAPIXTDBigScreenInfo, request);
        }

        /// <summary>
        /// 开放平台 - 根据消费信息查询券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.OpenAPI.GetConsumeSendCouponResponse> OpenAPIGetConsumeSendCoupon(ClientApp.Service.ContractModel.OpenAPI.GetConsumeSendCouponRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.OpenAPI.GetConsumeSendCouponRequest, ClientApp.Service.ContractModel.OpenAPI.GetConsumeSendCouponResponse>(APIUrl.OpenAPIGetConsumeSendCoupon, request);
        }

        /// <summary>
        /// 开放平台 - 消费积分数据录入 -  用户积分数据(进BI)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> OpenAPIUserScoreBIImportSave(UserScoreBIImportRequest request)
        {
            return await _client.PostAsync<UserScoreBIImportRequest, ResponseModel>(APIUrl.OpenAPIUserScoreBIImportSave, request);
        }

        /// <summary>
        /// 开放平台 - 消费积分数据录入 -  用户积分数据(进BI)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel<UserScoreGetBIImportDataResponseModel>> OpenAPIUserScoreGetBIImportData(UserScoreGetBIImportDataRequest request)
        {
            return await _client.PostAsync<UserScoreGetBIImportDataRequest, ClientApp.Service.ContractModel.ResponseModel<UserScoreGetBIImportDataResponseModel>>(APIUrl.OpenAPIUserScoreGetBIImportData, request);
        }

        /// <summary>
        /// 开放平台 - 消费积分数据录入 -  用户积分数据(进BI)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> OpenAPIUserScoreReturnByBIImportData(UserScoreReturnByBIImportDataRequest request)
        {
            return await _client.PostAsync<UserScoreReturnByBIImportDataRequest, ResponseModel>(APIUrl.OpenAPIUserScoreReturnByBIImportData, request);
        }

        /// <summary>
        /// 开放平台 - 太古里 - 券同步失败记录查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.TGL.TGLCouponNotifySyncErrorRecordResponse> OpenAPITGLGetCouponNotifySyncErrorRecord(ClientApp.Service.ContractModel.Coupons.CouponNotifySyncErrorRecordRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Coupons.CouponNotifySyncErrorRecordRequest, ClientApp.Service.ContractModel.TGL.TGLCouponNotifySyncErrorRecordResponse>(APIUrl.OpenAPITGLGetCouponNotifySyncErrorRecord, request);
        }

        /// <summary>
        /// 开放平台 - 太古里 - 券同步失败 - 重试完成同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel> OpenAPITGLCouponNotifySyncCompleteMany(ClientApp.Service.ContractModel.TGL.TGLCouponNotifySyncCompleteManyRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.TGL.TGLCouponNotifySyncCompleteManyRequest, ClientApp.Service.ContractModel.ResponseModel>(APIUrl.OpenAPITGLCouponNotifySyncCompleteMany, request);
        }

        /// <summary>
        /// 开放平台 - 积分抵现 - 检查
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.Point.PointDeductionCheckResponse> OpenAPIPointDeductionCheck(ClientApp.Service.ContractModel.Point.PointDeductionCheckRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Point.PointDeductionCheckRequest, ClientApp.Service.ContractModel.Point.PointDeductionCheckResponse>(APIUrl.OpenAPIPointDeductionCheck, request);
        }

        /// <summary>
        /// 开放平台 - 积分抵现
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.Point.PointDeductionUseResponse> OpenAPIPointDeductionUse(ClientApp.Service.ContractModel.Point.PointDeductionUseRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Point.PointDeductionUseRequest, ClientApp.Service.ContractModel.Point.PointDeductionUseResponse>(APIUrl.OpenAPIPointDeductionUse, request);
        }

        /// <summary>
        /// 开放平台 - 积分抵现 - 退回
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.Point.PointDeductionReturnResponse> OpenAPIPointDeductionReturn(ClientApp.Service.ContractModel.Point.PointDeductionReturnRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Point.PointDeductionReturnRequest, ClientApp.Service.ContractModel.Point.PointDeductionReturnResponse>(APIUrl.OpenAPIPointDeductionReturn, request);
        }

        /// <summary>
        /// 开放平台 - 券组合核销 - 检查
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.Coupons.CouponComboine.CouponComboineUseCheckResponse> OpenAPICouponComboineUseCheck(ClientApp.Service.ContractModel.Coupons.CouponComboine.CouponComboineUseCheckRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Coupons.CouponComboine.CouponComboineUseCheckRequest, ClientApp.Service.ContractModel.Coupons.CouponComboine.CouponComboineUseCheckResponse>(APIUrl.OpenAPICouponComboineUseCheck, request);
        }


        /// <summary>
        /// 开放平台 - 券组合核销 - 核销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.Coupons.CouponComboine.CouponComboineUseResponse> OpenAPICouponComboineUse(ClientApp.Service.ContractModel.Coupons.CouponComboine.CouponComboineUseRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Coupons.CouponComboine.CouponComboineUseRequest, ClientApp.Service.ContractModel.Coupons.CouponComboine.CouponComboineUseResponse>(APIUrl.OpenAPICouponComboineUse, request);
        }

        /// <summary>
        /// 开放平台 - 券组合核销 - 退回
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel> OpenAPICouponComboineReturnExecute(ClientApp.Service.ContractModel.Coupons.CouponComboine.CouponComboineUseRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Coupons.CouponComboine.CouponComboineUseRequest, ClientApp.Service.ContractModel.ResponseModel>(APIUrl.OpenAPICouponComboineReturnExecute, request);
        }

        #region 宜家荟聚定制车场优惠
        /// <summary>
        ///开放平台-宜家荟聚定制车场优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.YJHJ.PlatePromotionResponse> GetPlatePromotionRecord(ClientApp.Service.ContractModel.YJHJ.PlatePromotionRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.YJHJ.PlatePromotionRequest,
                  ClientApp.Service.ContractModel.YJHJ.PlatePromotionResponse>(APIUrl.OpenAPIYJHJPlatePromotionRecord, request);
        }
        #endregion

        #region park1903 红包过期 退款 通知
        /// <summary>
        /// 开放平台 -  park1903 红包过期 退款 通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DepositRedEnvelopeResponse> OpenAPIRedEnvelopeRefund(DepositRedEnvelopeRequest request)
        {
            return await _client.PostAsync<DepositRedEnvelopeRequest, DepositRedEnvelopeResponse>(APIUrl.OpenAPIRedEnvelopeRefund, request);
        }
        #endregion


        /// <summary>
        /// 开放平台 - 合景报表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.Report.KWGShopAndCouponResponse> OpenAPIKWGReportShopAndCoupon(ClientApp.Service.ContractModel.Report.KWGShopAndCouponRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Report.KWGShopAndCouponRequest, ClientApp.Service.ContractModel.Report.KWGShopAndCouponResponse>(APIUrl.KWGReportShopAndCoupon, request);
        }

        #endregion

        #region 定制 park1903 储值卡
        /// <summary>
        /// 获取储值卡配置信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DepositConfigResponse> GetDepositConfigAsync(DepositRequest request)
        {
            return await _client.PostAsync<DepositRequest, DepositConfigResponse>(APIUrl.GetDepositCofigInfo, request);
        }

        /// <summary>
        /// 获取储值卡会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DepositMemberInfoResponse> GetDepositMemberInfoAsync(DepositRequest request)
        {
            return await _client.PostAsync<DepositRequest, DepositMemberInfoResponse>(APIUrl.GetDepositMemberInfo, request);
        }

        #endregion

        #region 定制 拍卖下单支付 接口
        /// <summary>
        /// 定制 拍卖下单支付 接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AuctionPaymentResponse> AuctionPaymentAsync(AuctionPaymentRequest request)
        {
            return await _client.PostAsync<AuctionPaymentRequest, AuctionPaymentResponse>(APIUrl.CommonAuctionPayment, request);
        }

        #endregion

        #region 拍卖下单支付状态查询接口
        /// <summary>
        /// 定制 拍卖下单支付状态查询接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<int>> GetAuctionPaymentOrderAsync(AuctionPaymentRequest request)
        {
            return await _client.PostAsync<AuctionPaymentRequest, Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<int>>(APIUrl.CommonGetAuctionPaymentOrder, request);
        }

        #endregion

        #region BI
        /// <summary>
        /// 获取BI请求接口配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.BI.BIRequestConfigResponse> BIRequestConfig(ClientApp.Service.ContractModel.BI.BIRequestConfigRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.BI.BIRequestConfigRequest, ClientApp.Service.ContractModel.BI.BIRequestConfigResponse>(APIUrl.BIRequestConfig, request);
        }
        #endregion

        #region OuterAPI
        /// <summary>
        /// 云泰POS查询会员信息接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.OuterAPI.OuterAPIYTGetMallcardResponse> OuterAPIYTGetMallcard(ClientApp.Service.ContractModel.OuterAPI.OuterAPIYTGetMallcardRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.OuterAPI.OuterAPIYTGetMallcardRequest, ClientApp.Service.ContractModel.OuterAPI.OuterAPIYTGetMallcardResponse>(APIUrl.OuterAPIYTGetMallcard, request);
        }
        /// <summary>
        /// 朝阳大悦城-发送定制积分变动模板消息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel> OuterAPICYDYCSendBonusChangeWeChatTemplateMessage(ClientApp.Service.ContractModel.CYDYC.SendBonusChangeWeChatTemplateMessageRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.CYDYC.SendBonusChangeWeChatTemplateMessageRequest, ClientApp.Service.ContractModel.ResponseModel>(APIUrl.OuterAPICYDYCSendBonusChangeWeChatTemplateMessage, request);
        }
        /// <summary>
        /// 科传停车券核销-订单查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel<ClientApp.Service.ContractModel.TechTrans.TechTransParkCouponData>> OuterAPITechTransParkCouponUseOrderQuery(ClientApp.Service.ContractModel.TechTrans.TechTransParkCouponOrderQueryRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.TechTrans.TechTransParkCouponOrderQueryRequest, ClientApp.Service.ContractModel.ResponseModel<ClientApp.Service.ContractModel.TechTrans.TechTransParkCouponData>>(APIUrl.OuterAPITechTransParkCouponUseOrderQuery, request);
        }
        /// <summary>
        /// 科传停车券核销-订单保存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> OuterAPITechTransParkCouponUseOrderSave(ClientApp.Service.ContractModel.TechTrans.TechTransParkCouponOrderSaveRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.TechTrans.TechTransParkCouponOrderSaveRequest, ResponseModel>(APIUrl.OuterAPITechTransParkCouponUseOrderSave, request);
        }
        /// <summary>
        /// 科传停车券核销-订单删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> OuterAPITechTransParkCouponUseOrderRemove(ClientApp.Service.ContractModel.TechTrans.TechTransParkCouponOrderQueryRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.TechTrans.TechTransParkCouponOrderQueryRequest, ResponseModel>(APIUrl.OuterAPITechTransParkCouponUseOrderRemove, request);
        }

        /// <summary>
        /// 港汇恒隆 地锁状态通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> OuterAPIGHHLFloorLockStatusNotification(ClientApp.Service.ContractModel.HL.HengLongFloorLockRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.HL.HengLongFloorLockRequest, ResponseModel>(APIUrl.OuterAPIGHHLFloorLockStatusNotification, request);
        }


        /// <summary>
        /// 恒隆 HandsFree 消息回执
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel> OuterAPIHLHandsFreeSecretReport(ClientApp.Service.ContractModel.OuterAPI.OuterAPISecretReport request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.OuterAPI.OuterAPISecretReport, ClientApp.Service.ContractModel.ResponseModel>(APIUrl.OuterAPIHLHandsFreeSecretReport, request);
        }


        /// <summary>
        /// 聚龙湾 车辆预出场通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> OuterAPIJuLongWanPlateCaptureNotification(ClientApp.Service.ContractModel.XC.PreExitNotifyRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.XC.PreExitNotifyRequest, ResponseModel>(APIUrl.OuterAPIJuLongWanPlateCaptureNotification, request);
        }

        #endregion


        #region 开卡送奖励
        /// <summary>
        /// 开卡送奖励
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> SendRewardAsync(SendRewardRequest request)
        {
            return await _client.PostAsync<SendRewardRequest, Mc.Custom.ClientApp.Service.ContractModel.ResponseModel>(APIUrl.MQOpenMallCardReward, request);
        }
        #endregion

        #region 定制券相关

        /// <summary>
        /// 定制的券记录导入接口（接口会变动，不要直接使用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> CustomCouponRecordImport(ClientApp.Service.ContractModel.Import.BaseImportRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Import.BaseImportRequest, Mc.Custom.ClientApp.Service.ContractModel.ResponseModel>(APIUrl.CustomCouponRecordImport, request);
        }
        #endregion

        #region SSO授权登陆
        /// <summary>
        /// 查询第三方平台账户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<MPUserModel>> QueryMPUserAsync(QueryMPUserRequest request)
        {
            return await _client.PostAsync<QueryMPUserRequest, Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<MPUserModel>>(APIUrl.QueryMPUser, request);
        }

        /// <summary>
        /// Mp账户解绑
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> UnBindMPUserAsync(UnBindMPUserRequest request)
        {
            return await _client.PostAsync<UnBindMPUserRequest, Mc.Custom.ClientApp.Service.ContractModel.ResponseModel>(APIUrl.UnBindMPUser, request);
        }
        #endregion

        #region 人到场推送VIP客服大使
        /// <summary>
        /// 人到场推送VIP客服大使
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> SendMessageAsync(SendMessageRequest request)
        {
            return await _client.PostAsync<SendMessageRequest, Mc.Custom.ClientApp.Service.ContractModel.ResponseModel>(APIUrl.MQHumanPresenceSendMessage, request);
        }
        #endregion
        #endregion

        #region ITC积分清零
        /// <summary>
        /// 积分变动消息订阅接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> ItcMQBonusChange(ClientApp.Service.ContractModel.MallCard.MQBonusChangeRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MallCard.MQBonusChangeRequest, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.ItcMQBonusChange, request);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQClearItcBonus(CommonRequest request)
        {
            return await _client.PostAsync<CommonRequest, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.ClearItcBonus, request);
        }
        /// <summary>
        /// ITC开卡接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQItcBingMallCard(ClientApp.Service.ContractModel.MallCard.MQOpenOrBindingMallCardRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.MallCard.MQOpenOrBindingMallCardRequest, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.MQItcOpenCard, request);
        }
        #endregion

        #region 太古汇
        /// <summary>
        /// 代客泊车会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.XYTGL.ParkingRightsResponse> ParkingRightsAsync(ClientApp.Service.ContractModel.XYTGL.ParkingRightsRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.XYTGL.ParkingRightsRequest,
                ClientApp.Service.ContractModel.XYTGL.ParkingRightsResponse>(APIUrl.ParkingRights, request);
        }
        #endregion

        /// <summary>
        /// Shop/GetActList
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.Shop.GetActListResponse> GetActList(ClientApp.Service.ContractModel.Shop.GetActListRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Shop.GetActListRequest,
               ClientApp.Service.ContractModel.Shop.GetActListResponse>(APIUrl.ShopActList, request);
        }

        #region 套餐大礼包
        /// <summary>
        /// 重试发券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> ReSendCoupon(OrderDetailRequest request)
        {
            return await _client.PostAsync<OrderDetailRequest, Mc.Custom.ClientApp.Service.ContractModel.ResponseModel>(APIUrl.ReSendCoupon, request);
        }
        #endregion

        #region 新城
        /// <summary>
        /// 新城集团联名登录-生成ticket
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel<string>> XCGetMPSinglePointTicket(ClientApp.Service.ContractModel.XC.GetMPSinglePointTicketRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.XC.GetMPSinglePointTicketRequest,
               ClientApp.Service.ContractModel.ResponseModel<string>>(APIUrl.XCGetMPSinglePointTicket, request);
        }
        /// <summary>
        /// 新城集团联名登录-ticket验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel<string>> XCMPSinglePointTicketAuth(ClientApp.Service.ContractModel.XC.MPSinglePointTicketAuthRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.XC.MPSinglePointTicketAuthRequest,
               ClientApp.Service.ContractModel.ResponseModel<string>>(APIUrl.XCMPSinglePointTicketAuth, request);
        }

        #endregion

        /// <summary>
        /// 商户端查询当前商户的会员列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel<List<QueryShopMenber_UResponse>>> QueryUserByShop(QueryShopMenber_U request)
        {
            return await _client.PostAsync<QueryShopMenber_U,
              ClientApp.Service.ContractModel.ResponseModel<List<QueryShopMenber_UResponse>>>(APIUrl.WDQueryUserByShop, request);
        }
        /// <summary>
        /// 根据会员卡号，绑定该用户成功本店会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel<bool>> WDBindShopMenber(BindShopMenberRequest request)
        {
            return await _client.PostAsync<BindShopMenberRequest,
              ClientApp.Service.ContractModel.ResponseModel<bool>>(APIUrl.WDBindShopMenber, request);
        }

        /// <summary>
        /// 微众用户激活发布消息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel> WeBankRegisterNotifyPublish(RegisterNotifyRequest request)
        {
            return await _client.PostAsync<RegisterNotifyRequest,
              ClientApp.Service.ContractModel.ResponseModel>(APIUrl.WeBankRegisterNotifyPublish, request);
        }

        /// <summary>
        /// 文件上传成功通知事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel> WeBankUploadNotify(UploadNotifyRequest request)
        {
            return await _client.PostAsync<UploadNotifyRequest,
              ClientApp.Service.ContractModel.ResponseModel>(APIUrl.WeBankUploadNotify, request);
        }

        /// <summary>
        /// 添加异常日志
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel> AddExceptionLog(ExceptionLogRequest request)
        {
            return await _client.PostAsync<ExceptionLogRequest,
                ClientApp.Service.ContractModel.ResponseModel>(APIUrl.AddExLog, request);
        }

        #region  新天地
        /// <summary>
        ///  商户审核通过
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> XTDShopAuditPass(ShopAuditPassRequest request)
        {
            return await _client.PostAsync<ShopAuditPassRequest,
                   ClientApp.Service.ContractModel.ResponseModel>(APIUrl.XTDShopAuditPass, request);
        }
        /// <summary>
        ///  手动处理预约订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ManualEndParkingReservationOrder(ManualEndRequest request)
        {
            return await _client.PostAsync<ManualEndRequest,
                   ClientApp.Service.ContractModel.ResponseModel>(APIUrl.ManualEndParkingReservationOrder, request);
        }
        /// <summary>
        /// 岭南天地智能客服推送
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> XTDCustomerServicePush(CustomerServicePushRequest request)
        {
            return await _client.PostAsync<CustomerServicePushRequest,
                   ClientApp.Service.ContractModel.ResponseModel>(APIUrl.XTDCustomerServicePush, request);
        }
        #endregion

        #region 小桔充电桩
        /// <summary>
        /// 添加小桔充电桩权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AddXiaoJuRight(ClientApp.Service.ContractModel.XYTGH.AddXiaoJuRightRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.XYTGH.AddXiaoJuRightRequest,
                ClientApp.Service.ContractModel.ResponseModel>(APIUrl.AddXiaoJuRight, request);
        }
        #endregion

        #region 恒隆地锁 OA 
        /// <summary>
        /// 管理员获取车位列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.HL.FloorLockListModelResponse> AdminGetFloorLockList(ClientApp.Service.ContractModel.HL.GetMemberProfileRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.HL.GetMemberProfileRequest,
                ClientApp.Service.ContractModel.HL.FloorLockListModelResponse>(APIUrl.AdminGetFloorLockList, request);
        }

        /// <summary>
        /// 管理员确认降锁:
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AdminConfirmFloorLockUpdownState(ClientApp.Service.ContractModel.HL.GetFloorLockListRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.HL.GetFloorLockListRequest,
               ResponseModel>(APIUrl.AdminConfirmFloorLockUpdownState, request);
        }
        /// <summary>
        /// 降锁记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.HL.FloorLockLiftRecordResponse> AdminGetFloorLockLiftRecord(ClientApp.Service.ContractModel.HL.GetFloorLockListRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.HL.GetFloorLockListRequest,
                  ClientApp.Service.ContractModel.HL.FloorLockLiftRecordResponse>(APIUrl.AdminGetFloorLockLiftRecord, request);
        }
        #endregion


        #region 联名登录相关接口
        /// <summary>
        /// 第三方项目id与猫酷项目ID的关联查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel<List<MallRelationsModel>>>
                QueryMallRelations(QueryMallRelationsRequest request)
        {
            return await _client.PostAsync<QueryMallRelationsRequest,
               ClientApp.Service.ContractModel.ResponseModel<List<MallRelationsModel>>>(APIUrl.QueryMallRelations, request);
        }
        #endregion

        #region 吾悦营销产品关联猫酷券
        /// <summary>
        /// 营销产品对应的券模板的券核销记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel<GetCouponListByMarketingProductIDRes>> GetCouponListByMarketingProductID(GetCouponListByMarketingProductIDRequest request)
        {
            return await _client.PostAsync<GetCouponListByMarketingProductIDRequest,
                ClientApp.Service.ContractModel.ResponseModel<GetCouponListByMarketingProductIDRes>>(APIUrl.GetCouponListByMarketingProductID, request);
        }

        /// <summary>
        /// 营销产品对应的券模板详细记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel<List<GetCouponTemplateListByMarketingProductIDResult>>> GetCouponTemplateListByMarketingProductID(GetCouponTemplateListByMarketingProductIDRequest request)
        {
            return await _client.PostAsync<GetCouponTemplateListByMarketingProductIDRequest,
                ClientApp.Service.ContractModel.ResponseModel<List<GetCouponTemplateListByMarketingProductIDResult>>>(APIUrl.GetCouponTemplateListByMarketingProductID, request);
        }

        /// <summary>
        /// 营销产品对应的券刷新
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel> RefreshMarketingProductBindCoupon(RefreshMarketingProductBindCouponByRelatedCouponIDRequest request)
        {
            return await _client.PostAsync<RefreshMarketingProductBindCouponByRelatedCouponIDRequest,
                ClientApp.Service.ContractModel.ResponseModel>(APIUrl.RefreshMarketingProductBindCoupon, request);
        }

        /// <summary>
        /// 营销产品绑定的券模板
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel<GetMarketingProductBindListByMainPrjIDRes>> GetMarketingProductBindListByMainPrjID(GetMarketingProductBindListByMainPrjIDRequest request)
        {
            return await _client.PostAsync<GetMarketingProductBindListByMainPrjIDRequest,
                ClientApp.Service.ContractModel.ResponseModel<GetMarketingProductBindListByMainPrjIDRes>>(APIUrl.GetMarketingProductBindListByMainPrjID, request);
        }

        /// <summary>
        /// 活动终止事件通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel> MarketingProductEventEndNotice(MarketingProductEventEndNoticeRequest request)
        {
            return await _client.PostAsync<MarketingProductEventEndNoticeRequest,
                ClientApp.Service.ContractModel.ResponseModel>(APIUrl.MarketingProductEventEndNotice, request);
        }
        #endregion

        #region 电商订单数据同步

        /// <summary>
        /// 电商收货地址数据同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel> ECommerceAddressDataSync(ECommerceAddressChangeRequest request)
        {
            return await _client.PostAsync<ECommerceAddressChangeRequest,
                ClientApp.Service.ContractModel.ResponseModel>(APIUrl.ECommerceAddressChangeDataSync, request);
        }

        /// <summary>
        /// 电商订单数据同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel> ECSalesDataSync(SalesDataSyncRequest request)
        {
            return await _client.PostAsync<SalesDataSyncRequest,
                ClientApp.Service.ContractModel.ResponseModel>(APIUrl.ECSalesDataSync, request);
        }

        /// <summary>
        /// 电商销售数据退款同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel> ECSalesReturnDataSync(SalesDataReturnSyncRequest request)
        {
            return await _client.PostAsync<SalesDataReturnSyncRequest,
                ClientApp.Service.ContractModel.ResponseModel>(APIUrl.ECSalesReturnDataSync, request);
        }
        #endregion

        /// <summary>
        /// 新增更新报表任务-日
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel> ReportNewDayJob(ClientApp.Service.ContractModel.Report.NewDayJobRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.Report.NewDayJobRequest, ClientApp.Service.ContractModel.ResponseModel>(APIUrl.ReportNewDayJob, request);
        }


        #region 恒隆机械车场

        /// <summary>
        /// 猫管家-管理员/操作员 车位工单 列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel<List<ParkingSpaceOrderModel>>> OAAdminGetParkingSpaceOrderList(GetOperatorOrderListRequest request)
        {
            return await _client.PostAsync<GetOperatorOrderListRequest, Custom.ClientApp.Service.ContractModel.ResponseModel<List<ParkingSpaceOrderModel>>>(APIUrl.OAAdminGetParkingSpaceOrderList, request);
        }




        /// <summary>
        /// 猫管家-管理员/操作员 车位工单 详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel<ParkingSpaceOrderModel>> OAAdminGetParkingSpaceOrderDetail(GetParkingSpaceOrderStatusRequest request)
        {
            return await _client.PostAsync<GetParkingSpaceOrderStatusRequest, Custom.ClientApp.Service.ContractModel.ResponseModel<ParkingSpaceOrderModel>>(APIUrl.OAAdminGetParkingSpaceOrderDetail, request);
        }
        /// <summary>
        /// 猫管家-管理员 分派工单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> OAAdminAssignOrder(OAAdminAssignOrderRequest request)
        {
            return await _client.PostAsync<OAAdminAssignOrderRequest, Custom.ClientApp.Service.ContractModel.ResponseModel<bool>>(APIUrl.OAAdminAssignOrder, request);
        }

        /// <summary>
        /// 猫管家-管理员 获取商场操作员列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel<List<ParkingSpaceOperatorModel>>> OAAdminGetOperatorList(ParkingSpaceRequest request)
        {
            return await _client.PostAsync<ParkingSpaceRequest, Custom.ClientApp.Service.ContractModel.ResponseModel<List<ParkingSpaceOperatorModel>>>(APIUrl.OAAdminGetOperatorList, request);

        }

        /// <summary>
        /// 猫管家-操作员 接单 到场 结单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> OAOperatorChangeOrderStatus(OperatorChangeOrderStatusRequest request)
        {
            return await _client.PostAsync<OperatorChangeOrderStatusRequest, Custom.ClientApp.Service.ContractModel.ResponseModel<bool>>(APIUrl.OAOperatorChangeOrderStatus, request);
        }

        #region 会话
        /// <summary>
        /// 获取工单会话列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel<List<GetQAModel>>> OAMechanicalPakingGetQAList(GetQAListRequest request)
        {
            return await _client.PostAsync<GetQAListRequest, Custom.ClientApp.Service.ContractModel.ResponseModel<List<GetQAModel>>>(APIUrl.OAMechanicalPakingGetQAList, request);
        }

        /// <summary>
        /// 获取会话详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel<List<GetQAModel>>> OAMechanicalPakingGetMessageList(GetMessageListRequest request)
        {
            return await _client.PostAsync<GetMessageListRequest, Custom.ClientApp.Service.ContractModel.ResponseModel<List<GetQAModel>>>(APIUrl.OAMechanicalPakingGetMessageList, request);
        }
        /// <summary>
        /// 操作员 管理员 回复消息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel> OAMechanicalPakingSendMessage(ParkingSendMessageRequest request)
        {
            return await _client.PostAsync<ParkingSendMessageRequest, Custom.ClientApp.Service.ContractModel.ResponseModel>(APIUrl.OAMechanicalPakingSendMessage, request);
        }
        #endregion

        #endregion

        #region 电子烟 发送定制消息

        /// <summary>
        /// 电子烟 发送定制消息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel> ECShopSendNews(SendCustomNewsRequest request)
        {
            return await _client.PostAsync<SendCustomNewsRequest, Custom.ClientApp.Service.ContractModel.ResponseModel>(APIUrl.ECShopSendNews, request);
        }

        #endregion

        #region 娃娃机扣除积分

        /// <summary>
        /// 娃娃机扣除积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<Mc.Custom.ClientApp.Service.ContractModel.TGL.DeductionPointsResponse>> DeductionPoints(Mc.Custom.ClientApp.Service.ContractModel.TGL.DeductionPointsRequest request)
        {
            return await _client.PostAsync<Mc.Custom.ClientApp.Service.ContractModel.TGL.DeductionPointsRequest, Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<Mc.Custom.ClientApp.Service.ContractModel.TGL.DeductionPointsResponse>>(APIUrl.DeductionPointsURL, request);
        }

        #endregion

        #region 前滩太古里
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.TaikooLi.TaikooLiAQIResponse> GetTaikooLiAQIHour(ClientApp.Service.ContractModel.TaikooLi.TaikooLiAQIRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.TaikooLi.TaikooLiAQIRequest, ClientApp.Service.ContractModel.TaikooLi.TaikooLiAQIResponse>(APIUrl.TaikooLiAQIHourURL, request);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.TaikooLi.TaikooLiAQIGroupResponse> GetTaikooLiAQIHourGroup(ClientApp.Service.ContractModel.TaikooLi.TaikooLiAQIRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.TaikooLi.TaikooLiAQIRequest, ClientApp.Service.ContractModel.TaikooLi.TaikooLiAQIGroupResponse>(APIUrl.TaikooLiAQIHourGroupURL, request);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.TaikooLi.TaikooLiAirQualityIndexResponse> GetTaikooLiAirQualityIndex(ClientApp.Service.ContractModel.TaikooLi.TaikooLiAQIRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.TaikooLi.TaikooLiAQIRequest, ClientApp.Service.ContractModel.TaikooLi.TaikooLiAirQualityIndexResponse>(APIUrl.TaikooLiAirQualityIndexURL, request);
        }

        /// <summary>
        /// 更新智能跑道运动数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> UpdateTaikooLiSportData(ClientApp.Service.ContractModel.TaikooLi.TaikooLiUpdateSportDataRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.TaikooLi.TaikooLiUpdateSportDataRequest, Mc.Custom.ClientApp.Service.ContractModel.ResponseModel>(APIUrl.TaikooLiUpdateTaikooLiSportDataURL, request);
        }

        /// <summary>
        /// 太古里 运通卡 打标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> AddTaikooLiMemberTag(ClientApp.Service.ContractModel.TaikooLi.TaikooLiAddMemberTagRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.TaikooLi.TaikooLiAddMemberTagRequest, Mc.Custom.ClientApp.Service.ContractModel.ResponseModel>(APIUrl.TaikooLiAddMemberTagURL, request);
        }


        #endregion 前滩太古里

        #region 卓越集团

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<Tuple<bool, string>>> ZhuoYueExchangecode(exchangecodeRequest request)
        {
            return await _client.PostAsync<exchangecodeRequest, Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<Tuple<bool, string>>>(APIUrl.ZhuoYueExchangecode, request);
        }
        #endregion 卓越集团


        #region 宜家荟聚双会员
        /// <summary>
        /// 宜家荟聚双会员绑定
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel<BindMallCardResponse>> BindMallCard(BindMallCardRequest request)
        {

            return await _client.PostAsync<BindMallCardRequest, ClientApp.Service.ContractModel.ResponseModel<BindMallCardResponse>>(APIUrl.yjhjBindMallCard, request);
        }
        /// <summary>
        /// 宜家荟聚双会员解绑
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel<bool>> UnBindMallCard(UnBindMallCardRequest request)
        {
            return await _client.PostAsync<UnBindMallCardRequest, ClientApp.Service.ContractModel.ResponseModel<bool>>(APIUrl.yjhjUnBindMallCard, request);
        }

        /// <summary>
        /// 兑吧使用猫酷会员卡号绑定双会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel<bool>> BingYJMemberCardOpen(BindUnBindYJMemberCardRequest request)
        {
            return await _client.PostAsync<BindUnBindYJMemberCardRequest, ClientApp.Service.ContractModel.ResponseModel<bool>>(APIUrl.BingYJMemberCardOpen, request);
        }

        public async Task<ClientApp.Service.ContractModel.ResponseModel<bool>> UnBingYJMemberCardOpen(BindUnBindYJMemberCardRequest request)
        {
            return await _client.PostAsync<BindUnBindYJMemberCardRequest, ClientApp.Service.ContractModel.ResponseModel<bool>>(APIUrl.UnBingYJMemberCardOpen, request);
        }
        #endregion

        #region 新鸿基

        /// <summary>
        /// 新鸿基查询消费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.PageResponseModel<List<MemberConsumeModel>>> QueryConsumeList(MemberConsumeRequest request)
        {
            return await _client.PostAsync<MemberConsumeRequest, ClientApp.Service.ContractModel.PageResponseModel<List<MemberConsumeModel>>>(APIUrl.QueryConsumeList, request);
        }
        #endregion

        #region 荟聚

        /// <summary>
        /// 武汉荟聚查询商户商品信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.WHHJ.WHHJShopResponse> GetGatherShop(ClientApp.Service.ContractModel.WHHJ.GatherShopRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.WHHJ.GatherShopRequest, ClientApp.Service.ContractModel.WHHJ.WHHJShopResponse>(APIUrl.GetGatherShop, request);
        }

        /// <summary>
        /// 武汉荟聚添加or修改商户商品信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel> SaveOrUpdateGatherShop(ClientApp.Service.ContractModel.WHHJ.InertGatherShopRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.WHHJ.InertGatherShopRequest, ClientApp.Service.ContractModel.ResponseModel>(APIUrl.InsertGatherShop, request);
        }
        #endregion

        #region 支付相关
        /// <summary>
        /// 商圈积分通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQOfflineConsumeNotify(Mc.Custom.ClientApp.Service.ContractModel.PayCenter.MQOfflineConsumeNotifyRequest request)
        {
            return await _client.PostAsync<ClientApp.Service.ContractModel.PayCenter.MQOfflineConsumeNotifyRequest, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>(APIUrl.MQOfflineConsumeNotify, request);
        }
        #endregion

        #region 商户同步
        /// <summary>
        /// 商户数据同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> ShopDataSyncJob(BaseMallIdRequest request)
        {
            return await _client.PostAsync<BaseMallIdRequest, Mc.Custom.ClientApp.Service.ContractModel.ResponseModel>(APIUrl.ShopDataSyncJob, request);
        }
        #endregion
    }
}
