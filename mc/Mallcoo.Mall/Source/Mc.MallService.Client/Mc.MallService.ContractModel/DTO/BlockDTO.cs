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
    /// 楼层信息
    /// </summary>
    [DataContract]
    public class FloorDTO
    {
        /// <summary>
        /// 街区编号
        /// </summary>
        [DataMember(Name = "id")]
        public long ID { get; set; }

        /// <summary>
        /// 街区名称
        /// </summary>
        [DataMember(Name = "name")]
        public string Name { get; set; }

        /// <summary>
        /// 街区描述
        /// </summary>
        [DataMember(Name = "description")]
        public string Description { get; set; }

        /// <summary>
        /// 街区中心点
        /// </summary>
        [DataMember(Name = "centerLoc")]
        public InnerLoc CenterLoc { get; set; }

        /// <summary>
        /// 楼层列表
        /// </summary>
        [DataMember(Name = "floorList")]
        public List<FloorDTO> FloorList { get; set; }
    }
}
