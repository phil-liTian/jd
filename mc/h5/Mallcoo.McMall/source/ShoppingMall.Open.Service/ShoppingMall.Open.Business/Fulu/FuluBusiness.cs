using ShoppingMall.Entity.Fulu;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.Open.Business.Fulu.Request;
using ShoppingMall.Open.Business.XGCoupon;
using ShoppingMall.OpenService.Repository;
using ShoppingMall.OpenService.Repository.Fulu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Fulu
{
    /// <summary>
    /// 福禄相关
    /// </summary>
    public class FuluBusiness
    {
        #region GetInstance

        private static Lazy<FuluBusiness> _instance = new Lazy<FuluBusiness>(() => new FuluBusiness());
        public static FuluBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储

        /// <summary>
        /// 福禄商品变更通知
        /// </summary>
        private FuluProductChangeTaskRepository fuluProductChangeTaskRepo => MongoDB.Repository.RepositoryContainer.Resolve<FuluProductChangeTaskRepository>();

        /// <summary>
        /// 福禄订单结果通知
        /// </summary>
        private FuluOrderNotifyTaskRepository fuluOrderNotifyTaskRepo => MongoDB.Repository.RepositoryContainer.Resolve<FuluOrderNotifyTaskRepository>();


        #endregion

        /// <summary>
        /// 商品变更通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public string ProductNotify(FuluBaseRequest<FuluProductRequest> request)
        {
            if (request == null || request.bizContent == null)
            {
                return "parameter error";
            }
            fuluProductChangeTaskRepo.Insert(new Entity.Fulu.FuluProductChangeTask(request.appId, request.bizContent.productId, request.bizContent.changedType, request.bizContent.productSaleStatus, request.bizContent.productPrice));
            return "success";
        }

        /// <summary>
        /// 订单结果通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public string OrderNotify(FuluBaseRequest<FuluOrderRequest> request)
        {
            if (request == null || request.bizContent == null)
            {
                return "parameter error";
            }
            var entity = new FuluOrderNotifyTask();
            entity.AppID = request.appId;
            entity.ProductID = request.bizContent.productId;
            entity.ChargeFinishTime=request.bizContent.chargeFinishTime;
            entity.BuyNum = request.bizContent.buyNum;
            entity.OperatorSerialNumber = request.bizContent.operatorSerialNumber;
            entity.OrderNo = request.bizContent.orderNo;
            entity.OutOrderNo= request.bizContent.outOrderNo;
            entity.Price= request.bizContent.price;
            entity.OrderStatus = request.bizContent.orderStatus;
            entity.RechargeDescription = request.bizContent.rechargeDescription;
            fuluOrderNotifyTaskRepo.Insert(entity);
            return "success";

        }

    }
}
