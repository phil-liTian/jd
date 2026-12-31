using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    public class BonusRecord
    {
        /// <summary>
        /// 扣除的积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 是否返成功回了积分当排号取消
        /// </summary>
        public bool IsRevertWhenCancel { get; set; }
        /// <summary>
        /// 是否返成功回了积分当排号失败
        /// </summary>
        public bool IsRevertWhenFailed { get; set; }
        /// <summary>
        /// 扣减积分备注
        /// </summary>
        public string ReduceRemark { get; set; }
        /// <summary>
        /// 积分返还备注
        /// </summary>
        public string RevertRemark { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
    }
}
