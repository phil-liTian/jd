using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.IO;

namespace Mc.Park.Service
{
    /// <summary>
    /// 京东加密函数
    /// </summary>
    public class JDSecurity
    {
        ~JDSecurity()
        {
        }

        public JDSecurity()
        {
        }

        // 返回值：Base64格式的签名信封
        public static string SignEnvelop(string strPfxCertBase64, string strPfxCertPwd, string strPubCertBase64, byte[] bData)
        {
            byte[] pubCert = null;
            byte[] pfxCert = null;
            string evpDataB64 = "";
            ContentInfo signContentInfo = new ContentInfo(bData);
            SignedCms signed = new SignedCms(signContentInfo, false);
            pfxCert = Convert.FromBase64String(strPfxCertBase64);
            X509Certificate2 sign_cert = new X509Certificate2(pfxCert, strPfxCertPwd, X509KeyStorageFlags.MachineKeySet);
            CmsSigner signer = new CmsSigner(sign_cert);
            signer.DigestAlgorithm = new Oid("1.3.14.3.2.26", "sha1");
            signer.IncludeOption = X509IncludeOption.EndCertOnly;
            signed.ComputeSignature(signer, true);

            pubCert = Convert.FromBase64String(strPubCertBase64);
            X509Certificate2 evp_cert = new X509Certificate2(pubCert);
            ContentInfo evpContentInfo = new ContentInfo(signed.Encode());
            EnvelopedCms evp = new EnvelopedCms(evpContentInfo);
            CmsRecipient recp = new CmsRecipient(evp_cert);
            evp.Encrypt(recp);
            evpDataB64 = Convert.ToBase64String(evp.Encode(), Base64FormattingOptions.None);

            return evpDataB64;
        }

        // 获取文件的Base64
        public static string GetFileBase64(string strFilePath)
        {
            int file_len = 0;
            byte[] buf = new byte[81920];
            FileStream file = new FileStream(strFilePath, FileMode.Open);
            file.Seek(0, SeekOrigin.Begin);
            file_len = file.Read(buf, 0, buf.Length);
            return Convert.ToBase64String(buf, 0, file_len, Base64FormattingOptions.None);
        }

        //static void Main(string[] args)
        //{
        //    JDSecurity obj = new JDSecurity();
        //    string pfx = obj.GetFileBase64("server.pfx");
        //    string cert = obj.GetFileBase64("aks_12_002.cer");
        //    System.Console.WriteLine(obj.SignEnvelop(pfx, "axsedfv", cert, System.Text.Encoding.ASCII.GetBytes("122344545")));
        //    return;
        //}
    }
}
