using Mc.CatCoupon.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.MP.Service.DICT
{
    /// <summary>
    /// 卡券各类型
    /// </summary>
    public static class DataDict_CardVoucher
    {
        #region 卡券类型

        /// <summary>
        /// 卡券类型
        /// </summary>
        public readonly static Dictionary<CardVoucherType, string> CardVoucherTypeDict = new Dictionary<CardVoucherType, string>()
        {
            {CardVoucherType.Vouchers, CardVoucherType.Vouchers.Description()},
            {CardVoucherType.DiscountCoupon, CardVoucherType.DiscountCoupon.Description()},
            {CardVoucherType.ExchangeVoucher, CardVoucherType.ExchangeVoucher.Description()},
            {CardVoucherType.Coupon, CardVoucherType.Coupon.Description()},
            {CardVoucherType.ParkingTicket, CardVoucherType.ParkingTicket.Description()},
            {CardVoucherType.EntranceVoucher, CardVoucherType.EntranceVoucher.Description()}
        };

        public static Dictionary<CardVoucherType, string> CardVoucherTypeDicts = new Dictionary<CardVoucherType, string>();

        #endregion

        #region 操作类型

        /// <summary>
        /// 操作类型
        /// </summary>
        public readonly static Dictionary<CatOperatorType, string> CatOperatorTypeDict = new Dictionary<CatOperatorType, string>()
        {
            {CatOperatorType.AddDelivery,CatOperatorType.AddDelivery.Description() },
            {CatOperatorType.ReduceDelivery,CatOperatorType.ReduceDelivery.Description() },
            {CatOperatorType.InitDelivery,CatOperatorType.InitDelivery.Description() },
            {CatOperatorType.AddUser,CatOperatorType.AddUser.Description() },
            {CatOperatorType.ReduceUser,CatOperatorType.ReduceUser.Description() }
        };

        #endregion

        #region 导出类型

        /// <summary>
        /// 导出类型
        /// </summary>
        public readonly static Dictionary<ExportTaskType, string> ExportTypeDict = new Dictionary<ExportTaskType, string>()
        {
            {ExportTaskType.CardVoucherInfoList, ExportTaskType.CardVoucherInfoList.Description()},
            {ExportTaskType.ThirdPartyVCode, ExportTaskType.ThirdPartyVCode.Description()},
            {ExportTaskType.VoucherChannelList, ExportTaskType.VoucherChannelList.Description()},
            {ExportTaskType.OfflineCouponList, ExportTaskType.OfflineCouponList.Description()},
            {ExportTaskType.OfflineDeliveryList, ExportTaskType.OfflineDeliveryList.Description()},
            {ExportTaskType.DeliveryPointList, ExportTaskType.DeliveryPointList.Description()},
            {ExportTaskType.CancelList, ExportTaskType.CancelList.Description()},
            {ExportTaskType.PutInChannelList, ExportTaskType.PutInChannelList.Description()}
            //{ExportTaskType.PDFList, ExportTaskType.PDFList.Description()}
        };

        #endregion

        #region 导出状态

        /// <summary>
        /// 导出状态
        /// </summary>
        public readonly static Dictionary<ExportTaskStatus, string> ExportStatusDict = new Dictionary<ExportTaskStatus, string>()
        {
            {ExportTaskStatus.Queue, ExportTaskStatus.Queue.Description()},
            {ExportTaskStatus.ExportIn, ExportTaskStatus.ExportIn.Description()},
            {ExportTaskStatus.ExportSuccess, ExportTaskStatus.ExportSuccess.Description()},
            {ExportTaskStatus.Failure, ExportTaskStatus.Failure.Description()},
            {ExportTaskStatus.Expired, ExportTaskStatus.Expired.Description()}
        };

        #endregion

        /// <summary>
        /// 发券方式
        /// </summary>
        public readonly static Dictionary<CatSendCouponType, string> CatSendCouponTypeDict = new Dictionary<CatSendCouponType, string>()
        {
            {CatSendCouponType.AppointUser,CatSendCouponType.AppointUser.Description() },
            {CatSendCouponType.QrCode,CatSendCouponType.QrCode.Description() },
            {CatSendCouponType.LongTermQRCode,CatSendCouponType.LongTermQRCode.Description() }
        };
    }
}
