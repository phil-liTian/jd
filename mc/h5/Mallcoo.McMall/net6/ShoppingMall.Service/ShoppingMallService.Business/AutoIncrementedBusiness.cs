using OpenMongoRep= ShoppingMall.Open.Repository.Mongo;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenEntity= ShoppingMall.OpenEntity;
using System.Security.Cryptography;

namespace ShoppingMallService.Business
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

        OpenMongoRep.AutoIncrementedRepository AutoIncrementedRep_Open
        {
            get { return RepositoryContainer.Resolve<OpenMongoRep.AutoIncrementedRepository>(); }
        }

        AutoIncrementedRepository AutoIncrementedRep
        {
            get { return RepositoryContainer.Resolve<AutoIncrementedRepository>(); }
        }


        #region Open Mongo
        /// <summary>
        /// 获取退款分账退还号
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        public string GetTRReturnNo(long mid, long sid)
        {
            var no = GetSerialNumberWidthShopID("TradeRebateReturn", "TRReturnNo", mid, sid);
            return string.Format("{0}{1}{2}", "trr", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 获取退款分账退还号
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        public string GetJDSendPostFeeRefundNo(long mid)
        {
            var no = GetSerialNumberWidthMallID("OrderReturn", "RefundNo", mid);
            return string.Format("{0}{1}{2}", "rfd", FormatDateTime(DateTime.Now), no);
        }

        #endregion

        #region ShoppingMall Mongo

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

        #endregion
        /// <summary>
        /// 获取到自增的值
        /// </summary>
        /// <param name="collection"></param>
        /// <param name="field"></param>
        /// <param name="value">增加值</param>
        /// <param name="def">起始值</param>
        /// <returns></returns>
        public string GetSerialNumberWidthMallID(string collection, string field, long mallId, long inc = 1, long def = 10000001)
        {
            string formatStr = "{0:D4}";
            if (mallId.ToString().Length > 4)
            {
                formatStr = "{0:D5}";
            }
            var m = AutoIncrementedRep_Open.FindOneAndUpdate(x => x.CollectionName == collection && x.FieldName == field, u => u.Inc(x => x.IncrementID, inc));
            if (m == null)
            {
                var item = new OpenEntity.AutoIncremented();
                item.CollectionName = collection;
                item.FieldName = field;
                item.IncrementID = def;
                AutoIncrementedRep_Open.Insert(item);

                return string.Format(formatStr, mallId) + def;
            }
            return string.Format(formatStr, mallId) + m.IncrementID;
        }

        /// <summary>
        /// 获取到自增的值
        /// </summary>
        /// <param name="collection"></param>
        /// <param name="field"></param>
        /// <param name="value">增加值</param>
        /// <param name="def">起始值</param>
        /// <returns></returns>
        private string GetSerialNumberWidthShopID(string collection, string field, long mallId, long shopId, long inc = 1, long def = 10000001)
        {
            string formatStr = "{0:D4}";
            string formatStrShopID = "{0:D6}";
            if (mallId.ToString().Length > 4)
            {
                formatStr = "{0:D5}";
            }
            if (shopId.ToString().Length > 6)
            {
                formatStrShopID = "{0:D7}";
            }
            var m = AutoIncrementedRep_Open.FindOneAndUpdate(x => x.CollectionName == collection && x.FieldName == field, u => u.Inc(x => x.IncrementID, inc));
            if (m == null)
            {
                var item = new OpenEntity.AutoIncremented();
                item.CollectionName = collection;
                item.FieldName = field;
                item.IncrementID = def;
                AutoIncrementedRep_Open.Insert(item);

                return string.Format(formatStr, mallId) + string.Format(formatStrShopID, shopId) + def;
            }
            return string.Format(formatStr, mallId) + string.Format(formatStrShopID, shopId) + m.IncrementID;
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

        /// <summary>
        /// 酒窖单编号
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public string GetCellarNo(long mid)
        {
            var no = AutoIncrementedRep.GetSerialNumberWidthMallID("WineCellar", "CellarNo", mid);
            return string.Format("{0}{1}{2}", "wcn", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 生成交易单号
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public string GetOrderTradeNo(long mid)
        {
            var no = AutoIncrementedRep.GetSerialNumberWidthMallID("OrderTrade", "OrderTradeNo", mid);
            return string.Format("{0}_{1}{2}", "tde", FormatDateTime(DateTime.Now), no);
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
    }
}
