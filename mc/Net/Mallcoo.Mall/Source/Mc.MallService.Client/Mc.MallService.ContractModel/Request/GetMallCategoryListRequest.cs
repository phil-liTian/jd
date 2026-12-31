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
    public class GetMallCategoryListRequest : BasePageRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        [DataMember(Name ="mallId")]
        public long MallID { get; set; }

        /// <summary>
        /// 业态级别
        /// </summary>
        [DataMember(Name = "level")]
        public int? Level { get; set; }

        /// <summary>
        /// 父级业态ID(code)
        /// </summary>
        [DataMember(Name = "parentId")]
        public int? ParentId { get; set; }

        /// <summary>
        ///查询状态
        /// </summary>
        [DataMember(Name = "statusList")]
        public List<int> StatusList { get; set; }
    }
}
