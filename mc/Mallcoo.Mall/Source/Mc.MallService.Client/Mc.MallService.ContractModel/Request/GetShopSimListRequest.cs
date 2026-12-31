using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.Request
{
    /// <summary>
    /// 获取商户列表请求参数
    /// </summary>
    [DataContract]
    public class GetShopSimListRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        [DataMember(Name = "mallId")]
        public long MallID { get; set; }

        /// <summary>
        ///商户ID集合
        /// </summary>
        [DataMember(Name = "shopIdList")]
        public List<int> ShopIdList { get; set; }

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
