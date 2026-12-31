using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.PaymentProvider.Providers;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity.Account;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Service
{
    [DependencyIoc(typeof(ICmbSignService))]
    public class CmbSignService : ICmbSignService
    {
        private Microsoft.Extensions.DependencyInjection.IServiceCollection services = null;
        public CmbSignService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            services = _services;
        }


        /// <summary>
        /// 获取签约内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<UserSignResponse>> GetSignHtml(UserSignRequest request)
        {
            PayResponse<UserSignResponse> result = new PayResponse<UserSignResponse>();
            if (request.MallID < 1 || request.UserId < 1)
            {
                result.Code = -1;
                result.Message = "参数不正确";
                return result;
            }
            var provider = ObjectFactory.GetInstance<IAccountProvider>( services,(int)PayChannel.CmbPay);
            var response = await provider.GetSignParams(new SignRequest()
            {
                MallID = request.MallID,
                ReturnUrl = request.ReturnUrl,
                UserId = request.UserId
            });
            return new PayResponse<UserSignResponse>()
            {
                Code = 1,
                Message = "成功",
                Data = new UserSignResponse()
                {
                    SubmitHtml = response.SubmitHtml
                }
            };
        }

        /// <summary>
        /// 查询用户是否已经签约
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<CmbCheckSignResponse>> CheckSign(CmbCheckSignRequest request)
        {
            var provider = ObjectFactory.GetInstance<IAccountProvider>(services, (int)PayChannel.CmbPay);
            var response = await provider.CheckSign(new CheckSignRequest()
            {
                MallID = request.MallID,
                UserID = request.UserID
            });
            return new PayResponse<CmbCheckSignResponse>()
            {
                Code = 1,
                Data = new CmbCheckSignResponse()
                {
                    HasSign = response.HasSign
                },
                Message = "成功"
            };

        }

        #region 免密支付相关
        /// <summary>
        /// 关闭支付协议的免密支付功能
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<CloseNoSecPayResponse>> CloseNoSecPayAction(CloseNoSecPayRequest request)
        {
            PayResponse<CloseNoSecPayResponse> result = new PayResponse<CloseNoSecPayResponse>();
            if (request.MallID < 1 || request.UserId < 1)
            {
                result.Code = -1;
                result.Message = "参数不正确";
                return result;
            }
            CmbNoSecPayprovider provider = new CmbNoSecPayprovider(services);
            return await provider.CloseNoSecPayAction(request);
        }

        /// <summary>
        /// 免密支付获取签约内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<UserSignResponse>> GetNoSecSignHtml(UserSignRequest request)
        {
            PayResponse<UserSignResponse> result = new PayResponse<UserSignResponse>();
            if (request.MallID < 1 || request.UserId < 1)
            {
                result.Code = -1;
                result.Message = "参数不正确";
                return result;
            }

            //TODO  没有采用注入的方式，待调整
            CmbNoSecPayprovider provider = new CmbNoSecPayprovider(services);
            return await provider.GetNoSecSignHtml(request);
        }

        #endregion
    }
}
