using Mc.Park.Enum.QualificationDiscount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity.QualificationDiscount
{
    /// <summary>
    /// 高级限制条件
    /// </summary>
    public class AdvancedTerm
    {
        /// <summary>
        /// Type类型：会员卡等级（1），勋章（2），消费（3）
        /// </summary>
        public AdvancedType Type { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 启用标识
        /// </summary>
        public bool Enabled { get; set; }

        /// <summary>
        /// 条件
        /// </summary>
        public List<long> TermList { get; set; }

        /// <summary>
        /// 条件,用名称作为唯一值（比如，用户标签）
        /// </summary>
        public List<string> TermNameList { get; set; }

        /// <summary>
        /// 类型判断，0 任意一个；1 全部；2 实际数量【MedalCheckNum】，（用于，勋章，用户标签）
        /// </summary>
        public int MedalCheckType { get; set; }

        /// <summary>
        /// 类型数量
        /// </summary>
        public int? MedalCheckNum { get; set; }

        /// <summary>
        /// 消费金额(元)
        /// </summary>
        public double ConsumAmount { get; set; }

    }
}
