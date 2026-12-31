using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.Custom.Code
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
        /// <param name="num">生成数量</param>
        /// <param name="length">随机字符串的长度</param>
        /// <returns></returns>
        public static List<string> GetCSPRNGStringListNoRepeat(int num, int length)
        {
            var results = new List<string>();
            RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
            StringBuilder sb = new StringBuilder();

            for (int _i = 0; _i < num; _i++)
            {
                int max = RNGDicChars.Length - 1;
                for (int i = 0; i < length; i++)
                {

                    int rnd = new Random().Next(0, 61);
                    sb.Append(RNGDicChars[rnd]);
                }
                string result = sb.ToString();
                sb.Clear();
                if (results.Contains(result))
                {
                    _i -= 1;
                    continue;
                }
                results.Add(result);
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

        /// <summary>
        /// 随机数生成(加密随机数生成器)
        /// </summary>
        /// <param name="length">随机数的长度</param>
        /// <returns></returns>
        public static string GetCSPRNGNumberString(int length)
        {
            RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
            StringBuilder sb = new StringBuilder();
            byte[] data = new byte[8];
            int max = 9;
            for (int i = 0; i < length; i++)
            {
                rng.GetBytes(data);
                int rnd = (int)Math.Round(Math.Abs(BitConverter.ToInt64(data, 0)) / (decimal)long.MaxValue * max, 0);
                sb.Append(rnd);
            }
            string result = sb.ToString();
            sb.Clear();
            return result;
        }
    }
}
