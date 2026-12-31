using Mc.Gift.MP.ContractModel.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public  class UpdateGiftOrderRequest:BaseIDRequest
    {
        /// <summary>
        /// 1、扣积分超时
        /// 2、发券超时
        /// 3、标记为已退积分
        /// 4、补发券
        /// 5、扣权益超时
        /// </summary>
        public int OpType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int OpVal { get; set; }
    }
}
