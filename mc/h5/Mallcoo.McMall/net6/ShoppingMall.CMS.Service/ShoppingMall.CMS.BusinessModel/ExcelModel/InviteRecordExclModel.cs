using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{
    /// <summary>
    /// 邀请好友记录导出
    /// </summary>
    public class InviteRecordExclModel : ExcelModelBase
    {
        /// <summary>
        /// 邀请人ID
        /// </summary>
        [ExcelField("邀请人ID", 0)]
        public long UID { get; set; }

        /// <summary>
        /// 邀请人
        /// </summary>
        [ExcelField("昵称", 1)]
        public string Name { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        [ExcelField("手机号", 2)]
        public string Moblie { get; set; }

        /// <summary>
        /// 成功邀请时间
        /// </summary>
        [ExcelField("成功邀请时间", 3)]
        public string InviteTime { get; set; }

        /// <summary>
        /// 被邀请人ID
        /// </summary>
        [ExcelField("被邀请人ID", 4)]
        public long InviteeUID { get; set; }

        /// <summary>
        /// 被邀请人昵称
        /// </summary>
        [ExcelField("被邀请人昵称", 5)]
        public string Invitee { get; set; }

        /// <summary>
        /// 被邀请人手机号
        /// </summary>
        [ExcelField("被邀请人手机号", 6)]
        public string InviteeMoblie { get; set; }


        /// <summary>
        /// 被邀请人订单总数（笔）
        /// </summary>
        [ExcelField("被邀请人订单总数（笔）", 7)]
        public long OrderNum { get; set; }

        /// <summary>
        /// 被邀请人订单总额（元）
        /// </summary>
        [ExcelField("被邀请人订单总额（元）", 8)]
        public double TotalAmount { get; set; }
    }
}
