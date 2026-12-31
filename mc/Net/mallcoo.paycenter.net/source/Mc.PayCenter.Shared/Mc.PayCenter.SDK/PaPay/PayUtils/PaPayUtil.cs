using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.PaPay.Models;
using Mc.PayCenter.SDK.PayUtil;
using Mc.PayCenter.Util;
using System.Text;
using System.Web;

namespace Mc.PayCenter.SDK.PaPay.PayUtils
{
    public static class PaPayUtil
    {
        static readonly string FrontPayUrl = GlobalConfigContainerUtil.Instance().PaPayUrl;
        static readonly string BackPayUrl = GlobalConfigContainerUtil.Instance().PaBackUrl;
        static readonly Log PaLog = new Log("PaPay");
        public static string UnifiedOrder(PaymentOrder order, PaPayAccount account, string token, string returnUrl = "")
        {
            //新版本接口使用开放平台
            //创建请求参数实体
            var request = PaPayDataBuilder.CreateRequest<PaPayRequest>(order, account);
            if (!string.IsNullOrEmpty(token))
                request.Token = token;
            if (!string.IsNullOrEmpty(returnUrl))
            {
                request.FrontEndUrl = returnUrl;
            }
            //生成签名
            request.Signature = PaPayDataBuilder.MakeSign(request);
            //生成支付链接并返回
            return BuildSubmitForm(request);
        }
        /// <summary>
        /// 查询订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<PaPayQueryResult> OrderQuery(PaymentOrder order, PaPayAccount account)
        {
            var request = PaPayDataBuilder.CreateRequest<PaPayQueryRequest>(order, account);
            request.Signature = PaPayDataBuilder.MakeSign(request);
            return await Post<PaPayQueryResult, PaPayQueryRequest>(request, BackPayUrl);
        }
        /// <summary>
        /// 查询退款状态
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<PaPayQueryResult> RefundQuery(RefundOrder order, PaPayAccount account)
        {
            var request = PaPayDataBuilder.CreateRequest<PaRefundQueryRequest>(order, account);
            request.Signature = PaPayDataBuilder.MakeSign(request);
            return await Post<PaPayQueryResult, PaRefundQueryRequest>(request, BackPayUrl);
        }
        /// <summary>
        /// 发起退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<PaPayRefundResult> Refund(RefundOrder order, PaPayAccount account)
        {
            var request = PaPayDataBuilder.CreateRequest<PaPayRenfundRequest>(order, account);
            request.Signature = PaPayDataBuilder.MakeSign(request);
            return await Post<PaPayRefundResult, PaPayRenfundRequest>(request, BackPayUrl);
        }

        /// <summary>
        /// 验证签名
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="paykey"></param>
        /// <returns></returns>
        public static bool ValidateSign(string notify, string paykey)
        {
            return PaPayDataBuilder.ValidateSign(notify, paykey);
        }

        public static bool ValidateOffLineSign(string notify, string payKey)
        {
            return PaPayDataBuilder.ValidateOffLineSign(notify, payKey);
        }

        public static string CallbackSuccess(PaPayAccount account)
        {
            var result = PaPayDataBuilder.CreateRequest<PaCallbackSuccess>(null, account);
            result.Signature = PaPayDataBuilder.MakeSign(result);
            return PaPayDataBuilder.ToPostData(result);
        }

        static string BuildSubmitForm(PaPayRequest request)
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

        static async Task<T> Post<T, TRequest>(TRequest request, string url)
        {
            var data = PaPayDataBuilder.ToPostData(request);
            PaLog.Info($"Papay Request:url:{url},data:{data}");
            var response = await HttpUtil.PostAsyncTLS12(data, url, "application/x-www-form-urlencoded");
            PaLog.Info($"PaPay Response:{response}");
            return PaPayDataBuilder.FromString<T>(response);
        }


    }
}
