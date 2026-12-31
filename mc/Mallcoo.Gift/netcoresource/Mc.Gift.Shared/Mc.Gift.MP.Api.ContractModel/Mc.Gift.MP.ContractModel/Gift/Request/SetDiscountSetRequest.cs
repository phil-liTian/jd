using Mc.Gift.MP.ContractModel.Base;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public  class SetDiscountSetRequest:BaseMallIDRequest
    {
        /// <summary>
        /// 编号
        /// </summary>
        public string OrderRecord { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; } = Status.Normal;
    }
}
