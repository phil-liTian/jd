using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 线下渠道签约账户
    /// </summary>
    [DependencyIoc(typeof(IOfflineAccountService))]
    public class OfflineAccountService : IOfflineAccountService
    {
        private IServiceCollection services = null;
        public OfflineAccountService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            services = _services;
        }


        /// <summary>
        /// 标记用户签约，需要验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<SignUserAuthResponse>> SignUserAuth(SignUserAuthRequest request)
        {
            if (request.MallID < 1 || request.OffLinePayChannel == Enum.OffLinePayChannel.None)
            {
                throw new McPayException(Enum.ResponseCode.ParameterError);
            }

            IOfflineAccountProvider provider = Util.ObjectFactory.GetInstance<IOfflineAccountProvider>(services, request.OffLinePayChannel);
            if (provider == null)
            {
                throw new McPayException(Enum.ResponseCode.PayChannelInavailable);
            }
            await provider.SignUserAuth(request);
            return PayResponse<SignUserAuthResponse>.Success(new SignUserAuthResponse());
        }

        /// <summary>
        /// 查询用户授权状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<QueryUserAuthStatusResponse>> QueryUserAuthStatus(QueryUserAuthStatusRequest request)
        {
            QueryUserAuthStatusResponse response = new QueryUserAuthStatusResponse();
            if (request.MallID < 1 || request.OffLinePayChannel == Enum.OffLinePayChannel.None || string.IsNullOrEmpty(request.ChannelUserId))
            {
                throw new McPayException(Enum.ResponseCode.ParameterError);
            }
            IOfflineAccountProvider provider = Util.ObjectFactory.GetInstance<IOfflineAccountProvider>(services, request.OffLinePayChannel);
            if (provider == null)
            {
                throw new McPayException(Enum.ResponseCode.PayChannelInavailable);
            }
            var result = await provider.QueryUserSign(request.MallID, request.AppId, request.ChannelUserId,request.UserId);

            if (result.Status == Enum.CommonResultState.Success)
            {
                response.AuthorizeState = result.AuthorizeState;
                response.MallID = request.MallID;
                response.UserID = result.UserId;

                return PayResponse<QueryUserAuthStatusResponse>.Success(response);
            }
            else
            {
                return PayResponse<QueryUserAuthStatusResponse>.Error((int)ResponseCode.QueryUserAuthFailed,result.Message);
            }
        }



        /// <summary>
        /// 查询用户积分待提交状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<QueryUserPointCommitStatusResponse>> QueryUserPointCommitStatus(QueryUserPointCommitStatusRequest request)
        {
            QueryUserPointCommitStatusResponse response = new QueryUserPointCommitStatusResponse();
            if (request.MallID < 1 || request.OffLinePayChannel == Enum.OffLinePayChannel.None || string.IsNullOrEmpty(request.ChannelUserId)
                || string.IsNullOrEmpty(request.AppId))
            {
                throw new McPayException(Enum.ResponseCode.ParameterError);
            }
            IOfflineAccountProvider provider = Util.ObjectFactory.GetInstance<IOfflineAccountProvider>(services,request.OffLinePayChannel);
            if (provider == null)
            {
                throw new McPayException(Enum.ResponseCode.PayChannelInavailable);
            }
            var result = await provider.QueryUserPointCommitStatus(request);
            return result;
        }
    }
}
