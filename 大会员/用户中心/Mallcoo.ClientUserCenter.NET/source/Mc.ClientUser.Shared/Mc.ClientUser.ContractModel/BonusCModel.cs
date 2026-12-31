using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ContractModel
{
    /// <summary>
    /// 积分
    /// </summary>
    [DataContract]
    public class BonusCModel
    {
        [DataMember(Name = "tb")]
        public double TotleBonus { get; set; }
        /// <summary>
        /// 支付是否需要密码（按商场走，不同商场配置不同）
        /// </summary>
        [DataMember(Name ="inp")]
        public bool IsNeedPwd { get; set; }
    }
}
