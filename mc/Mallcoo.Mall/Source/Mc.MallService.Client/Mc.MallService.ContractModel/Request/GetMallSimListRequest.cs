using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.Request
{
    /// <summary>
    /// 通过集团ID列表或商场ID列表查询商场信息列表
    /// </summary>
    [DataContract]
    public class GetMallSimListRequest : BaseRequest
    {
        /// <summary>
        /// 集团ID集合
        /// </summary>
        [DataMember(Name = "groupIdList")]
        public List<long> GroupIDList { get; set; }
        /// <summary>
        /// 商场ID集合
        /// </summary>
        [DataMember(Name = "mallIdList")]
        public List<long> MallIDList { get; set; }
        /// <summary>
        ///查询状态
        /// </summary>
        [DataMember(Name = "statusList")]
        public List<int> StatusList { get; set; }
    }
}
