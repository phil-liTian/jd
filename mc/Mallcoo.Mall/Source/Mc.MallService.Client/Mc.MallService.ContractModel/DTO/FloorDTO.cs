using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.DTO
{
    /// <summary>
    /// 街区信息
    /// </summary>
    [DataContract]
    public class BlockDTO
    {
        /// <summary>
        /// 楼层编号
        /// </summary>
        [DataMember(Name = "id")]
        public long ID { get; set; }

        /// <summary>
        /// 楼层名称
        /// </summary>
        [DataMember(Name = "name")]
        public string Name { get; set; }

        /// <summary>
        /// 楼层业态，多个以/分隔
        /// </summary>
        [DataMember(Name = "tag")]
        public string Tag { get; set; }

        /// <summary>
        /// 是否有停车场
        /// </summary>
        [DataMember(Name = "IsHavePark")]
        public bool? isHavePark { get; set; }

        /// <summary>
        ///是否有商户
        /// </summary>
        [DataMember(Name = "IsHaveShop")]
        public bool? isHaveShop { get; set; }

        /// <summary>
        /// 是否是入口楼层
        /// </summary>
        [DataMember(Name = "IsEntrance")]
        public bool? isEntrance { get; set; }
    }
}
