using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.Request
{
    /// <summary>
    /// 获取商场配置请求参数
    /// </summary>
    [DataContract]
    public class GetMallConfigRequest : BaseRequest
    {
        [DataMember(Name ="mallId")]
        public long MallID { get; set; }
    }
}
