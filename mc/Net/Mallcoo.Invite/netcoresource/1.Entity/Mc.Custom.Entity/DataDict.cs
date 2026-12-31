using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Custom.Entity
{
    public static class DataDict
    {

        #region 物品租赁
        /// <summary>
        /// 物品租赁期限-天
        /// </summary>
        public static IDictionary<Enum.Lease.LeaseDateLimit, string> LeaseItemDateLimit = new Dictionary<Enum.Lease.LeaseDateLimit, string>()
        {
            { Enum.Lease.LeaseDateLimit.today,"当天"},
            { Enum.Lease.LeaseDateLimit.tomorrow,"次日"},
            { Enum.Lease.LeaseDateLimit.dayAfterTomorrow,"第3天"},
            { Enum.Lease.LeaseDateLimit.aWeek,"第7天"},
            { Enum.Lease.LeaseDateLimit.halfAMonth,"第15天"}
        };
        #endregion
    }
}
