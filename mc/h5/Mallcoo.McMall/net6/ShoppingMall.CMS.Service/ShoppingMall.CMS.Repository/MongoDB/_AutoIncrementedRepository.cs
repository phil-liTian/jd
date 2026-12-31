using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    public class _AutoIncrementedRepository : ShoppingMallBaseRepository_Mongo<AutoIncremented, string>
    {
        /// <summary>
        /// 格式化日期
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        private string FormatDateTime(DateTime time)
        {
            int value = Convert.ToInt32(time.ToString("yyyyMMdd"));
            return ConvertHex(value);

        }

        /// <summary>
        /// int转十六进制
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string ConvertHex(int value)
        {
            string s = value.ToString("X");
            return s;
        }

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
            var m = FindOneAndUpdate(x => x.CollectionName == collection && x.FieldName == field, u => u.Inc(x => x.IncrementID, inc));
            if (m == null)
            {
                var item = new AutoIncremented();
                item.CollectionName = collection;
                item.FieldName = field;
                item.IncrementID = def;
                Insert(item);

                return string.Format(formatStr, mallId) + def;
            }
            return string.Format(formatStr, mallId) + m.IncrementID;
        }

        /// <summary>
        /// 获取退款分账退还号 京东速配与普通退款单调用
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        public string GetRefundNo(long mid)
        {
            var no = GetSerialNumberWidthMallID("OrderReturn", "RefundNo", mid);
            return string.Format("{0}{1}{2}", "rfd", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 获取订单集合流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public string GetOrderTradeNo(long mid)
        {
            var no = GetSerialNumberWidthMallID("OrderTrade", "OrderTradeNo", mid);
            return string.Format("{0}_{1}{2}", "tde", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 获取订单流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public string GetOrderNo(long mid)
        {
            var no = GetSerialNumberWidthMallID("Order", "OrderNo", mid);
            return string.Format("{0}{1}{2}", "smo", FormatDateTime(DateTime.Now), no);
        }
    }
}
