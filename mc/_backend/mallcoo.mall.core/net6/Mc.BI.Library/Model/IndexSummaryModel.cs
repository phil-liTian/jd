using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.BI.Library.Model
{
    /// <summary>
    /// MP-首页汇总统计
    /// </summary>
    public class IndexSummaryModel
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 上线至今-净关注用户数(旧)
        /// </summary>
        public int TillNow_NetFollowCount { get; set; }

        /// <summary>
        /// 上线至今-净关注用户数(新)
        /// </summary>
        public int? TillNow_WXCount { get; set; }

        /// <summary>
        /// 本年-新增粉丝数
        /// </summary>
        public int ThisYear_FollowCount { get; set; }


        /// <summary>
        /// 上线至今-新增会员数
        /// </summary>
        public long TillNow_MemberCount { get; set; }

        /// <summary>
        /// 本年-新增会员数
        /// </summary>
        public long ThisYear_MemberCount { get; set; }


        /// <summary>
        /// 本年-会员增加积分数
        /// </summary>
        public long ThisYear_AddBonus { get; set; }

        /// <summary>
        /// 本年-会员使用积分数
        /// </summary>
        public long ThisYear_UseBonus { get; set; }


        /// <summary>
        /// 本年-券领取数
        /// </summary>
        public int ThisYear_RecieveCount { get; set; }

        /// <summary>
        /// 本年-券核销数
        /// </summary>
        public int ThisYear_VerificateCount { get; set; }

        /// <summary>
        /// 本年-券核销率
        /// </summary>
        public decimal ThisYear_VerificateRate { get; set; }


        /// <summary>
        /// 本年-团购购买笔数
        /// </summary>
        public int ThisYear_SaleCount { get; set; }

        /// <summary>
        /// 本年-团购购买金额
        /// </summary>
        public double ThisYear_SaleAmount { get; set; }


        /// <summary>
        /// 本年-停车缴费成功笔数
        /// </summary>
        public int ThisYear_AmontTimes { get; set; }

        /// <summary>
        /// 本年-实缴停车费金额
        /// </summary>
        public double ThisYear_OrderPrice { get; set; }


        /// <summary>
        /// 本年-积分兑换使用积分数
        /// </summary>
        public long ThisYear_GiftBonus { get; set; }

        /// <summary>
        /// 本年-线上礼品兑换笔数
        /// </summary>
        public long ThisYear_GiftNumber { get; set; }

    }
}
