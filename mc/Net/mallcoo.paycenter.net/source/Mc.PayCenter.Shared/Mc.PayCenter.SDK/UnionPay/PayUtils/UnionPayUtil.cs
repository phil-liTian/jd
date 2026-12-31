using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.PayUtil;
using Mc.PayCenter.SDK.UnionPay.Models;

namespace Mc.PayCenter.SDK.UnionPay.PayUtils
{
    public class UnionPayUtil
    {
        static UnionPayDataBuilder _builder = new UnionPayDataBuilder();
        /// <summary>
        /// 预下单，生成自动提交的表单
        /// </summary>
        /// <param name="order">订单数据</param>
        /// <param name="account">支付账户</param>
        /// <param name="returnUrl">支付完成或取消时跳转链接</param>
        /// <returns></returns>
        public static string UnifiedOrder(PaymentOrder order, UnionPayAccount account, string returnUrl = "")
        {
            //新版本接口使用开放平台
            //创建请求参数实体
            try
            {
                var request = _builder.CreateRequest<UnPayRequest>(order, account);
                if (!string.IsNullOrEmpty(returnUrl))
                {
                    request.FrontUrl = returnUrl;
                }

                //生成签名
                request.Sign = _builder.MakeSign(request);
                return BuildSubmitForm(request);
            }
            catch (Exception)
            {
                throw new McPayException(ResponseCode.PrivateKeyError);
            }
            //生成支付链接并返回

        }
        /// <summary>
        /// 查询订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<UnPayQueryResult> OrderQuery(PaymentOrder order, UnionPayAccount account)
        {
            var request = _builder.CreateRequest<UnPayQueryRequest>(order, account);
            request.Sign = _builder.MakeSign(request);
            return await Post<UnPayQueryResult, UnPayQueryRequest>(request, UnPayConfig.QueryUrl);
        }
        /// <summary>
        /// 查询退款状态
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<UnRefundQueryResult> RefundQuery(RefundOrder order, UnionPayAccount account)
        {
            var request = _builder.CreateRequest<UnRefundQueryRequest>(order, account);
            request.Sign = _builder.MakeSign(request);
            return await Post<UnRefundQueryResult, UnRefundQueryRequest>(request, UnPayConfig.QueryUrl);
        }
        /// <summary>
        /// 发起退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<UnRefundResult> Refund(RefundOrder order, UnionPayAccount account)
        {
            var request = _builder.CreateRequest<UnRefundRequest>(order, account);
            request.Sign = _builder.MakeSign(request);
            return await Post<UnRefundResult, UnRefundRequest>(request, UnPayConfig.BackPayUrl);
        }

        /// <summary>
        /// 验证签名
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="publicKey"></param>
        /// <returns></returns>
        public static bool ValidateSign(string notify, string publicKey)
        {
            return _builder.ValidateSign(notify, publicKey);
        }

        static string BuildSubmitForm(UnPayRequest request)
        {
            StringBuilder html = new StringBuilder();
            html.AppendLine("<html>");
            html.AppendLine("<head>");
            html.AppendFormat("<meta http-equiv=\"Content-Type\" content=\"text/html; charset={0}\" />", UnPayConfig.Encoding);
            html.AppendLine("</head>");
            html.AppendLine("<body onload=\"OnLoadSubmit();\">");
            html.AppendFormat("<form id=\"pay_form\" action=\"{0}\" method=\"post\">", UnPayConfig.PayUrl);
            var reqData = TypeInfoUtil.GetRequestDictionary(request);
            foreach (KeyValuePair<string, object> kvp in reqData)
            {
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
            var data = _builder.ToPostData(request);

            var response = await HttpUtil.PostAsync(data, url, "application/x-www-form-urlencoded");
            return _builder.FromString<T>(response);
        }
    }
}
