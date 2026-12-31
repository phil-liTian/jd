using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.ExtraChance
{
    /// <summary>
    /// 发放额外参与机会Entity
    /// </summary>
    public class SendChanceEntity
    {
        /// <summary>
        /// 集团ID【与MallID必传有且仅有一个】
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 商场ID【与GroupID必传有且仅有一个】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 渠道追踪ID（渠道内唯一）【必填】
        /// </summary>
        public string ChannelTraceID { get; set; }

        #region 用户相关信息
        /// <summary>
        /// 用户ID【必填】
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 手机号【选填，有则传入】
        /// </summary>
        public string Mobile { get; set; }
        #endregion

        #region 满赠规则信息
        /// <summary>
        /// 满赠基础规则ID(IncentiveBaseRule._id)【必填】
        /// </summary>
        public long IBRID { get; set; }

        /// <summary>
        /// 满赠高级规则ID(IncentiveAdvancedRule._id)【选填】
        /// </summary>
        public long? IARID { get; set; }
        #endregion

        /// <summary>
        /// 参与机会次数【必填，大于0】
        /// </summary>
        public int JoinLimitCount { get; set; }

        #region 名额可用时间
        /// <summary>
        /// 名额可用时间【开始】【必填】【若不限制，可给个大的时间范围】
        /// </summary>
        public DateTime EnableBeginTime { get; set; }

        /// <summary>
        /// 名额可用时间【结束】【必填】【若不限制，可给个大的时间范围】
        /// </summary>
        public DateTime EnableEndTime { get; set; }
        #endregion

        /// <summary>
        /// 是否仅为商场
        /// </summary>
        /// <returns></returns>
        public bool IsMall() => GroupID <= 0 && MallID > 0;

        /// <summary>
        /// 是否仅为集团
        /// </summary>
        /// <returns></returns>
        public bool IsGroup() => GroupID > 0 && MallID <= 0;

        /// <summary>
        /// 是否非商场或者集团
        /// </summary>
        /// <returns></returns>
        public bool IsNonGroupAndMall() => !IsGroup() && !IsMall();
    }
}
