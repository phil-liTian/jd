using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.Request
{
    [DataContract]
    public class GetGroupListRequest : BasePageRequest
    {
        /// <summary>
        /// 集团ID集合
        /// </summary>
        [DataMember(Name = "idList")]
        public List<long> IDList { get; set; }

        /// <summary>
        ///查询状态
        /// </summary>
        [DataMember(Name = "statusList")]
        public List<int> StatusList { get; set; }
    }
}
