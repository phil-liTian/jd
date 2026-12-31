using Mc.Gift.MP.ContractModel.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public  class CouponPreferentialRequest:BaseIDRequest
    {
        /// <summary>
        /// 优惠名称
        /// </summary>
        public string DiscountName { get; set; }
        /// <summary>
        /// 券类型 1|代金券
        /// </summary>
        public int CouponType { get; set; }

        /// <summary>
        /// 券使用限制  1:每天x张|2:每次(单)x张|0:不限
        /// </summary>
        public int CouponLimitType { get; set; }

        /// <summary>
        /// 券使用限制 设定每天使用张数
        /// </summary>
        public int CouponUseNumber { get; set; }

        /// <summary>
        /// 券使用限制 设定每次使用张数
        /// </summary>
        public int CouponUseNumberEverytime { get; set; }

        /// <summary>
        /// 是否智选
        /// </summary>
        public bool IsIntellegent { get; set; }
    }
}
