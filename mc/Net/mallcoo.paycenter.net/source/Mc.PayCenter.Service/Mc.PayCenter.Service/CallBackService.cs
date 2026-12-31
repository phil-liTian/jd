using System;
using System.Threading.Tasks;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 支付回调方法
    /// </summary>
    [DependencyIoc(typeof(ICallBackService))]
    public class CallBackService : ICallBackService
    {
        private PaymentProviderFactory paymentProviderFactory;
        private Microsoft.Extensions.DependencyInjection.IServiceCollection services = null;
        public CallBackService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            paymentProviderFactory = ObjectFactory.GetInstance<PaymentProviderFactory>(_services);
            services = _services;
        }

        public async Task<string> CallBack(string notify, int channel)
        {
            var provider = await paymentProviderFactory.GetPayProvider(channel);
            return await provider.CallBack(notify, channel);
        }

        /// <summary>
        /// 通用支付回调
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<PayCallbackResponse> CallBackCommon(string notify, int channel)
        {
            var provider = await paymentProviderFactory.GetPayProvider(channel);
            return await provider.CallBackCommon(notify, channel);
        }


        public async Task<RefundCallbackResponse> RefundCallBack(string notify, int channel)
        {
            var provider = await paymentProviderFactory.GetPayProvider(channel);
            return await provider.RefundCallBack(notify, channel);
        }

        /// <summary>
        /// 招行签约回调，这个方法很快将去掉
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        public async Task<string> CmbUserSignCallBack(string notify)
        {
            var provider = ObjectFactory.GetInstance<IAccountProvider>(services,(int)PayChannel.CmbPay);
            var response = await provider.SignCallback(notify);
            return response.SuccessContent;
        }

        /// <summary>
        /// 招行免密签约回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        public Task<string> CmbNoSecUserSignCallBack(string notify)
        {
            //TODO  没有采用注入的方式，待调整
            var provider = new PaymentProvider.Providers.CmbNoSecPayprovider(services);
            return provider.UserSignCallback(notify);
        }

    }
}
