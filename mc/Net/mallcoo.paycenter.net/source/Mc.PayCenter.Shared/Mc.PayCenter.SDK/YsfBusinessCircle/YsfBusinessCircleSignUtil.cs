using Mc.PayCenter.SDK.AliPay.AliEncrypt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 云闪付商圈工具类
    /// </summary>
    public class YsfBusinessCircleSignUtil
    {
        public static bool ValidateSign(string content, string sign, string publicKey, string signType, string charset = "utf-8")
        {
            try
            {
                RSA rsaPub = RSA.Create();
                rsaPub.ImportSubjectPublicKeyInfo(Convert.FromBase64String(publicKey), out _);

                if ("RSA2".Equals(signType))
                {
                    bool bVerifyResultOriginal = rsaPub.VerifyData(Encoding.GetEncoding(charset).GetBytes(content), Convert.FromBase64String(sign), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                    return bVerifyResultOriginal;
                }
                else
                {
                    bool bVerifyResultOriginal = rsaPub.VerifyData(Encoding.GetEncoding(charset).GetBytes(content), Convert.FromBase64String(sign), HashAlgorithmName.SHA1, RSASignaturePadding.Pkcs1);
                    return bVerifyResultOriginal;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
