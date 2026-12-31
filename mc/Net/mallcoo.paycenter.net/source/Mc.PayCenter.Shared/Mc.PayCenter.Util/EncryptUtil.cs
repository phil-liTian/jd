using System.Text.RegularExpressions;

namespace Mc.PayCenter.Util
{
    public class EncryptUtil
    {
        //获取脱敏数据
        public static string GetDesensitizeData(char str, int len)
        {
            return "";
        }



        public static string MobileHideSensitive(string mobile)
        {

            if (!string.IsNullOrEmpty(mobile) && mobile.Length > 7)
            {
                return Regex.Replace(mobile, "(?<=\\w{3})\\w(?=\\w{4})", "*");
            }
            else if (mobile.Length > 4)
            {
                return mobile = "****" + mobile.Substring(mobile.Length - 4, 4);
            }
            else
            {
                return mobile;
            }
        }

        public static string IDHideSensitive(string source)
        {
            if (!string.IsNullOrEmpty(source) && source.Length > 7)
            {
                return Regex.Replace(source, "(?<=\\w{3})\\w(?=\\w{4})", "*");
            }
            else if (source.Length > 4)
            {
                return source = "****" + source.Substring(source.Length - 4, 4);
            }
            else
            {
                return source;
            }
        }

    }
}
