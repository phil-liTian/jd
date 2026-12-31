using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    public class AutoIncrementedRepository : ShoppingMallBaseRepository_Mongo<AutoIncremented, string>
    {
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
            var m = this.FindOneAndUpdate(x => x.CollectionName == collection && x.FieldName == field, u => u.Inc(x => x.IncrementID, inc));
            if (m == null)
            {
                var item = new AutoIncremented();
                item.CollectionName = collection;
                item.FieldName = field;
                item.IncrementID = def;
                this.Insert(item);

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
        public string GetSerialNumberWidthShopID(string collection, string field, long mallId, long shopId, long inc = 1, long def = 10000001)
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
            var m = this.FindOneAndUpdate(x => x.CollectionName == collection && x.FieldName == field, u => u.Inc(x => x.IncrementID, inc));
            if (m == null)
            {
                var item = new AutoIncremented();
                item.CollectionName = collection;
                item.FieldName = field;
                item.IncrementID = def;
                this.Insert(item);

                return string.Format(formatStr, mallId) + string.Format(formatStrShopID, shopId) + def;
            }
            return string.Format(formatStr, mallId) + string.Format(formatStrShopID, shopId) + m.IncrementID;
        }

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
        /// 业务补差回退订单号
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        public string GetSubsibyReturnNo(long mid, long sid)
        {
            var no = GetSerialNumberWidthShopID("OrderReturn", "SubsibyReturnNo", mid, sid);

            return string.Format("{0}{1}{2}", "srn", FormatDateTime(DateTime.Now), no);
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

        // <summary>
        /// 获取批量定制退单流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public string GetBCOrderRefundNo(long mid)
        {
            var no = GetSerialNumberWidthMallID("BatchCustomReturnOrder", "RefundNo", mid);
            return string.Format("{0}{1}{2}", "rfd", FormatDateTime(DateTime.Now), no);
        }

    }
}
