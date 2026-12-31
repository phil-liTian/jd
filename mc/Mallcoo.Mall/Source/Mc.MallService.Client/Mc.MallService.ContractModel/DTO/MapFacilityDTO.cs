using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.DTO
{
    /// <summary>
    /// 商场样式信息
    /// </summary>
    [DataContract]
    public class MapFacilityDTO
    {
        /// <summary>
        /// 样式ID
        /// </summary>
        [DataMember(Name = "classID")]
        public string ClassID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [DataMember(Name = "name")]
        public string Name { get; set; }

        /// <summary>
        /// 搜索页图标
        /// </summary>
        [DataMember(Name = "iconForSearch")]
        public string IconForSearch { get; set; }

        /// <summary>
        /// 地图页图标
        /// </summary>
        [DataMember(Name = "iconForMap")]
        public string IconForMap { get; set; }

        /// <summary>
        /// 是否是默认
        /// </summary>
        [DataMember(Name = "isDefault")]
        public bool IsDefault { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        [DataMember(Name = "sortNum")]
        public int sortNum { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        [DataMember(Name = "mallID")]
        public long MallID { get; set; }

        /// <summary>
        /// 商场
        /// </summary>
        [DataMember(Name = "mallName")]
        public string MallName { get; set; }

    }
}
