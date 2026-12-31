using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.PayUtil;
using Mc.PayCenter.Util.Encrypt;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.PayCenter.SDK.JdNoSecPay
{
    public class JdNoSecDataBuilder
    {

        /// <summary>
        /// 加密业务数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="account"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public static string EncryptDataRSA<T>(JdNoSecPayAccount account,JdNoSecRequestModel<T> request) where T : IJdRequestData, new()
        {
            var dic = TypeInfoUtil.GetRequestSortedDictionary(request.ReqData);

            string evpDataB64 = "";

            string strSerializeJSON = JsonConvert.SerializeObject(dic);
            byte[] data = Encoding.UTF8.GetBytes(strSerializeJSON);

            byte[] pubCert = account.AgreementCert;
            byte[] pfxCert = account.Certificate;
            X509Certificate2 sign_cert = X509Certificate2Store.GetX509Certificate2(pfxCert, account.CertificatePwd);
            CmsSigner signer = new CmsSigner(sign_cert);
            ContentInfo signContentInfo = new ContentInfo(data);
            SignedCms signed = new SignedCms(signContentInfo, false);
            signer.DigestAlgorithm = new Oid("1.3.14.3.2.26", "sha1");
            signer.IncludeOption = X509IncludeOption.EndCertOnly;
            signed.ComputeSignature(signer, true);
            X509Certificate2 evp_cert = X509Certificate2Store.GetX509Certificate2(pubCert);
            ContentInfo evpContentInfo = new ContentInfo(signed.Encode());
            EnvelopedCms evp = new EnvelopedCms(evpContentInfo);
            CmsRecipient recp = new CmsRecipient(evp_cert);
            evp.Encrypt(recp);
            evpDataB64 = Convert.ToBase64String(evp.Encode(), Base64FormattingOptions.None);
            return evpDataB64;
        }







        /// <summary>
        /// RSA加密
        /// </summary>
        /// <param name="dic">数据</param>
        /// <param name="priPath">用户秘钥文件地址，pfx格式文件</param>
        /// <param name="pubPath">代付证书文件地址，cer格式文件</param>
        /// <param name="password">用户秘钥文件（pfx）的密码</param>
        /// <returns>加密后数据字符串</returns>
        public static string EncryptDataRSA(SortedDictionary<string, string> dic, JdNoSecPayAccount account)
        {
            string evpDataB64 = "";

            string strSerializeJSON = JsonConvert.SerializeObject(dic);
            byte[] data = Encoding.UTF8.GetBytes(strSerializeJSON);

            byte[] pubCert = account.AgreementCert;
            byte[] pfxCert = account.Certificate;
            X509Certificate2 sign_cert = X509Certificate2Store.GetX509Certificate2(pfxCert, account.CertificatePwd);
            CmsSigner signer = new CmsSigner(sign_cert);
            ContentInfo signContentInfo = new ContentInfo(data);
            SignedCms signed = new SignedCms(signContentInfo, false);
            signer.DigestAlgorithm = new Oid("1.3.14.3.2.26", "sha1");
            signer.IncludeOption = X509IncludeOption.EndCertOnly;
            signed.ComputeSignature(signer, true);
            X509Certificate2 evp_cert = X509Certificate2Store.GetX509Certificate2(pubCert);
            ContentInfo evpContentInfo = new ContentInfo(signed.Encode());
            EnvelopedCms evp = new EnvelopedCms(evpContentInfo);
            CmsRecipient recp = new CmsRecipient(evp_cert);
            evp.Encrypt(recp);
            evpDataB64 = Convert.ToBase64String(evp.Encode(), Base64FormattingOptions.None);
            return evpDataB64;
        }

        ///解码
        public static string DecodeBase64( string code, string code_type= "UTF-8")
        {
            string decode = "";
            byte[] bytes = Convert.FromBase64String(code);
            try
            {
                decode = Encoding.GetEncoding(code_type).GetString(bytes);
            }
            catch
            {
                decode = code;
            }
            return decode;
        }

        public static T ConvertFromJson<T>(string jsonData, bool fromCalback =false)
        {
            if (fromCalback)
            {
                jsonData = System.Web.HttpUtility.UrlDecode(jsonData.Split('=')[1]);
            }
            return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(jsonData);
        }

        /// <summary>
        /// 将请求实体改为form表单格式字符串
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <returns></returns>
        public static string ToUrlData(SortedDictionary<string, string> dic)
        {
            var sb = new StringBuilder();
            foreach (KeyValuePair<string, string> pair in dic)
            {
                sb.Append($"{pair.Key}={HttpUtility.UrlEncode(pair.Value)}&");
            }
            return sb.ToString().TrimEnd('&');
        }

        /// <summary>
        /// POST数据处理
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sign"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public static string ToUrlData<T>(string sign,JdNoSecRequestModel<T> request) where T : IJdRequestData, new()
        {

            var dic = TypeInfoUtil.GetRequestStringSignSortedDictionary(request);
            dic.Add("sign", sign);
            var sb = new StringBuilder();
            foreach (KeyValuePair<string, string> pair in dic)
            {
                sb.Append($"{pair.Key}={HttpUtility.UrlEncode(pair.Value)}&");
            }
            return sb.ToString().TrimEnd('&');
        }

        /// <summary>
        /// 获取随机字符串
        /// </summary>
        /// <param name="codeCount"></param>
        /// <returns></returns>
        public static string CreateRandomCode(int codeCount)
        {
            string allChar = "0,1,2,3,4,5,6,7,8,9,A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,W,X,Y,Z";
            //里面的字符你可以自己加啦
            string[] allCharArray = allChar.Split(',');
            string randomCode = "";
            int temp = -1;
            Random random = new Random();
            for (int i = 0; i < codeCount; i++)
            {
                if (temp != -1)
                {
                    random = new Random(i * temp * (int)DateTime.Now.Ticks);
                }
                int t = random.Next(35);
                if (temp == t)
                {
                    return CreateRandomCode(codeCount);
                }
                temp = t;
                randomCode += allCharArray[temp];
            }
            return randomCode;
        }

    }
}
