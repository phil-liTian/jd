using System.Runtime.Serialization;

namespace Mc.MallService.ContractModel.Pojo
{
    /// <summary>
    /// 地理位置类
    /// </summary>
    [DataContract]
    public class Loc
    {
        /// <summary>
        /// 经度
        /// </summary>
        [DataMember(Name = "longitude")]
        public double Longitude { get; set; }

        /// <summary>
        ///  纬度
        /// </summary>
        [DataMember(Name = "latitude")]
        public double Latitude { get; set; }
    }
}
