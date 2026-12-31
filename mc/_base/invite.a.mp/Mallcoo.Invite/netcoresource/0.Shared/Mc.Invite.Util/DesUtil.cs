using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;
using System.Security.Cryptography;
using System.IO;

namespace Mc.Invite.ClientApp.API.HostCore.Util
{
    public class DesUtil
    {
        /// <summary>
        /// 加密字符串 返回base64编码
        /// author yue
        /// </summary>
        /// <param name="input"></param>
        /// <param name="sKey"></param>
        /// <returns></returns>
        public static string EncryptDESToBase64(string key, string input)
        {
            byte[] data = Encoding.UTF8.GetBytes(input);
            //DESCryptoServiceProvider  key = 
            using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
            {

                des.Key = Encoding.UTF8.GetBytes(key);
                des.Mode = CipherMode.ECB;
                ICryptoTransform desencrypt = des.CreateEncryptor();
                byte[] result = desencrypt.TransformFinalBlock(data, 0, data.Length);
                return Convert.ToBase64String(result);
            }
        }

        /// <summary>
        /// 加密字符串 返回HEX编码
        /// author yue
        /// </summary>
        /// <param name="input"></param>
        /// <param name="sKey"></param>
        /// <returns></returns>
        public static string EncryptDESToHex(string key, string input)
        {
            byte[] data = Encoding.UTF8.GetBytes(input);
            using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
            {
                des.Key = ASCIIEncoding.ASCII.GetBytes(key);
                des.Mode = CipherMode.ECB;
                ICryptoTransform desencrypt = des.CreateEncryptor();
                byte[] result = desencrypt.TransformFinalBlock(data, 0, data.Length);
                return BitConverter.ToString(result).ToLower().Replace("-", "");
            }
        }


        /// <summary>
        /// 解密base64字符串
        /// </summary>
        /// <param name="input"></param>
        /// <param name="sKey"></param>
        /// <returns></returns>
        public static string DecryptBase64String(string key, string input)
        {

            byte[] data = Convert.FromBase64String(input);
            using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
            {
                des.Key = ASCIIEncoding.ASCII.GetBytes(key);
                des.Mode = CipherMode.ECB;
                ICryptoTransform desencrypt = des.CreateDecryptor();
                byte[] result = desencrypt.TransformFinalBlock(data, 0, data.Length);
                return Encoding.UTF8.GetString(result);
            }
        }

        /// <summary>
        /// 解密hex字符串
        /// </summary>
        /// <param name="input"></param>
        /// <param name="sKey"></param>
        /// <returns></returns>
        public static string DecryptHexString(string key, string input)
        {
            char[] arr = input.ToCharArray();
            int len = arr.Length;
            StringBuilder strs = new StringBuilder();
            int count = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (count == 2 && i < len)
                {
                    strs.Append("-");
                    count = 0;
                }
                strs.Append(arr[i]);
                count++;
            }
            string[] s = strs.ToString().Split("-".ToCharArray());
            byte[] data = new byte[s.Length];
            for (int i = 0; i < s.Length; i++)
            {
                data[i] = byte.Parse(s[i].ToString(), System.Globalization.NumberStyles.HexNumber);
            }
            using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
            {
                des.Key = ASCIIEncoding.ASCII.GetBytes(key);
                des.Mode = CipherMode.ECB;
                ICryptoTransform desencrypt = des.CreateDecryptor();
                byte[] result = desencrypt.TransformFinalBlock(data, 0, data.Length);
                return Encoding.UTF8.GetString(result);
            }
        }



        #region 扫码积分用加解密
        /// <summary>
        /// des64加密
        /// </summary>
        /// <param name="message">明文</param>
        /// <param name="key">密钥(8位长度的字符串)</param>
        /// <returns>密文</returns>
        public static string Des64Encrypt(string message, string key, PaddingMode paddingMode = PaddingMode.Zeros)
        {
            DES des = new DESCryptoServiceProvider();
            des.Key = Encoding.Default.GetBytes(key);
            des.IV = Encoding.Default.GetBytes(key);
            des.Mode = CipherMode.ECB;////兼容其他语言的Des加密算法
            des.Padding = paddingMode;//自动补0 
            byte[] bytes = Encoding.Default.GetBytes(message);
            byte[] resultBytes = des.CreateEncryptor().TransformFinalBlock(bytes, 0, bytes.Length);
            return Convert.ToBase64String(resultBytes);
        }

        /// <summary>
        /// des64解密
        /// </summary>
        /// <param name="message">密文</param>
        /// <param name="key">密钥(8位长度的字符串)</param>
        /// <returns>明文</returns>
        public static string Des64Decrypt(string message, string key, PaddingMode paddingMode = PaddingMode.Zeros)
        {
            try
            {
                byte[] data = Convert.FromBase64String(message);
                byte[] bKey = Encoding.Default.GetBytes(key.Substring(0, 8));
                byte[] bIV = bKey;
                DESCryptoServiceProvider desc = new DESCryptoServiceProvider();
                desc.Mode = CipherMode.ECB;//兼容其他语言的Des加密算法,这两行很重要,不加则会解密出错
                desc.Padding = paddingMode;//自动补0  
                MemoryStream mStream = new MemoryStream();
                CryptoStream cStream = new CryptoStream(mStream, desc.CreateDecryptor(bKey, bIV), CryptoStreamMode.Write);
                cStream.Write(data, 0, data.Length);
                cStream.FlushFinalBlock();
                byte[] result = mStream.ToArray();
                return Encoding.Default.GetString(result, 0, result.Length);
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        /// <summary>  
        /// MD5加密（32位）  
        /// </summary>  
        /// <param name="EncryptString">待加密的密文</param>  
        /// <returns>加密的密文</returns>  
        public static string MD5EncryptTo32(string EncryptString)
        {
            if (string.IsNullOrEmpty(EncryptString)) { throw (new Exception("密文不得为空")); }
            MD5 m_ClassMD5 = new MD5CryptoServiceProvider();
            string m_strEncrypt = "";
            try
            {
                m_strEncrypt = BitConverter.ToString(m_ClassMD5.ComputeHash(Encoding.Default.GetBytes(EncryptString))).Replace("-", "");
            }
            catch (ArgumentException ex) { throw ex; }
            catch (CryptographicException ex) { throw ex; }
            catch (Exception ex) { throw ex; }
            finally { m_ClassMD5.Clear(); }
            return m_strEncrypt;
        }

        /// <summary>  
        /// MD5加密（16位）  
        /// </summary>  
        /// <param name="EncryptString">需要加密的字符串</param>  
        /// <returns></returns>
        public static string MD5EncryptTo16(string EncryptString)
        {
            if (string.IsNullOrEmpty(EncryptString)) { throw (new Exception("密文不得为空")); }
            string tt = GetFormMD5(EncryptString);
            if (tt == "" || tt.Length < 30)
            {
                return string.Empty;
            }
            else
            {
                return tt.Substring(8, 16);
            }
        }

        public static string GetFormMD5(string source)
        {
            using (var md5 = MD5.Create())
            {
                var result = md5.ComputeHash(Encoding.UTF8.GetBytes(source));
                var dest = BitConverter.ToString(result);
                return dest.Replace("-", "").ToUpper();
            }
        }

        /// <summary>
        /// DES加密
        /// </summary>
        /// <param name="EncryptString">待加密密文</param>
        /// <param name="key">密钥，且必须为8位(若大于8位，则在该方法内部有处理)</param>
        /// <param name="paddingMode">对称算法中使用的填充模式</param>
        /// <param name="mode">对称算法的运算模式</param>
        /// <returns></returns>
        public static string DesEncrypt(string EncryptString, string key, PaddingMode paddingMode = PaddingMode.Zeros, CipherMode mode = CipherMode.ECB)
        {
            if (string.IsNullOrEmpty(EncryptString)) { throw (new Exception("密文不得为空")); }
            if (string.IsNullOrEmpty(key)) { throw (new Exception("密钥不得为空")); }
            using (System.Security.Cryptography.DESCryptoServiceProvider des = new System.Security.Cryptography.DESCryptoServiceProvider())
            {
                byte[] inputByteArray = Encoding.UTF8.GetBytes(EncryptString);
                byte[] keyByteArray = new byte[8];
                byte[] inputKeyByteArray = ASCIIEncoding.ASCII.GetBytes(key);
                for (int i = 0; i < 8; i++)
                {
                    if (inputKeyByteArray.Length > i)
                        keyByteArray[i] = inputKeyByteArray[i];
                    else
                        keyByteArray[i] = 0;
                }
                des.Key = keyByteArray;
                des.IV = keyByteArray;
                des.Mode = mode;
                des.Padding = paddingMode;
                System.IO.MemoryStream ms = new System.IO.MemoryStream();
                using (System.Security.Cryptography.CryptoStream cs = new System.Security.Cryptography.CryptoStream(ms, des.CreateEncryptor(), System.Security.Cryptography.CryptoStreamMode.Write))
                {
                    cs.Write(inputByteArray, 0, inputByteArray.Length);
                    cs.FlushFinalBlock();
                    cs.Close();
                }
                string str = Convert.ToBase64String(ms.ToArray());
                ms.Close();
                return str;
            }
        }

        #region 64进制(string)与10进制(long)互相转换
        /// <summary>
        /// long类型10进制转换成string类型64进制
        /// </summary>
        /// <param name="xx"></param>
        /// <returns></returns>
        public static string long10ToStr64(long xx)
        {
            string a = "";
            while (xx >= 1)
            {
                int index = Convert.ToInt16(xx - (xx / 64) * 64);
                a = Base64Code[index] + a;
                xx = xx / 64;
            }
            return a;
        }

        /// <summary>
        /// string类型64进制转换成long 10进制
        /// </summary>
        /// <param name="xx"></param>
        /// <returns></returns>
        public static long Str64ToLong10(string xx)
        {
            long a = 0;
            int power = xx.Length - 1;

            for (int i = 0; i <= power; i++)
            {
                a += _Base64Code[xx[power - i].ToString()] * Convert.ToInt64(Math.Pow(64, i));
            }

            return a;
        }

        private static Dictionary<int, string> Base64Code = new Dictionary<int, string>() {
{   0  ,"A"}, {   1  ,"B"}, {   2  ,"C"}, {   3  ,"D"}, {   4  ,"E"}, {   5  ,"F"}, {   6  ,"G"}, {   7  ,"H"}, {   8  ,"I"},
{   9  ,"J"},{   10  ,"K"}, {   11  ,"L"}, {   12  ,"M"}, {   13  ,"N"}, {   14  ,"O"}, {   15  ,"P"}, {   16  ,"Q"},
{   17  ,"R"}, {   18  ,"S"}, {   19  ,"T"},{   20  ,"U"}, {   21  ,"V"}, {   22  ,"W"}, {   23  ,"X"}, {   24  ,"Y"},
{   25  ,"Z"}, {   26  ,"a"}, {   27  ,"b"}, {   28  ,"c"}, {   29  ,"d"},{   30  ,"e"}, {   31  ,"f"}, {   32  ,"g"},
{   33  ,"h"}, {   34  ,"i"}, {   35  ,"j"}, {   36  ,"k"}, {   37  ,"l"}, {   38  ,"m"}, {   39  ,"n"},{   40  ,"o"},
{   41  ,"p"}, {   42  ,"q"}, {   43  ,"r"}, {   44  ,"s"}, {   45  ,"t"}, {   46  ,"u"}, {   47  ,"v"}, {   48  ,"w"},
{   49  ,"x"},{   50  ,"y"}, {   51  ,"z"}, {   52  ,"0"}, {   53  ,"1"}, {   54  ,"2"}, {   55  ,"3"}, {   56  ,"4"},
{   57  ,"5"}, {   58  ,"6"}, {   59  ,"7"},{   60  ,"8"}, {   61  ,"9"}, {   62  ,"-"}, {   63  ,"_"}, };

        private static Dictionary<string, int> _Base64Code
        {
            get
            {
                return Enumerable.Range(0, Base64Code.Count()).ToDictionary(i => Base64Code[i], i => i);
            }
        }
        #endregion
        #endregion
    }
}