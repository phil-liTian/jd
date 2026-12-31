using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Order
{
    public  class DiscountCoreDeductModel
    {
        /// <summary>
        /// 核销编号 非必填 规则提供核销编号，用以回滚
        /// </summary>
        public string RightsID { get; set; }
        /// <summary>
        /// 核销的唯一标识
        /// </summary>
        public string SerialNo { get; set; }
        /// <summary>
        /// 回滚编号
        /// </summary>
        public string OrderRecord { get; set; }
    }
}
