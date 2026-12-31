using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Nest;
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
    public static class CardVoucherInfoEsUtil
    {
        #region 券表通用的使用状态查询条件拼接
        /// <summary>
        /// 券表通用的使用状态查询条件拼接
        /// </summary>
        /// <param name="allQuery">全部查询条件</param>
        /// <param name="useState">券使用状态</param>
        /// <param name="dateTimeFormat">时间字段格式</param>
        /// <returns></returns>
        public static void GetUseStateFilter(List<QueryContainer> queryList, UseCouponState useState, string dateTimeFormat)
        {
            if (useState == UseCouponState.None)
            {
                return;
            }

            //券使用状态查询
            switch (useState)
            {
                case UseCouponState.Normal: //未使用券的应该要未到过期时间
                    queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.UseState), Value = UseCouponState.Normal });
                    queryList.Add(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OverdueTime), GreaterThan = DateTime.Now.ToUniversalTime().ToString(dateTimeFormat) });
                    //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.UseState), Value = UseCouponState.Normal });
                    //allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OverdueTime), GreaterThan = DateTime.Now.ToUniversalTime().ToString(dateTimeFormat) });
                    break;
                case UseCouponState.Expire:
                    /**
                    * 已过期的券有两种情况
                    * 1. 已处于过期状态
                    * 2. 处于未使用但是到了过期时间
                    */
                    var expireQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.UseState), Value = UseCouponState.Expire });
                    var normalOverQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.UseState), Value = UseCouponState.Normal });
                    normalOverQuery = normalOverQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OverdueTime), LessThanOrEqualTo = DateTime.Now.ToUniversalTime().ToString(dateTimeFormat) });
                    var overQuery = expireQuery || normalOverQuery;
                    queryList.Add(overQuery);
                    //allQuery = allQuery && overQuery;
                    break;
                default:
                    queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.UseState), Value = useState });
                    //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.UseState), Value = useState });
                    break;
            }

            //return allQuery;
        }
        #endregion
    }
}
