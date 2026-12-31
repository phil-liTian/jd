using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 商场补贴
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class MallAllowance
    {
        /// <summary>
        /// 补贴对象
        /// </summary>
        public MallAllowanceTarget MallAllowanceTarget { get; set; }

        /// <summary>
        /// 商场补贴类型
        /// </summary>
        public MallAllowanceType MallAllowanceType { get; set; }

        /// <summary>
        /// 商场补贴时间
        /// </summary>
        public double MallAllowanceTime { get; set; }

        /// <summary>
        /// 商场补贴金额
        /// </summary>
        public double MallAllowanceAmount { get; set; }

        /// <summary>
        /// 获取hash值
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return string.Concat(MallAllowanceTarget, MallAllowanceType, MallAllowanceTime, MallAllowanceAmount).GetHashCode();
        }
    }
}
