using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.PayUtil;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace Mc.PayCenter.SDK.CcbPay
{
    public class CCBWxPayUtil
    {
        //建行微信小程序域名
        static readonly string CCBMinPayUrl = Util.GlobalConfigContainerUtil.Instance().CCBMinPayUrl;

        static Log _log = new Log(nameof(CCBWxPayUtil));

        /// <summary>
        /// 统一下单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="openId"></param>
        /// <returns></returns>
        public static async Task<Tuple<CCBMinPayResponse, string>> WxMinUnifiedOrder(PaymentOrder order, CCBWxPayAccount account, string openId)
        {

            var requestInfo = "";
            order.PayAccountVersion = account.Version;
            //获取请求参数
            var request = new CCBMinUnifiedRequest(order, account);

            openId = await HttpUtil.GetOpenId(openId, account.AppId, account.AppSecret);

            request.SUB_OPENID = openId;
            requestInfo = JsonConvert.SerializeObject(request);

            //校验公钥
            if (string.IsNullOrEmpty(account.PubKey) || account.PubKey.Length < 30)
            {
                throw new Entity.Exceptions.McPayException(ResponseCode.UnifiedOrderFaild, "支付参数配置异常");
            }
            //mac校验参数
            var macReqData = "";

            var baseReqDataStart = "MERCHANTID=" + request.MERCHANTID + "&POSID=" + request.POSID + "&BRANCHID=" + request.BRANCHID + "&ORDERID=" + request.ORDERID + "&PAYMENT=" + request.PAYMENT + "&CURCODE=" + request.CURCODE + "&TXCODE="
                + request.TXCODE + "&REMARK1=" + request.REMARK1 + "&REMARK2=" + request.REMARK2 + "&TYPE=" + request.InterfaceType;


            var baseReqDataEnd = "&GATEWAY=" + request.GATEWAY + "&CLIENTIP=" + request.CLIENTIP + "&REGINFO=" + request.REGINFO + "&PROINFO=" + request.PROINFO +
                "&REFERER=" + request.REFERER + "&TRADE_TYPE=" + request.TRADE_TYPE + "&SUB_APPID=" + request.SUB_APPID + "&SUB_OPENID=" + request.SUB_OPENID;


            //拼接mac校验数据
            macReqData = baseReqDataStart + "&PUB=" + account.PubKey.Substring(account.PubKey.Length - 30, 30) + baseReqDataEnd;

            //加签
            request.MAC = Md5Sign(macReqData);

            //统一下单请求地址和参数
            string url = CCBMinPayUrl + "?CCB_IBSVersion=V6&" + baseReqDataStart + baseReqDataEnd + "&MAC=" + request.MAC;

            try
            {
                //统一下单获取参数
                var unifiedOrderResult = await ExcuteAsync(url);

                var unifiedOrderEntity = JsonConvert.DeserializeObject<CCBMinUnifiedResponse>(unifiedOrderResult);
                //判断是否请求成功
                if (!unifiedOrderEntity.SUCCESS)
                {
                    throw new Entity.Exceptions.McPayException(ResponseCode.UnifiedOrderFaild, "支付参数配置异常");
                }
                //提交请求地址
                var response = await ExcuteAsync(unifiedOrderEntity.PAYURL, "", "application/x-www-form-urlencoded");
                //转换实体
                var result = JsonConvert.DeserializeObject<CCBMinPayResponse>(response);

                return new Tuple<CCBMinPayResponse, string>(result, url);
            }
            catch (Exception ex)
            {
                throw new Entity.Exceptions.McPayException(ResponseCode.UnifiedOrderFaild, "支付参数配置异常");
            }
        }

        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CCBMinQueryResponse> OrderQuery(PaymentOrder order, CCBWxPayAccount account)
        {

            //获取请求参数
            var request = new CCBMinQueryRequest();

            request.AssembleData(account, order);

            var macReqData = "MERCHANTID=" + request.MERCHANTID + "&BRANCHID=" + request.BRANCHID + "&POSID=" + request.POSID
                           + "&ORDERDATE=" + request.ORDERDATE + "&BEGORDERTIME=" + request.BEGORDERTIME + "&ENDORDERTIME=" + request.ENDORDERTIME
                           + "&ORDERID=" + request.ORDERID + "&QUPWD=" + "&TXCODE=" + request.TXCODE + "&TYPE=" + request.TYPE + "&KIND=" + request.KIND
                           + "&STATUS=" + request.STATUS + "&SEL_TYPE=" + request.SEL_TYPE + "&PAGE=" + request.PAGE + "&OPERATOR=" + request.OPERATOR + "&CHANNEL=" + request.CHANNEL;


            var reqUrlData = "MERCHANTID=" + request.MERCHANTID + "&BRANCHID=" + request.BRANCHID + "&POSID=" + request.POSID + "&ORDERDATE=" + request.ORDERDATE
                           + "&BEGORDERTIME=" + request.BEGORDERTIME + "&ENDORDERTIME=" + request.ENDORDERTIME + "&ORDERID=" + request.ORDERID + "&QUPWD=" + request.QUPWD
                           + "&TXCODE=" + request.TXCODE + "&TYPE=" + request.TYPE + "&KIND=" + request.KIND + "&STATUS=" + request.STATUS + "&SEL_TYPE=" + request.SEL_TYPE
                           + "&PAGE=" + request.PAGE + "&OPERATOR=" + request.OPERATOR + "&CHANNEL=" + request.CHANNEL;

            //加签
            request.MAC = Md5Sign(macReqData);
            //请求地址添加MAC
            string url = CCBMinPayUrl + "?" + reqUrlData + "&MAC=" + request.MAC;

            var unifiedOrderResult = await ExcuteAsync(url);

            _log.Info("建行微信小程序订单号:" + order.Id + ",查询支付结果:" + unifiedOrderResult);
            //转换实体
            var response = XmlDeserialize<CCBMinQueryResponse>(typeof(CCBMinQueryResponse), ConvertXmlToString(unifiedOrderResult));
            return response;
        }

        //Xml处理
        public static string ConvertXmlToString(string xmlString)
        {
            xmlString = xmlString.Replace("\r", "");
            xmlString = xmlString.Replace("\n", "");
            xmlString = xmlString.Replace("\t", "");
            xmlString = Regex.Replace(xmlString, @">\s+<", "><");
            xmlString = Regex.Replace(xmlString, @"\s+/>", "/>");
            xmlString = xmlString.Replace("encoding=\"utf-8\"", "encoding=\"UTF-8\"");

            return xmlString;
        }
        /// <summary>
        /// 退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="paymentOrder"></param>
        /// <returns></returns>
        public static async Task<CCBMinRefundResponse> Refund(RefundOrder order, CCBWxPayAccount account, PaymentOrder paymentOrder)
        {

            //获取请求参数
            var request = new CCBMinRefundRequest(order, account);

            string xmlRequest = "<?xml version=\"1.0\" encoding=\"GB2312\" standalone=\"yes\" ?>"
                + "<TX>"
                + "<REQUEST_SN>" + request.REQUEST_SN + "</REQUEST_SN>"
                + "<CUST_ID>" + request.CUST_ID + "</CUST_ID>"
                + "<USER_ID>" + request.USER_ID + "</USER_ID>"
                + "<PASSWORD>" + request.PASSWORD + "</PASSWORD>"
                + "<TX_CODE>" + request.TX_CODE + "</TX_CODE>"
                + "<LANGUAGE>" + request.LANGUAGE + "</LANGUAGE>"
                + "<TX_INFO >"
                + "<MONEY>" + request.MONEY + "</MONEY>"
                + " <ORDER>" + request.ORDER + "</ORDER>"
                + " <REFUND_CODE> " + request.REFUND_CODE + "</REFUND_CODE>"
                + "</TX_INFO>"
                //+ "<SIGN_INFO></SIGN_INFO>"
                //+ "<SIGNCERT></ SIGNCERT >"
                + "</TX>";
            string paramsXml = "requestXml=" + xmlRequest;
            //GB18030中文乱码处理
            var result = await HttpUtil.PostAsyncWithEncode(paramsXml, account.LocalPlatformUrl, Encoding.GetEncoding("GB18030"), "application/x-www-form-urlencoded");

            _log.Info("建行微信小程序订单号:" + order.Id + ",退款结果:" + result + ",CCBMinLocalPlatformUrl:" + account.LocalPlatformUrl);
            //实体转换
            var response = XmlDeserialize<CCBMinRefundResponse>(typeof(CCBMinRefundResponse), ConvertXmlToString(result));
            return response;
        }


        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CCBMinRefundQueryResponse> RefundQuery(RefundOrder order, CCBWxPayAccount account)
        {

            //获取请求参数
            var request = new CCBMinRefundQueryRequest();

            request.AssembleData(account, order);

            string xmlRequest = "<?xml version=\"1.0\" encoding=\"GB2312\" standalone=\"yes\" ?>"
                + "<TX>"
                + "<REQUEST_SN>" + request.REQUEST_SN + "</REQUEST_SN>"
                + "<CUST_ID>" + request.CUST_ID + "</CUST_ID>"
                + "<USER_ID>" + request.USER_ID + "</USER_ID>"
                + "<PASSWORD>" + request.PASSWORD + "</PASSWORD>"
                + "<TX_CODE>" + request.TX_CODE + "</TX_CODE>"
                + "<LANGUAGE>" + request.LANGUAGE + "</LANGUAGE>"
                + "<TX_INFO >"
                + "<KIND>" + request.KIND + "</KIND>"
                + " <ORDER>" + request.ORDER + "</ORDER>"
                    + " <NORDERBY> " + request.NORDERBY + "</NORDERBY>"
                      + "<PAGE>" + request.PAGE + "</PAGE>"
                + " <STATUS>" + request.STATUS + "</STATUS>"
                + "</TX_INFO>"
                + "</TX>";
            string paramsXml = "requestXml=" + xmlRequest;


            //GB18030中文乱码处理
            var result = await HttpUtil.PostAsyncWithEncode(paramsXml, account.LocalPlatformUrl, Encoding.GetEncoding("GB18030"), "application/x-www-form-urlencoded");
            _log.Info("建行微信小程序订单号:" + order.Id + ",退款查询结果:" + result);
            //实体转换
            var response = XmlDeserialize<CCBMinRefundQueryResponse>(typeof(CCBMinRefundQueryResponse), ConvertXmlToString(result));
            return response;

        }

        /// <summary>
        /// 执行请求
        /// </summary>
        /// <param name="url"></param>
        /// <param name="param"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public static async Task<string> ExcuteAsync(string url, string param = "", string dataType = "application/x-www-form-urlencoded")
        {
            var response = await HttpUtil.PostAsync(param, url, dataType);
            return response;
        }


        /// <summary>
        /// 加签
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        static string Md5Sign(string content)
        {
            //MD5加密
            var md5 = MD5.Create();
            var bs = md5.ComputeHash(Encoding.UTF8.GetBytes(content));
            var sb = new StringBuilder();
            foreach (byte b in bs)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }

        /// <summary>
        /// 从通知字符串中解析为响应类型
        /// </summary>
        /// <typeparam name="TRequest"></typeparam>
        /// <param name="notify"></param>
        /// <returns></returns>
        public static TRequest FromString<TRequest>(string notify)
        {
            var t = Activator.CreateInstance<TRequest>();
            //将字符串按&分割 ，并在每一项中以=分割，取出键值对
            var dir = notify.Split('&');
            var dic = new Dictionary<string, string>();
            foreach (var d in dir)
            {
                var index = d.IndexOf('=');
                if (index < 0)
                    continue;
                var key = d.Substring(0, index);
                var value = d.Substring(index + 1, d.Length - index - 1);
                if (!string.IsNullOrEmpty(value))
                    dic.Add(key, value);
            }
            //var dic= dir.Select(d => d.Split('=')).Where(keys => keys.Length == 2).ToDictionary(keys => keys[0], keys => keys[1]);
            //通过反射设置实体的属性值，并将结果对象返回
            var properties = TypeInfoUtil.GetRequestProperties(t);
            foreach (var p in properties)
            {
                var name = p.GetCustomAttributes<HttpParamAttribute>(true).FirstOrDefault()?.Name;
                if (string.IsNullOrEmpty(name))
                    continue;
                var value = "";
                if (dic.TryGetValue(name, out value))
                {
                    if (!string.IsNullOrEmpty(value))
                        p.SetValue(t, Convert.ChangeType(value, p.PropertyType));
                }
            }
            return t;
        }

        /// <summary>
        /// XML转换为实体对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="type"></param>
        /// <param name="xml"></param>
        /// <returns></returns>
        public static T XmlDeserialize<T>(Type type, string xml)
        {
            try
            {
                using (StringReader sr = new StringReader(xml))
                {
                    XmlSerializer xmldes = new XmlSerializer(type);

                    return (T)xmldes.Deserialize(sr);

                }
            }
            catch (Exception ex)
            {
                throw new Exception("将XML转换成实体对象异常", ex);
            }
        }
    }
}
