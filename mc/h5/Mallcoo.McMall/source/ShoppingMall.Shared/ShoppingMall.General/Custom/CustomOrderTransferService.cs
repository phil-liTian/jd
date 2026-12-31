using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General.GeneralRepository.Custom.ERP;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.General.Custom
{
    /// <summary>
    /// 移库单
    /// </summary>
    public class CustomOrderTransferService
    {
        #region GetInstance

        private static Lazy<CustomOrderTransferService> _instance = new Lazy<CustomOrderTransferService>(() => new CustomOrderTransferService());
        public static CustomOrderTransferService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储

        /// <summary>
        /// 移库单
        /// </summary>
        OrderTransferCommonRepository customOrderTransferRep => RepositoryContainer.Resolve<OrderTransferCommonRepository>();

        /// <summary>
        /// 移库单明细
        /// </summary>
        OrderTransferDetailCommonRepository customOrderTransferDetailRep => RepositoryContainer.Resolve<OrderTransferDetailCommonRepository>();

        /// <summary>
        /// 订单商品明细
        /// </summary>
        CustomOrderSkuCommonRepository customOrderSkuRep => RepositoryContainer.Resolve<CustomOrderSkuCommonRepository>();

        /// <summary>
        ///  erp 网格确认占有与 释放任务
        /// </summary>
        GridTaskCommonRepository gridTaskCommonRep => RepositoryContainer.Resolve<GridTaskCommonRepository>();
        #endregion

        /// <summary>
        /// 回滚
        /// </summary>
        /// <param name="renewOrderId"></param>
        public void RollBack(long renewOrderId,long uid,string userName) {
            var customOrderTransfer = customOrderTransferRep.Get(x => x.RenewOrderID == renewOrderId) ?? new CustomOrderTransfer();
            customOrderTransferRep.UpdateOne(x => x.ID == customOrderTransfer.ID, x => x.Set(t => t.Status, Status.Deleted)
             .Set(t => t.OperateID, uid).Set(t => t.Operator, userName).Set(t => t.OperateTime, DateTime.Now));
            customOrderTransferDetailRep.UpdateMany(x => x.OrderTransferID == customOrderTransfer.ID, x => x.Set(t => t.Status, Status.Deleted)
                .Set(t => t.UpdatorID, uid).Set(t => t.Updator, userName).Set(t => t.UpdateTime, DateTime.Now));
            var orderTransferDetails = customOrderTransferDetailRep.GetList(x => x.OrderTransferID == customOrderTransfer.ID);
            TransferRollBack(customOrderTransfer, orderTransferDetails, uid,userName);
        }

        /// <summary>
        /// 移库单回滚
        /// </summary>
        /// <param name="data"></param>
        public void TransferRollBack(CustomOrderTransfer orderTransfer, List<CustomOrderTransferDetail> orderTransferDetail,long uid,string userName)
        {
            var orderSkuIds = orderTransferDetail.Select(x => x.CustomOrderSkuID).ToList();
            // 修改订单商品明细状态
            customOrderSkuRep.UpdateMany(x => orderSkuIds.Contains(x.ID), x => x.Set(t => t.OrderSkuStatus, CustomOrderSkuStatus.Completed));

            //  解除仓位占用
            RollBackPosition(orderTransfer, orderTransfer.MallID, uid,userName);
           
        }

        /// <summary>
        /// 解除仓位占用
        /// </summary>
        /// <param name="item2"></param>
        private void RollBackPosition(CustomOrderTransfer orderTransfer, long mallID,long uid,string userName)
        {
            //解除仓库占用名额 
            var m = new GridTask(uid, userName);
            m.Type = 2;
            m.TransferID = orderTransfer.ID;
            m.UID = uid;
            m.MallID = mallID;
            gridTaskCommonRep.Insert(m);
        }

        /// <summary>
        /// 确认仓位占用
        /// </summary>
        /// <param name="item2"></param>
        public void ComfirmPosition(CustomOrderTransfer orderTransfer, long mallID, long uid, string userName) {
            //成功后直接确认占用
           
            var m = new GridTask(uid, userName);
            m.Type = 1;
            m.TransferID = orderTransfer.ID;
            m.UID = uid;
            m.MallID = mallID;
            gridTaskCommonRep.Insert(m);
        }

    }
}
