using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Model
{
    public class MemberRight
    {
        /// <summary>
        /// 会员等级
        /// </summary>
        public string MemberGrade { get; set; }

        /// <summary>
        /// 权益ID
        /// </summary>
        public string RightID { get; set; }

        /// <summary>
        /// 权益类型 (0|现金，1|时间)
        /// </summary>
        public int RightType { get; set; }

        /// <summary>
        /// 权益抵扣时间
        /// </summary>
        public double RightTime { get; set; }

        /// <summary>
        /// 权益抵扣金额
        /// </summary>
        public double RightAmount { get; set; }
    }

    public class DzMemberRight
    {
        ///// <summary>
        ///// 会员等级
        ///// </summary>
        //public string MemberGrade { get; set; }

        /// <summary>
        /// 权益ID
        /// </summary>
        public string RightID { get; set; }

        /// <summary>
        /// 权益类型 (0|现金，1|时间)
        /// </summary>
        public int RightType { get; set; }

        /// <summary>
        /// 权益抵扣时间
        /// </summary>
        public double RightTime { get; set; }

        /// <summary>
        /// 权益抵扣金额
        /// </summary>
        public double RightAmount { get; set; }
    }
}
