using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.Request
{
    /// <summary>
    /// 获取商户配置列表请求参数
    /// </summary>
    [DataContract]
    public class GetShopConfigListRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        [DataMember(Name = "mallId")]
        public long MallID { get; set; }

        /// <summary>
        ///商家ID集合
        /// </summary>
        [DataMember(Name = "shopIdList")]
        public List<long> ShopIdList { get; set; }

    }
}
