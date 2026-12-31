using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.Request
{
    /// <summary>
    /// 新增商场工单请求
    /// </summary>
    [DataContract]
    public class AddMallApplicationRequest : BaseRequest
    {
        /// <summary>
        /// 商场名称
        /// </summary>
        [DataMember(Name = "name")]
        public string Name { get; set; }

        /// <summary>
        /// 私有化CRM商场ID
        /// </summary>
        [DataMember(Name = "privateCRMMallID")]
        public long PrivateCRMMallID { get; set; }

        /// <summary>
        /// 主数据系统项目id
        /// </summary>
        [DataMember(Name = "mainID")]
        public string MainID { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        [DataMember(Name = "creatorID")]
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [DataMember(Name = "creator")]
        public string Creator { get; set; }

    }
}
