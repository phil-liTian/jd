using System;
using System.Linq;

namespace Mc.PayCenter.SDK.PayUtil
{
    public static class StringExtenssion
    {
      public  static string ToUtf8String(this string origString)
        {
            //StringBuilder sb = new StringBuilder();
            //var buffer = Encoding.UTF8.GetBytes(origString);
            //foreach (byte b in buffer)
            //{
            //    sb.Append('%');
            //    sb.Append(b.ToString("X"));
            //}
            //return sb.ToString();
            //var buffer = Encoding.ASCII.GetBytes(origString);
            //return Encoding.UTF8.GetString(buffer);
            string reString = null;
            char[] ac = origString.ToCharArray();
            int num;
            foreach (char c in ac)
            {
                num = (int)c;
                string n = num.ToString("X2");
                if (n.Length == 4)
                    reString += "&#x" + n+";";
                else
                    reString += c;
            }
          return reString;
        }

        public static bool IsChinaString(this string origString)
        {
            return origString.Where((t, i) => Convert.ToInt32(Convert.ToChar(origString.Substring(i, 1))) >= Convert.ToInt32(Convert.ToChar(128))).Any();
        }
    }
}
