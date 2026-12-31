using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.Request
{
    /// <summary>
    /// 获取商场信息请求参数
    /// </summary>
    [DataContract]
    public class GetShopInfoRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        [DataMember(Name ="mallId")]
        public long MallID { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        [DataMember(Name = "shopId")]
        public long ShopId { get; set; }

        /// <summary>
        /// 商家编号
        /// </summary>
        [DataMember(Name = "shopCode")]
        public string ShopCode { get; set; }

        /// <summary>
        /// 商家主数据ID
        /// </summary>
        [DataMember(Name = "mainId")]
        public string MainId { get; set; }

        /// <summary>
        /// 是否忽略状态
        /// </summary>
        [DataMember(Name = "isIgoredStatus")]
        public bool IsIgoredStatus { get; set; }
    }
}
