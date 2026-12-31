using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.JdNoSecPay.JdNoSecRequest;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using System.Text;

namespace Mc.PayCenter.SDK.JdNoSecPay
{
    public class JdNoSecPayUtil
    {
        //签名类型
        static readonly string SING_TYPE = "SHA-256";

        //京东免密域名
        static readonly string JdNoSecPayDomainUrl = GlobalConfigContainerUtil.Instance().JdNoSecPayDomainUrl;

        static Log _log = new Log(nameof(JdNoSecPayUtil));

        #region 京东无感停车
        /// <summary>
        /// 
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="carNumber"></param>
        /// <param name="chargingTime"></param>
        /// <param name="parkingName"></param>
        /// <returns></returns>
        public static async Task<Tuple<JdNoSecPayResult, string>> NosecPay(PaymentOrder order, JdNoSecPayAccount account, string carNumber, int chargingTime, string parkingName,string jdNoSecAgrNo,string parkPlace)
        {
            string url = JdNoSecPayDomainUrl + "interc/agreementPayV";

            JdNoSecRequestModel<JdNoSecPayParams> request = new JdNoSecRequestModel<JdNoSecPayParams>();
            request.AssembleData(account, order);
            //风控信息
            var riskInfo = new RiskInfo
            {
                ParkDuration = chargingTime.ToString(),
                ParkPlace = parkPlace
            };
            request.ReqData.RiskInfo = JsonConvert.SerializeObject(riskInfo);

            //京东代扣协议号
            request.ReqData.AgreementNo = jdNoSecAgrNo;
            //加密后数据
            string encryptData = JdNoSecDataBuilder.EncryptDataRSA(account, request);
            request.EncData = encryptData;
            //签名数据
            string sign = JdNoSecSignUtil.MakeSign(SING_TYPE, account.PayKey, request);
            //签名赋值
            request.Sign = sign;
            string json = JdNoSecDataBuilder.ToUrlData(sign, request);
            return new Tuple<JdNoSecPayResult, string>(await JdNoSecPayClient.ExcuteAsync<JdNoSecPayResult>(json, url, account.PayKey), json);
        }

        /// <summary>
        /// 免密支付订单查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account">
        /// <returns></returns>
        public static async Task<Tuple<JdNoSecPayQueryResult, string>> NoSecTradeQuery(PaymentOrder order, JdNoSecPayAccount account)
        {

            string url = JdNoSecPayDomainUrl + "interc/tradeQueryV";

            JdNoSecRequestModel<JdNoSecOrderQueryData> request = new JdNoSecRequestModel<JdNoSecOrderQueryData>();
            request.AssembleData(account, order);
            //加密后数据
            string encryptData = JdNoSecDataBuilder.EncryptDataRSA(account, request);
            request.EncData = encryptData;
            //签名数据
            string sign = JdNoSecSignUtil.MakeSign(SING_TYPE, account.PayKey, request);
            //签名赋值
            request.Sign = sign;
            string json = JdNoSecDataBuilder.ToUrlData(sign, request);
            return new Tuple<JdNoSecPayQueryResult, string>(await JdNoSecPayClient.ExcuteAsync<JdNoSecPayQueryResult>(json, url, account.PayKey), json);
        }

        /// <summary>
        /// 免密退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JdNoSecRefundQueryResult> NoSecRefundQuery(RefundOrder order, JdNoSecPayAccount account)
        {

            string url = JdNoSecPayDomainUrl + "interc/tradeQueryV";
            JdNoSecRequestModel<JdNoSecRefundOrderQueryData> request = new JdNoSecRequestModel<JdNoSecRefundOrderQueryData>();
            request.AssembleData(account, order);
            //加密后数据
            string encryptData = JdNoSecDataBuilder.EncryptDataRSA(account, request);
            request.EncData = encryptData;
            //签名数据
            string sign = JdNoSecSignUtil.MakeSign(SING_TYPE, account.PayKey, request);
            //签名赋值
            request.Sign = sign;
            string json = JdNoSecDataBuilder.ToUrlData(sign, request);
            return await JdNoSecPayClient.ExcuteAsync<JdNoSecRefundQueryResult>(json, url, account.PayKey);
        }


        /// <summary>
        /// 免密退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="paymentOrder"></param>
        /// <returns></returns>
        public static async Task<JdNoSecRefundResult> NoSecRefund(RefundOrder order, JdNoSecPayAccount account, PaymentOrder paymentOrder)
        {
            string url = JdNoSecPayDomainUrl + "interB/agreementPayService/refundMe";

            var logSb = new StringBuilder();
            logSb.AppendLine($"京东无感停车退款支付单号：{order.Id},订单号：{order.OrderNo}");
            JdNoSecRequestModel<JdNoSecRefundData> request = new JdNoSecRequestModel<JdNoSecRefundData>();
            request.AssembleData(account, order);
            //加密后数据
            string encryptData = JdNoSecDataBuilder.EncryptDataRSA(account, request);
            request.EncData = encryptData;
            //签名数据
            string sign = JdNoSecSignUtil.MakeSign(SING_TYPE, account.PayKey, request);
            //签名赋值
            request.Sign = sign;
            string json = JdNoSecDataBuilder.ToUrlData(sign, request);
            return await JdNoSecPayClient.ExcuteAsync<JdNoSecRefundResult>(json, url, account.PayKey);
        }

        #endregion



        public static bool VerifySign(string notify,  string payKey)
        {
            var result = JsonConvert.DeserializeObject<JdNoSecTradeResult>(notify);
            return JdNoSecSignUtil.Verify(result.Sign, result.SignType, payKey, result);
        }
    }
}
