using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    public class CashPoolMoneyModel
    {
        /// <summary>
        /// 可用资金
        /// </summary>
        public double AvailableMoney { get; set; }

        /// <summary>
        ///  占用资金
        /// </summary>
        public double OccupyMoney { get; set; }

        /// <summary>
        /// 使用资金
        /// </summary>
        public double UseMoney { get; set; }

        /// <summary>
        /// 占用锁定资金
        /// </summary>
        public double LockMoney { get; set; }

        /// <summary>
        /// 使用锁定资金
        /// </summary>
        public double UseLockMoney { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        public ApplyCategories Type { get; set; }
        /// <summary>
        /// 业务类型描述
        /// </summary>
        public string TypeDesc { get; set; }
    }
}