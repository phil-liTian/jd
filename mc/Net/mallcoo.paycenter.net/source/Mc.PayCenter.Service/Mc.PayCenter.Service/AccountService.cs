using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 个人账号相关服务
    /// </summary>
    [DependencyIoc(typeof(IAccountService))]
    public class AccountService : IAccountService
    {
        private IServiceCollection services = null;
        public AccountService(IServiceCollection _services)
        {
            services = _services;
        }


        /// <summary>
        /// 获取开通渠道账户需要的参数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<AccountSignResult>> GetSignParams(AccountSignRequest request)
        {
            if (request.MallID == 0 || (request.PayChannel == (int)Enum.PayChannel.None && request.OffLinePayChannel == Enum.OffLinePayChannel.None))
            {
                throw new McPayException(Enum.ResponseCode.ParameterError);
            }

            IAccountProvider provider;

            if (request.PayChannel != (int)Enum.PayChannel.None)
            {
                provider = Util.ObjectFactory.GetInstance<IAccountProvider>(services,request.PayChannel);
            }
            else
            {
                provider = Util.ObjectFactory.GetInstance<IAccountProvider>(services, request.OffLinePayChannel);
            }
            if (provider == null)
            {
                throw new McPayException(Enum.ResponseCode.ChannelNotSupportFund);
            }

            var response = await provider.GetSignParams(new ProviderEntity.Account.SignRequest()
            {
                ChannelName = request.ChannelName,
                DataSource = request.DataSource,
                MallID = request.MallID,
                ReturnUrl = request.ReturnUrl,
                SecondCode = request.SecondCode,
                UserId = request.UserId,
                ShopId = request.ShopId,
                AppId = request.AppId,
                OpenId = request.OpenId
            });
            var result = new AccountSignResult()
            {
                SubmitHtml = response.SubmitHtml
            };
            return PayResponse<AccountSignResult>.Success(result);
        }

        /// <summary>
        /// 查询用户是否已经签约
        /// </summary>
        /// <param name="MallId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<AccountCheckSignResult>> CheckSign(AccountCheckSignRequest request)
        {
            if (request == null || request.MallID == 0 || request.PayChannel == (int)Enum.PayChannel.None)
            {
                throw new McPayException(Enum.ResponseCode.ParameterError);
            }

            var provider = Util.ObjectFactory.GetInstance<IAccountProvider>(services, request.PayChannel);
            if (provider == null)
            {
                throw new McPayException(Enum.ResponseCode.ChannelNotSupportFund);
            }
            var response = await provider.CheckSign(new ProviderEntity.Account.CheckSignRequest()
            {
                MallID = request.MallID,
                UserID = request.UserID
            });
            var result = new AccountCheckSignResult()
            {
                HasSign = response.HasSign
            };
            return PayResponse<AccountCheckSignResult>.Success(result);
        }

        /// <summary>
        /// 签约回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        public async Task<PayResponse<AccountSignCallbackResult>> SignCallback(AccountSignCallbackRequest request)
        {
            if (request.PayChannel == (int)Enum.PayChannel.None)
            {
                throw new McPayException(Enum.ResponseCode.ParameterError);
            }
            var provider = Util.ObjectFactory.GetInstance<IAccountProvider>(services, request.PayChannel);
            if (provider == null)
            {
                throw new McPayException(Enum.ResponseCode.ChannelNotSupportFund);
            }

            var response = await provider.SignCallback(request.Notify);
            return PayResponse<AccountSignCallbackResult>.Success(new AccountSignCallbackResult()
            {
                SuccessContent = response.SuccessContent,
                ReturnUrl = response.ReturnUrl
            });
        }
    }
}
