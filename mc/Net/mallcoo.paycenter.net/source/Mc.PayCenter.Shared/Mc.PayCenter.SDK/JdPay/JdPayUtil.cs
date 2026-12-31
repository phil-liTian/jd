using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.JdPay.Models;
using Mc.PayCenter.SDK.PayUtil;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using System.Text;
using System.Web;

namespace Mc.PayCenter.SDK.JdPay
{
    public static class JdPayUtil
    {
        static readonly string FrontPayUrl = Util.GlobalConfigContainerUtil.Instance().JdPayUrl;
        static readonly string RefundUrl = Util.GlobalConfigContainerUtil.Instance().JdRefundUrl;
        static readonly string QueryUrl = Util.GlobalConfigContainerUtil.Instance().JdQueryUrl;
        static readonly string RefundQueryUrl = Util.GlobalConfigContainerUtil.Instance().JdRefundQueryUrl;

        static readonly Log jdLog = new Log("JdPayUtil");

        public static string UnifiedOrder(PaymentOrder order, JdPayAccount account, int chargingTime = 0, string parkPlace = "")
        {
            //创建请求参数实体
            var request = JdPayDataBuilder.CreateRequest<JdPayRequest>(order, account);

            //添加风控信息
            if (!string.IsNullOrEmpty(parkPlace) || chargingTime > 0)
            {
                //风控信息
                var riskInfo = new JdRiskInfo
                {
                    ParkDuration = chargingTime.ToString(),
                    ParkPlace = parkPlace
                };
                request.RiskInfo = JsonConvert.SerializeObject(riskInfo);

            }
            jdLog.Info("jdpay UnifiedOrder request:" + JsonConvert.SerializeObject(request));
            //生成签名
            request.Sign = JdPayDataBuilder.MakeSign(request, account);
            //加密字段
            JdPayDataBuilder.DesRequestField(request, account);
            //生成支付链接并返回
            jdLog.Info("jdpay UnifiedOrder request include singn:" + JsonConvert.SerializeObject(request));
            return BuildSubmitForm(request);
        }

        /// <summary>
        /// 查询订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JdPayNotify> OrderQuery(PaymentOrder order, JdPayAccount account)
        {
            var request = JdPayDataBuilder.CreateRequest<JdPayQueryRequest>(order, account);
            jdLog.Info("jdpay OrderQuery request:" + JsonConvert.SerializeObject(request));
            var reqXmlStr = JdPayDataBuilder.MakeSignXml(request, account);
            jdLog.Info("jdpay OrderQuery request sign:" + reqXmlStr);
            var resultJsonData = await HttpPostUtil.postRest(QueryUrl, reqXmlStr);
            System.Diagnostics.Debug.WriteLine("http返回:" + resultJsonData);
            jdLog.Info("jdpay OrderQuery response:" + resultJsonData);
            var result = JdPayDataBuilder.GetQueryResultXml<JdPayNotify>(resultJsonData, account);
            jdLog.Info("jdpay OrderQuery response result:" + JsonConvert.SerializeObject(result));
            return result;
        }

        /// <summary>
        /// 查询退款状态
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JdPayRefundNotify> RefundQuery(RefundOrder order, JdPayAccount account)
        {
            var request = JdPayDataBuilder.CreateRequest<JdPayRenfundQueryRequest>(order, account);
            jdLog.Info("jdpay Refund  Query request:" + JsonConvert.SerializeObject(request));
            var reqXmlStr = JdPayDataBuilder.MakeSignXml(request, account);
            jdLog.Info("jdpay Refund  Query request sign:" + reqXmlStr);
            var resultJsonData = await HttpPostUtil.postRest(RefundQueryUrl, reqXmlStr);
            System.Diagnostics.Debug.WriteLine("http返回:" + resultJsonData);
            jdLog.Info("jdpay Refund  Query response:" + resultJsonData);
            var result = JdPayDataBuilder.GetQueryResultXml<JdPayRefundNotify>(resultJsonData, account);
            jdLog.Info("jdpay Refund  Query response  result:" + JsonConvert.SerializeObject(result));
            return result;
        }

        /// <summary>
        /// 发起退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<RefundResponse> Refund(RefundOrder order, JdPayAccount account)
        {
            var request = JdPayDataBuilder.CreateRequest<JdPayRenfundRequest>(order, account);
            jdLog.Info("jdpay Refund request:" + JsonConvert.SerializeObject(request));
            var reqXmlStr = JdPayDataBuilder.MakeSignXml(request, account);
            jdLog.Info("jdpay Refund request sign:" + reqXmlStr);
            var resultJsonData = await HttpPostUtil.postRest(RefundUrl, reqXmlStr);
            System.Diagnostics.Debug.WriteLine("http返回:" + resultJsonData);
            jdLog.Info("jdpay Refund response:" + resultJsonData);
            var result = JdPayDataBuilder.GetQueryResultXml<RefundResponse>(resultJsonData, account);
            jdLog.Info("jdpay Refund response result:" + JsonConvert.SerializeObject(result));
            return result;
        }

        static string BuildSubmitForm(JdPayRequest request)
        {
            StringBuilder html = new StringBuilder();
            html.AppendLine("<html>");
            html.AppendLine("<head>");
            html.AppendFormat("<meta http-equiv=\"Content-Type\" content=\"text/html; charset={0}\" />", "UTF-8");
            html.AppendLine("</head>");
            html.AppendLine("<body onload=\"OnLoadSubmit();\">");
            html.AppendFormat("<form id=\"pay_form\" action=\"{0}\" method=\"post\">", FrontPayUrl);
            var reqData = TypeInfoUtil.GetRequestDictionary(request);
            foreach (KeyValuePair<string, object> kvp in reqData)
            {
                //if (kvp.Value.ToString().IsChinaString())
                //    html.AppendFormat("<input type=\"hidden\" name=\"{0}\" id=\"{0}\" value=\"{1}\" />", kvp.Key, HttpUtility.HtmlEncode(kvp.Value.ToString()));
                //else
                if (kvp.Key.ToLower() == "merreserved")
                    html.AppendFormat("<input type=\"hidden\" name=\"{0}\" id=\"{0}\" value=\"{1}\" />", kvp.Key, HttpUtility.HtmlEncode(kvp.Value.ToString()));
                else
                    html.AppendFormat("<input type=\"hidden\" name=\"{0}\" id=\"{0}\" value=\"{1}\" />", kvp.Key, kvp.Value);
            }
            html.AppendLine("</form>");
            html.AppendLine("<script type=\"text/javascript\">");
            html.AppendLine("<!--");
            html.AppendLine("function OnLoadSubmit()");
            html.AppendLine("{");
            html.AppendLine("document.getElementById(\"pay_form\").submit();");
            html.AppendLine("}");
            html.AppendLine("//-->");
            html.AppendLine("</script>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");
            string result = html.ToString();
            return result;
        }

    }
}
