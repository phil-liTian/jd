using Mc.DiscountCore.Repository;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.Service.Repository;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    public class IncrementedService
    {
        #region GetInstance
        private static Lazy<IncrementedService> _instance = new Lazy<IncrementedService>(() => new IncrementedService());

        public static IncrementedService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private IncrementedService() { }

        AutoIncrementedRepo AutoIncrementedRep
        {
            get { return RepositoryContainer.Resolve<AutoIncrementedRepo>(); }
        }

        /// <summary>
        /// 获取订单集合流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="payType"></param>
        /// <returns></returns>
        public async Task<string> GetOrderTradeNo(long mid, PayType payType)
        {
            var no = await AutoIncrementedRep.GetSerialNumberWidthMallID("OrderTrade", "OrderTradeNo", mid);
            return string.Format("{0}{1}_{2}{3}", "tde_park", (int)payType, FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 获取订单流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<string> GetOrderNo(long mid)
        {
            var no = await AutoIncrementedRep.GetSerialNumberWidthMallID("Order", "OrderNo", mid);
            return string.Format("{0}{1}{2}", "pko", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 获取退款订单集合流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="payType"></param>
        /// <returns></returns>
        public async Task<string> GetRefundOrderTradeNo(long mid, PayType payType)
        {
            var no = await AutoIncrementedRep.GetSerialNumberWidthMallID("RefundOrderTrade", "OrderTradeNo", mid);
            return string.Format("{0}{1}_{2}{3}", "tde_park_refund", (int)payType, FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 获取退款订单流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<string> GetRefundOrderNo(long mid)
        {
            var no = await AutoIncrementedRep.GetSerialNumberWidthMallID("RefundOrder", "OrderNo", mid);
            return string.Format("{0}{1}{2}", "pko_refund", FormatDateTime(DateTime.Now), no);
        }
        public async Task<string> GetInvoiceBusiNo(long mid)
        {
            var no = await AutoIncrementedRep.GetSerialNumberWidthMallID("InvoiceCenter", "BusiNo", mid);
            return string.Format("{0}{1}{2}", "parkic_", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 获取订单流水号
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public async Task<string> GetBusiNoByPorsche(long mid)
        {
            var no = await AutoIncrementedRep.GetSerialNumberWidthMallID("PorscheOrder", "OrderNo", mid);
            return string.Format("{0}{1}{2}", "porsche_", FormatDateTime(DateTime.Now), no);
        }

        // <summary>
        /// 获取资金增减订单号流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<string> GetTradeNo(long mid)
        {
            var no = await AutoIncrementedRep.GetSerialNumberWidthMallID("ShopReduction", "FundInOutNo", mid);
            return string.Format("{0}{1}{2}", "TCJM", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 格式化日期
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        private string FormatDateTime(DateTime time)
        {
            int value = Convert.ToInt32(time.ToString("yyyyMMdd"));
            return value.ToString("X");
        }

        /// <summary>
        /// 获取车辆流水号
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public async Task<string> GetGlobalSerialNumber(long mid)
        {
            var no = await AutoIncrementedRep.GetSerialNumberWidthMallID("EnterInfo", "GlobalSerialNumber", mid);
            return string.Format("{0}{1}{2}", "GSN", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 获取订单集合流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="payType"></param>
        /// <returns></returns>
        public async Task<string> GetOutOrderTradeNo(long mid)
        {
            var no = await AutoIncrementedRep.GetSerialNumberWidthMallID("OutOrderTrade", "OrderTradeNo", mid);
            return string.Format("{0}{1}_{2}", "tde_yd", FormatDateTime(DateTime.Now), no);
        }
    }
}
