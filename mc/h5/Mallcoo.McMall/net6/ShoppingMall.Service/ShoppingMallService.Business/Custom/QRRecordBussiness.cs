using MongoDB.Driver;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Custom;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo.Custom;
using ShoppingMall.Service.Repository.Redis;
using System;

namespace ShoppingMallService.Business.Custom
{
    /// <summary>
    /// 商品二维码记录
    /// </summary>
    public class QRRecordBussiness
    {
        #region GetInstance
        private static Lazy<QRRecordBussiness> _instance = new Lazy<QRRecordBussiness>(() => new QRRecordBussiness());

        public static QRRecordBussiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 私定二维码 生成记录
        /// </summary>
        QRRecordRepository qrRecordRep => RepositoryContainer.Resolve<QRRecordRepository>();

        /// <summary>
        /// 订单redis仓储
        /// </summary>
        ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();

        /// <summary>
        /// 私定二维码活动 item 
        /// </summary>
        QRCodeActivityItemRepository qrCodeActivityItemRep => RepositoryContainer.Resolve<QRCodeActivityItemRepository>();

        /// <summary>
        /// 发货单明细
        /// </summary>
        CellarDeliveryDetailRepository cellarDeliveryDetailRep => RepositoryContainer.Resolve<CellarDeliveryDetailRepository>();

        CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        #endregion



        /// <summary>
        /// 根据商品码获取二维码记录
        /// </summary>
        /// <param name="barCode"></param>
        /// <returns></returns>
        public QRRecord GetByCOrderSkuID(long cOrderSkuID)
        {
            return qrRecordRep.Get(x => x.COrderSkuID == cOrderSkuID);
        }

        /// <summary>
        /// 保存二维码code
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="corderID"></param>
        /// <param name="corderDetailID"></param>
        /// <param name="barCode"></param>
        /// <param name="actItem"></param>
        /// <param name="type"></param>
        /// <param name="operatorName"></param>
        /// <param name="operatorID"></param>
        /// <returns></returns>
        public ResponseModel<GetProductQRCodeDTO> SaveQRRecord(long mallId, long orderID, long orderDetailID, string barCode, QRCodeActivityItem actItem, int type, string operatorName, long operatorID)
        {
            var result = new ResponseModel<GetProductQRCodeDTO>();
            result.Data = new GetProductQRCodeDTO();
            //1s 强制锁
            bool redis_lock = rep_Redis.LockeTake(barCode, "JWJ", 1);
            if (!redis_lock)
            {
                result.Code = -1;
                result.Message = "请勿重复操作";
                return result;
            }
            long corderID = orderID;
            long corderDetailID = orderDetailID;

            if (type == 2)
            {
                var deliveryDetail = cellarDeliveryDetailRep.Get(x => x.ID == orderID);
                if (deliveryDetail == null)
                {
                    result.Code = -1;
                    result.Message = "参数错误";
                    return result;
                }
                corderID = deliveryDetail.COrderID;
                corderDetailID = deliveryDetail.COrderDetailID;
            }
            var orderSku = CustomOrderSkuBussiness.GetInstance.GetOrderSku(mallId, corderID, corderDetailID, barCode);
            if (orderSku == null)
            {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }
            var oldRecord = QRRecordBussiness.GetInstance.GetByCOrderSkuID(orderSku.ID);
            if (oldRecord != null)
            {
                result.Data.UniqueCode = oldRecord.UniqueCode;
                return result;
            }

            ////若没有可用库存数量 则直接返回
            //if (item == null) { return result; }
            var cOrder = customOrderRep.Get(x => x.ID == corderID);
            var record = new QRRecord(mallId, type, operatorName, operatorID);
            record.COrderID = orderID;
            record.COrderDetailID = orderDetailID;
            record.COrderSkuID = orderSku.ID;
            record.UID = cOrder?.UID ?? 0;
            record.ActID = actItem?.QRCodeActivityID??0;
            record.CouponCode = actItem?.CouponCode??"";
            record.CouponID = actItem?.CouponID??0;
            record.CouponName = actItem?.CouponName??"";
            record.CouponType = actItem?.CouponType??0;
            record.PutID = actItem?.PutInID??0;
            record.UniqueCode = Guid.NewGuid().ToString("n");

            qrRecordRep.Insert(record);
            result.Data.UniqueCode = record.UniqueCode;
            return result;
        }

    }
}
