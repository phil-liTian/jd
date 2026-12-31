using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.PaymentProvider.RelateProvider;
using Mc.PayCenter.SDK;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider
{
    /// <summary>
    /// 微信关联商户相关实现
    /// </summary>
    [DependencyIoc(typeof(IRelateProvider), ApplyCategories.WxBusiness)]
    public class WxBusinessRelateProvider : BaseRelateProvider<WxBusinessRelateAccount>
    {

        public WxBusinessRelateProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            
        }


        /// <summary>
        /// 关联商户提交
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override Task<ChannelRspResult> RelateApplySubmit(ShopAccount shopAccount, WxBusinessRelateAccount account)
        {
            throw new NotImplementedException();
        }
    }
}
