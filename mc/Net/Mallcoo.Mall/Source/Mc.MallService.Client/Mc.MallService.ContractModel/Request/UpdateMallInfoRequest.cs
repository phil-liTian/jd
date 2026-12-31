using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.Request
{
    /// <summary>
    /// 更新商场信息请求参数
    /// </summary>
    [DataContract]
    public class UpdateMallInfoRequest : BaseRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        [DataMember(Name = "mallId")]
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        [DataMember(Name = "name")]
        public string Name { get; set; }

        /// <summary>
        /// 商场Logo
        /// </summary>
        [DataMember(Name = "logo")]
        public string Logo { get; set; }

        /// <summary>
        /// 商场地址
        /// </summary>
        [DataMember(Name = "address")]
        public string Address { get; set; }

    }
}
