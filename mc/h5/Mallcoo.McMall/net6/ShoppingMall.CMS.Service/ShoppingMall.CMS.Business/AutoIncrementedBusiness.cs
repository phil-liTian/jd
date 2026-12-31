using ShoppingMall.Open.Repository.Mongo;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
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
        /// 获取商户维度订单集合流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public string GetTradeRebateNo(long mid, long sid)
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

        public string GetCellarNo(long mid)
        {
            var no = AutoIncrementedRep.GetSerialNumberWidthMallID("WineCellar", "CellarNo", mid);
            return string.Format("{0}{1}{2}", "wcn", FormatDateTime(DateTime.Now), no);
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
