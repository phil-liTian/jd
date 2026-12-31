using ShoppingMall.ContractModel;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.ThirdParty.Service.Impl.Settlement;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Enum;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Request;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Response;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Service;

namespace ShoppingMall.Service.Settlement
{
    /// <summary>
    /// 清结算中心 service
    /// </summary>
    public class SettlementService
    {
        #region GetInstance
        private static Lazy<SettlementService> _lazy = new Lazy<SettlementService>(() => { return new SettlementService(); });
        public static SettlementService GetInstance
        {
            get { return _lazy.Value; }
        }
        private SettlementService() { }
        #endregion


        #region Init

        /// <summary>
        /// 第三方订单处理任务表 仓储
        /// </summary>
        private ThirdPartyOrderBuyTaskRepository ThirdPartyOrderBuyTaskRep => RepositoryContainer.Resolve<ThirdPartyOrderBuyTaskRepository>();
        #endregion

        /// <summary>
        /// 反查
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<int> Check(SettlementCheckRequest request)
        {
            //订单
            if (request.RefId.StartsWith("smo"))
            {
                return CheckOrder(request);
            }
            //退单
            if (request.RefId.StartsWith("rfd"))
            {
                return CheckAfsOrder(request);
            }

            return new ResponseModel<int>() { Data = (int)TransactionStatus.UnEnsure, Message = "单号不对" };
        }

        /// <summary>
        /// 订单检查
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private ResponseModel<int> CheckOrder(SettlementCheckRequest request)
        {
            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.GetByNo(request.RefId);
            }
            if (order == null)
            {
                return new ResponseModel<int>() { Data = (int)TransactionStatus.UnEnsure, Message = "未找到对应订单" };
            }
            if (order.OrderStatus == Enum.OrderStatus.SystemClose || order.OrderStatus == Enum.OrderStatus.AuditClose)
            {
                return new ResponseModel<int>() { Data = (int)TransactionStatus.RollBack, Message = "虚拟商品充值取消" };
            }

            ThirdPartyOrderBuyTask task = ThirdPartyOrderBuyTaskRep.GetByOrderNo(order.ID);
            if (task.OrderBuyTaskStatus == Enum.OrderBuyTaskStatus.Processing)
            {
                return new ResponseModel<int>() { Data = (int)TransactionStatus.UnEnsure, Message = "任务处于处理中" };
            }
            if (task.OrderBuyTaskStatus == Enum.OrderBuyTaskStatus.Completed)
            {
                #region 福禄/橙券商品在异步创建订单后，还要再异步等待充值结果，所以此处要特殊处理（异步创建第三方订单成功、且）
                if (task.ProductSource3TPP == Enum.ProductSource3TP.Fulu || task.ProductSource3TPP == Enum.ProductSource3TP.ChengQuan || task.ProductSource3TPP == Enum.ProductSource3TP.JDJingXuan)
                {
                    if (order.ThirdPartyOrderStatus != Enum.ThirdPartyOrderStatus.Fulu_RechargSuccess)
                    {
                        if (order.ProductSource3TP == Enum.ProductSource3TP.ChengQuan && order.ThirdPartyOrderStatus == Enum.ThirdPartyOrderStatus.Fulu_RechargFail)
                        {
                            return new ResponseModel<int>() { Data = (int)TransactionStatus.RollBack, Message = "虚拟商品充值失败" };
                        }
                        if (order.ProductSource3TP == Enum.ProductSource3TP.JDJingXuan && (order.OrderStatus == Enum.OrderStatus.SystemClose || order.OrderStatus == Enum.OrderStatus.AuditClose))
                        {
                            return new ResponseModel<int>() { Data = (int)TransactionStatus.RollBack, Message = "虚拟商品充值失败" };
                        }
                        return new ResponseModel<int>() { Data = (int)TransactionStatus.UnEnsure, Message = "虚拟商品充值中" };
                    }
                }
                #endregion

                return new ResponseModel<int>() { Data = (int)TransactionStatus.Ensure };
            }
            return new ResponseModel<int>() { Data = (int)TransactionStatus.UnEnsure };
        }

        /// <summary>
        /// 退单检查
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private ResponseModel<int> CheckAfsOrder(SettlementCheckRequest request)
        {
            ReturnOrder returnOrder = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                returnOrder = work.ReturnOrderRep.GetByNo(request.RefId);
            }
            if (returnOrder == null)
            {
                return new ResponseModel<int>() { Data = (int)TransactionStatus.UnEnsure, Message = "未找到对应退单" };
            }

            if (returnOrder.ReturnOrderStatus == Enum.ReturnOrderStatus.Returned)
            {
                return new ResponseModel<int>() { Data = (int)TransactionStatus.Ensure };
            }
            if (returnOrder.ReturnOrderStatus == Enum.ReturnOrderStatus.Reject)
            {
                return new ResponseModel<int>() { Data = (int)TransactionStatus.RollBack };
            }

            return new ResponseModel<int>() { Data = (int)TransactionStatus.UnEnsure };
        }



        /// <summary>
        /// 调用清结算中心资金预占用接口
        /// </summary>
        /// <param name="order"></param>
        /// <param name="sumAmount"></param>
        /// <returns></returns>
        public async Task<ThirdParty.Service.Impl.ResponseModel<MallSettlementPreResponse>> CallSettlementPre(long mallId, string orderNo, decimal sumAmount, string appKey, int cashBusinessID, long operatorId, string @operator)
        {
            MallSettlementPreRequest preRequest = new MallSettlementPreRequest()
            {
                MallID = mallId,
                CashPlatformID = SettlementConfig.CashPlatformID,
                CashBusinessID = cashBusinessID,
                Ispno = appKey,
                RefID = orderNo,
                PreType = PreType.Use,
                Amount = sumAmount * 100,
                OptionTime = DateTime.Now,
                CreatorID = operatorId,
                Creator = @operator
            };
            ThirdParty.Service.Impl.ResponseModel<MallSettlementPreResponse> preResponse = await MallSettlementPreService.GetInstance.Execute(preRequest, mallId, orderNo);
            return preResponse;
        }
    }
}
