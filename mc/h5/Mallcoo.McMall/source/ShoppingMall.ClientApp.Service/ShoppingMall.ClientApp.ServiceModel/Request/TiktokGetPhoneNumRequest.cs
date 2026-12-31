using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Request
{
    /// <summary>
    /// 抖音小程序获取手机号
    /// </summary>
    public class TiktokGetPhoneNumRequest: RequestModel
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 通过login接口获取到登录凭证code
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 对称解密算法初始向量
        /// </summary>
        public string IV { get; set; }

        /// <summary>
        /// 对称解密的目标密文
        /// </summary>
        public string EncryptedData { get; set; }
    }
}
