using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service2.ContractModel.DTO.Service.Param
{
    [DataContract]
    /// <summary>
    /// ApiConfigInvokeParam
    /// </summary>
    public class ApiConfigInvokeParam:BaseParam
    {
        [DataMember(Name = "url")]
        /// <summary>
        /// 接口地址
        /// </summary>
        public string Url { get; set; }

        [DataMember(Name = "data")]
        /// <summary>
        /// Json数据
        /// </summary>
        public Object Data { get; set; }

        [DataMember(Name = "basicInfo")]
        /// <summary>
        /// BasicInfo
        /// </summary>
        public Object BasicInfo { get; set; }

    }
}
