using Mc.MemberPro.Code.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User.Model
{
    /// <summary>
    /// 根据手机号或会员卡号查询付费会员信息
    /// </summary>
    public class GetVipByMobileOrCardModel
    {
        /// <summary>
        /// 付费会员状态
        /// </summary>
        public MemberPlusStatusC MemberPlusStatus { get; set; }

        /// <summary>
        /// 当前（或过期前）卡级id
        /// </summary>
        public long MemberPlusLevelID { get; set; }

        /// <summary>
        /// 当前（或过期前）卡级名称
        /// </summary>
        public string MemberPlusLevelName { get; set; }

        /// <summary>
        /// 初次成为付费会员时间
        /// </summary>
        public DateTime? FirstBuyTime { get; set; }

        /// <summary>
        /// 生效时间，也是最近一次购买，激活，变更卡级的时间
        /// </summary>
        public DateTime? EnableTime { get; set; }

        /// <summary>
        /// 付费会员到期时间
        /// </summary>
        public DateTime? ExpireTime { get; set; }

        /// <summary>
        /// 当前生效中周期的开始时间
        /// </summary>
        public DateTime? CurEnableTime { get; set; }

        /// <summary>
        /// 当前生效中周期的结束时间
        /// </summary>
        public DateTime? CurExpireTime { get; set; }

    }

}
