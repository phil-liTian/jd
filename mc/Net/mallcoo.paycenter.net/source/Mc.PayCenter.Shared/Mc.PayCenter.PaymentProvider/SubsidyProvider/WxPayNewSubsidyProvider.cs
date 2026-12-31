using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.Subsidies;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.WxPayNew;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.SubsidyProvider
{
    /// <summary>
    /// 电商收付通补差实现
    /// </summary>
    [DependencyIoc(typeof(ISubsidyProvider), (int)PayChannel.WxPayNew)]
    public class WxPayNewSubsidyProvider : BaseSusbsidyProvider<WxPayNewAccount>
    {
        public WxPayNewSubsidyProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Util.Log(nameof(WxPayNewSubsidyProvider)),_services)
        {

        }

        #region 补差相关方法

        /// <summary>
        /// 补差接口
        /// </summary>
        /// <param name="task"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<SubsidyCreatModel> SubsidyCreate(SubsidyOrderTask task, WxPayNewAccount account)
        {
            var response = await WxPayNewUtil.SubsidyCreate(task, account);
            var result = new SubsidyCreatModel()
            {
                IsSuccess = response.IsSuccess,
                Code = response.code,
                Message = response.message ?? response.code,
                Result = response.result ?? response.code,
            };
            if (response.IsSuccess)
            {
                result.SuccessTime = DateTime.Parse(response.success_time);
                result.SubsidyNo = response.subsidy_id;
                result.Message = "补差成功";
                result.Code = "1";//1表示补差成功

            }
            return result;
        }

        /// <summary>
        /// 补差回退接口
        /// </summary>
        /// <param name="task"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<SubsidyReturnModel> SubsidyReturn(SubsidyReturnOrderTask task, WxPayNewAccount account)
        {
            var response = await WxPayNewUtil.SubsidyReturn(task, account);
            var result = new SubsidyReturnModel()
            {
                Code = response.code,
                Message = response.message,
                IsSuccess = response.IsSuccess,
                Result = response.result,
                SubsidyRefundNo = response.subsidy_refund_id,
            };
            if (response.IsSuccess)
            {
                result.SuccessTime = DateTime.Parse(response.success_time);
            }
            return result;
        }

        #endregion
    }
}
