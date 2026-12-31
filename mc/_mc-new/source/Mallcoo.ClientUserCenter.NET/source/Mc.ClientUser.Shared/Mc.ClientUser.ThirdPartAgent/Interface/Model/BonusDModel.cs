using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ThirdPartAgent.Model
{
    /// <summary>
    /// 积分实体,第三方接口返回数据标准实体
    /// </summary>
    public class BonusDModel : BaseModel
    {
        /// <summary>
        /// 积分总额
        /// </summary>
        public double TotalBonus { get; set; }
        /// <summary>
        /// 使用是否需要密码
        /// </summary>
        public bool IsNeedPwd { get; set; }
    }
}
