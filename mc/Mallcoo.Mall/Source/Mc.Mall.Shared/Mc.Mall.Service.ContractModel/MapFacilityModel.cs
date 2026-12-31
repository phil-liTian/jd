using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    /// <summary>
    /// 地图
    /// </summary>
    public class MapFacilityModel
    {
        /// <summary>
        /// 设备ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 样式ID
        /// </summary>
        public string ClassID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 搜索页图标
        /// </summary>
        public string IconForSearch { get; set; }
        /// <summary>
        /// 地图页图标
        /// </summary>
        public string IconForMap { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class MapFacilityRequest : RequestModel
    {
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class MapFacilityResponse : ResponseModel<List<MapFacilityModel>>
    {

    }

}
