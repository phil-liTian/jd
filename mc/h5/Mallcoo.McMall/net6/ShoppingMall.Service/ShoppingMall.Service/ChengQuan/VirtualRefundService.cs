using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Model;
using ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Request;
using ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Response;
using ShoppingMall.ContractModel.ThirdPlatform.Response;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Entity.ThirdPlatform;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Service.Repository.Mongo.Task;
using ShoppingMall.Service.Repository.Redis;
using ShoppingMallService.Business;
using ShoppingMallService.Business.MallShop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZXing.QrCode.Internal;
using static Mysqlx.Expect.Open.Types.Condition.Types;

namespace ShoppingMall.Service.ChengQuan
{
    /// <summary>
    /// 虚拟商品退单
    /// </summary>
    public class VirtualRefundService
    {
        #region GetInstance
        private static Lazy<VirtualRefundService> _lazy = new Lazy<VirtualRefundService>(() => { return new VirtualRefundService(); });
        public static VirtualRefundService GetInstance
        {
            get { return _lazy.Value; }
        }
        private VirtualRefundService() { }



        #endregion

        #region 仓储
        /// <summary>
        /// 下游分销商 与猫酷订单对应关系
        /// </summary>
        private DownstreamOrderRepository downstreamOrderRep => RepositoryContainer.Resolve<DownstreamOrderRepository>();


        /// <summary>
        /// 订单redis仓储
        /// </summary>
        private ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();


        #endregion

        private static string RefundSubmit_Lock_Prefix = "downstream_refundOrderSubimit";

        /// <summary>
        /// 申请退款接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<VirtualOrderRefundModel> OrderRefund(VirtualOrderRefundRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ThirdOrderID))
            {
                return ResponseModel<VirtualOrderRefundModel>.Fail((int)DownstreamApiCode.ParamError, "单号不能为空");
            }
            string key = $"{request.MallID}_{request.ThirdOrderID}";
            var isLock = rep_Redis.LockeTake(key, RefundSubmit_Lock_Prefix, 10);
            if (!isLock)
            {
                return ResponseModel<VirtualOrderRefundModel>.Fail((int)DownstreamApiCode.InSubmitOrder, "正在执行中，请勿重复下单");
            }
            var dowmstreamOrder = downstreamOrderRep.GetByThirdOrderID(request.MallID, request.ThirdOrderID);
            if (dowmstreamOrder == null)
            {
                rep_Redis.LockRelease(key, RefundSubmit_Lock_Prefix);
                return ResponseModel<VirtualOrderRefundModel>.Fail((int)DownstreamApiCode.ParamError, "参数错误，未查到到指定订单");
            }
            Order order = null;
            OrderDetail orderDetail = new OrderDetail();
            ReturnOrder returnOrder = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.ID == dowmstreamOrder.OrderID);
                orderDetail = work.OrderDetailRep.Get(x => x.OrderID == dowmstreamOrder.OrderID && x.OrderMode == Enum.OrderMode.Order);
                returnOrder = work.ReturnOrderRep.Get(x => x.OrderID == dowmstreamOrder.OrderID && x.Status == Mc.Mall.Enum.Status.Normal
                && x.ReturnOrderStatus != Enum.ReturnOrderStatus.Canceled && x.ReturnOrderStatus != Enum.ReturnOrderStatus.Reject);
            }
            var model = new VirtualOrderRefundModel();
            if (returnOrder != null)
            {
                model.State = 10;
                if (returnOrder.ReturnOrderStatus == Enum.ReturnOrderStatus.Reject)
                {
                    model.State = 30;
                }
                else if (returnOrder.ReturnOrderStatus == Enum.ReturnOrderStatus.Returned)
                {
                    model.State = 20;
                }
                model.ThirdOrderID = request.ThirdOrderID;
                model.RefundNo = returnOrder.RefundNo;
                rep_Redis.LockRelease(key, RefundSubmit_Lock_Prefix);
                return ResponseModel<VirtualOrderRefundModel>.Success(model);
            }
            if (order == null || order.OrderStatus != Enum.OrderStatus.Accomplished)
            {
                rep_Redis.LockRelease(key, RefundSubmit_Lock_Prefix);
                return ResponseModel<VirtualOrderRefundModel>.Fail((int)DownstreamApiCode.RefundFailForOrderStatus, "当前订单状态不可退");
            }

            if (orderDetail.Quantity - orderDetail.BackQuantity <= 0)
            {
                rep_Redis.LockRelease(key, RefundSubmit_Lock_Prefix);
                return ResponseModel<VirtualOrderRefundModel>.Fail((int)DownstreamApiCode.CanNotRefunded, "已创建退单");
            }
            if (order.ProductSource3TP != Enum.ProductSource3TP.JDJingXuan)
            {
                rep_Redis.LockRelease(key, RefundSubmit_Lock_Prefix);
                return ResponseModel<VirtualOrderRefundModel>.Fail((int)DownstreamApiCode.CanNotRefunded, "当前订单，不可退");
            }
            var mallconfig = ReturnOrderBusiness.GetInstance.GetMallConfig(order.MallID);
            //获取商户信息
            var shop = MallShopBusiness.GetInstance.GetShop(order.MallID, order.ShopID);


            var resRO = ReturnOrderBusiness.GetInstance.initReturnOrders(order, orderDetail, mallconfig, order.MallID, orderDetail.Quantity - orderDetail.BackQuantity
                , order.UID, order.UserName, shop, "开放平台接口退", "用户主动退", false, true, 1);
            if (resRO.Code != 1)
            {
                rep_Redis.LockRelease(key, RefundSubmit_Lock_Prefix);
                return ResponseModel<VirtualOrderRefundModel>.Fail((int)DownstreamApiCode.SystemError, "系统异常");
            }
            //添加异步退款任务
            returnOrder = resRO.Data.Item1;
            ReturnOrderBusiness.GetInstance.AddTPAfsOrderTask(returnOrder, order);

            model = new VirtualOrderRefundModel();
            model.State = 10;
            model.ThirdOrderID = request.ThirdOrderID;
            model.RefundNo = returnOrder.RefundNo;
            rep_Redis.LockRelease(key, RefundSubmit_Lock_Prefix);
            return ResponseModel<VirtualOrderRefundModel>.Success(model);
        }

        /// <summary>
        /// 退单查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<VirtualQueryRefundModel> QueryRefund(VirtualQueryRefundRequest request)
        {
            var dowmstreamOrder = downstreamOrderRep.GetByThirdOrderID(request.MallID, request.ThirdOrderID);
            if (dowmstreamOrder == null)
            {
                return ResponseModel<VirtualQueryRefundModel>.Fail((int)DownstreamApiCode.ParamError, "参数错误，未查到到指定订单");
            }
            ReturnOrder returnOrder = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                returnOrder = work.ReturnOrderRep.GetList(x => x.OrderID == dowmstreamOrder.OrderID && x.Status == Mc.Mall.Enum.Status.Normal).ToList().OrderByDescending(x => x.ID).FirstOrDefault();
            }
            if (returnOrder == null)
            {
                return ResponseModel<VirtualQueryRefundModel>.Fail((int)DownstreamApiCode.ParamError, "参数错误，未查到到退单信息");
            }
            var model = new VirtualQueryRefundModel();
            model.ThirdOrderID = request.ThirdOrderID;
            model.FailMsg = "";
            model.State = 10;
            model.RefundNo = returnOrder.RefundNo;
            if (returnOrder.ReturnOrderStatus == Enum.ReturnOrderStatus.Reject)
            {
                model.FailMsg = returnOrder.RejectReason;
                model.State = 30;
                return ResponseModel<VirtualQueryRefundModel>.Success(model);
            }
            if (returnOrder.ReturnOrderStatus == Enum.ReturnOrderStatus.Returned)
            {
                model.State = 20;
                return ResponseModel<VirtualQueryRefundModel>.Success(model);
            }
            return ResponseModel<VirtualQueryRefundModel>.Success(model);
        }
    }
}
