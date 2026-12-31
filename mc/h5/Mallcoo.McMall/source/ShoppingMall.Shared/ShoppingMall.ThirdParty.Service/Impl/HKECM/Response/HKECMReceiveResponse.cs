using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ShoppingMall.ThirdParty.Service.Impl.HKECM.Response
{
    /// <summary>
    /// 回调返回
    /// </summary>
    [XmlType("response")]
    public class HKECMReceiveResponse : HKECMResponse
    {
        /// <summary>
        /// 失败
        /// </summary>
        /// <param name="ErrorCode"></param>
        /// <param name="ErrorMsg"></param>
        /// <returns></returns>
        public new static HKECMReceiveResponse Failed(string ErrorCode, string ErrorMsg)
        {
            HKECMReceiveResponse res = new HKECMReceiveResponse
            {
                Success = "false",
                ErrorCode = ErrorCode,
                ErrorMsg = ErrorMsg
            };
            return res;
        }

        /// <summary>
        /// 成功
        /// </summary>
        /// <param name="errorMsg"></param>
        /// <returns></returns>
        public new static HKECMReceiveResponse Successed(string errorMsg)
        {
            return new HKECMReceiveResponse() { Success = "true", ErrorMsg = errorMsg };
        }
    }
}
