using MongoDB.Repository;
using ShoppingMall.ContractModel;
using ShoppingMall.Entity;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Enum;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

            ThirdPartyOrderBuyTask task = ThirdPartyOrderBuyTaskRep.GetByOrderNo(request.RefId);
            if (task.OrderBuyTaskStatus == Enum.OrderBuyTaskStatus.Processing)
            {
                return new ResponseModel<int>() { Data = (int)TransactionStatus.UnEnsure, Message = "任务处于处理中" };
            }
            if (task.OrderBuyTaskStatus == Enum.OrderBuyTaskStatus.Completed)
            {
                #region 福禄商品在异步创建订单后，还要再异步等待充值结果，所以此处要特殊处理（异步创建第三方订单成功、且）
                if (task.ProductSource3TPP == Enum.ProductSource3TP.Fulu)
                {
                    if (order.ThirdPartyOrderStatus != Enum.ThirdPartyOrderStatus.Fulu_RechargSuccess)
                    {
                        return new ResponseModel<int>() { Data = (int)TransactionStatus.UnEnsure, Message = "福禄商品充值中" };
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

            return new ResponseModel<int>() { Data = (int)TransactionStatus.UnEnsure };
        }
    }
}
