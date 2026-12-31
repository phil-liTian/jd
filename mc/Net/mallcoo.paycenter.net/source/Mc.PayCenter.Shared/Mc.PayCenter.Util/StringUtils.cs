using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Mc.PayCenter.Util
{
    public static class StringUtils
    {
        private static readonly char[] NumberAry = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', };
        public static string RandomNumber(int length)
        {
            System.Text.StringBuilder newRandom = new System.Text.StringBuilder(10);
            Random rd = new Random();
            for (int i = 0; i < length; i++)
            {
                newRandom.Append(NumberAry[rd.Next(10)]);
            }
            return newRandom.ToString();
        }


        private static readonly char[] CharAry =
            {
                'a','b','c','d','e','f','g','h','i','j','k','l','m','n','o','p','q','r','s','t','u','v','w','x','y','z',
                'A','B','C','D','E','F','G','H','I','J','K','L','M','N','O','P','Q','R','S','T','U','V','W','X','Y','Z'
            };
        public static string RandomString(int length)
        {
            System.Text.StringBuilder newRandom = new System.Text.StringBuilder(52);
            Random rd = new Random();
            for (int i = 0; i < length; i++)
            {
                newRandom.Append(CharAry[rd.Next(52)]);
            }
            return newRandom.ToString();
        }

        public static string GenerateId(string pre, string appPre, long inc)
        {
            var end = inc.ToString();
            end = end.Length > 10 ? end.Substring(end.Length - 10, 10) : end.PadLeft(10, '0');
            return $"{pre}{appPre}{DateTime.Now.ToString("yyyyMMddHHmmss")}{end}";
        }
        public static string GenerateLengthId(string pre, long inc)
        {
            var end = inc.ToString();
            end = end.Length > 8 ? end.Substring(end.Length - 8, 8) : end.PadLeft(8, '0');
            return $"{pre}{DateTime.Now.ToString("yyyyMMdd")}{end}";
        }
        /// <summary>
        /// 截取固定字节长度字符串(中英文混合)
        /// </summary>
        /// <param name="str"></param>
        /// <param name="len"></param>
        /// <returns></returns>
        public static string GetCutOutString(string str, int len)
        {
            string result = string.Empty;// 最终返回的结果
            int byteLen = System.Text.Encoding.Default.GetByteCount(str);// 单字节字符长度

            int charLen = str.Length;// 把字符平等对待时的字符串长度
            int byteCount = 0;// 记录读取进度
            int pos = 0;// 记录截取位置
            if (byteLen > len)
            {
                for (int i = 0; i < charLen; i++)
                {
                    if (Convert.ToInt32(str.ToCharArray()[i]) > 255)// 按中文字符计算加2
                    {
                        byteCount += 2;
                    }
                    else// 按英文字符计算加1
                    {
                        byteCount += 1;
                    }
                    if (byteCount > len)// 超出时只记下上一个有效位置
                    {
                        pos = i;
                        break;
                    }
                    else if (byteCount == len)// 记下当前位置
                    {
                        pos = i + 1;
                        break;
                    }
                }

                if (pos >= 0)
                {
                    result = str.Substring(0, pos);
                }
            }
            else
            {
                result = str;
            }

            return result + ",";
        }

        /// <summary>
        /// 设置通用猫酷的Body
        /// </summary>
        /// <returns></returns>
        public static string SetCommonPayBody(Dictionary<string, string> body, string appName)
        {
            const int bodyPrefixMaxLength = 52;
            //判断生成的Body长度
            var bodyPostfixDic = new Dictionary<string, string>();
            var postfixSb = new StringBuilder();
            bodyPostfixDic.Add("Company", "Mallcoo");
            bodyPostfixDic.Add("AppName", appName);
            foreach (var item in bodyPostfixDic)
            {
                postfixSb.Append($"{item.Key}={item.Value},");
            }
            //如果未传入
            var sb = new StringBuilder();
            if (body == null)
            {
                sb.Append(postfixSb.ToString());
            }
            else
            {
                string bodyString = string.Empty;
                foreach (var item in body)
                {
                    bodyString += $"{item.Key}={item.Value},";
                }
                //用于生成body，在调用支付中心统一下单接口，生成attcah参数，有长度限制
                if (System.Text.Encoding.Default.GetByteCount(bodyString) > bodyPrefixMaxLength)
                {
                    bodyString = StringUtils.GetCutOutString(bodyString, bodyPrefixMaxLength);
                }
                sb.Append(bodyString);
                sb.Append(postfixSb.ToString());
            }
            return sb.ToString();
        }

    }
}
