using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace Mc.Coupon.Weixin.Util
{
    public class IdBuilder
    {
        static int _orderCounter = 0;
        static string _orderIdFormat;
        static int _ruleCounter = 0;
        static string _ruleIdFormat;

        static IdBuilder()
        {
            int runId = ProcessHelper.GetRunId();
            string runIdLabel = Math.Abs((runId % 100)).ToString("00");
            _orderIdFormat = "PY0{0}{1:0000}" + runIdLabel + "{2:000}";
            _ruleIdFormat = "WXYCZ{0}{1}{2:0000}";
        }

        /// <summary>
        /// 创建OrderID
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public static string CreateOrderId(string ruleNo)
        {
            if (string.IsNullOrWhiteSpace(ruleNo))
                return null;
            int counter = Interlocked.Increment(ref _orderCounter);
            return string.Format(_orderIdFormat, GetTimestampString(), ruleNo, counter % 1000);
        }

        /// <summary>
        /// 创建券规则编号
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public static string CreateRuleId(string ruleNo)
        {
            if (string.IsNullOrWhiteSpace(ruleNo))
                return null;
            int counter = Interlocked.Increment(ref _ruleCounter);
            return string.Format(_ruleIdFormat, ruleNo, DateTime.Now.ToString("yyyyMMdd"), counter % 1000);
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
        /// 时间戳
        /// </summary>
        /// <returns></returns>
        private static string GetTimestampString(DateTime datetime)
        {
            TimeSpan ts = datetime.ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            return Convert.ToInt64(ts.TotalSeconds).ToString();
        }
        /// <summary>
        /// 生成微信券核销明细唯一性ID
        /// </summary>
        /// <param name="couponId">券ID</param>
        /// <param name="transactionId">支付单号</param>
        /// <param name="couponAmount">优惠金额</param>
        /// <param name="transactionType">交易类型（1支付 2退款）</param>
        /// <param name="transactionTime">交易时间</param>
        /// <returns></returns>
        public static string CreateCouponUseRefID(string couponId, string transactionId,long couponAmount,int transactionType,DateTime transactionTime)
        {
            var txt = couponId + transactionId + couponAmount + transactionType + GetTimestampString(transactionTime);
            using (MD5 mi = MD5.Create())
            {
                byte[] buffer = Encoding.Default.GetBytes(txt);
                //开始加密
                byte[] newBuffer = mi.ComputeHash(buffer);
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < newBuffer.Length; i++)
                {
                    sb.Append(newBuffer[i].ToString("x2"));
                }
                return sb.ToString().ToUpper();
            }
        }

    }
}
