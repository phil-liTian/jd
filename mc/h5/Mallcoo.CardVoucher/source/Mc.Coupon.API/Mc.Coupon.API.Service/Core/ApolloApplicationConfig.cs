using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Service.Core
{
    /// <summary>
    /// apollo中的相关配置值
    /// </summary>
    public class ApolloApplicationConfig
    {
        /// <summary>
        /// 券核销是否校验用户开关（true：校验，false：不校验）
        /// </summary>
        public static bool Coupon_Use_CheckUser_Switch { get; set; }
    }
}
