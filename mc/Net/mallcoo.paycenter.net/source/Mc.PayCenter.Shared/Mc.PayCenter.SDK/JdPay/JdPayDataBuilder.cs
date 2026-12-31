using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.JdPay.Models;
using Mc.PayCenter.SDK.PayUtil;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;

namespace Mc.PayCenter.SDK.JdPay
{
    public static class JdPayDataBuilder
    {
        static Log _log=new Log("JdPayDataBuilder");
        public static TRequest CreateRequest<TRequest>(object order, JdPayAccount account) where TRequest : JdPayBase, new()
        {
            var result = new TRequest();
            result.InitRequest(order, account);
            return result;
        }

        public static string MakeSignXml<TRequest>(TRequest request, JdPayAccount account) where TRequest : JdPayBase
        {
            var querydic = TypeInfoUtil.GetRequestSortedDictionary(request);
            String reqXmlStr = XMLUtil.encryptReqXml(account.CertificateString, account.DesPayKey, querydic);
            return reqXmlStr;
        }
        public static string MakeSign<TRequest>(TRequest request, JdPayAccount account) where TRequest : JdPayBase
        {
            var dic = TypeInfoUtil.GetSignDictionary(request);
            var keys = dic.Keys.ToArray();
            Array.Sort(keys, (a, b) => string.Compare(a, b, StringComparison.Ordinal));
            StringBuilder signSb = new StringBuilder();
            foreach (var k in keys)
            {
                if (dic[k] == null)
                {
                    continue;
                }
                if (dic[k] is decimal && (decimal)dic[k] == 0)
                {
                    continue;
                }
                if (dic[k] is DateTime && (DateTime)dic[k] == DateTime.MinValue)
                    continue;
                if (dic[k] is ValueType || dic[k] is string)
                {
                    //if (dic[k].ToString().IsChinaString())
                    //    signSb.Append($"{k}={HttpUtility.HtmlEncode(dic[k].ToString())}&");
                    //else
                        signSb.Append($"{k}={dic[k] }&");
                }
                else
                    signSb.Append($"{k}={JsonConvert.SerializeObject(dic[k])}&");
            }
            var signString = signSb.ToString().TrimEnd('&');
            _log.Info($"京东支付签名原串：{signString}");
            var result = SignWithRSAPriKey(signString, account.CertificateString);
            return result;
        }

        public static TResponse GetQueryResultXml<TResponse>(string resultJsonData, JdPayAccount account)
        {
            var result = XMLUtil.decryptResXml<TResponse>(JdPayConfig.RsaPubKey, account.DesPayKey, resultJsonData);
            return result;
        }

        public static String SignWithRSAPriKey(string sourceSignString, string rsaPriKey)
        {
            //摘要
            String sha256SourceSignString = SHAUtil.encryptSHA256(sourceSignString);
            System.Diagnostics.Debug.WriteLine("sha256摘要:" + sha256SourceSignString);
            byte[] newsks = RSACoder.encryptByPrivateKey(sha256SourceSignString, rsaPriKey);
            return Convert.ToBase64String(newsks, Base64FormattingOptions.InsertLineBreaks);
        }

        /// <summary>
        /// 对字段Des加密
        /// </summary>
        /// <typeparam name="TRequest"></typeparam>
        /// <param name="request"></param>
        /// <param name="account"></param>
        public static void DesRequestField<TRequest>(TRequest request, JdPayAccount account) where TRequest : JdPayBase
        {
            byte[] desKey = Convert.FromBase64String(account.DesPayKey);
            var properties = TypeInfoUtil.GetRequestProperties(request);
            foreach (var item in properties)
            {
                var attr = item.GetCustomAttributes<HttpParamAttribute>(true).FirstOrDefault();
                if (attr == null || attr.Name == "version" || attr.Name == "sign" || attr.Name == "merchant") continue;
                var o = item.GetValue(request);
                if (o == null)
                    continue;
                var value = Des3.Des3EncryptECB(desKey, o.ToString());
                item.SetValue(request, value, null);
            }
        }

        public static TRequest FromXml<TRequest>(string notify, JdPayAccount account)
        {
            var publicKey = JdPayConfig.RsaPubKey;
            var desKey = account.DesPayKey;
            var result = XMLUtil.decryptResXml<TRequest>(publicKey, desKey, notify);
            return result;
        }

        public static T DecryptResXml<T>(string rsaPubKey, string strDesKey, string xmlResp)
        {
            Type type = typeof(T);
            JdPayResponse jdPayRes = Deserialize<JdPayResponse>(typeof(JdPayResponse), xmlResp);
            object entity = type.Assembly.CreateInstance(type.FullName);

            String encryptStr = jdPayRes.encrypt;
            if (!"".Equals(encryptStr))
            {
                byte[] key = Convert.FromBase64String(strDesKey);
                String base64EncryptStr = Encoding.UTF8.GetString(Convert.FromBase64String(encryptStr));
                String reqBody = Des3.Des3DecryptECB(key, base64EncryptStr);
                System.Diagnostics.Debug.WriteLine("请求返回encrypt Des解密后:" + reqBody);

                XmlDocument reqBodyDoc = new XmlDocument();
                reqBodyDoc.LoadXml(reqBody);

                String inputSign = getValue(reqBodyDoc, "sign");
                String billsInfoList = getValue(reqBodyDoc, "billsInfoList");
                System.Diagnostics.Debug.WriteLine("billsInfoList:" + billsInfoList);

                System.Diagnostics.Debug.WriteLine("请求返回sign:" + inputSign);
                XmlNode jdpayRoot = reqBodyDoc.SelectSingleNode("jdpay");
                XmlNode signNode = jdpayRoot.SelectSingleNode("sign");
                jdpayRoot.RemoveChild(signNode);

                //XmlNodeList nodelist = jdpayRoot.ChildNodes;

                String reqBodyStr = ConvertXmlToString(reqBodyDoc);
                String xmlh = xmlResp.Substring(0, xmlResp.IndexOf("<jdpay>"));
                if (xmlh != null && !"".Equals(xmlh))
                {
                    reqBodyStr = reqBodyStr.Replace("<?xml version=\"1.0\" encoding=\"UTF-8\"?>", xmlh);
                }

                System.Diagnostics.Debug.WriteLine("本地摘要原串:" + reqBodyStr);
                String sha256SourceSignString = SHAUtil.encryptSHA256(reqBodyStr);
                System.Diagnostics.Debug.WriteLine("本地摘要:" + sha256SourceSignString);
                byte[] decryptByte = RSACoder.decryptByPublicKey(inputSign, rsaPubKey);
                String decryptStr = Des3.bytesToString(decryptByte);
                System.Diagnostics.Debug.WriteLine("解密后摘要:" + decryptStr);
                if (sha256SourceSignString.Equals(decryptStr))
                {
                    System.Diagnostics.Debug.WriteLine("验签通过");
                    entity = Deserialize<T>(type, reqBody);
                }
                else
                {

                    System.Diagnostics.Debug.WriteLine("验签失败");
                    throw new Exception("验签失败");
                }

            }
            setProperValue(entity, "version", jdPayRes.version);
            setProperValue(entity, "merchant", jdPayRes.merchant);
            setProperValue(entity, "result", jdPayRes.result);

            return (T)entity;
        }

        /// <summary>  
        /// 将XmlDocument转化为string  
        /// </summary>  
        /// <param name="xmlDoc"></param>  
        /// <returns></returns>  
        public static string ConvertXmlToString(XmlDocument xmlDoc)
        {
            MemoryStream stream = new MemoryStream();
            XmlTextWriter writer = new XmlTextWriter(stream, System.Text.Encoding.UTF8);
            writer.Formatting = System.Xml.Formatting.Indented;
            xmlDoc.Save(writer);
            StreamReader sr = new StreamReader(stream, System.Text.Encoding.UTF8);
            stream.Position = 0;
            string xmlString = sr.ReadToEnd();
            sr.Close();
            stream.Close();
            xmlString = xmlString.Replace("\r", "");
            xmlString = xmlString.Replace("\n", "");
            xmlString = xmlString.Replace("\t", "");
            xmlString = Regex.Replace(xmlString, @">\s+<", "><");
            xmlString = Regex.Replace(xmlString, @"\s+/>", "/>");
            xmlString = xmlString.Replace("encoding=\"utf-8\"", "encoding=\"UTF-8\"");
            return xmlString;
        }

        private static String getValue(XmlDocument doc, String name)
        {
            XmlNodeList nodeList = doc.GetElementsByTagName(name);
            if (nodeList != null && nodeList.Count > 0)
            {
                return nodeList[0].InnerText;
            }
            return "";
        }

        private static void setProperValue(object entity, String field, Object value)
        {
            Type t = entity.GetType();
            PropertyInfo[] props = t.GetProperties();
            foreach (PropertyInfo prop in props)
            {
                if (field.Equals(prop.Name))
                {
                    prop.SetValue(entity, value);
                }
            }
        }

        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="type">类型</param>
        /// <param name="xml">XML字符串</param>
        /// <returns></returns>
        public static T Deserialize<T>(Type type, string xml)
        {
            //JsonConvert.DeserializeObjectAsync
            try
            {
                using (StringReader sr = new StringReader(xml))
                {
                    XmlSerializer xmldes = new XmlSerializer(type);
                    //List<BillsInfo> list2 = (T)xmldes.Deserialize(typeof(List<BillsInfo>), xml) as List<BillsInfo>;
                    return (T)xmldes.Deserialize(sr);
                    // var serializer = new XmlSerializer(typeof(Products));
                    //var items = (Products)serializer.Deserialize(reader);
                    //if (items != null)
                    //{
                    //products = items.Items;
                    //}
                }
            }
            catch (Exception e)
            {
                System.Diagnostics.Debug.WriteLine("ERROR " + e.StackTrace);
                System.Diagnostics.Debug.WriteLine("ERROR " + e.Message);
                return default(T);
            }
        }

    }
}
