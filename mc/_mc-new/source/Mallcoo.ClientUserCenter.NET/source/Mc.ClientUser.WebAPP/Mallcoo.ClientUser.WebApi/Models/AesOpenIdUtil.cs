using System.Text;
using Mc.Web.Util;

namespace Mc.ClientUser.API.HostCore
{
    public sealed class AesOpenIdUtil
    {
        /// <summary>
        /// AES密钥
        /// </summary>
        private const string AES_KEY = "mjal2d0t2l1coo0pay8ali12155141jd";

        /// <summary>
        /// AES密钥向量
        /// </summary>
        private const string AES_IV = "jdtmallalicoopay";

        private AesOpenIdUtil(string decrypt, string encrypt)
        {
            DecryptID = decrypt;
            EncryptID = encrypt;
        }

        public static AesOpenIdUtil Of(string decrypt, string encrypt) => new AesOpenIdUtil(decrypt, encrypt);

        /// <summary>
        /// 生成OpenID信息（已加密的OpenID）
        /// </summary>
        /// <param name="encrypt">已加密的OpenID</param>
        /// <returns></returns>
        public static AesOpenIdUtil FromEncrypt(string encrypt)
        {
            var decrypt = EncryptHelper.AESDecrypt(encrypt, AES_KEY, Encoding.UTF8.GetBytes(AES_IV));
            return Of(decrypt, encrypt);
        }

        /// <summary>
        /// 生成OpenID信息（已解密的OpenID）
        /// </summary>
        /// <param name="decrypt">已解密的OpenID</param>
        /// <returns></returns>
        public static AesOpenIdUtil FromDecrypt(string decrypt)
        {
            var encrypt = EncryptHelper.AESEncrypt(decrypt, AES_KEY, Encoding.UTF8.GetBytes(AES_IV));
            return Of(decrypt, encrypt);
        }


        /// <summary>
        /// 解密OpenID
        /// </summary>
        public string DecryptID { get; }

        /// <summary>
        /// 加密OpenID
        /// </summary>
        public string EncryptID { get; }
    }
}