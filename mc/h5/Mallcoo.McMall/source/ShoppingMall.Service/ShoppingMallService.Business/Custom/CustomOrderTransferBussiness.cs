using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.General.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo.Custom.ERP;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Request;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business.Custom
{
    /// <summary>
    /// 移库单相关
    /// </summary>
    public class CustomOrderTransferBussiness
    {
        #region GetInstance
        private static Lazy<CustomOrderTransferBussiness> _instance = new Lazy<CustomOrderTransferBussiness>(() => new CustomOrderTransferBussiness());

        public static CustomOrderTransferBussiness GetInstance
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
        CustomOrderTransferRepository customOrderTransferRep => RepositoryContainer.Resolve<CustomOrderTransferRepository>();

        /// <summary>
        /// 移库单明细
        /// </summary>
        CustomOrderTransferDetailRepository customOrderTransferDetailRep => RepositoryContainer.Resolve<CustomOrderTransferDetailRepository>();

        /// <summary>
        /// 订单商品明细
        /// </summary>
        CustomOrderSkuRepository customOrderSkuRep => RepositoryContainer.Resolve<CustomOrderSkuRepository>();

        /// <summary>
        /// erp 网格确认占有与 释放任务
        /// </summary>
        GridTaskRepository gridTaskRep => RepositoryContainer.Resolve<GridTaskRepository>();

        #endregion

        /// <summary>
        /// 更新移库单Status 状态
        /// </summary>
        /// <param name="renewOrderId"></param>
        public void UpdateStatus(RenewOrder entity) {
            var customOrderTransfer = customOrderTransferRep.Get(x => x.RenewOrderID == entity.ID) ?? new CustomOrderTransfer();
            customOrderTransferRep.UpdateOne(x => x.ID == customOrderTransfer.ID, x => x.Set(t => t.Status, Status.Normal)
             .Set(t => t.OperateID, 0).Set(t => t.Operator, "支付回调").Set(t => t.OperateTime, DateTime.Now));
            customOrderTransferDetailRep.UpdateMany(x => x.OrderTransferID == customOrderTransfer.ID, x => x.Set(t => t.Status, Status.Normal)
                .Set(t => t.UpdatorID, 0).Set(t => t.Updator, "支付回调").Set(t => t.UpdateTime, DateTime.Now));
            CustomOrderTransferService.GetInstance.ComfirmPosition(customOrderTransfer, entity.MallID,entity.UID, "支付回调");
        }

    }
}
