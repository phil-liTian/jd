using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.BillProvider
{
    /// <summary>
    /// 微信商圈收付通账单相关实现
    /// </summary>
    [DependencyIoc(typeof(IBillProvider), (int)PayChannel.WxBusinessCirclePay)]
    public class WxbCircleBillProviderr : BaseBillProvider<WxPayNewAccount>
    {

        private IShopChannelPayAccountConfigRepository _channelPayAccountConfigRep;
        private IPayChannelRepository payChannelRepository = null;
        public WxbCircleBillProviderr(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            _channelPayAccountConfigRep = ObjectFactory.GetInstance<IShopChannelPayAccountConfigRepository>(_services);
            payChannelRepository = ObjectFactory.GetInstance<IPayChannelRepository>(_services);
        }
        /// <summary>
        /// 获取渠道账户信息
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="mchId"></param>
        /// <returns></returns>
        public override async Task<FundBillChannelInfo> ChannelAccountInfoQuery(int channel, long mchId)
        {
            //拼接配置Id
            string configId = $"{mchId}_{(int)channel}";
            var wxChannelPayAccount = await _channelPayAccountConfigRep.GetAsync(configId);
            if (wxChannelPayAccount == null || string.IsNullOrEmpty(wxChannelPayAccount.MchNum))
            {
                throw new Entity.Exceptions.McPayException(ResponseCode.CurrentShopAccountNotFoundOrComplete);
            }

            FundBillChannelInfo result = new FundBillChannelInfo();
            result.Channel = channel;
            var channelInfo = await payChannelRepository.GetByEnum(channel);
            result.ChannelName = channelInfo.DisplayName;
            result.MchNo = wxChannelPayAccount.MchNum;
            result.Extension = new List<string>{
                     "资金明细账单内将包含业务交易、退款、手续费等该账户资金变动的所有明细内容",
                     "微信仅支持获取1年内的交易明细账单",
                     "确认获取后将在2小时内发送至填写的邮箱"
                    };
            return result;
        }

        public override async Task<BillDownLoadResponse> ChannelMerchantBillDownLoad(string billDate, WxPayNewAccount account, int channel, string channelMchId)
        {
            throw new NotImplementedException();
        }

        public override async Task<string> FundFlowBillDownLoad(string billDate, WxPayNewAccount account)
        {
            throw new NotImplementedException();
        }

        public override async Task<string> FundTradeBillDownLoad(string billDate, WxPayNewAccount account)
        {
            throw new NotImplementedException();
        }

        public override async Task<string> MerchantFundFlowBillDownLoad(string billDate, WxPayNewAccount account)
        {
            throw new NotImplementedException();
        }
    }
}
