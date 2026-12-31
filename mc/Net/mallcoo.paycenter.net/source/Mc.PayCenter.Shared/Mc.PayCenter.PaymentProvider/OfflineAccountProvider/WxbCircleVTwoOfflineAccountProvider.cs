using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.SDK.WxBusinessCircle;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Encrypt;
using MongoDB.Bson;

namespace Mc.PayCenter.PaymentProvider.OfflineAccountProvider
{

    /// <summary>
    /// 微信商圈线下账户2.0
    /// </summary>
    [DependencyIoc(typeof(IOfflineAccountProvider), OffLinePayChannel.WeiXinMallVTwo)]
    public class WxbCircleVTwoOfflineAccountProvider : BaseOfflineAccountProvider<WxMallOfflinePayAccount>
    {
        private static IServiceAccountRepository _serviceAccountRepository;

        protected readonly IPayAccountService _payAccountService;
        readonly IAppAccountRepository _appAccountRepository;

        readonly IUserCenterClientWrap _userCenterClientWrap;

        public WxbCircleVTwoOfflineAccountProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            _serviceAccountRepository = ObjectFactory.GetInstance<IServiceAccountRepository>(_services);
            _payAccountService = ObjectFactory.GetInstance<IPayAccountService>(_services);
            _appAccountRepository = ObjectFactory.GetInstance<IAppAccountRepository>(_services);
            _userCenterClientWrap = ObjectFactory.GetInstance<IUserCenterClientWrap>(_services);
        }


        /// <summary>
        /// 查询用户签约
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="appId"></param>
        /// <param name="channelUserId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public override async Task<UserAuthQueryResult> QueryUserSign(long mallId, string appId, string channelUserId, long userId = 0)
        {
            //商圈查询用户授权结果
            UserAuthQueryResult response = new UserAuthQueryResult()
            {
                Message = "查询失败",
                Status = CommonResultState.Failed
            };
            //获取用户Id
            var userReq = new ClientUser.Service.ContractModel.GetUserBatchRequest { GetList = new List<ClientUser.Service.ContractModel.GetUserBatchModel>() };
            userReq.GetList.Add(new ClientUser.Service.ContractModel.GetUserBatchModel
            { MallID = mallId, ParaType = 9, ParaValue = channelUserId, RefID = "abc" });
            var userInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(userReq);

            if (userInfo.Code != 1 || userInfo.Data == null || userInfo.Data.UserBatchDic == null)
            {
                response.Message = "查询用户中心报错";
                return response;
            }
            response.UserId = userInfo.Data.UserBatchDic.Values.FirstOrDefault()?.UserID ?? 0;
            if (response.UserId <= 0)
            {
                response.Message = "用户不存在";
                return response;
            }
            response.Status = CommonResultState.Success;
            return response;
        }

        /// <summary>
        /// 写入用户授权信息
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        protected override async Task<SignUserAuthResponse> SignUserAuth(OfflineChannelSignRecord record)
        {

            //保存签约记录
            await offlineChannelSignRecordRepository.UpsertRecord(record);

            DateTime exeTime = DateTime.Now.AddDays(1).Date;

            //生成查询
            await _queryUserAuthTaskRep.AddTask(new QueryUserAuthTask()
            {
                MallID = record.MallId,
                UserID = record.UserId,
                OffLineChannel = record.OffLinePayChannel,
                OpenId = record.OpenId,
                AppId = record.AppId,
                NextExeTime = exeTime.AddMinutes(20),
                CreateTime = DateTime.Now
            });
            return new SignUserAuthResponse();
        }


        /// <summary>
        /// 数据处理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public override OfflineChannelSignRecord ProcessData(SignUserAuthRequest request)
        {
            WxMallVTwoOfflineSignRecordExtend recordExtend = new WxMallVTwoOfflineSignRecordExtend()
            {
                MiniOpenId = request.WxMiniOpenId
            };
            OfflineChannelSignRecord record = new OfflineChannelSignRecord()
            {
                MallId = request.MallID,
                UserId = request.UserId,
                OffLinePayChannel = request.OffLinePayChannel,
                OpenId = request.OpenId,
                AppId = request.AppId,
                CreateTime = DateTime.Now,
                AuthorizeState = request.AuthorizeState,
                UpdateTime = DateTime.Now,
                AuthorizeTime = request.AuthorizeTime,
                Extend = recordExtend.ToBsonDocument()
            };
            return record;
        }


        /// <summary>
        /// 查询用户待积分提交状态
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="channelUserId"></param>
        /// <returns></returns>
        public override async Task<PayResponse<QueryUserPointCommitStatusResponse>> QueryUserPointCommitStatus(QueryUserPointCommitStatusRequest request)
        {
            //商圈查询用户授权结果
            PayResponse<QueryUserPointCommitStatusResponse> response = new PayResponse<QueryUserPointCommitStatusResponse>()
            {
                Data = new QueryUserPointCommitStatusResponse()
            };

            //获取微信配置
            var wxMemberBusConfigResponse = await _userCenterClientWrap.GetWxMemberBusConfigAsync(request.MallID);
            if (wxMemberBusConfigResponse.Code == 1 && wxMemberBusConfigResponse.Data != null)
            {
                if (!wxMemberBusConfigResponse.Data.IsWaitRecordBonusRemind)
                {
                    response.Code = (int)ResponseCode.NotOpenBonusRemind;
                    response.Message = ResponseCode.NotOpenBonusRemind.Description();
                    return response;
                }
                if (request.PageType.HasValue && wxMemberBusConfigResponse.Data.BonusRemindPageList != null && wxMemberBusConfigResponse.Data.BonusRemindPageList.Count > 0 && !wxMemberBusConfigResponse.Data.BonusRemindPageList.Contains((int)request.PageType))
                {
                    response.Code = (int)ResponseCode.PageNotAllowBonusRemind;
                    response.Message = ResponseCode.PageNotAllowBonusRemind.Description();
                    return response;
                }
            }

            //获取线下支付账号
            var account = await this.GetAccount(request.MallID);
            if (account == null)
            {
                response.Message = ResponseCode.PayAccountNotFound.Description();
                return response;
            }
            //获取商户号
            var appAccount = await _appAccountRepository.GetAppAccountByNameAsync("微信商圈");
            if (appAccount == null || appAccount.ID <= 0)
            {
                response.Message = ResponseCode.PayAccountNotFound.Description();
                return response;
            }
            string accountId = await _payAccountService.GetAccountId(request.MallID, appAccount.ID, null);
            var payAccount = await _payAccountService.GetPayAccount<WxPayAccount>(accountId, (int)PayChannel.WxMpPay);
            if (payAccount == null || string.IsNullOrEmpty(payAccount.MchId))
            {
                response.Message = ResponseCode.PayAccountNotFound.Description();
                return response;
            }

            //获取品牌方信息
            string brandId = await _userCenterClientWrap.GetBrandId(request.MallID);
            if (string.IsNullOrEmpty(brandId))
            {
                response.Message = ResponseCode.BrandConfigNotExist.Description();
                return response;
            }
            //查询用户授权
            var pointCommitResponse = await WxBusinessCircleUtil.QueryUserPointCommitStatus(request.ChannelUserId, request.AppId, brandId, payAccount.MchId, account);
            if (pointCommitResponse != null && pointCommitResponse.IsSuccess)
            {
                if (pointCommitResponse.points_commit_status == "PENDING")
                {
                    response.Data.IsHasPendingPoint = true;
                }
                response.Code = (int)ResponseCode.Success;
                response.Data.BonusRemindPopupPhoto = wxMemberBusConfigResponse.Data?.BonusRemindPopupPhoto ?? "";
            }
            else
            {
                response.Message += pointCommitResponse.Message;
            }
            return response;
        }


        /// <summary>
        /// 获取线下支付账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private async Task<WxMallOfflinePayAccount> GetAccount(long mallId)
        {
            //获取服务商账号
            var serviceAccounts = await _serviceAccountRepository.GetListAsync(null);
            var serviceAccount = serviceAccounts?.FirstOrDefault();
            if (serviceAccount == null)
            {
                return null;
            }
            WxMallOfflinePayAccount account = new WxMallOfflinePayAccount()
            {
                Certificate = X509Certificate2Store.GetX509Certificate2(serviceAccount.Certificate, serviceAccount.CertificatePwd),
                CertificateBytes = serviceAccount.Certificate,
                ApiSecretKey = serviceAccount.CertificatePwd,
                IsUsePayPub = serviceAccount.IsUsePayPub,
                PlatformPayPublicKey = serviceAccount.PlatformPayPublicKey,
                PlatformPayPubKeyId = serviceAccount.PlatformPayPubKeyId
            };
            return account;
        }
    }
}
