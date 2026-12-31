using Mc.Park.Entity;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Mc.Park.ThirdParty.Util
{
    public static class CommonHelper
    {
        /// <summary>
        /// 获取指定位数的随机字符串
        /// </summary>
        /// <param name="count"></param>
        /// <returns></returns>
        public static string getString(int count)
        {
            int number;
            string checkCode = String.Empty;     //存放随机码的字符串 

            System.Random random = new Random();

            for (int i = 0; i < count; i++) //产生4位校验码 
            {
                number = random.Next();
                number = number % 36;
                if (number < 10)
                {
                    number += 48;    //数字0-9编码在48-57 
                }
                else
                {
                    number += 55;    //字母A-Z编码在65-90 
                }

                checkCode += ((char)number).ToString();
            }
            return checkCode;
        }


        ///// <summary>
        /////格式化输出十六进制字符串
        ///// </summary>
        ///// <param name="InBytes"></param>
        ///// <returns></returns>
        public static string ByteToString(byte[] InBytes)
        {
            string StringOut = string.Empty;
            foreach (byte InByte in InBytes)
            {
                string msg = String.Format("{0:X2} ", InByte).Trim();
                StringOut = StringOut + msg;
            }
            return StringOut;
        }


        /// <summary>
        /// 字符串转16进制字节数组
        /// </summary>
        /// <param name="hexString"></param>
        /// <returns></returns>
        public static byte[] StringToHexByte(string hexString)
        {
            hexString = hexString.Replace(" ", "");
            if ((hexString.Length % 2) != 0)
                hexString += " ";
            byte[] returnBytes = new byte[hexString.Length / 2];
            for (int i = 0; i < returnBytes.Length; i++)
                returnBytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
            return returnBytes;
        }

        /// <summary>
        /// 字符串转为字典
        /// </summary>
        /// <param name="responseStr"></param>
        /// <returns></returns>
        public static Dictionary<string, string> GetDictionary(this string resStr)
        {
            //以“&”字符切割字符串
            string[] strSplitText = resStr.Split('&');
            //把切割后的字符串数组变成变量与数值组合的字典数组
            Dictionary<string, string> dicText = new Dictionary<string, string>();
            for (int i = 0; i < strSplitText.Length; i++)
            {
                //获得第一个=字符的位置
                int nPos = strSplitText[i].IndexOf('=');
                //获得字符串长度
                int nLen = strSplitText[i].Length;
                //获得变量名
                string strKey = strSplitText[i].Substring(0, nPos);
                //获得数值
                string strValue = strSplitText[i].Substring(nPos + 1, nLen - nPos - 1);
                //放入字典类数组中
                dicText.Add(strKey, strValue);
            }
            return dicText;
        }

        ///// <summary>
        ///// 短信通知
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <param name="phoneList"></param>
        ///// <param name="msg"></param>
        //public static void SmsNotify(long mallID, List<string> phoneList, string msg)
        //{
        //    if (phoneList == null) phoneList = new List<string>();
        //    //phoneList.Add("15821753692");  // 小明手机号
        //    //phoneList.Add("18521594616");  // 老方手机号
        //    SmsHelper.SmsOutSideHelper.SingleSend(new SmsHelper.Entity.Sms()
        //    {
        //        MallID = 1,
        //        Message = msg,
        //        Mobile = string.Join(",", phoneList),
        //        SmsSendType = SmsHelper.SmsSendType.Content
        //    });
        //}

        /// <summary>
        /// 获取联系人
        /// </summary>
        /// <param name="phoneList"></param>
        /// <returns></returns>
        public static string GetNotifyPersons(List<string> phoneList, bool isAddDev = true)
        {
            if (phoneList == null) phoneList = new List<string>();
            if (isAddDev)
            {
                //phoneList.Add("15821753692");  // 小明手机号
                //phoneList.Add("18521594616");  // 老方手机号
            }

            return string.Join(",", phoneList);
        }

        /// <summary>
        ///  Url编码
        /// </summary>
        /// <param name="strSrc"></param>
        /// <param name="encoding"></param>
        /// <param name="bToUpper"></param>
        /// <returns></returns>
        public static string UrlEncode(string strSrc, System.Text.Encoding encoding, bool bToUpper = false)
        {
            System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
            for (int i = 0; i < strSrc.Length; i++)
            {
                string t = strSrc[i].ToString();
                string k = System.Web.HttpUtility.UrlEncode(t, encoding);
                if (t == k)
                {
                    stringBuilder.Append(t);
                }
                else
                {
                    if (bToUpper)
                        stringBuilder.Append(k.ToUpper());
                    else
                        stringBuilder.Append(k);
                }
            }
            if (bToUpper)
                return stringBuilder.ToString().Replace("+", "%2B");
            else
                return stringBuilder.ToString();
        }

        public static string GetXmlString(this string content, string path)
        {
            try
            {
                var resultPath = "";
                if (path.Contains("{0}"))
                {
                    var p = path.Replace("{0}", ".*?");
                    var regex = new Regex(p);
                    var match = regex.Match(content);
                    var t = match.Value.Substring(match.Value.IndexOf(">") + 1);
                    resultPath = t.Substring(0, t.IndexOf("<"));
                }
                else
                {
                    var tag = "<" + path + ">";
                    var tag1 = "</" + path + ">";
                    var regex = new Regex(tag + ".*?" + tag1);
                    var match = regex.Match(content);
                    resultPath = match.Value.Replace(tag, "").Replace(tag1, "");
                    if (string.IsNullOrWhiteSpace(resultPath))
                    {
                        regex = new Regex(tag + @"[\w\W]*" + tag1);
                        match = regex.Match(content);
                        resultPath = match.Value.Replace(tag, "").Replace(tag1, "");
                    }
                }
                return resultPath;
            }
            catch (Exception)
            {
                return "";
            }
        }

        /// <summary>
        /// 获取XML中的指定节点内的文本内容（无视所有子节点标签）
        /// </summary>
        /// <param name="xmlText"></param>
        /// <param name="elementName"></param>
        /// <param name="ignoreNamespace">是否删掉xml文档里所有无用的xmlns属性(方便解析元素名称)，默认不删除</param>
        /// <returns></returns>
        public static string GetXmlElementText(this string xmlText, string elementName, bool ignoreNamespace = false)
        {
            try
            {
                if (ignoreNamespace)
                {
                    //删掉所有的xmlns、xsi属性,但包含soap头的除外
                    string filter = @"xmlns(:(?!soap)\w+)?=""([^""]+)""|xsi(:\w+)?=""([^""]+)""";
                    xmlText = Regex.Replace(xmlText, filter, "");
                }
                XDocument xDoc = XDocument.Parse(xmlText);
                var element = xDoc.Descendants(elementName).FirstOrDefault();
                if (element != null)
                {
                    return element.Value;
                }
            }
            catch { }
            return string.Empty;
        }

        #region 将一个对象序列化为XML字符串
        /// <summary>
        /// 将一个对象序列化为XML字符串
        /// </summary>
        /// <param name="o">要序列化的对象</param>
        /// <param name="encoding">编码方式</param>
        /// <returns>序列化产生的XML字符串</returns>
        public static string XmlSerialize(object o, Encoding encoding)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                XmlSerializeInternal(stream, o, encoding);

                stream.Position = 0;
                using (StreamReader reader = new StreamReader(stream, encoding))
                {
                    return reader.ReadToEnd();
                }
            }
        }

        private static void XmlSerializeInternal(Stream stream, object o, Encoding encoding)
        {
            if (o == null)
                throw new ArgumentNullException("o");
            if (encoding == null)
                throw new ArgumentNullException("encoding");

            XmlSerializer serializer = new XmlSerializer(o.GetType());

            XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
            //Add an empty namespace and empty value
            ns.Add("", "");

            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Indent = true;
            settings.NewLineChars = "\r\n";
            settings.Encoding = encoding;
            settings.IndentChars = "    ";

            using (XmlWriter writer = XmlWriter.Create(stream, settings))
            {
                serializer.Serialize(writer, o, ns);
                writer.Close();
            }
        }
        #endregion

        /// <summary>  
        /// 根据GUID获取16位的唯一字符串  
        /// </summary>  
        /// <param name=\"guid\"></param>  
        /// <returns></returns>  
        public static string GuidTo16String()
        {
            long i = 1;
            foreach (byte b in Guid.NewGuid().ToByteArray())
                i *= ((int)b + 1);
            return string.Format("{0:x}", i - DateTime.Now.Ticks);
        }


        //UNICODE字符转为中文  
        public static string TransCoding(string code)
        {
            string outStr = "";
            if (!string.IsNullOrEmpty(code))
            {
                string[] strlist = code.Replace("//", "").Split('u');
                try
                {
                    for (int i = 1; i < strlist.Length; i++)
                    {
                        //将unicode字符转为10进制整数，然后转为char中文字符  
                        outStr += (char)int.Parse(strlist[i], System.Globalization.NumberStyles.HexNumber);
                    }
                }
                catch (FormatException ex)
                {
                    outStr = ex.Message;
                }
            }
            return outStr;
        }

        #region  小票号格式化
        /// <summary>
        /// 小票号
        /// </summary>
        /// <param name="ticket">小票号</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static string SubinFormatTicket(string ticket)
        {
            string newTicket = string.Empty;
            if (string.IsNullOrEmpty(ticket) || !(ticket.Length == 10 || (ticket.Length == 14 && ticket.Contains("."))))
            {
                return ticket;
            }
            if (ticket.Contains("."))
            {
                newTicket = ticket;
            }
            else
            {
                newTicket = string.Format("{0}.0{1}.0{2}", ticket.Substring(0, 4), ticket.Substring(4, 3), ticket.Substring(7));
            }

            return newTicket;
        }
        #endregion


        #region GZip压缩
        /// <summary>
        /// GZip压缩
        /// </summary>
        /// <param name="rawData"></param>
        /// <returns></returns>
        public static byte[] Compress(byte[] rawData)
        {
            MemoryStream ms = new MemoryStream();
            System.IO.Compression.GZipStream compressedzipStream = new System.IO.Compression.GZipStream(ms, System.IO.Compression.CompressionMode.Compress, true);
            compressedzipStream.Write(rawData, 0, rawData.Length);
            compressedzipStream.Close();
            return ms.ToArray();
        }
        #endregion

        /// <summary>
        /// 单位转换
        /// </summary>
        /// <param name="amount"></param>
        /// <param name="operators"></param>
        /// <returns></returns>
        public static double ConvertUnit(this double amount, char operators = '*')
        {
            return operators == '*' ? amount * 100 : amount / 100;
        }

        /// <summary>
        /// 单位转换
        /// </summary>
        /// <param name="amount"></param>
        /// <param name="operators"></param>
        /// <returns></returns>
        public static double ConvertUnit(this decimal amount, char operators = '=')
        {
            if (operators == '*')
            {
                return (double)Math.Round((decimal)(amount * 100), 2, MidpointRounding.AwayFromZero);
            }
            if (operators == '/')
            {
                return (double)Math.Round((decimal)(amount / 100), 2, MidpointRounding.AwayFromZero);
            }
            return (double)Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// 单位转换
        /// </summary>
        /// <param name="amount"></param>
        /// <param name="operators"></param>
        /// <returns></returns>
        public static int ConvertUnit(this int time, char operators = '*')
        {
            return operators == '*' ? time * 60 : time / 60;
        }

        /// <summary>
        /// json格式串 格式转换
        /// </summary>
        /// <param name="jsondata"></param>
        /// <param name="v"></param>
        /// <returns></returns>
        public static string FormatJsonData(this string jsondata, params string[] v)
        {
            return string.Format("{" + jsondata + "}", v);
        }

        public static HttpReturn Request(this long mallID, string method, List<string> requestObjs)
        {
            var _3rdHttp = Util.Config._3rdHttp;
            if (!string.IsNullOrWhiteSpace(_3rdHttp))
            {
                var json = Newtonsoft.Json.JsonConvert.SerializeObject(new { MallID = mallID, Method = method, RequestObjs = requestObjs });
                var postdata = json;
                var ret = new WebRequestHelper() { ContentType = "application/json" }.PostRequest(_3rdHttp + "Http/HttpRequest", postdata);
                if (ret == null || string.IsNullOrWhiteSpace(ret.Return))
                {
                    throw new Exception("远程访问内部会员服务失败");
                }
                var response = Newtonsoft.Json.JsonConvert.DeserializeObject<BaseResponse>(ret.Return);
                var httpReturn = Newtonsoft.Json.JsonConvert.DeserializeObject<HttpReturn>(response.d);
                if (httpReturn != null)
                {
                    return httpReturn;
                }
                else
                {
                    throw new Exception(response.d + "|from|3rdHttp");
                }
            }
            else
            {
                throw new Exception("3rdHttp配置为空");
            }
        }

        public static string GetResult(JObject jObject, string name)
        {
            try
            {
                var res = (string)jObject[name];
                return res;
            }
            catch (Exception)
            {
                return "";
            }
        }

        public static int DivideAndCeil(this int value, int divisor)
        {
            return (value + divisor - 1) / divisor;
        }

        public static int GetParkingMunitesByTime(DateTime now, DateTime entryTime)
        {
            TimeSpan timeDifference = now - entryTime;
            int totalMinutes = (int)timeDifference.TotalMinutes;

            // 如果存在秒数（即秒数大于0），则分钟数加1
            if (timeDifference.Seconds > 0)
            {
                totalMinutes++;
            }
            return totalMinutes;
        }

        public static string GetPayedTime(DateTime? PayTime)
        {
            string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            if (PayTime.HasValue)
            {
                DateTime df = DateTime.Parse("0001-01-01 00:00:00");
                if (df == PayTime.Value)
                {
                    return now;
                }
                return PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
            }
            return now;
        }
    }
}
