using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Business
{
    /// <summary>
    /// 付费会员 配置 通用类
    /// </summary>
    public class MemberProConfigBusiness
    {
        #region GetInstance
        private static Lazy<MemberProConfigBusiness> _lazy = new Lazy<MemberProConfigBusiness>(() => { return new MemberProConfigBusiness(); });
        public static MemberProConfigBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private MemberProConfigBusiness() { }
        #endregion

        #region 获取配置的有效期描述
        /// <summary>
        /// 获取配置的有效期描述
        /// </summary>
        /// <param name="validDate">有效期实体</param>
        /// <returns></returns>
        public string GetValidDateDesc(IndateType indateType, ValidDate validDate, DateTime fixedDateBegin, DateTime fixedDateEnd)
        {
            StringBuilder sb_Desc = new StringBuilder();

            if (indateType == IndateType.RelativeCycle || indateType == IndateType.None)
            {
                if (validDate.Year > 0)
                {
                    sb_Desc.Append(string.Format("{0} 年", validDate.Year));
                }
                if (validDate.Month > 0)
                {
                    sb_Desc.Append(string.Format("{0} 个月", validDate.Month));
                }
                if (validDate.Quarter > 0)
                {
                    sb_Desc.Append(string.Format("{0} 个季度", validDate.Quarter));
                }
                if (validDate.Day > 0)
                {
                    sb_Desc.Append(string.Format("{0} 天", validDate.Day));
                }
            }
            else if (indateType == IndateType.Fixed)
            {
                sb_Desc.Append(string.Format($"{fixedDateBegin:yyyy-MM-dd HH:mm:ss} - {fixedDateEnd:yyyy-MM-dd HH:mm:ss}"));
            }

            return sb_Desc.ToString();
        }
        #endregion

        #region 根据付费会员和购买规格，生成实际的 生效/过期 时间
        /// <summary>
        /// 根据付费会员和购买规格，生成实际的 生效/过期 时间
        /// 生成的生效时间
        /// 生成的生效时间
        /// </summary>
        /// <param name="mExpireTime">用户付费会员过期时间</param>
        /// <param name="indateType">有效期类型</param>
        /// <param name="validDate">付费会员指定规格的有效期</param>
        /// <param name="fixedDateBegin">固定有效期-开始时间</param>
        /// <param name="fixedDateEnd">固定有效期-结束时间</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns></returns>
        public Tuple<DateTime, DateTime> CreateExpiredTime(MemberPlusStatus? mStatus, DateTime? mExpireTime, IndateType indateType, ValidDate validDate, DateTime fixedDateBegin, DateTime fixedDateEnd
            , DateTime nowTime, bool isExchangeCardLevel = false)
        {
            DateTime oEnableTime = DateTime.MinValue;
            DateTime oExpireTime = DateTime.MinValue;

            if (indateType == IndateType.RelativeCycle)
            {
                /**
                 * 实际的 生效时间 和 过期时间 计算如下（时分秒都是 00:00:00 和 23:59:59）：
                 * 1. 当 付费会员 还未到期时，生效时间 = 付费会员到期时间 + 1天
                 * 2. 当 付费会员 已过期 或 是第一次购买付费会员 时，生效时间 = 当前日期
                 * 3. 到期时间 = 生效时间 + 有效期 - 1天
                 */
                //if (isExchangeCardLevel == false && mExpireTime.HasValue && mExpireTime >= nowTime)
                if (!isExchangeCardLevel && mExpireTime.HasValue && mExpireTime >= nowTime && mStatus.HasValue && (mStatus == MemberPlusStatus.Un_Effect || mStatus == MemberPlusStatus.Take_Effect))
                {
                    //oEnableTime = Convert.ToDateTime(mExpireTime.Value.AddDays(1).ToShortDateString() + " 00:00:00");
                    //如果先买了固定有效期，再买别的周期，则可能导致中间会有几个小时的间隔，本次调整为消除间隔
                    oEnableTime = mExpireTime.Value;
                }
                else
                {
                    //oEnableTime = Convert.ToDateTime(nowTime.ToShortDateString() + " 00:00:00");
                    //时分秒为当前购买的时分秒，而非之前的00:00:00
                    oEnableTime = nowTime;
                }
                oExpireTime = oEnableTime.AddYears(validDate.Year).AddMonths(validDate.Quarter * 3).AddMonths(validDate.Month).AddDays(validDate.Day);
                oExpireTime = Convert.ToDateTime(oExpireTime.ToShortDateString() + " 23:59:59");
            }
            else if (indateType == IndateType.Fixed)
            {
                oEnableTime = fixedDateBegin;
                oExpireTime = fixedDateEnd;
            }

            return new Tuple<DateTime, DateTime>(oEnableTime, oExpireTime);
        }
        #endregion
    }
}
