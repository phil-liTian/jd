using MongoDB.Driver;
using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.Repository.Mongo.Custom.ERP;
using ShoppingMall.ClientApp.Repository.Redis;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service.Custom
{
    /// <summary>
    /// 私定二维码相关
    /// </summary>
    public class QRCodeActivityService
    {
        #region GetInstance

        private static Lazy<QRCodeActivityService> _instance = new Lazy<QRCodeActivityService>(() => new QRCodeActivityService());
        public static QRCodeActivityService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private QRCodeActivityService() { }

        #endregion

        #region 仓储

        /// <summary>
        /// 私定二维码 生成记录
        /// </summary>
        QRRecordRepository qrRecordRep => RepositoryContainer.Resolve<QRRecordRepository>();

        /// <summary>
        /// 订单商品明细
        /// </summary>
        CustomOrderSkuRepository customOrderSkuRep => RepositoryContainer.Resolve<CustomOrderSkuRepository>();

        /// <summary>
        /// 定制明细
        /// </summary>
        OrderCustomizeDetailRepository orderCustomizeDetailRep => RepositoryContainer.Resolve<OrderCustomizeDetailRepository>();

        /// <summary>
        /// 订单明细
        /// </summary>
        CustomOrderDetailRepository customOrderDetailRep => RepositoryContainer.Resolve<CustomOrderDetailRepository>();

        /// <summary>
        ///寄送单
        /// </summary>
        CellarDeliveryDetailRepository cellarDeliveryDetailRep => RepositoryContainer.Resolve<CellarDeliveryDetailRepository>();

        /// <summary>
        /// 寄送配置
        /// </summary>
        CellarCustomizeDetailRepository cellarCustomizeDetailRep => RepositoryContainer.Resolve<CellarCustomizeDetailRepository>();

        /// <summary>
        /// 私定二维码活动
        /// </summary>
        QRCodeActivityRepository qRCodeActivityRep => RepositoryContainer.Resolve<QRCodeActivityRepository>();

        /// <summary>
        /// 私定二维码活动Item
        /// </summary>
        QRCodeActivityItemRepository qRCodeActivityItemRep => RepositoryContainer.Resolve<QRCodeActivityItemRepository>();

        private DrpCustomerBindTaskRepository drpCustomerBindTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<DrpCustomerBindTaskRepository>();


        #endregion

        /// <summary>
        /// 获取二维码 商品信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uniqueCode"></param>
        public ResponseModel<GetQRProductInfoModel> GetQRProductInfo(long mallID, string uniqueCode, long uid)
        {
            var result = new ResponseModel<GetQRProductInfoModel>();
            if (mallID < 1000 || string.IsNullOrWhiteSpace(uniqueCode))
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            uniqueCode = uniqueCode.Trim();
            var qrRecord = qrRecordRep.Get(x => x.MallID == mallID && x.UniqueCode == uniqueCode);
            if (qrRecord == null)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            var data = new GetQRProductInfoModel();

            if (qrRecord.ActID == 0)
            {
                GetQRRecord(qrRecord, mallID);
            }

            if (qrRecord.ActID > 0)
            {
                data.CanCollect = true;
            }

            var orderSku = customOrderSkuRep.Get(x => x.MallID == mallID && x.ID == qrRecord.COrderSkuID);
            data.BarCode = orderSku?.BarCode ?? "";
            long corderId = qrRecord.COrderID;
            long corderDetailId = qrRecord.COrderDetailID;
            long dliveryDetailID = 0;
            if (qrRecord.Type == 2)
            {
                var deliveryDetail = cellarDeliveryDetailRep.Get(x => x.ID == qrRecord.COrderID);
                corderId = deliveryDetail.COrderID;
                corderDetailId = deliveryDetail.COrderDetailID;
                dliveryDetailID = deliveryDetail.ID;
            }
            var orderDetail = customOrderDetailRep.Get(x => x.MallID == mallID && x.COrderID == corderId && x.ID == corderDetailId);
            var skus = orderDetail.PropertyValueNames.Split(',');
            data.WineBody = skus[0];
            data.WineRelish = skus[1];

            if (qrRecord.Type == 2)
            {
                data = GetDeliveryCustomize(mallID, corderId, corderDetailId, dliveryDetailID, data);
            }
            else
            {
                data = GetOrderCustomize(mallID, corderId, corderDetailId, data);
            }
            data.OverView = CustomCurveBussiness.GetInstance.GetOverViewByBarCode(orderDetail, orderSku, data.BarCode);
            result.Data = data;
            var cOrder = CustomOrderBusiness.GetInstance.GetCustomOrder(corderId);
            if (cOrder.UID != uid)
            {
                drpCustomerBindTaskRep.Insert(new Entity.Custom.YOD.TaskEntity.DrpCustomerBindTask(mallID, cOrder.UID, uid,true));
            }
            return result;
        }

        /// <summary>
        /// 获取活动
        /// </summary>
        /// <param name="qrRecord"></param>
        /// <param name="mallID"></param>
        private void GetQRRecord(Entity.Custom.QRRecord qrRecord, long mallID)
        {
            var act = qRCodeActivityRep.GetQRCodeActivity(mallID);
            if (act == null) { return; }
            var actItem = qRCodeActivityItemRep.GetQRCodeActivityItem(mallID, act.ID);
            if (actItem == null) { return; }
            qrRecord.ActID = actItem?.QRCodeActivityID ?? 0;
            qrRecord.CouponCode = actItem?.CouponCode ?? "";
            qrRecord.CouponID = actItem?.CouponID ?? 0;
            qrRecord.CouponName = actItem?.CouponName ?? "";
            qrRecord.CouponType = actItem?.CouponType ?? 0;
            qrRecord.PutID = actItem?.PutInID ?? 0;
            qrRecordRep.UpdateOne(x => x.ID == qrRecord.ID, x => x.Set(t => t.ActID, qrRecord.ActID)
            .Set(t => t.CouponCode, qrRecord.CouponCode).Set(t => t.CouponID, qrRecord.CouponID).Set(t => t.CouponName, qrRecord.CouponName)
             .Set(t => t.CouponType, qrRecord.CouponType).Set(t => t.PutID, qrRecord.PutID).Set(t => t.UpdateTime, DateTime.Now));
        }


        /// <summary>
        /// 寄送定制配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="corderId"></param>
        /// <param name="corderDetailId"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private GetQRProductInfoModel GetDeliveryCustomize(long mallID, long corderId, long corderDetailId, long dliveryDetailID, GetQRProductInfoModel data)
        {
            var customizeDetails = cellarCustomizeDetailRep.GetList(x => x.MallID == mallID && x.RID == dliveryDetailID && x.COrderID == corderId && x.COrderDetailID == corderDetailId && x.DetailType == CustomizeDetailTypeEnum.CellarDelivery);
            var wineBody = customizeDetails.FirstOrDefault(x => x.Type == Enum.Custom.CustomConfigType.WineBody);
            data.WineBodyDesc = wineBody?.Property1 ?? "";
            data.WineBodyImg = wineBody?.Photo1 ?? "";
            var wineRelish = customizeDetails.FirstOrDefault(x => x.Type == Enum.Custom.CustomConfigType.Relish);
            data.WineRelishFlavor = wineRelish?.Property1 ?? "";
            data.WineRelishDesc = wineRelish?.Property2 ?? "";
            data.WineRelisImg = wineRelish?.Photo1 ?? "";
            var Wishe = customizeDetails.FirstOrDefault(x => x.Type == Enum.Custom.CustomConfigType.Wishes);
            data.WishTitle = Wishe?.Property1 ?? "";
            data.WishContent = Wishe?.Property2 ?? "";
            data.WineLabel = customizeDetails.FirstOrDefault(x => x.Type == Enum.Custom.CustomConfigType.WineLabel)?.Property2 ?? "";
            data.ProductImg = CustomService.GetInstance.GetPrePhoto(mallID, customizeDetails.FirstOrDefault(x => x.Type == Enum.Custom.CustomConfigType.WineLabel)?.CustomConfigID ?? 0, customizeDetails.FirstOrDefault(x => x.Type == Enum.Custom.CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0, customizeDetails.FirstOrDefault(x => x.Type == Enum.Custom.CustomConfigType.WineBody)?.Property4??"").Data?.Url;
            return data;
        }

        /// <summary>
        /// 订单定制配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="corderId"></param>
        /// <param name="corderDetailId"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private GetQRProductInfoModel GetOrderCustomize(long mallID, long corderId, long corderDetailId, GetQRProductInfoModel data)
        {
            var customizeDetails = orderCustomizeDetailRep.GetList(x => x.MallID == mallID && x.COrderID == corderId && x.COrderDetailID == corderDetailId);
            var wineBody = customizeDetails.FirstOrDefault(x => x.Type == Enum.Custom.CustomConfigType.WineBody);
            data.WineBodyDesc = wineBody?.Property1 ?? "";
            data.WineBodyImg = wineBody?.Photo1 ?? "";

            var wineRelish = customizeDetails.FirstOrDefault(x => x.Type == Enum.Custom.CustomConfigType.Relish);
            data.WineRelishFlavor = wineRelish?.Property1 ?? "";
            data.WineRelishDesc = wineRelish?.Property2 ?? "";
            data.WineRelisImg = wineRelish?.Photo1 ?? "";
            var Wishe = customizeDetails.FirstOrDefault(x => x.Type == Enum.Custom.CustomConfigType.Wishes);
            data.WishTitle = Wishe?.Property1 ?? "";
            data.WishContent = Wishe?.Property2 ?? "";
            data.WineLabel = customizeDetails.FirstOrDefault(x => x.Type == Enum.Custom.CustomConfigType.WineLabel)?.Property2 ?? "";
            data.ProductImg = CustomService.GetInstance.GetPrePhoto(mallID, customizeDetails.FirstOrDefault(x => x.Type == Enum.Custom.CustomConfigType.WineLabel)?.CustomConfigID ?? 0, customizeDetails.FirstOrDefault(x => x.Type == Enum.Custom.CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0, customizeDetails.FirstOrDefault(x => x.Type == Enum.Custom.CustomConfigType.WineBody)?.Property4 ?? "").Data?.Url;
            return data;
        }


        /// <summary>
        /// 获取二维码券活动信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uniqueCode"></param>
        /// <returns></returns>
        public ResponseModel<GetQRActivityInfoModel> GetQRActivityInfo(long mallID, string uniqueCode)
        {
            var result = new ResponseModel<GetQRActivityInfoModel>();
            if (mallID < 1000 || string.IsNullOrWhiteSpace(uniqueCode))
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            uniqueCode = uniqueCode.Trim();
            var qrRecord = qrRecordRep.Get(x => x.MallID == mallID && x.UniqueCode == uniqueCode);
            if (qrRecord == null)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            if (qrRecord.RecordStatus == QRRecordStatus.Receive)
            {
                result.Code = Code.CodeEnum.QRActvityTips;
                result.Message = "来晚一步，券已被领取";
            }
            var act = qRCodeActivityRep.Get(x => x.MallID == mallID && x.ID == qrRecord.ActID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (act == null)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            if (act == null || !act.IsOnline || act.EndTime < DateTime.Now)
            {
                result.Code = Code.CodeEnum.QRActvityTips;
                result.Message = "抱歉，活动已结束";
            }
            if (act.StartTime > DateTime.Now)
            {
                result.Code = Code.CodeEnum.QRActvityTips;
                result.Message = "活动尚未开始";
            }
            var data = new GetQRActivityInfoModel();
            var item = qRCodeActivityItemRep.Get(x => x.QRCodeActivityID == act.ID);
            data.Desc = act.Desc;
            data.CouponCode = item.CouponCode;
            data.CouponID = item.CouponID;
            data.CouponName = item.CouponName;
            data.CouponType = item.CouponType;
            data.CouponTypeDesc = item.CouponTypeDesc;
            var param = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.GetRulesParam
            {
                MallID = mallID,
                PlatformRuleNo = item.CouponCode,
                pageIndex = 1,
                pageSize = 1,
                PlatformType = 1
            };
            var response = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRules(param);

            if (response.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                var info = response.Data?.GetRulesList?.FirstOrDefault() ?? new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.GetRules_Out();
                if (info.Type == Mc.CouponCenter.Enum.CardVoucherType.DiscountCoupon)
                {
                    data.CouponFaceValue = info.DiscountAmount ?? 0;
                }
                else
                {
                    data.CouponFaceValue = info.ReduceMoney ?? 0;
                }
            }
            else
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "获取券信息有误";
            }
            result.Data = data;
            return result;
        }

        /// <summary>
        /// 领取
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uniqueCode"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel UserReceive(long mallID, string uniqueCode, long uid, string openID)
        {
            var result = new ResponseModel();
            if (mallID < 1000 || string.IsNullOrWhiteSpace(uniqueCode))
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            uniqueCode = uniqueCode.Trim();
            var qrRecord = qrRecordRep.Get(x => x.MallID == mallID && x.UniqueCode == uniqueCode);
            if (qrRecord == null)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }

            if (qrRecord.RecordStatus == QRRecordStatus.Receive)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "来晚一步，券已被领取";
                return result;
            }
            try
            {
                var res = QRCodeActivityBussiness.Instance.UserReceive(uid, openID, qrRecord);
                if (res.Code != Code.CodeEnum.Success)
                {
                    result.Code = Code.CodeEnum.Error;
                    result.Message = res.Message;
                }
                return result;
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = ex.Message;
                return result;
            }
        }

        /// <summary>
        /// 获取落地页交易曲线图数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uniqueCode"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public ResponseModel<List<GetCurveDataModel>> GetCurveData(long mallID, string barCode, CurveDateType dataType = CurveDateType.OneMouth)
        {
            var result = new ResponseModel<List<GetCurveDataModel>>();
            if (mallID < 1000 || string.IsNullOrWhiteSpace(barCode))
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            //uniqueCode = uniqueCode.Trim();
            //var qrRecord = qrRecordRep.Get(x => x.MallID == mallID && x.UniqueCode == uniqueCode);
            //if (qrRecord == null)
            //{
            //    result.Code = Code.CodeEnum.ParameterError;
            //    result.Message = "参数错误";
            //    return result;
            //}
            var orderSku = customOrderSkuRep.Get(x => x.MallID == mallID && x.BarCode == barCode);
            if (orderSku == null)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            var orderDetail = customOrderDetailRep.Get(x => x.ID == orderSku.COrderDetailID);
            //var barCode = orderSku?.BarCode ?? "";
            var batch = barCode.Substring(0, barCode.Length - 4);
            batch = batch.Substring(batch.Length - 3, 3);
            result.Data = CustomCurveBussiness.GetInstance.GetCurveData(orderDetail.PropertyValueIds, batch, dataType);
            return result;
        }
    }
}
