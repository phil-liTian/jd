using Mc.PayCenter.Data.MongoRepositorys.PayChannels;
using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.PaymentProvider.PayProvider;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.PaymentProvider
{
    /// <summary>
    /// 支付服务商工厂
    /// 使用的时候使用单例
    /// </summary>
    [DependencyIoc(typeof(PaymentProviderFactory))]
    public class PaymentProviderFactory
    {
        private IUrlRouteConfigRepository urlRouteConfigRepository;
        private Dictionary<int, IPayProvider> commonPayProviders;

        private IServiceCollection services = null;

        public PaymentProviderFactory(IServiceCollection _services)
        {
            services = _services;
            urlRouteConfigRepository = Util.ObjectFactory.GetInstance<IUrlRouteConfigRepository>(_services);
            commonPayProviders = new Dictionary<int, IPayProvider>();
        }

        private async Task<UrlRouteConfig> GetUrlRouteConfig(int channel)
        {
            return await urlRouteConfigRepository.GetUrlRouteConfig(channel);
        }

        /// <summary>
        /// 根据支付渠道获取支付供应商
        /// </summary>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<IPayProvider> GetPayProvider(int channel)
        {
            //先去查询是否切换到urlRoute
            var urlRouteConfig = await GetUrlRouteConfig(channel);
            if (urlRouteConfig != null && urlRouteConfig.UseUrlRoute)
            {
                //todo 这边这么写会有问题，需要有多个对象的实例，还要考虑在传入的时候写入channelId
                return Util.ObjectFactory.GetInstance<CommonPayProvider>(services);
            }
            return Util.ObjectFactory.GetInstance<IPayProvider>(services,channel);
        }
    }
}
