using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.ProviderEntity.WithHolding;
using Mc.PayCenter.SDK.JdAggregate;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.WithHoldingProvider
{
    /// <summary>
    /// 代扣，分期使用的provider
    /// </summary>
    [DependencyIoc(typeof(IWithHoldingProvider), (int)PayChannel.JdaWhiteBill)]
    public class JdaWithHoldingProvider : BaseWithHoldingProvider<JdaPayAccount>
    {
        private IPayOrderExtendRepository _OrderExtendRepository = null;
        protected readonly IShopAccountRepository _shopAccountRepository;

        /// <summary>
        /// 商户渠道支付账号
        /// </summary>
        protected readonly IShopChannelPayAccountConfigRepository _shopChannelPayAccountConfigRep;

        public JdaWithHoldingProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            _OrderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            _shopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);
            _shopChannelPayAccountConfigRep = ObjectFactory.GetInstance<IShopChannelPayAccountConfigRepository>(_services);
        }

        /// <summary>
        /// 分期查询
        /// </summary>
        /// <returns></returns>
        public override async Task<PlanCalculateResult> PlanCalculate(CombinePaymentOrder order)
        {
            PlanCalculateResult result = null;

            var account = await this.GetAccount(order.MallId, (int)PayChannel.JdaWhiteBill);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }

            List<PayOrderExtend> orderExtends = await _OrderExtendRepository.GetOrderExtendByCombineOrderId(order.Id);
            List<Tuple<long, long>> MchIdAndshopId = orderExtends.Select(l => new Tuple<long, long>(l.SharingExtend.MchId, l.SharingExtend.ShopId)).ToList();
            
            var mchList = await _shopAccountRepository.GetAccountListAsyncById(MchIdAndshopId);

            if (mchList == null || mchList.Count() == 0)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }

            var channelPayAccounts = await _shopChannelPayAccountConfigRep.GetListByMchIdsAndChannel(mchList.Select(p => p.ID).ToList(), (int)PayChannel.JdaWhiteBill);

            //调用分期接口
            var response = await JdaWhiteBillPayUtil.CreditFqQuery(order, null, account, channelPayAccounts);
            if (!response.isSuccess())
            {
                throw new McPayException(ResponseCode.Error, response.msg);
            }
            result = new PlanCalculateResult()
            {
                PlanBillInfos = new List<PlanBillInfoResult>()
            };

            foreach (var item in response.data.billsInfo)
            {
                //由于风控原因，单独过滤1期和12期
                if (item.plan == 3 || item.plan == 6)
                {
                    //这边如果有异常，考虑throw 数据转换异常
                    //后续两条路线，一条是封装微软默认的异常，后续考虑在外面一起处理问题，另外一种，考虑就和系统中提供的异常类型和常见的异常
                    var bill = new PlanBillInfoResult()
                    {
                        PlanFee = decimal.Parse(item.planFee),
                        PlanNum = item.plan,
                        Rate = item.rate,
                        TotalAmount = decimal.Parse(item.total),
                        TotalFee = decimal.Parse(item.fee),
                        PerPay = decimal.Parse(item.firstPay),
                        IsUseOrder = item.isUseOrder == "1"
                    };

                    //这边写便于测试的数据
                    if ((order.MallId == 10296 || order.MallId == 10223) && order.TotalAmount == 99)
                    {
                        bill.PlanFee = 0;
                    }
                    result.PlanBillInfos.Add(bill);
                }
            }



            return result;
        }

        public override void AccountClose()
        {
            throw new NotImplementedException();
        }

        public override void AccountOpen()
        {
            throw new NotImplementedException();
        }

        public override void AccountQuery()
        {
            throw new NotImplementedException();
        }

    }
}
