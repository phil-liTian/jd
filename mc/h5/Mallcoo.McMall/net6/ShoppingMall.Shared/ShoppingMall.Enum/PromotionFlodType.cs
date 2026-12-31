using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 优惠叠加类型 
    /// </summary>
    public enum PromotionFlodType
    {

        #region 积分抵现叠加  100~199

        /// <summary>
        /// 满减与积分抵现
        /// </summary>
        MoneyOff_PointsCash = 101,

        /// <summary>
        /// 券与积分抵现
        /// </summary>
        Coupon_PointsCash = 102,

        /// <summary>
        /// 勋章与积分抵现
        /// </summary>
        Medal_PointsCash = 103,

        /// <summary>
        /// 秒杀与积分抵现
        /// </summary>
        Seckill_PointsCash = 104,

        /// <summary>
        /// 拼团与积分抵现
        /// </summary>
        Group_PointsCash = 105,

        /// <summary>
        /// 会员等级(新)与积分抵现
        /// </summary>
        Member_PointsCash = 106,

        #endregion

        #region 会员等级折扣  200~299

        /// <summary>
        /// 满减与会员等级
        /// </summary>
        MoneyOff_Member = 201,

        /// <summary>
        /// 优惠券与会员等级
        /// </summary>
        Coupon_Member = 202,

        /// <summary>
        /// 勋章与会员等级
        /// </summary>
        Medal_Member = 203,

        /// <summary>
        /// 秒杀与会员等级
        /// </summary>
        Seckill_Member = 204,

        /// <summary>
        /// 拼团与会员等级
        /// </summary>
        Group_Member = 205,

        /// <summary>
        /// 积分抵现与会员等级
        /// </summary>
        PointsCash_Member = 206,
        #endregion
    }
}
