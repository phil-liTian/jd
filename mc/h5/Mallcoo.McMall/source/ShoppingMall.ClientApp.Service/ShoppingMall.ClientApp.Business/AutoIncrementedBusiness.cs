using Mallcoo.Lib.Enum;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    public class AutoIncrementedBusiness
    {
        #region GetInstance
        private static Lazy<AutoIncrementedBusiness> _instance = new Lazy<AutoIncrementedBusiness>(() => new AutoIncrementedBusiness());

        public static AutoIncrementedBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private AutoIncrementedBusiness() { }

        AutoIncrementedRepository AutoIncrementedRep
        {
            get { return RepositoryContainer.Resolve<AutoIncrementedRepository>(); }
        }

        /// <summary>
        /// 获取订单集合流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public string GetOrderTradeNo(long mid)
        {
            var no = AutoIncrementedRep.GetSerialNumberWidthMallID("OrderTrade", "OrderTradeNo", mid);
            return string.Format("{0}_{1}{2}", "tde", FormatDateTime(DateTime.Now), no);
        }


        /// <summary>
        /// 获取订单集合流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public string GetBatchOrderTradeNo(long mid)
        {
            var no = AutoIncrementedRep.GetSerialNumberWidthMallID("OrderTrade", "OrderTradeNo", mid);
            return string.Format("{0}_{1}{2}", "bct", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 获取商户维度订单集合流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public string GetTradeRebateNo(long mid,long sid)
        {
            var no = AutoIncrementedRep.GetSerialNumberWidthShopID("TradeRebate", "TradeRebateNo", mid, sid);
            return string.Format("{0}{1}{2}", "tr", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 获取订单流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public string GetOrderNo(long mid)
        {
            var no = AutoIncrementedRep.GetSerialNumberWidthMallID("Order", "OrderNo", mid);
            return string.Format("{0}{1}{2}", "smo", FormatDateTime(DateTime.Now), no);
        }

        // <summary>
        /// 获取批量定制订单流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public string GetBCOrderNo(long mid)
        {
            var no = AutoIncrementedRep.GetSerialNumberWidthMallID("BatchCustomOrder", "BCOrderNo", mid);
            return string.Format("{0}{1}{2}", "bco", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 获取退单流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public string GetOrderRefundNo(long mid)
        {
            var no = AutoIncrementedRep.GetSerialNumberWidthMallID("OrderReturn", "RefundNo", mid);
            return string.Format("{0}{1}{2}", "rfd", FormatDateTime(DateTime.Now), no);
        }

        // <summary>
        /// 获取批量定制退单流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public string GetBCOrderRefundNo(long mid)
        {
            var no = AutoIncrementedRep.GetSerialNumberWidthMallID("BatchCustomReturnOrder", "RefundNo", mid);
            return string.Format("{0}{1}{2}", "rfd", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 获取拼团订单编号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public string GetGroupOrderNo(long mid)
        {
            var no = AutoIncrementedRep.GetSerialNumberWidthMallID("OrderGroup", "OrderGroupNo", mid);
            return string.Format("{0}_{1}{2}", "ogn", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 酒窖编号
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public string GetCellarNo(long mid)
        {
            var no = AutoIncrementedRep.GetSerialNumberWidthMallID("WineCellar", "CellarNo", mid);
            return string.Format("{0}{1}{2}", "wcn", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 酒窖续费单编号
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public string GetRenewNo(long mid)
        {
            var no = AutoIncrementedRep.GetSerialNumberWidthMallID("WineCellar", "RenewOrderNo", mid);
            return string.Format("{0}{1}{2}", "reo", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 移库单单号
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public string GetTransferNo(long mid) {
            var no = AutoIncrementedRep.GetSerialNumberWidthMallID("CustomOrderTransfer", "TransferNo", mid);
            return string.Format("{0}{1}{2}", "tfo", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 出库单单号
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public string GetDeliveryNo(long mid)
        {
            var no = AutoIncrementedRep.GetSerialNumberWidthMallID("CustomOrderDelivery", "DeliveryNo", mid);
            return string.Format("{0}{1}{2}", "cod", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 格式化日期
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        private string FormatDateTime(DateTime time)
        {
            int value = Convert.ToInt32(time.ToString("yyyyMMdd"));
            return Common.ConvertHex(value);
        }

    }
}
