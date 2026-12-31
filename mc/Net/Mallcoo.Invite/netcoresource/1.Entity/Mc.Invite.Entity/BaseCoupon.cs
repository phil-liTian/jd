using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.Entity
{
    /// <summary>
    /// 投放券基类
    /// </summary>
    public class BasePutInCoupon
    {
        /// <summary>
        /// 券规则ID
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public string VoucherTypeName { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public int VoucherType { get; set; }

        /// <summary>
        /// 规则编号
        /// </summary>
        public string VoucherNo { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutInID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string VorcherName { get; set; }

        /// <summary>
        /// 有效期
        /// </summary>
        public string EffectiveTips { get; set; }

        /// <summary>
        /// 当前剩余量
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 投放总量
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 可用库存
        /// </summary>
        public int AvailableCount { get; set; }

        /// <summary>
        /// 每次发放数量
        /// </summary>
        public int CountPerTimes { get; set; } = 1;
    }
}
