using System.Runtime.Serialization;

namespace Mc.MallService.ContractModel.Pojo
{
    /// <summary>
    /// 联系电话信息
    /// </summary>
    [DataContract]
    public class TelPhone
    {
        /// <summary>
        /// 号码说明
        /// </summary>
        [DataMember(Name = "phoneRemark")]
        public string PhoneRemark { get; set; }

        /// <summary>
        ///  固定电话号码
        /// </summary>
        [DataMember(Name = "phone")]
        public string Phone { get; set; }
    }
}
