using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Repository.Common
{
    /// <summary>
    /// 券表es查询帮助
    /// </summary>
    public static class CardVoucherInfoDorisUtil
    {
        #region 券表通用的使用状态查询条件拼接
        /// <summary>
        /// 券表通用的使用状态查询条件拼接
        /// </summary>
        /// <param name="sql">全部查询条件</param>
        /// <param name="useState">券使用状态</param>
        /// <returns></returns>
        public static void GetUseStateFilter(StringBuilder sql, UseCouponState useState)
        {
            if (useState == UseCouponState.None)
            {
                return;
            }

            //券使用状态查询
            switch (useState)
            {
                case UseCouponState.Normal: //未使用券的应该要未到过期时间
                    sql.Append($" and {nameof(CardVoucherInfo.UseState)} = {(int)UseCouponState.Normal} ");
                    sql.Append($" and {nameof(CardVoucherInfo.OverdueTime)} > '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}' ");
                    break;
                case UseCouponState.Expire:
                    /**
                    * 已过期的券有两种情况
                    * 1. 已处于过期状态
                    * 2. 处于未使用但是到了过期时间
                    */
                    //两层嵌套：and (UseState = Expire or (UseState = Normal and OverdueTime <= now))
                    sql.Append($" and ({nameof(CardVoucherInfo.UseState)} = {(int)UseCouponState.Expire}   ");
                    sql.Append($" or ( {nameof(CardVoucherInfo.UseState)} = {(int)UseCouponState.Normal} ");
                    sql.Append($" and  {nameof(CardVoucherInfo.OverdueTime)} <= '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}' ) ) ");
                    break;
                default:
                    sql.Append($" and {nameof(CardVoucherInfo.UseState)} = {(int)useState} ");
                    break;
            }
        }
        #endregion
    }
}
