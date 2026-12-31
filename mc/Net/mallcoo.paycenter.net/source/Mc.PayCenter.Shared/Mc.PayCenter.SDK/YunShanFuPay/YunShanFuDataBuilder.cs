using Mc.PayCenter.SDK.PayUtil;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Reflection;
using System.IO;
using Org.BouncyCastle.Pkcs;

namespace Mc.PayCenter.SDK.YunShanFuPay
{
    /// <summary>
    /// 云闪付数据处理类
    /// </summary>
    public class YunShanFuDataBuilder
    {
        /// <summary>
        /// 初始化证书
        /// </summary>
        /// <param name="certBytes"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public static YunShanFuCert InitCert(byte[] certBytes, string password)
        {
            Stream fileStream = null;
            try
            {
                fileStream = new MemoryStream(certBytes);

                Pkcs12Store store = new Pkcs12Store(fileStream, password.ToCharArray());

                string pName = null;
                foreach (string n in store.Aliases)
                {
                    if (store.IsKeyEntry(n))
                    {
                        pName = n;
                        //break;
                    }
                }
                YunShanFuCert signCert = new YunShanFuCert();
                signCert.PrivateKey = store.GetKey(pName).Key;
                X509CertificateEntry[] chain = store.GetCertificateChain(pName);
                signCert.SerialNumber = chain[0].Certificate.SerialNumber.ToString();
                return signCert;
            }
            finally
            {
                if (fileStream != null)
                    fileStream.Close();
            }
        }

        /// <summary>
        /// 验签
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="publicKey"></param>
        /// <returns></returns>
        public static bool ValidateSign(string notify, string publicKey)
        {
            string sign = "";
            var ary = notify.Split('&');
            var dic = new SortedDictionary<string, string>();
            foreach (var str in ary)
            {
                var index = str.IndexOf('=');
                if (index < 0)
                    continue;
                var key = str.Substring(0, index);
                var value = str.Substring(index + 1, str.Length - index - 1);
                //sign需要URL解码后用于后续验证
                if (key == "signature")
                {
                    sign = HttpUtility.UrlDecode(value);
                    continue;
                }
                dic.Add(key, HttpUtility.UrlDecode(value));
            }
            StringBuilder sb = new StringBuilder();
            foreach (KeyValuePair<string, string> item in dic)
            {
                sb.Append($"{item.Key}={item.Value}&");
            }
            var signStr = sb.ToString().TrimEnd('&');
            return YunShanFuSecurity.ValidateSign(sign, signStr, publicKey);
        }


        /// <summary>
        /// 将请求实体改为form表单格式字符串
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <returns></returns>
        public static string ToUrlData<T>(T t) where T : YunShanFuBaseData
        {

            var dic = TypeInfoUtil.GetParamDic(t);

            var sb = new StringBuilder();
            foreach (KeyValuePair<string, string> pair in dic)
            {
                sb.Append($"{pair.Key}={HttpUtility.UrlEncode(pair.Value)}&");
            }
            return sb.ToString().TrimEnd('&');
        }
        /// <summary>
        /// 获取参数字典
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <returns></returns>
        public static IDictionary<string, string> GetParamDic<T>(T t) where T : YunShanFuBaseData
        {
            //取请求参数类型所有需要用于请求的参数信息（无论是否需要用于签名）
            var dic = t.GetRequestDictionary();
            var result = new Dictionary<string, string>();
            foreach (KeyValuePair<string, object> pair in dic)
            {
                //字段值不能为null，会影响后续流程
                if (pair.Value == null)
                {
                    continue;
                }
                //类型为decimal且值为0时不加入
                if (pair.Value is decimal && (decimal)pair.Value == 0)
                {
                    continue;
                }
                //为时间格式且为空值时不加入
                if (pair.Value is DateTime && (DateTime)pair.Value == DateTime.MinValue)
                    continue;
                //如果是值类型或String类型，直接转为字符串后添加，否则直接用json.net序列化
                if (pair.Value is ValueType || pair.Value is string)
                    result.Add(pair.Key, pair.Value.ToString());
                else
                {
                    var jSetting = new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore };
                    result.Add(pair.Key, JsonConvert.SerializeObject(pair.Value, Formatting.Indented, jSetting));
                }
            }
            return result;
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
                    dic.Add(key, HttpUtility.UrlDecode(value));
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
    }
}
