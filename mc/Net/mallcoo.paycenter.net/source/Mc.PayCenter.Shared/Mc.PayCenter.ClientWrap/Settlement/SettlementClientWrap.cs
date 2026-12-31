using Mc.PayCenter.Data;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using Mc.Settlement.Service.ContractModel;
using Raven.Rpc.HttpProtocol;

namespace Mc.PayCenter.ClientWrap
{
    /// <summary>
    /// 封装结算中心相关客户端方法
    /// </summary>
    [DependencyIoc(typeof(ISettlementClientWrap))]
    public class SettlementClientWrap : ISettlementClientWrap
    {
        static SettlementClientWrap()
        {
            string systemId = GlobalConfigContainerUtil.Instance().Tracing.SystemID;
            string systemname = GlobalConfigContainerUtil.Instance().Tracing.SystemName;
            string environmentType = GlobalConfigContainerUtil.Instance().Tracing.Environment;

            //结算中心client
            string settlementServiceDomain = GlobalConfigContainerUtil.Instance().SettlementServiceDomain;
            var settlementService = new RpcHttpClient(settlementServiceDomain);
            Mc.Settlement.Service.Client.APIClient.Init(settlementService);
        }

        /// <summary>
        /// 占用金额，本接口如果失败将丢弃
        /// 这笔使用可能会被退回,如果后续发现补差失败，未来将进行退回
        /// 业务一级id：支付中心订单号
        /// 业务二级id：支付中心补差单号
        /// 业务订单号：支付中心自行生成的订单号，建议用支付中心补差单号（重入判断字段）,
        /// </summary>
        /// <returns></returns>
        public async Task<ClientWrapResponse> Pre(SubsidyOrderTask task)
        {
            ClientWrapResponse result = new ClientWrapResponse();
            PreUseRequest request = new PreUseRequest()
            {
                Amount = task.Amount,
                Creator = task.Creator,
                CreatorID = task.CreatorId,
                MallID = task.MallId,
                CashPlatformID = (int)task.SubsidyPlatform,
                CashBusinessID = (int)task.SubsidyBusiness,
                RefID = task.ID,
                OneBusRefID = task.PayOrderId,
                TwoBusRefID = task.ID,
                PreType = Settlement.Enum.PreType.Use,
                OptionTime = DateTime.Now,
                OneBusRefNO = string.Empty,
                TwoBusRefNO = string.Empty,
                ISPNO = task.SPMchNo
            };
            var preResponse = await Mc.Settlement.Service.Client.APIClient.GetInstance.PreAsync(request);
            result.Code = preResponse.Code;
            result.Message = preResponse.Message;
            return result;
        }

        /// <summary>
        /// 二次确认占用情况，支持确认和回滚
        /// </summary>
        /// <returns></returns>
        public async Task Ensure(SubsidyOrder order, bool commit)
        {
            EnsureUseRequest request = new EnsureUseRequest()
            {
                CashBusinessID = (int)order.SettlementSubsidy.SubsidyBusiness,
                CashPlatformID = (int)order.SettlementSubsidy.SubsidyPlatform,
                MallID = order.MallId,
                RefID = order.ID,
                PreType = Settlement.Enum.PreType.Use,
                TransactionStatus = commit ? Settlement.Enum.TransactionStatus.Commit : Settlement.Enum.TransactionStatus.RollBack
            };
            await Mc.Settlement.Service.Client.APIClient.GetInstance.EnsureAsync(request);
        }

        /// <summary>
        /// 补差订单进行退回
        /// 业务一级id：退款所属订单的支付中心订单号
        /// 业务二级id：退款所属订单支付中心补差单号
        /// 业务订单号：退款所属退款单的补差回退订单号
        /// 业务一级订单号：支付中心退款订单号
        /// 业务二级订单号：支付中心所属于这笔退款的补差回退订单号 
        /// </summary>
        /// <returns></returns>
        public async Task<ClientWrapResponse> UseReturn(SubsidyReturnOrder order)
        {
            ClientWrapResponse result = new ClientWrapResponse();
            PreUseRequest request = new PreUseRequest()
            {
                Amount = order.ReturnAmount,
                Creator = order.Creator,
                CreatorID = order.CreatorId,
                MallID = order.MallId,
                CashPlatformID = (int)order.SettlementUseReturnData.SubsidyPlatform,
                CashBusinessID = (int)order.SettlementUseReturnData.SubsidyBusiness,
                RefID = order.ID,
                OneBusRefID = order.PayOrderId,
                TwoBusRefID = order.SubsidyOrderId,
                OptionTime = DateTime.Now,
                OneBusRefNO = order.RefundOrderId,
                TwoBusRefNO = order.ID,
                PreType = Settlement.Enum.PreType.UseReturn,
                ISPNO = order.SPMchNo
            };
            var preResponse = await Mc.Settlement.Service.Client.APIClient.GetInstance.PreAsync(request);
            result.Code = preResponse.Code;
            result.Message = preResponse.Message;
            return result;
        }


    }
}
