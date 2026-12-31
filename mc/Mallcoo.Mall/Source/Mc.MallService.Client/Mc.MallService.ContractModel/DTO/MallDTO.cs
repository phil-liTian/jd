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
    /// 商场信息
    /// </summary>
    [DataContract]
    public class MallDTO
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        [DataMember(Name = "id")]
        public long ID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        [DataMember(Name = "name")]
        public string Name { get; set; }
        /// <summary>
        /// 主数据系统项目id
        /// </summary>
        [DataMember(Name = "mainID")]
        public string MainID { get; set; }

        /// <summary>
        /// 商场Logo
        /// </summary>
        [DataMember(Name = "logo")]
        public string Logo { get; set; }

        /// <summary>
        /// 街区
        /// </summary>
        [DataMember(Name = "blockList")]
        public List<BlockDTO> BlockList { get; set; }

        /// <summary>
        /// 楼层
        /// </summary>
        [DataMember(Name = "floorList")]
        public List<FloorDTO> FloorList { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        [DataMember(Name = "address")]
        public string Address { get; set; }

        /// <summary>
        /// 所在省份
        /// </summary>
        [DataMember(Name = "province")]
        public string Province { get; set; }

        /// <summary>
        /// 所在省份ID
        /// </summary>
        [DataMember(Name = "provinceId")]
        public long ProvinceID { get; set; }

        /// <summary>
        /// 所在城市
        /// </summary>
        [DataMember(Name = "city")]
        public string City { get; set; }

        /// <summary>
        /// 所在城市ID
        /// </summary>
        [DataMember(Name = "cityId")]
        public long CityID { get; set; }

        /// <summary>
        /// 所在区县
        /// </summary>
        [DataMember(Name = "district")]
        public string District { get; set; }
        /// <summary>
        /// 所在区县ID
        /// </summary>
        [DataMember(Name = "districtId")]
        public long DistrictID { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [DataMember(Name = "telphone")]
        public string Telphone { get; set; }

        /// <summary>
        /// 排序权重
        /// </summary>
        [DataMember(Name = "rank")]
        public int Rank { get; set; }

        /// <summary>
        /// 是否有路径规划
        /// </summary>
        [DataMember(Name = "isHaveMapRoute")]
        public bool? IsHaveMapRoute { get; set; }

        /// <summary>
        /// 是否支持室内定位（web）
        /// </summary>
        [DataMember(Name = "isSupWebNavi")]
        public bool? IsSupWebNavi { get; set; }

        /// <summary>
        /// 地图坐标
        /// </summary>
        [DataMember(Name = "location")]
        public Loc Location { get; set; }

        /// <summary>
        /// 是否支持地图模块
        /// </summary>
        [DataMember(Name = "isSupMap")]
        public bool? IsSupMap { get; set; }

        /// <summary>
        /// 地图版本名称
        /// </summary>
        [DataMember(Name = "mapVersion")]
        public string MapVersion { get; set; }
        /// <summary>
        /// 是否支持导航模块
        /// </summary>
        [DataMember(Name = "isSupNavi")]
        public bool? IsSupNavi { get; set; }

        /// <summary>
        /// 导航版本名称
        /// </summary>
        [DataMember(Name = "naviVersion")]
        public string NaviVersion { get; set; }
        /// <summary>
        /// 是否支持定位模块
        /// </summary>
        [DataMember(Name = "isSupLocation")]
        public bool? IsSupLocation { get; set; }

        /// <summary>
        /// 定位版本名称
        /// </summary>
        [DataMember(Name = "locationVersion")]
        public string LocationVersion { get; set; }

        /// <summary>
        /// 是否集团商场
        /// </summary>
        [DataMember(Name = "isGroup")]
        public bool? IsGroup { get; set; }

        /// <summary>
        /// 删除|-1,冻结|0,正常|1
        /// </summary>
        [DataMember(Name = "status")]
        public Status Status { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        [DataMember(Name = "groupID")]
        public long? GroupID { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [DataMember(Name = "createTime")]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        [DataMember(Name = "creatorId")]
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [DataMember(Name = "creator")]
        public string Creator { get; set; }
    }
}
