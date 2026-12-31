using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.JdAggregate;
using Mc.PayCenter.Util;
using Newtonsoft.Json;

namespace Mc.PayCenter.PaymentProvider.BasicProvider
{
    /// <summary>
    /// 聚合基础相关实现
    /// </summary>
    [DependencyIoc(typeof(IBasicProvider), (int)PayChannel.JdAggregate)]
    [DependencyIoc(typeof(IBasicProvider), (int)ApplyCategories.JdAggregate)]
    public class JdAggregateBasicProvider : BaseBasicProvider<JdaApplyAccount>
    {
        private Log _log = null;
        protected readonly IPlatformAccountService _platformAccountService;
        protected readonly IShopPayAccountService _shopPayAccountService;
        public JdAggregateBasicProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _log = new Log(nameof(JdAggregateBasicProvider));

            _platformAccountService = ObjectFactory.GetInstance<IPlatformAccountService>(_services);
            _shopPayAccountService = ObjectFactory.GetInstance<IShopPayAccountService>(_services);
        }

        /// <summary>
        /// 获取基础信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="msgType"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public override async Task<string> GetBasicMessage(long mallId, string msgType, object param)
        {
            //获取类型信息
            Type t = this.GetType();
            var methList = t.GetMethods();
            foreach (var methodp in methList)
            {
                var attribute = (MsgAttribute)methodp.GetCustomAttributes(typeof(MsgAttribute), false).SingleOrDefault();
                if (attribute != null && attribute.msgType == msgType)
                {
                    try
                    {
                        Task<string> task = methodp.Invoke(this, new object[] { param, mallId }) as Task<string>;
                        string result = await task;
                        return result;
                    }
                    catch (Exception ex)
                    {
                        _log.Info("京东基础信息请求异常{0}:", ex.Message);
                        _log.Info("京东基础信息请求Exception{0}:", ex);
                        throw new McPayException(ResponseCode.BasicMessageNetError);
                    }
                }
            }
            throw new McPayException(ResponseCode.BasicMessageNotSupport);
        }

        /// <summary>
        /// 获取基础信息-省份列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Msg(msgType = "province")]
        public async Task<string> GetBaseProvinceList(object param, long mallId)
        {
            var account = await this.GetPlatfromAccount(mallId);
            //执行你的方法
            var response = await JdAggregatePayUtil.GetBaseProvinceList(account);
            return response;
        }
        /// <summary>
        /// 获取基础信息-城市列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Msg(msgType = "city")]
        public async Task<string> GetBaseCityList(object param, long mallId)
        {
            var body = JsonConvert.DeserializeObject<JdAggregateRegionBody>(param.ToString());
            if (body == null || string.IsNullOrEmpty(body.Code))
            {
                throw new McPayException(ResponseCode.ParameterError);
            }
            var account = await this.GetPlatfromAccount(mallId);
            var response = await JdAggregatePayUtil.GetBaseCityList(body.Code, account);
            //执行你的方法
            return response;
        }
        /// <summary>
        /// 获取基础信息-地区列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Msg(msgType = "district")]
        public async Task<string> GetBaseDistrictList(object param, long mallId)
        {
            //执行方法
            var body = JsonConvert.DeserializeObject<JdAggregateRegionBody>(param.ToString());
            if (body == null || string.IsNullOrEmpty(body.Code))
            {
                throw new McPayException(ResponseCode.ParameterError);
            }
            var account = await this.GetPlatfromAccount(mallId);
            var response = await JdAggregatePayUtil.GetBaseDistrictList(body.Code, account);
            return response;
        }

        /// <summary>
        /// 获取基础信息-行业接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Msg(msgType = "industry")]
        public async Task<string> GetBaseIndustryList(object param, long mallId)
        {
            //执行方法
            var account = await this.GetPlatfromAccount(mallId);
            //执行方法
            var response = await JdAggregatePayUtil.GetBaseIndustryList(account);
            return response;
        }

        /// <summary>
        /// 获取基础信息-二级行业接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Msg(msgType = "secondIndustry")]
        public async Task<string> GetBaseSecondIndustryList(object param, long mallId)
        {
            //执行方法
            var body = JsonConvert.DeserializeObject<JdAggregateSecondIndustryBody>(param.ToString());
            if (body == null || string.IsNullOrEmpty(body.Code))
            {
                throw new McPayException(ResponseCode.ParameterError);
            }
            var account = await this.GetPlatfromAccount(mallId);
            var response = await JdAggregatePayUtil.GetBaseSecondIndustryList(body.Code, account);
            return response;
        }
        /// <summary>
        /// 获取支付银行列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Msg(msgType = "payBank")]
        public async Task<string> GetBasePayBankList(object param, long mallId)
        {
            //执行方法
            var account = await this.GetPlatfromAccount(mallId);
            var response = await JdAggregatePayUtil.GetBasePayBankList(account);
            return response;
        }
        /// <summary>
        /// 通过银行关键字查询银行列表接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Msg(msgType = "bank")]
        public async Task<string> GetBaseBankListByName(object param, long mallId)
        {
            //执行方法
            var body = JsonConvert.DeserializeObject<JdAggregateBankListBody>(param.ToString());
            if (body == null || string.IsNullOrEmpty(body.KeyName))
            {
                throw new McPayException(ResponseCode.ParameterError);
            }
            var account = await this.GetPlatfromAccount(mallId);

            var response = await JdAggregatePayUtil.GetBaseBankListByName(body.KeyName, account);
            return response;
        }
        /// <summary>
        /// 通过银行code和支行关键字查询支行接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Msg(msgType = "subBank")]
        public async Task<string> GetBaseSubBankList(object param, long mallId)
        {
            //执行方法
            var body = JsonConvert.DeserializeObject<JdAggregateSubBankBody>(param.ToString());
            if (body == null || string.IsNullOrEmpty(body.Code) || string.IsNullOrEmpty(body.KeyName))
            {
                throw new McPayException(ResponseCode.ParameterError);
            }

            var account = await this.GetPlatfromAccount(mallId);

            var response = await JdAggregatePayUtil.GetBaseSubBankList(body.Code, body.KeyName, account);
            return response;
        }

        /// <summary>
        /// 获取支付账号
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        private async Task<JdaApplyAccount> GetPlatfromAccount(long mallId, long shopId = 0)
        {
            //获取支付账号
            //var shopAccount = await _shopPayAccountService.GetShopPayAccount<SettleAccount>(shopId, channel);
            //if (shopAccount == null || string.IsNullOrEmpty(shopAccount.GetMchId()))
            //    throw new McPayException(ResponseCode.ShopPayAccountIsError);

            var account = await _platformAccountService.GetPlatfromAccountByApplyChannel<BaseApplyAccount>(mallId, ApplyChannelType.JdAggregate, 0);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            return account as JdaApplyAccount;
        }
    }
}
