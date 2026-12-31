using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel
{
    /// <summary>
    /// 签名入参 父类
    /// </summary>
    public abstract class SignBaseRequest : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 系统分配的应用程序标识
        /// </summary>
        public string AppKey { get; set; }
        /// <summary>
        /// 签名
        /// </summary>
        public string Sign { get; set; }
        /// <summary>
        /// 时间戳 UTC
        /// </summary>
        public string Timestamp { get; set; }
        /// <summary>
        /// API版本
        /// </summary>
        public string Version { get; set; }
        /// <summary>
        /// 返回数据格式,默认Json
        /// </summary>
        public string Format { get; set; }

        /// <summary>
        /// 获取请求签名
        /// </summary>
        /// <returns></returns>
        public string GetSign()
        {
            return Sign;
        }
    }
}
