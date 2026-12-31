using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RefreshData.DataMigration.Model
{
    /// <summary>
    /// 付费会员Excel
    /// </summary>
    public class MemberProModel
    {
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 当前卡级名称
        /// </summary>
        public string CurentCardLevelName { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string RealName { get; set; }

        /// <summary>
        /// 身份证号
        /// </summary>
        public string IdNumber { get; set; }

        /// <summary>
        /// 生效时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 首次购买时间
        /// </summary>
        public DateTime FirstBuyTime { get; set; }

        /// <summary>
        /// 付费会员状态
        /// </summary>
        public string MemberPlusStatus { get; set; }

    }
}
