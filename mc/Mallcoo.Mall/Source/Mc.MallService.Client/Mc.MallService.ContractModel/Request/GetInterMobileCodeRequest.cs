using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.Request
{
    /// <summary>
    /// 获取国际手机号代码集合请求参数
    /// </summary>
    [DataContract]
    public class GetInterMobileCodeRequest : BaseRequest
    {
        /// <summary>
        /// 国际手机号代码主键集合
        /// </summary>
        [DataMember(Name = "idList")]
        public List<long> IDList { get; set; }
    }
}
