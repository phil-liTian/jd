using Mc.Custom.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.Customer
{
    public class CustomerManagerForMemberCouponExcelModel
    {

        /// <summary>
        /// 客户经理姓名
        /// </summary>
        [SubDisplayName("客户经理", 1)]
        public string CustomerName { get; set; }

        /// <summary>
        /// 会员姓名
        /// </summary>
        [SubDisplayName("用户姓名", 2)]
        public string UserName { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        [SubDisplayName("会员卡号", 3)]
        public string CardNo { get; set; }

        /// <summary>
        /// 会员手机号
        /// </summary>
        [SubDisplayName("手机号", 4)]
        public string Mobile { get; set; }

        /// <summary>
        /// 卡券名称
        /// </summary>
        [SubDisplayName("卡券名称", 5)]
        public string CouponName { get; set; }

        /// <summary>
        /// 模板编号
        /// </summary>
        [SubDisplayName("券模板编号	", 6)]
        public string CouponRuleNo { get; set; }

        /// <summary>
        ///过期时间
        /// </summary>
        [SubDisplayName("券到期时间	", 7)]
        public DateTime OverdueTime { get; set; }
    }
}