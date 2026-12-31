using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.Request
{
    /// <summary>
    /// 获取商家下拉列表请求参数
    /// </summary>
    [DataContract]
    public class GetShopBriListRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        [DataMember(Name = "mallId")]
        public long MallID { get; set; }

        /// <summary>
        ///查询状态
        /// </summary>
        [DataMember(Name = "statusList")]
        public List<int> StatusList { get; set; }

        /// <summary>
        ///下架状态
        /// </summary>
        [DataMember(Name = "shelfOff")]
        public bool? ShelfOff { get; set; }

    }
}
