using Org.BouncyCastle.Utilities.Encoders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace ShoppingMall.Web.Util.RSA
{

    public static class RSAUtil
    {

        /// <summary>
        /// 加签
        /// </summary>
        /// <param name="signedString"></param>
        /// <param name="xmlPrivateKey"></param>
        /// <returns></returns>
        public static string Sign(string signedString, string xmlPrivateKey)
        {
            //signedString = "appId=20201026140534345&bizContent={\"idType\":\"1\",\"memberId\":\"18221874232\",\"version\":\"1.0\"}&charset=UTF-8&format=JSON&method=allinpay.shopoint.memberService.memberQuery&timestamp=2024-01-04 20:09:08&version=1.0";
            //加载私钥  
            RSACryptoServiceProvider privateRsa = new RSACryptoServiceProvider();
            privateRsa.FromXmlString(xmlPrivateKey);
            //签名返回
            using (var sha256 = new SHA256CryptoServiceProvider())
            {
                var signData = privateRsa.SignData(Encoding.UTF8.GetBytes(signedString), sha256);
                return Convert.ToBase64String(signData);
            }
        }

        /// <summary>
        /// 验签
        /// </summary>
        /// <param name="data"></param>
        /// <param name="sign"></param>
        /// <param name="xmlPublicKey"></param>
        /// <returns></returns>

        public static bool Verify(string data, string sign, string publicKey)
        {
            using (RSACryptoServiceProvider rsa = FromXmlString(publicKey))
            {
                byte[] signature = Convert.FromBase64String(sign);
                SHA256Managed sha256 = new SHA256Managed();
                RSAPKCS1SignatureDeformatter df = new RSAPKCS1SignatureDeformatter(rsa);
                df.SetHashAlgorithm("SHA256");
                byte[] compareByte = sha256.ComputeHash(Encoding.UTF8.GetBytes(data));
                return df.VerifySignature(compareByte, signature);
            }
        }

        // <summary>
        /// 重写FromXmlString方法
        /// </summary>
        /// <param name="xmlString"></param>
        /// <returns></returns>
        public static RSACryptoServiceProvider FromXmlString(string xmlString)
        {
            var rsa = new RSACryptoServiceProvider();
            RSAParameters parameters = new RSAParameters();
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xmlString);
            if (xmlDoc.DocumentElement.Name.Equals("RSAKeyValue"))
            {
                foreach (XmlNode node in xmlDoc.DocumentElement.ChildNodes)
                {
                    switch (node.Name)
                    {
                        case "Modulus": parameters.Modulus = Convert.FromBase64String(node.InnerText); break;
                        case "Exponent": parameters.Exponent = Convert.FromBase64String(node.InnerText); break;
                        case "P": parameters.P = Convert.FromBase64String(node.InnerText); break;
                        case "Q": parameters.Q = Convert.FromBase64String(node.InnerText); break;
                        case "DP": parameters.DP = Convert.FromBase64String(node.InnerText); break;
                        case "DQ": parameters.DQ = Convert.FromBase64String(node.InnerText); break;
                        case "InverseQ": parameters.InverseQ = Convert.FromBase64String(node.InnerText); break;
                        case "D": parameters.D = Convert.FromBase64String(node.InnerText); break;
                    }
                }
            }
            else
            {
                throw new Exception("Invalid XML RSA key.");
            }

            rsa.ImportParameters(parameters);
            return rsa;
        }


        /// <summary>
        /// 获取实体字段
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="request"></param>
        /// <returns></returns>
        public static Dictionary<string, string> GetEntityFields<TEntity>(TEntity request)
        {
            Dictionary<string, string> dict = new Dictionary<string, string>();

            PropertyInfo[] properties = request.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (PropertyInfo property in properties)
            {
                string fieldName = property.Name;
                string fieldValue = property.GetValue(request)?.ToString() ?? null;
                dict[fieldName] = fieldValue;
            }
            return dict;
        }


        /// <summary>
        /// 字符串拼接
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public static string GenerateSignString(Dictionary<string, string> parameters)
        {
            var sortedParameters = parameters
           .Where(p => !string.IsNullOrEmpty(p.Value) && p.Key != "sign" && p.Key != "signType")
           .OrderBy(p => p.Key, new AsciiComparer())
           .ToDictionary(p => p.Key, p => p.Value);
            return string.Join("&", sortedParameters.Select(p => $"{p.Key}={p.Value}"));
        }


        private class AsciiComparer : IComparer<string>
        {
            public int Compare(string x, string y)
            {
                for (int i = 0; i < Math.Min(x.Length, y.Length); i++)
                {
                    if (x[i] != y[i])
                        return x[i].CompareTo(y[i]);
                }

                return x.Length.CompareTo(y.Length);
            }
        }

        /// <summary>
        /// 512 加密
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string SHA512(string input, string appSecret)
        {
            using (var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(appSecret)))
            {
                // 计算哈希值  
                byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(input));
                // 将哈希值转换为16进制字符串  
                return Hex.ToHexString(hash);
                //return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            }
        }
    }
}
