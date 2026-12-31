using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WftPay.WeiXin
{
    public class ModelBase
    {
        public ModelBase()
        {
            Version = "2.0";
            Charset = "UTF-8";
            SignType = "MD5";
            NonceStr= Guid.NewGuid().ToString("n");
        }

        /// <summary>
        /// 版本号，version默认值是2.0。
        /// </summary>
        [HttpParam("version")]
        public string Version { get; set; }
        /// <summary>
        /// 字符集 可选值 UTF-8 ，默认为 UTF-8。
        /// </summary>
        [HttpParam("charset")]
        public string Charset { get; set; }
        /// <summary>
        /// 签名类型，取值：MD5默认：MD5
        /// </summary>
        [HttpParam("sign_type")]
        public string SignType { get; set; }
        /// <summary>
        /// 签名
        /// </summary>
        [HttpParam("sign",false)]
        public string Sign { get; set; }
        /// <summary>
        /// 随机字符串，不长于 32 位
        /// </summary>
        [HttpParam("nonce_str")]
        public string NonceStr { get; set; }
        public string PayKey { get; set; }
    }
}
