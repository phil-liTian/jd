using Mc.MallService.Code;
using Mc.MallService.ContractModel.Pojo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.DTO
{
    /// <summary>
    /// 商家简略信息
    /// </summary>
    [DataContract]
    public class ShopBriDTO
    {
        /// <summary>
        /// 商家ID
        /// </summary>
        [DataMember(Name = "id")]
        public long ID { get; set; }

        /// <summary>
        /// 商家ID
        /// </summary>
        [DataMember(Name = "name")]
        public string Name { get; set; }

        /// <summary>
        /// 删除|-1,冻结|0,正常|1
        /// </summary>
        [DataMember(Name = "status")]
        public Status Status { get; set; }
    }
}
