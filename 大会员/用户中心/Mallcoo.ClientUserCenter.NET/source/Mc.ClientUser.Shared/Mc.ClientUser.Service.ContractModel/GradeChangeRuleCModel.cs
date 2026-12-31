
using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    public class GradeChangeRuleCModel
    {
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 升降级类型
        /// </summary>
        public GradeType GradeType { get; set; }
        /// <summary>
        /// 当前卡类型
        /// </summary>
        public long CurrentMemberCardConfigID { get; set; }
        /// <summary>
        /// 当前卡类型title
        /// </summary>
        public string CurrentMemberCardConfigTitle { get; set; }
        /// <summary>
        /// 目标卡类型
        /// </summary>
        public long PositionMemberCardConfigID { get; set; }
        /// <summary>
        /// 目标卡类型title
        /// </summary>
        public string PositionMemberCardConfigTitle { get; set; }
        /// <summary>
        /// 目标会员卡等级 [0~10 数字越大等级越高]
        /// </summary>
        public CardLevel PositionCardLevel { get; set; }


        #region 时间条件
        /// <summary>
        /// 降级时间条件
        /// </summary>
        public DeGradeTimeCondition DeGradeTimeCondition { get; set; }
        /// <summary>
        /// 升级时间条件
        /// </summary>
        public UpGradeTimeCondition UpGradeTimeCondition { get; set; }
        #endregion

        #region 积分金额条件
        /// <summary>
        /// 降级积分条件
        /// </summary>
        public DeGradeCondition DeGradeCondition { get; set; }
        /// <summary>
        /// 升级积分条件
        /// </summary>
        public UpGradeCondition UpGradeCondition { get; set; }
        /// <summary>
        /// 升降级积分值
        /// </summary>
        public double BonusCondition { get; set; }
        #endregion
    }

    public class GradeChangeRuleCModelRequest : RequestModel
    {
        public long MallID { get; set; }
        public long UserID { get; set; }
    }

    public class GradeChangeRuleCModelResponse : ResponseModel<List<GradeChangeRuleCModel>>
    {

    }
}
