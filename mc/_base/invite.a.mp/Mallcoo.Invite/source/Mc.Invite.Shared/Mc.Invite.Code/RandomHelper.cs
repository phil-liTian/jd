using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.Code
{
    public static class RandomHelper
    {
        private static char[] RNGDicChars = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
        /// <summary>
        /// 随机字符串生成(加密随机数生成器)
        /// </summary>
        /// <param name="num">生成数量</param>
        /// <param name="length">随机字符串的长度</param>
        /// <returns></returns>
        public static List<string> GetCSPRNGStringList(int num, int length)
        {
            var results = new List<string>();
            RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
            StringBuilder sb = new StringBuilder();

            for (int _i = 0; _i < num; _i++)
            {
                byte[] data = new byte[8];
                int max = RNGDicChars.Length - 1;
                for (int i = 0; i < length; i++)
                {
                    rng.GetBytes(data);
                    int rnd = (int)Math.Round(Math.Abs(BitConverter.ToInt64(data, 0)) / (decimal)long.MaxValue * max, 0);
                    sb.Append(RNGDicChars[rnd]);
                }
                results.Add(sb.ToString());
                sb.Clear();
            }

            return results;
        }

        /// <summary>
        /// 随机字符串生成(加密随机数生成器)
        /// </summary>
        /// <param name="length">随机字符串的长度</param>
        /// <returns></returns>
        public static string GetCSPRNGString(int length)
        {
            RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
            StringBuilder sb = new StringBuilder();
            byte[] data = new byte[8];
            int max = RNGDicChars.Length - 1;
            for (int i = 0; i < length; i++)
            {
                rng.GetBytes(data);
                int rnd = (int)Math.Round(Math.Abs(BitConverter.ToInt64(data, 0)) / (decimal)long.MaxValue * max, 0);
                sb.Append(RNGDicChars[rnd]);
            }
            string result = sb.ToString();
            sb.Clear();
            return result;
        }
    }
}
