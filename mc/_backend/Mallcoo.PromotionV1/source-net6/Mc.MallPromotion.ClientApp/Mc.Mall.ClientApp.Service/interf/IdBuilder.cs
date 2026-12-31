using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    internal class IdBuilder
    {
        static int _orderCounter = 0;
        static int _refundOrderCounter = 0;
        static string _orderIdFormat;
        static string _refundOrderIdFormat;
        static string _refundOrderInitiativeIdFormat;
        static string _refundTaskNoFormat;
        static int _billingOrderCounter = 0;
        static string _billingOrderIdFormat;

        static IdBuilder()
        {
            int runId = ProcessHelper.GetRunId();
            string runIdLabel = Math.Abs((runId % 100)).ToString("00");
            _orderIdFormat = "HD0{0}{1:0000}" + runIdLabel + "{2:000}";
            _refundOrderIdFormat = "HD1{0}{1:0000}" + runIdLabel + "{2:000}";
            _refundOrderInitiativeIdFormat = "HDR2{0}{1:0000}" + runIdLabel + "{2:000}";
            _refundTaskNoFormat = "TASK{0}{1:0000}" + runIdLabel + "{2:000}";
            _billingOrderIdFormat = "HDBIL{0}{1:0000}" + runIdLabel + "{2:000}";
        }

        /// <summary>
        /// 创建OrderID
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        internal static string CreateOrderId(long userId)
        {
            if (userId <1)
                return null;
            int counter = Interlocked.Increment(ref _orderCounter);
            return string.Format(_orderIdFormat, GetTimestampString(), userId % 10000, counter % 1000);
        }

        /// <summary>
        /// 创建退单ID
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        internal static string CreateRefundOrderId(long userId)
        {
            if (userId < 1)
                return null;
            int counter = Interlocked.Increment(ref _orderCounter);
            return string.Format(_refundOrderIdFormat, GetTimestampString(), userId % 10000, counter % 1000);
        }

        /// <summary>
        /// 创建主动退单ID
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        internal static string CreateInitiativeRefundOrderId(long userId)
        {
            if (userId < 1)
                return null;
            int counter = Interlocked.Increment(ref _orderCounter);
            return string.Format(_refundOrderInitiativeIdFormat, GetTimestampString(), userId % 10000, counter % 1000);
        }
        /// <summary>
        /// 时间戳
        /// </summary>
        /// <returns></returns>
        private static string GetTimestampString()
        {
            TimeSpan ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            return Convert.ToInt64(ts.TotalSeconds).ToString();
        }

        /// <summary>
        /// 日期戳
        /// </summary>
        /// <returns></returns>
        internal static long GetTimestamp()
        {
            TimeSpan ts = DateTime.Now.Date - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            return Convert.ToInt64(ts.Days);
        }

        /// <summary>
        /// 创建退单ID
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        internal static string CreateRefundTaskNo(long userId)
        {
            if (userId < 1)
                return null;
            int counter = Interlocked.Increment(ref _orderCounter);
            return string.Format(_refundTaskNoFormat, GetTimestampString(), userId % 10000, counter % 1000);
        }

        internal static string CreateBillingOrderId(long userId)
        {
            if (userId < 1)
                return null;
            int counter = Interlocked.Increment(ref _billingOrderCounter);
            return string.Format(_billingOrderIdFormat, GetTimestampString(), userId % 10000, counter % 1000);
        }
    }
}
