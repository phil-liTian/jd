using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 城市区域
    /// </summary>
    [DataContract]
    public class RegionResponse
    {
        /// <summary>
        /// 省
        /// </summary>
        [DataMember(Name = "Provs")]
        public IEnumerable<RegionSModel> ProvinceList { get; set; }

        /// <summary>
        /// 市
        /// </summary>
        [DataMember(Name = "Citys")]
        public IEnumerable<RegionSModel> CityList { get; set; }

        /// <summary>
        /// 区
        /// </summary>
        [DataMember(Name = "Countys")]
        public IEnumerable<RegionSModel> CountyList { get; set; }

        /// <summary>
        /// 乡镇、街道
        /// </summary>
        [DataMember(Name = "Towns")]
        public IEnumerable<RegionSModel> TownList { get; set; }
    }

    public class RegionNameMappingResponse
    {
        /// <summary>
        /// 省
        /// </summary>
        [DataMember(Name = "Prov")]
        public RegionSModel Province { get; set; }

        /// <summary>
        /// 市
        /// </summary>
        [DataMember(Name = "City")]
        public RegionSModel City { get; set; }

        /// <summary>
        /// 区
        /// </summary>
        [DataMember(Name = "County")]
        public RegionSModel County { get; set; }

        /// <summary>
        /// 乡镇、街道
        /// </summary>
        [DataMember(Name = "Town")]
        public RegionSModel Town { get; set; }

        /// <summary>
        /// 是否最大深度
        /// </summary>
        [DataMember(Name = "IsDepest")]
        public bool IsDeepest { get; set; }
    }

    /// <summary>
    /// 区域
    /// </summary>
    [DataContract]
    public class RegionChildrenResponse
    {
        /// <summary>
        /// 子级列表
        /// </summary>
        [DataMember(Name = "r")]
        public IEnumerable<RegionSModel> ChildList { get; set; }
    }

    /// <summary>
    /// 区域
    /// </summary>
    public class RegionSModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 父ID
        /// </summary>
        public int ParentID { get; set; }

        /// <summary>
        /// 级|省=1，市=2，区=3
        /// </summary>
        public int Depth { get; set; }

        /// <summary>
        /// 邮编
        /// </summary>
        public string ZipCode { get; set; }
    }
}
