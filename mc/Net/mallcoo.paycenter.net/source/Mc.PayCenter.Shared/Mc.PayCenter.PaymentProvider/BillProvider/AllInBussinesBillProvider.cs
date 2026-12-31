using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.PaymentProvider.BillProvider
{
    /// <summary>
    /// 通联支付分账相关
    /// </summary>

    [DependencyIoc(typeof(IBillProvider), (int)PayChannel.AllInSharing)]
    public class AllInBussinesBillProvider : BaseBillProvider<AllInSharingAccount>
    {
        private IShopChannelPayAccountConfigRepository _channelPayAccountConfigRep;

        private IPayChannelRepository _payChannelRepository;
        public AllInBussinesBillProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            _channelPayAccountConfigRep = ObjectFactory.GetInstance<IShopChannelPayAccountConfigRepository>(_services);
            _payChannelRepository = ObjectFactory.GetInstance<IPayChannelRepository>(_services);
        }
        /// <summary>
        /// 获取渠道账户信息
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="mchId"></param>
        /// <returns></returns>
        /// <exception cref="Entity.Exceptions.McPayException"></exception>
        public override async Task<FundBillChannelInfo> ChannelAccountInfoQuery(int channel, long mchId)
        {
            var channelPayAccountList = await _channelPayAccountConfigRep.GetChannelPayAccountConfigsByMchId(mchId);
            if (channelPayAccountList == null || channelPayAccountList.Count <= 0)
            {
                throw new Entity.Exceptions.McPayException(ResponseCode.ShopPayAccountIsError);
            }
            var allInBillPayAccount = channelPayAccountList.Where(t => t.Channel == (int)PayChannel.AllInSharing).FirstOrDefault();
            var allInAccount = channelPayAccountList.Where(t => t.Channel == (int)PayChannel.AllInSharing).FirstOrDefault();
            if (allInBillPayAccount == null && allInAccount == null)
            {
                throw new Entity.Exceptions.McPayException(ResponseCode.CurrentShopAccountNotFoundOrComplete);
            }
            FundBillChannelInfo result = new FundBillChannelInfo();
            result.Channel = channel;
            var channelInfo = await _payChannelRepository.GetByEnum(channel);
            result.ChannelName = channelInfo.DetailName;
            result.MchNo = allInBillPayAccount?.MchNum ?? allInAccount?.MchNum;
            result.Extension = new List<string>{
                     "资金明细账单内将包含业务交易、退款、手续费等该账户资金变动的所有明细内容",
                     "确认获取后将在2小时内发送至填写的邮箱",
                     "POS账单暂不支持导出"
                    };
            return result;
        }

        public override Task<BillDownLoadResponse> ChannelMerchantBillDownLoad(string billDate, AllInSharingAccount account, int channel, string channelMchId)
        {
            throw new NotImplementedException();
        }

        public override Task<string> FundFlowBillDownLoad(string billDate, AllInSharingAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<string> FundTradeBillDownLoad(string billDate, AllInSharingAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<string> MerchantFundFlowBillDownLoad(string billDate, AllInSharingAccount account)
        {
            throw new NotImplementedException();
        }
    }
}
