using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mall.Entity
{
    /// <summary>
    /// 积分扣除返回的实体
    /// </summary>
    public class BonusPost
    {
        /// <summary>
        /// 积分扣除情况（True扣除成功，否则失败）
        /// </summary>
        public bool ModifyOK { get; set; }

        /// <summary>
        /// 用户当前可用积分
        /// </summary>
        public decimal UserBonus { get; set; }

        /// <summary>
        /// 积分扣除提示
        /// </summary>
        public string Message { get; set; }
    }
}
