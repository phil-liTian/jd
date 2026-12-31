using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 自提有效期时间类型
    /// </summary>
    public enum PickUpTimeType
    {
        /// <summary>
        /// 用户卡券
        /// </summary>
        [Description("用户卡券")]
        None = 0,
        /// <summary>
        /// 小时
        /// </summary>
        [Description("小时")]
        Hour =1,
        /// <summary>
        /// 天
        /// </summary>
        [Description("天")]
        Day =2,
        /// <summary>
        /// 按固定时段
        /// </summary>
        [Description("固定时段")]
        FixedInterval = 3,

        /// <summary>
        /// 预约提货--餐饮及时送
        /// </summary>
        [Description("预约提货-小时")]
        PreBookHour = 4,

        /// <summary>
        /// 预约提货 --餐饮及时送
        /// </summary>
        [Description("预约提货-天")]
        PreBookDay = 5,

        /// <summary>
        /// 到店预约提货 （餐饮专属）
        /// </summary>
        [Description("到店预约提货-小时")]
        PreBookHourToShop = 6,

        /// <summary> 
        /// 到店预约提货  （餐饮专属）
        /// </summary>
        [Description("到店预约提货-天")]
        PreBookDayToShop = 7,

        /// <summary>
        /// 堂食  （餐饮专属）
        /// </summary>
        [Description("堂食")]
        DineIn = 8,


    }
}
