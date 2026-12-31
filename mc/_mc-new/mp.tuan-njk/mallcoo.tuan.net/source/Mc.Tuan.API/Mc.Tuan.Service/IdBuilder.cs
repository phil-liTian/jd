using Mc.Tuan.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Mc.Tuan.Util;

namespace Mc.Tuan.Service
{
    internal class IdBuilder
    {

        static int _orderCounter = 0;
        static int _refundOrderCounter = 0;
        static string _orderIdFormat;
        static string _refundOrderIdFormat;

        //团购分账订单
        static int _shareOrderCounter = 0;
        static string _shareOrderIdFormat;


        //团购完结分账单
        static int _finishShareOrderCounter = 0;
        static string _finishShareOrderIdFormat;
        static IdBuilder()
        {
            int runId = ProcessHelper.GetRunId();
            string runIdLabel = Math.Abs((runId % 100)).ToString("00");
            _orderIdFormat = "TG0{0}{1:0000}" + runIdLabel + "{2:000}";
            _refundOrderIdFormat = "TG1{0}{1:0000}" + runIdLabel + "{2:000}";
            _shareOrderIdFormat = "TGSO{0}{1:0000}" + runIdLabel + "{2:000}";
            _finishShareOrderIdFormat = "TGFSO{0}{1:0000}" + runIdLabel + "{2:000}";
        }

        /// <summary>
        /// 生成支付单号
        /// </summary>
        /// <remarks>
        /// Id格式
        /// {团购前缀}{支付单/退款单/...}{时间戳}{用户Id后4位}{进程运行Id后2位}{自增数3位}
        /// 示例
        /// TG01473735754122823002
        /// 团购前缀:TG
        /// 支付单:0
        /// 时间戳:1473735754   2016/9/13 11:2:34
        /// 进程运行Id后2位:23
        /// 用户Id后4位:1228
        /// 自增数3位:002
        /// </remarks>
        internal static string CreateOrderId(Order order)
        {
            if (order == null)
                return null;
            //if (!string.IsNullOrEmpty(order.ID))
            //    return order.ID;
            int counter = Interlocked.Increment(ref _orderCounter);
            order.ID = string.Format(_orderIdFormat, GetTimestampString(), order.UserId % 10000, counter % 1000);
            return order.ID;
        }

        internal static string CreateRefundOrderId(RefundOrder order)
        {
            if (order == null)
                return null;
            if (!string.IsNullOrEmpty(order.ID))
                return order.ID;
            int counter = Interlocked.Increment(ref _refundOrderCounter);
            order.ID = string.Format(_refundOrderIdFormat, GetTimestampString(), order.UserId % 10000, counter % 1000);
            return order.ID;
        }

        internal static long GetOrderLongId(string orderId)
        {
            return long.Parse(orderId.Substring(3));
        }

        private static string GetTimestampString()
        {
            TimeSpan ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            return Convert.ToInt64(ts.TotalSeconds).ToString();
        }

        /// <summary>
        /// 生成团购分账单编号
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        internal static string CreateTuanShareOrderId(long userId)
        {
            if (userId <= 0)
            {
                return null;
            }
            int counter = Interlocked.Increment(ref _shareOrderCounter);
            return string.Format(_shareOrderIdFormat, GetTimestampString(), userId % 10000, counter % 1000);
        }

        /// <summary>
        /// 生成团购完结分账单编号
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        internal static string CreateTuanFinishShareOrderId(long userId)
        {
            if (userId <= 0)
            {
                return null;
            }
            int counter = Interlocked.Increment(ref _finishShareOrderCounter);
            return string.Format(_finishShareOrderIdFormat, GetTimestampString(), userId % 10000, counter % 1000);
        }
    }
}
