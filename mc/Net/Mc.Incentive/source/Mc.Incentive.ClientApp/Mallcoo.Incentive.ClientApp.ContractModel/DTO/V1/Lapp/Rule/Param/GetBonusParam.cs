using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Rule
{
    /// <summary>
    /// 获取用户当前剩余积分
    /// </summary>
    public class GetBonusParam : LappBaseParam
    {
        /// <summary>
        /// UserID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 是否获取实时积分（true：获取实时积分，false：获取数据库缓存的积分）
        /// </summary>
        public bool IsReal { get; set; }
    }
}
