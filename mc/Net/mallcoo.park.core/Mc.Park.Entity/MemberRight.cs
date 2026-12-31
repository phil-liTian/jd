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
    /// 会员权益
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class MemberRight
    {
        /// <summary>
        /// 会员等级
        /// </summary>
        public string MemberLevel { get; set; }

        /// <summary>
        /// 会员等级ID
        /// </summary>
        public long CardTypeID { get; set; }

        /// <summary>
        /// 权益类型
        /// </summary>
        public MallAllowanceType RightType { get; set; }

        /// <summary>
        /// 时间权益
        /// </summary>
        public double MemberTime { get; set; }

        /// <summary>
        /// 金额权益
        /// </summary>
        public double MemberAmount { get; set; }


        /// <summary>
        /// 获取hash值
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return string.Concat(MemberLevel, RightType, MemberTime, MemberAmount).GetHashCode();
        }
        /// <summary>
        /// 获取hash值
        /// </summary>
        /// <returns></returns>
        public int GetKey()
        {
            return string.Concat(CardTypeID, (int)RightType, MemberTime, MemberAmount).GetHashCode();
        }
    }
}
