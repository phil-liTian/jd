using Org.BouncyCastle.Crypto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.YunShanFuPay
{
    /// <summary>
    /// 云闪付证书
    /// </summary>
    public class YunShanFuCert
    {
        /// <summary>
        /// 证书序列号
        /// </summary>
        public string SerialNumber { get; set; }
        public AsymmetricKeyParameter PrivateKey { get; set; }
    }
}
