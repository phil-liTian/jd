using Mc.Mall.Code;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Service
{

    [DependencyIoc(typeof(ISettlementService))]
    public class SettlementService : ISettlementService
    {
        private readonly ISubsidyOrderRepository _subsidyOrderRep;

        private readonly ISubsidyReturnOrderRepository _subsidyReturnOrderRep;



        public SettlementService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _subsidyOrderRep = ObjectFactory.GetInstance<ISubsidyOrderRepository>(_services);
            _subsidyReturnOrderRep = ObjectFactory.GetInstance<ISubsidyReturnOrderRepository>(_services);
        }


        /// <summary>
        /// 结算中心资金使用确认
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<SettlementCheckResponse>> SettlementConfirm(SettlementCheckRequest request)
        {
            var result = new PayResponse<SettlementCheckResponse>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new SettlementCheckResponse() { SettlementTransaction = SettlementTransaction.Unkonw }
            };
            string orderId = request.RefID;
            if (request.PreType == SettlementOperateType.Use)
            {
                var subsidyOrder = await _subsidyOrderRep.GetAsync(orderId);
                //如果为null，这笔数据不管
                if (subsidyOrder != null)
                {
                    var subsidyStatus = subsidyOrder.PayChannelSubsidy.SubsidiesStatus;
                    var commitStatus = new SubsidiesStatus[] { SubsidiesStatus.SUCCESS };
                    var roolBackStatus = new SubsidiesStatus[] { SubsidiesStatus.FAIL, SubsidiesStatus.REFUND };

                    if (commitStatus.Contains(subsidyStatus))
                    {
                        result.Data.SettlementTransaction = SettlementTransaction.Commit;
                    }
                    if (roolBackStatus.Contains(subsidyStatus))
                    {
                        result.Data.SettlementTransaction = SettlementTransaction.RollBack;
                    }
                }
            }
            //退回的时候暂时不考虑回滚业务逻辑
            if (request.PreType == SettlementOperateType.UseReturn)
            {
                result.Data.SettlementTransaction = SettlementTransaction.Commit;
            }
            return result;
        }





        /// <summary>
        /// 结算中心状态校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<int> CheckStatus(SettlementCheckRequest request)
        {
            if (request.PreType == SettlementOperateType.UseReturn)
            {
                var subsidyReturnOrder = await _subsidyReturnOrderRep.GetAsync(request.RefID);
                if (subsidyReturnOrder != null && subsidyReturnOrder.SettlementUseReturnData.SubsidyReturnSettlementStatus == SubsidyReturnSettlementStatus.Success)
                {
                    return Settlement.Enum.TransactionStatus.RollBack.GetValue();
                }
            }
            else 
            {
                var subsidyOrder = await _subsidyOrderRep.GetAsync(request.RefID);
                if (subsidyOrder != null)
                {
                    if (subsidyOrder.SettlementSubsidy.SubsidyDataStatus == SubsidyDataStatus.FundRoolBack)
                    {
                        return Settlement.Enum.TransactionStatus.RollBack.GetValue();
                    }
                    else if (subsidyOrder.SettlementSubsidy.SubsidyDataStatus == SubsidyDataStatus.Complete &&
                        subsidyOrder.PayChannelSubsidy.SubsidiesStatus == SubsidiesStatus.SUCCESS)
                    {
                        return Settlement.Enum.TransactionStatus.Commit.GetValue();
                    }
                }
            }
            return Settlement.Enum.TransactionStatus.Unkonw.GetValue();
        }
    }
}
