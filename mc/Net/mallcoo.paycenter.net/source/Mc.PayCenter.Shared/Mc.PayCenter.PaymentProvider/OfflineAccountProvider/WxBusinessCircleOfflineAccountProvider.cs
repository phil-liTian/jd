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

namespace Mc.PayCenter.PaymentProvider
{
    /// <summary>
    /// 微信商圈线下账户签约
    /// </summary>
    [DependencyIoc(typeof(IOfflineAccountProvider), OffLinePayChannel.WeiXinMall)]
    public class WxBusinessCircleOfflineAccountProvider : BaseOfflineAccountProvider<WxMallOfflinePayAccount>
    {
        private static IServiceAccountRepository _serviceAccountRepository;

        protected readonly IPayAccountService _payAccountService;
        readonly IAppAccountRepository _appAccountRepository;
        public WxBusinessCircleOfflineAccountProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            _serviceAccountRepository = ObjectFactory.GetInstance<IServiceAccountRepository>(_services);
            _payAccountService = ObjectFactory.GetInstance<IPayAccountService>(_services);
            _appAccountRepository = ObjectFactory.GetInstance<IAppAccountRepository>(_services );
        }

        /// <summary>
        /// 线下签约账户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        protected override async Task<SignUserAuthResponse> SignUserAuth(OfflineChannelSignRecord record)
        {
            //保存记录
            await offlineChannelSignRecordRepository.UpsertRecord(record);

            //生成查询
            await _queryUserAuthTaskRep.AddTask(new QueryUserAuthTask()
            {
                MallID = record.MallId,
                UserID = record.UserId,
                OffLineChannel = OffLinePayChannel.WeiXinMall,
                OpenId = record.OpenId,
                AppId = record.AppId,
                NextExeTime = DateTime.Now.AddDays(1).Date,
                CreateTime = DateTime.Now
            });

            return new SignUserAuthResponse();
        }

        /// <summary>
        /// 查询用户签约信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="appId"></param>
        /// <param name="openId"></param>
        /// <returns></returns>
        public async override Task<UserAuthQueryResult> QueryUserSign(long mallId,string appId,string channelUserId,long userId=0)
        {
            //商圈查询用户授权结果
            UserAuthQueryResult response = new UserAuthQueryResult()
            {
                Status =  CommonResultState.Failed,
                Message = "查询失败"
            };
       
            //获取线下支付账号
            var account = await this.GetAccount(mallId);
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
            string accountId = await _payAccountService.GetAccountId(mallId, appAccount.ID, null);
            var payAccount = await _payAccountService.GetPayAccount<WxPayAccount>(accountId, (int)PayChannel.WxMpPay);
            if (payAccount == null || string.IsNullOrEmpty(payAccount.MchId))
            {
                response.Message = ResponseCode.PayAccountNotFound.Description();
                return response;
            }

            response.UserId = userId;
            //查询用户授权
            var authResponse = await WxBusinessCircleUtil.QueryUserAutHorizations(channelUserId, appId, payAccount.MchId, account);
            if (authResponse != null && authResponse.IsSuccess)
            {
                //判断授权状态
                switch (authResponse.Authorize_State)
                {
                    //未授权
                    case "UNAUTHORIZED":
                        response.AuthorizeState = AuthorizeState.UNAUTHORIZED;
                        break;
                        //已授权
                    case "AUTHORIZED":
                        response.AuthorizeState = AuthorizeState.AUTHORIZED;
                        response.AuthorizeTime = Convert.ToDateTime(authResponse.Authorize_Time);
                        break;
                        //取消授权
                    case "DEAUTHORIZED":
                        response.AuthorizeState = AuthorizeState.DEAUTHORIZED;
                        response.DeauthorizeTime = Convert.ToDateTime(authResponse.Deauthorize_Time);
                        break;
                }
                response.Status =  CommonResultState.Success;
            }
            else
            {
                response.Message += authResponse.Message;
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


        /// <summary>
        /// 查询用户待积分提交状态
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="channelUserId"></param>
        /// <returns></returns>
        public override async Task<PayResponse<QueryUserPointCommitStatusResponse>> QueryUserPointCommitStatus(QueryUserPointCommitStatusRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
