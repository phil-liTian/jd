using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.Request
{
    /// <summary>
    /// 查询商场业态请求参数
    /// </summary>
    [DataContract]
    public class GetMallCategoryBriListRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        [DataMember(Name ="mallId")]
        public long MallID { get; set; }

        /// <summary>
        /// 父级业态ID(code)
        /// </summary>
        [DataMember(Name = "parentId")]
        public int? ParentId { get; set; }
    }
}
