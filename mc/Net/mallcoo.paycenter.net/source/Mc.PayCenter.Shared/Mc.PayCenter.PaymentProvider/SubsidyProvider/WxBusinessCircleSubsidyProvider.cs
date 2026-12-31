using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.Subsidies;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.WxBusinessCirclePay;
using Mc.PayCenter.Util;
using MongoDB.Bson.Serialization;

namespace Mc.PayCenter.PaymentProvider.SubsidyProvider
{
    /// <summary>
    /// 商圈收付通补差实现
    /// </summary>
    [DependencyIoc(typeof(ISubsidyProvider), (int)PayChannel.WxBusinessCirclePay)]
    public class WxBusinessCircleSubsidyProvider : BaseSusbsidyProvider<WxPayNewAccount>
    {

        //商场支付渠道管理配置
        protected readonly IShopMallPayChannelConfigRepository _shopMallPayChannelConfigRep;
        //商户支付渠道账号配置表
        protected readonly IShopChannelPayAccountConfigRepository _shopChannelPayAccountConfigRep;

        public WxBusinessCircleSubsidyProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Util.Log(nameof(WxBusinessCircleSubsidyProvider)),_services)
        {
            //商场支付渠道管理配置
            _shopMallPayChannelConfigRep = ObjectFactory.GetInstance<IShopMallPayChannelConfigRepository>(_services);
            _shopChannelPayAccountConfigRep = ObjectFactory.GetInstance<IShopChannelPayAccountConfigRepository>(_services);
        }
        /// <summary>
        /// 补差接口
        /// </summary>
        /// <param name="task"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<SubsidyCreatModel> SubsidyCreate(SubsidyOrderTask task, WxPayNewAccount account)
        {

            var result = new SubsidyCreatModel()
            {
                IsSuccess = false
            };
            //微信商圈支付账号
            WxbCirclePayBaseExt wxCircleMallChannelConfig;
            try
            {
                string wxbCircleConfigId = $"{task.MallId}_{(int)ApplyCategories.WxBusinessCircle}";
                //获取商圈支付账号
                var circlePayAccount = await _shopMallPayChannelConfigRep.GetAsync(wxbCircleConfigId);

                wxCircleMallChannelConfig = BsonSerializer.Deserialize<WxbCirclePayBaseExt>(circlePayAccount.Extend);
                if (wxCircleMallChannelConfig.ChargeMchId <= 0)
                {
                    result.Message = "商场商圈手续费支付账号未配置";
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Message = "商场商圈基础支付账号配置异常：" + ex.Message;
                return result;
            }

            //获取分帐方支付账号
            string congfigId = $"{wxCircleMallChannelConfig.MchId}_{(int)PayChannel.WxBusinessCirclePay}";
            var mallChannelPayAccountConfig = await _shopChannelPayAccountConfigRep.GetAsync(congfigId);
            if (mallChannelPayAccountConfig == null || string.IsNullOrEmpty(mallChannelPayAccountConfig.MchNum))
            {
                result.Message = "支付账号不存在";
                return result;
            }
            //请求补差
            var response = await WxBusinessCirclePayUtil.SubsidyCreate(task, account, mallChannelPayAccountConfig.MchNum);

            result = new SubsidyCreatModel()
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

            var result = new SubsidyReturnModel()
            {
                IsSuccess = false
            };
            //微信商圈支付账号
            WxbCirclePayBaseExt wxCircleMallChannelConfig;
            try
            {
                string wxbCircleConfigId = $"{task.MallId}_{(int)ApplyCategories.WxBusinessCircle}";
                //获取商圈支付账号
                var circlePayAccount = await _shopMallPayChannelConfigRep.GetAsync(wxbCircleConfigId);

                wxCircleMallChannelConfig = BsonSerializer.Deserialize<WxbCirclePayBaseExt>(circlePayAccount.Extend);
                if (wxCircleMallChannelConfig.ChargeMchId <= 0)
                {
                    result.Message = "商场商圈手续费支付账号未配置";
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Message = "商场商圈基础支付账号配置异常：" + ex.Message;
                return result;
            }

            //获取分帐方支付账号
            string congfigId = $"{wxCircleMallChannelConfig.MchId}_{(int)PayChannel.WxBusinessCirclePay}";
            var mallChannelPayAccountConfig = await _shopChannelPayAccountConfigRep.GetAsync(congfigId);
            if (mallChannelPayAccountConfig == null || string.IsNullOrEmpty(mallChannelPayAccountConfig.MchNum))
            {
                result.Message = "支付账号不存在";
                return result;
            }
            var response = await WxBusinessCirclePayUtil.SubsidyReturn(task, account, mallChannelPayAccountConfig.MchNum);
             result = new SubsidyReturnModel()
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
    }
}
