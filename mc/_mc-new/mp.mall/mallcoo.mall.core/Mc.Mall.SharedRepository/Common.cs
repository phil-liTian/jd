using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.Mall.SharedRepository
{
    public static class Common
    {
        /// 
        /// <summary>
        /// 是否标准版商场
        /// </summary>
        public static bool IsSPMall(long mallID)
        {
            return mallID >= 10000;
        }

        /// 
        /// <summary>
        /// 是否标准版商户
        /// </summary>
        public static bool IsSPShop(long shopID)
        {
            return shopID >= 500000;
        }

        /// <summary>
        /// 判断字符串是否为手机号码格式
        /// </summary>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public static bool IsMobile(string mobile)
        {
            String mobilePattern = @"^[1-9][0-9]{10}$";
            Regex regex = new Regex(mobilePattern, RegexOptions.IgnoreCase);

            return (regex.Match(mobile).Success);
        }

        public static string GenerationRandomNum(int length)
        {
            char[] Pattern = new char[] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
            string result = "";
            int n = Pattern.Length;
            System.Random random = new Random(~unchecked((int)DateTime.Now.Ticks));
            for (int i = 0; i < length; i++)
            {
                int rnd = random.Next(0, n);
                result += Pattern[rnd];
            }
            return result;
        }

        public static string GenerationRandomString(int length)
        {
            char[] Pattern = new char[] {'2', '3', '4', '5', '6', '7', '8', '9',
                'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'm', 'n','p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z',
                'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z' };
            string result = "";
            int n = Pattern.Length;
            System.Random random = new Random(~unchecked((int)DateTime.Now.Ticks));
            for (int i = 0; i < length; i++)
            {
                int rnd = random.Next(0, n);
                result += Pattern[rnd];
            }
            return result;
        }
    }
}
