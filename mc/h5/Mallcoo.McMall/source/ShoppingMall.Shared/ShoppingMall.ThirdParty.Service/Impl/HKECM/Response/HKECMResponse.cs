using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ShoppingMall.ThirdParty.Service.Impl.HKECM.Response
{
    /// <summary>
    /// 海库ECM基础返回体
    /// </summary>
    public class HKECMResponse
    {
        /// <summary>
        /// true：成功，false：失败。
        /// </summary>
        [XmlElement("success")]
        public string Success { get; set; }

        /// <summary>
        /// 错误编码
        /// </summary>
        [XmlElement("errorcode")]
        public string ErrorCode { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        [XmlElement("errormsg")]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// 失败
        /// </summary>
        /// <param name="ErrorCode"></param>
        /// <param name="ErrorMsg"></param>
        /// <returns></returns>
        public static HKECMResponse Failed(string ErrorCode, string ErrorMsg)
        {
            HKECMResponse res = new HKECMResponse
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
        public static HKECMResponse Successed(string errorMsg)
        {
            return new HKECMResponse() { Success = "true", ErrorMsg = errorMsg };
        }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess
        {
            get
            {
                return this.Success != null && this.Success.ToUpper().Equals("TRUE");
            }
        }
    }
}
