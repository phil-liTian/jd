using System.Runtime.Serialization;

namespace Mc.MallService.ContractModel.Pojo
{
    /// <summary>
    /// 室内定位坐标
    /// </summary>
    [DataContract]
    public class InnerLoc
    {
        /// <summary>
        /// x轴
        /// </summary>
        [DataMember(Name = "x")]
        public double X { get; set; }

        /// <summary>
        ///  y轴
        /// </summary>
        [DataMember(Name = "y")]
        public double Y { get; set; }
    }
}
