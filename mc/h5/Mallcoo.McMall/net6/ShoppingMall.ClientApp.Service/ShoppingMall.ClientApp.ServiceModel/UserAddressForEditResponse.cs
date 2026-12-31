using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 用于用户地址编辑显示的DTO
    /// </summary>
    [DataContract]
    public class UserAddressForEditResponse
    {
        /// <summary>
        /// 商品信息相关
        /// </summary>
        [DataMember(Name = "addr")]
        public UserAddressSModel UserAddressSModel { get; set; }

        /// <summary>
        /// 省
        /// </summary>
        [DataMember(Name = "provs")]
        public List<ProvinceSModel> ProvinceSModelList { get; set; }

        /// <summary>
        /// 市
        /// </summary>
        [DataMember(Name = "citys")]
        public List<CitySModel> CitySModelList { get; set; }

        /// <summary>
        /// 区
        /// </summary>
        [DataMember(Name = "districts")]
        public List<DistrictSModel> DistrictSModelList { get; set; }

        /// <summary>
        /// 乡镇、街道
        /// </summary>
        [DataMember(Name = "towns")]
        public List<TownSModel> TownSModelList { get; set; }
    }

    /// <summary>
    /// 省
    /// </summary>
    [DataContract]
    public class ProvinceSModel {

        [DataMember(Name = "id")]
        public int Id { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }
    }

    /// <summary>
    /// 市
    /// </summary>
    [DataContract]
    public class CitySModel
    {
        [DataMember(Name = "id")]
        public int Id { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }
    }

    /// <summary>
    /// 区
    /// </summary>
    [DataContract]
    public class DistrictSModel
    {
        [DataMember(Name = "id")]
        public int Id { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }
    }
    /// <summary>
    /// 乡镇、街道
    /// </summary>
    [DataContract]
    public class TownSModel
    {
        [DataMember(Name = "id")]
        public int Id { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }
    }

}
