using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Utils
{
    public static class ObjectExtensions
    {
        public static DateTime DBNull = "1900-01-01 00:00:00".TryDateTime();

        #region TryInt

        /// <summary>
        /// 转换为Int，默认值：int.MinValue
        /// </summary>
        public static int TryInt(this object value)
        {
            return TryInt(value, int.MinValue);
        }
        /// <summary>
        /// 转换为Int
        /// </summary>
        /// <param name="value">输入的内容</param>
        /// <param name="defValue">默认值</param>
        /// <returns></returns>
        public static int TryInt(this object value, int defValue)
        {
            int temp = int.MinValue;
            return int.TryParse(value + "", out temp) ? temp : defValue;
        }
        /// <summary>
        /// 转换为Int
        /// </summary>
        /// <param name="value">输入的内容</param>
        /// <param name="defValue">默认值</param>
        /// <returns></returns>
        public static int? TryInt(this object value, int? defValue)
        {
            int temp = int.MinValue;
            return int.TryParse(value + "", out temp) ? temp : defValue;
        }

        #endregion

        #region  TryDateTime
        
        /// <summary>
        /// 转换为DateTime，默认值：DateTimeExtension.DBNull
        /// </summary>
        public static DateTime TryDateTime(this Object strText)
        {
            return TryDateTime(strText, DBNull);
        }
        /// <summary>
        /// 格式化DateTime
        /// </summary>
        /// <param name="strText">DateTime Value</param>
        /// <returns></returns>
        public static string TryDefaultDateTime(this Object strText)
        {
            if (strText == null || ((DateTime)strText).Year == DBNull.Year)
            {
                return null;
            }
            return TryDateTime(strText, DBNull).ToString();
        }
        /// <summary>
        /// 转换为DateTime
        /// </summary>
        /// <param name="strText"></param>
        /// <param name="defValue">默认值</param>
        /// <returns></returns>
        public static DateTime TryDateTime(this Object strText, DateTime defValue)
        {
            DateTime temp = DBNull;
            return DateTime.TryParse(strText + "", out temp) ? temp : defValue;
        }

        #endregion

        #region TryString

        /// <summary>
        /// 转换为String，默认值String.Empty
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string TryString(this object s)
        {
            return TryString(s, "");
        }
        /// <summary>
        /// 转换为String
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string TryString(this object s, string defvalue)
        {
            return s == null ? defvalue : s.ToString();
        }

        #endregion
        
    }
}
